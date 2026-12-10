using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using static RPGzin.Core.ResolvedStateCodec;

namespace RPGzin.Core
{
    public sealed partial class DungeonGame
    {
        const int ResolvedVersion = 3;
        const int PreviousResolvedVersion = 2;
        const int CheckpointMagic = 0x43504752; // RGPC on disk.
        const int EventMagic = 0x45504752; // RGPE on disk.
        const int HashLength = 32;

        // Field order is part of the file format. References into the actor roster are
        // encoded separately as IDs, since the scheduler uses reference identity.
        static readonly FieldInfo[] AuthorityFields = new[]
        {
            "actors", "spawns", "edits", "lastStroke", "revision", "nextId", "round", "turnId", "encounters", "phase",
            "sequences", "acceptedIds", "initiativeTieBreak", "used", "block", "nominated",
            "<Activation>k__BackingField", "<Exceptional>k__BackingField", "<BasicAvailable>k__BackingField",
            "phaseStart", "openingDeadline", "token", "due", "pendingBudget", "disconnected", "disconnectedAt",
            "choosing", "resolutionPausedAt", "tolerance", "randomDraws",
            "loadouts", "automaticAbilities", "pulses", "controls", "effectsByAbility", "clockStats",
            "cooldownLengths", "cooldowns", "effectId", "numericActors", "numericEquipment",
            "absorptions", "temporaryAbsorptions", "revenge", "playableProfiles",
            "threatRules", "tauntImmune", "threat", "taunts", "experimentalMartial", "stances",
            "fieldTotems", "experimentalRecovery", "recoveryCheckpoint", "rewardedEncounters"
        }.Select(name => typeof(DungeonGame).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Campo ausente no esquema ARQ-08: " + name)).ToArray();

        // Other instance fields are captured through dedicated slots/configuration or belong to
        // presentation, diagnostics, execution services and the independent command replay.
        static readonly string[] OtherFields =
        {
            "map", "initiative", "blocks", "combatNumericProfiles", "numericProfile", "editorSession", "heroLimit", "timing",
            "commandLock", "inbox", "issued", "serving", "dice", "resolvedFrame", "resolvedFault", "resolvedEvents",
            "history", "playerHistory", "animationViewers", "damageEvents", "effect", "animation", "fromX", "fromY", "toX", "toY",
            "journal", "rolls", "transitions", "numericResults", "abilityEvents", "diagnostics"
        };

        internal static void ValidateAuthoritySchema()
        {
            var covered = AuthorityFields.Select(field => field.Name).Concat(OtherFields).ToHashSet(StringComparer.Ordinal);
            covered.Add(EnemyMemoryField.Name);
            var actual = typeof(DungeonGame).GetFields(BindingFlags.Instance | BindingFlags.NonPublic).Select(field => field.Name);
            if (!covered.SetEquals(actual)) throw new InvalidOperationException("Campos autoritativos novos exigem classificação no esquema.");
        }

        static readonly FieldInfo EnemyMemoryField = typeof(DungeonGame)
            .GetField(nameof(enemyLastSeen), BindingFlags.Instance | BindingFlags.NonPublic);

        static readonly Type[] ExtraSlots = { typeof(Terrain[,]), typeof(int), typeof(int[]), typeof(int[][]), typeof(int[]) };
        static int SlotCount(int version) =>
            AuthorityFields.Length + ExtraSlots.Length + (version == ResolvedVersion ? 1 : 0);

        sealed class ResolvedConfiguration
        {
            public string Content, Profile;
            public byte[] ProfileFingerprint;
            public bool Editor;
            public int HeroLimit;
            public long Choice, Decision, Disconnect;
            public long? Machine;
        }

        sealed class ResolvedFrame
        {
            public int Version;
            public byte[] Configuration, StateHash, Chain;
            public byte[][] Slots;
            public long Sequence, Tick;
        }

        sealed class ResolvedRecord
        {
            public byte[] Configuration, Previous, StateHash;
            public long Sequence, Tick;
            public (int index, byte[] value)[] Changes;
        }

        ResolvedFrame resolvedFrame;
        InvalidDataException resolvedFault;
        readonly List<byte[]> resolvedEvents = new List<byte[]>();

        /// <summary>Opt in to host-only resolved events. Supply the SHA-256 of the authority's content manifest.</summary>
        public void StartResolvedJournal(string contentSha256)
        {
            string identity = ContentIdentity(contentSha256);
            lock (commandLock)
            {
                if (resolvedFrame != null) throw new InvalidOperationException("Diário de autoridade já iniciado.");
                var configuration = new ResolvedConfiguration
                {
                    Content = identity, Profile = numericProfile.Id, ProfileFingerprint = Fingerprint(numericProfile),
                    Editor = editorSession, HeroLimit = heroLimit, Choice = timing.Choice, Decision = timing.Decision,
                    Disconnect = timing.Disconnect, Machine = timing.Machine
                };
                var initial = new ResolvedFrame
                {
                    Version = ResolvedVersion, Slots = SnapshotSlots(ResolvedVersion), Configuration = Encode(configuration), Tick = timing.Now(),
                    Chain = new byte[HashLength]
                };
                initial.StateHash = FrameHash(initial);
                resolvedFrame = initial;
            }
        }

        /// <summary>Full authoritative checkpoint. Never send these bytes to a player.</summary>
        public byte[] CaptureResolvedCheckpoint() => CaptureResolvedCheckpoint(false);

        public byte[] CaptureResolvedCheckpoint(bool discardEvents)
        {
            lock (commandLock)
            {
                RequireResolvedJournal();
                UpdateResolvedState(timing.Now(), advanceIdleClock: true);
                var frame = RequireResolvedJournal();
                byte[] checkpoint = Seal(w =>
                {
                    Preamble(w, CheckpointMagic, frame.Version);
                    Blob(w, frame.Configuration);
                    w.Write(frame.Sequence);
                    w.Write(frame.Tick);
                    w.Write(frame.Chain);
                    w.Write(frame.StateHash);
                    foreach (byte[] slot in frame.Slots) Blob(w, slot);
                });
                if (discardEvents) resolvedEvents.Clear();
                return checkpoint;
            }
        }

        /// <summary>State-changing receipts after the base checkpoint, in authoritative order.</summary>
        public IReadOnlyList<byte[]> ResolvedEvents()
        {
            lock (commandLock)
            {
                RequireResolvedJournal();
                return resolvedEvents.Select(bytes => (byte[])bytes.Clone()).ToArray();
            }
        }

        public string ResolvedStateHash()
        {
            lock (commandLock)
            {
                var frame = RequireResolvedJournal();
                return Hex(StateHash(frame.Version, frame.Configuration, frame.Tick, SnapshotSlots(frame.Version)));
            }
        }

        ResolvedFrame RequireResolvedJournal()
        {
            if (resolvedFault != null) throw new InvalidOperationException("O diário de autoridade não pode ser exportado.", resolvedFault);
            return resolvedFrame ?? throw new InvalidOperationException("O diário de autoridade não está habilitado.");
        }

        void RecordResolvedState(long settledAt)
        {
            if (resolvedFrame == null || resolvedFault != null) return;
            try { UpdateResolvedState(settledAt, advanceIdleClock: false); }
            catch (InvalidDataException e) { resolvedFault = e; }
        }

        void UpdateResolvedState(long settledAt, bool advanceIdleClock)
        {
            if (settledAt < resolvedFrame.Tick) throw new InvalidDataException("Relógio autoritativo retrocedeu.");
            var previous = resolvedFrame;
            var slots = SnapshotSlots(previous.Version);
            var changes = new List<int>();
            for (int i = 0; i < slots.Length; i++)
                if (!slots[i].SequenceEqual(previous.Slots[i])) changes.Add(i);
            if (changes.Count == 0 && (!advanceIdleClock || settledAt == previous.Tick)) return;

            var next = new ResolvedFrame
            {
                Version = previous.Version, Configuration = previous.Configuration, Sequence = checked(previous.Sequence + 1),
                Tick = settledAt, Slots = slots
            };
            next.StateHash = FrameHash(next);
            byte[] configurationKey = Hash(next.Configuration);
            byte[] record = Seal(w =>
            {
                Preamble(w, EventMagic, next.Version);
                w.Write(configurationKey);
                w.Write(next.Sequence);
                w.Write(next.Tick);
                w.Write(previous.Chain);
                w.Write(next.StateHash);
                w.Write(changes.Count);
                foreach (int index in changes)
                {
                    w.Write(index);
                    Blob(w, slots[index]);
                }
            });
            next.Chain = SealHash(record);
            resolvedEvents.Add(record);
            resolvedFrame = next;
        }

        /// <summary>
        /// Restore a new authority from closed state changes. No command dispatch or random draw is involved.
        /// The supplied clock and dice serve only inputs received after restoration.
        /// </summary>
        public static DungeonGame RestoreResolved(byte[] checkpoint, IEnumerable<byte[]> events, string contentSha256,
            E1NumericProfile profile = null, Func<long> now = null, IDice dice = null, string expectedStateHash = null)
        {
            if (events == null) throw new ArgumentNullException(nameof(events));
            profile ??= E1NumericProfile.Experimental;
            string identity = ContentIdentity(contentSha256);
            var frame = ReadCheckpoint(checkpoint);
            var configuration = Decode<ResolvedConfiguration>(frame.Configuration);
            ValidateConfiguration(configuration, identity, profile);
            for (int i = 0; i < frame.Slots.Length; i++) Decode(SlotType(i), frame.Slots[i]);

            long baseSequence = frame.Sequence;
            var seen = new Dictionary<long, byte[]> { [baseSequence] = frame.Chain };
            byte[] configurationKey = Hash(frame.Configuration);
            foreach (byte[] bytes in events)
            {
                var record = ReadEvent(bytes, frame.Version);
                if (!record.Configuration.SequenceEqual(configurationKey))
                    throw new InvalidDataException("Evento pertence a outro conteúdo ou configuração.");
                byte[] key = SealHash(bytes);
                if (seen.TryGetValue(record.Sequence, out byte[] duplicate))
                {
                    if (!key.SequenceEqual(duplicate)) throw new InvalidDataException("Evento repetido conflitante.");
                    continue;
                }
                if (record.Sequence <= baseSequence || record.Sequence - 1 != frame.Sequence ||
                    !record.Previous.SequenceEqual(frame.Chain) || record.Tick < frame.Tick ||
                    (record.Changes.Length == 0 && record.Tick == frame.Tick))
                    throw new InvalidDataException("Lacuna, ordem inválida ou cadeia divergente.");
                foreach (var (index, value) in record.Changes)
                {
                    Decode(SlotType(index), value);
                    frame.Slots[index] = value;
                }
                frame.Tick = record.Tick;
                frame.Sequence = record.Sequence;
                frame.Chain = key;
                frame.StateHash = record.StateHash;
                CheckFrameHash(frame);
                seen.Add(record.Sequence, key);
            }

            if (expectedStateHash != null && !string.Equals(Hex(frame.StateHash), expectedStateHash, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("O diário não alcançou o hash esperado.");

            var elapsed = Stopwatch.StartNew();
            now ??= () => elapsed.ElapsedMilliseconds;
            long origin = now(), settledAt = frame.Tick;
            var timing = new SchedulerTiming(() => checked(settledAt + (now() - origin)), configuration.Choice,
                configuration.Decision, configuration.Machine, configuration.Disconnect);
            var game = new DungeonGame(dice, configuration.Editor, timing, profile, configuration.HeroLimit);
            try { game.InstallSlots(frame.Slots); }
            catch (Exception e) when (e is ArgumentException || e is NullReferenceException)
            {
                throw new InvalidDataException("Referências de estado inválidas.", e);
            }
            game.resolvedFrame = frame;
            if (game.ResolvedStateHash() != Hex(frame.StateHash)) throw new InvalidDataException("Estado restaurado divergente.");
            if (frame.Version == PreviousResolvedVersion)
            {
                // The old chain has been verified in its original format. Start a new
                // chain at the same logical time without fabricating any observations.
                game.resolvedFrame = new ResolvedFrame
                {
                    Version = ResolvedVersion, Configuration = frame.Configuration, Tick = frame.Tick,
                    Chain = new byte[HashLength], Slots = game.SnapshotSlots(ResolvedVersion)
                };
                game.resolvedFrame.StateHash = FrameHash(game.resolvedFrame);
            }
            return game;
        }

        byte[][] SnapshotSlots(int version)
        {
            var result = new byte[SlotCount(version)][];
            for (int i = 0; i < AuthorityFields.Length; i++)
                result[i] = Encode(AuthorityFields[i].FieldType, AuthorityFields[i].GetValue(this));
            int index = AuthorityFields.Length;
            result[index++] = Encode(map.AuthorityTerrain());
            result[index++] = Encode(map.Revision);
            result[index++] = Encode(initiative.Select(actor => actor.id).ToArray());
            result[index++] = Encode(blocks.Select(group => group.Select(actor => actor.id).ToArray()).ToArray());
            result[index++] = Encode(combatNumericProfiles.Keys.OrderBy(number => number).ToArray());
            if (version == ResolvedVersion) result[index] = Encode(enemyLastSeen);
            return result;
        }

        void InstallSlots(byte[][] slots)
        {
            for (int i = 0; i < AuthorityFields.Length; i++)
            {
                object value = Decode(AuthorityFields[i].FieldType, slots[i]);
                if (value == null && AuthorityFields[i].FieldType.IsGenericType &&
                    Nullable.GetUnderlyingType(AuthorityFields[i].FieldType) == null)
                    throw new InvalidDataException("Coleção de estado ausente.");
                AuthorityFields[i].SetValue(this, value);
            }
            int index = AuthorityFields.Length;
            map.InstallAuthorityTerrain(Decode<Terrain[,]>(slots[index++]), Decode<int>(slots[index++]));
            if (actors.Any(a => a == null || a.id <= 0 || a.id >= nextId || a.hp < 0 || a.maxHp < a.hp) ||
                actors.Select(a => a.id).Distinct().Count() != actors.Count ||
                phase == null || spawns == null || edits == null || (turnId != 0 && Find(turnId)?.hp is not > 0))
                throw new InvalidDataException("Lista de atores ou turno inválido.");
            var byId = actors.ToDictionary(a => a.id);
            DungeonActor ResolveActor(int id) => byId.TryGetValue(id, out var actor) ? actor :
                throw new InvalidDataException("Ator de iniciativa ausente.");
            initiative.AddRange(Decode<int[]>(slots[index++]).Select(ResolveActor));
            foreach (var group in Decode<int[][]>(slots[index++])) blocks.Add(group.Select(ResolveActor).ToList());
            foreach (int number in Decode<int[]>(slots[index++])) combatNumericProfiles.Add(number, numericProfile);
            if (index < slots.Length)
            {
                var memory = Decode<Dictionary<int, (int Id, int X, int Y)>>(slots[index]);
                if (memory == null || (memory.Count != 0 && (phase != "combate" || threatRules == null)))
                    throw new InvalidDataException("Memória de inimigos inválida.");
                foreach (var entry in memory)
                {
                    var enemy = Find(entry.Key);
                    var target = Find(entry.Value.Id);
                    if (enemy == null || !enemy.monster || !enemy.automatic || enemy.hp <= 0 ||
                        enemy.encounter != encounters || target == null || target.monster || target.hp <= 0 ||
                        !map.Inside(entry.Value.X, entry.Value.Y))
                        throw new InvalidDataException("Referência de memória inválida.");
                    enemyLastSeen.Add(entry.Key, entry.Value);
                }
            }
            // Earlier checkpoints kept the last block index after clearing the
            // scheduler. Preserve the original bytes and hash until the next transition.
            bool closedScheduler = (phase == "derrota" || phase == "exploração" || phase == "concluída") &&
                blocks.Count == 0 && initiative.Count == 0 && used.Count == 0 && turnId == 0;
            int lastBlock = closedScheduler ? actors.Count : blocks.Count;
            if (block < 0 || block > lastBlock || revision < 0 || nextId < 1 || token < 0 || Activation < 0 || randomDraws < 0)
                throw new InvalidDataException("Contadores de combate inválidos.");
        }

        static Type SlotType(int i) => i < AuthorityFields.Length ? AuthorityFields[i].FieldType :
            i < AuthorityFields.Length + ExtraSlots.Length ? ExtraSlots[i - AuthorityFields.Length] :
            EnemyMemoryField.FieldType;

        static ResolvedFrame ReadCheckpoint(byte[] bytes) => OpenSealed(bytes, r =>
        {
            int version = ReadVersion(r, CheckpointMagic);
            var frame = new ResolvedFrame
            {
                Version = version, Configuration = Blob(r), Sequence = r.ReadInt64(), Tick = r.ReadInt64(),
                Chain = ReadHash(r), StateHash = ReadHash(r), Slots = new byte[SlotCount(version)][]
            };
            if (frame.Sequence < 0 || (frame.Sequence == 0) != frame.Chain.All(b => b == 0))
                throw new InvalidDataException("Posição de checkpoint inválida.");
            for (int i = 0; i < frame.Slots.Length; i++) frame.Slots[i] = Blob(r);
            CheckFrameHash(frame);
            return frame;
        });

        static ResolvedRecord ReadEvent(byte[] bytes, int version) => OpenSealed(bytes, r =>
        {
            if (ReadVersion(r, EventMagic) != version)
                throw new InvalidDataException("Versão de evento incompatível com o checkpoint.");
            var record = new ResolvedRecord
            {
                Configuration = ReadHash(r), Sequence = r.ReadInt64(), Tick = r.ReadInt64(),
                Previous = ReadHash(r), StateHash = ReadHash(r), Changes = new (int, byte[])[Count(r, SlotCount(version))]
            };
            int previous = -1;
            if (record.Sequence <= 0) throw new InvalidDataException("Sequência de evento inválida.");
            for (int i = 0; i < record.Changes.Length; i++)
            {
                int index = Count(r, SlotCount(version) - 1);
                if (index <= previous) throw new InvalidDataException("Campos de evento fora de ordem.");
                previous = index;
                record.Changes[i] = (index, Blob(r));
            }
            return record;
        });

        static void ValidateConfiguration(ResolvedConfiguration configuration, string content, E1NumericProfile profile)
        {
            if (configuration == null || configuration.Content != content || configuration.Profile != profile.Id ||
                configuration.ProfileFingerprint == null || !configuration.ProfileFingerprint.SequenceEqual(Fingerprint(profile)))
                throw new InvalidDataException("Perfil ou conteúdo incompatível com o checkpoint.");
            if (configuration.HeroLimit < 1 || configuration.HeroLimit > 32 || configuration.Choice <= 0 ||
                configuration.Decision <= 0 || configuration.Machine <= 0 || configuration.Disconnect < 0)
                throw new InvalidDataException("Configuração do agendador inválida.");
        }

        static string ContentIdentity(string hash)
        {
            if (hash == null || hash.Length != 64 || !hash.All(Uri.IsHexDigit))
                throw new ArgumentException("Informe o SHA-256 do manifesto de conteúdo.", nameof(hash));
            return hash.ToLowerInvariant();
        }

        static byte[] Fingerprint(E1NumericProfile profile) => Hash(Encode(profile));
        static byte[] Hash(byte[] bytes) { using var sha = SHA256.Create(); return sha.ComputeHash(bytes); }
        static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        static byte[] SealHash(byte[] bytes) => bytes.Skip(bytes.Length - HashLength).ToArray();
        static byte[] ReadHash(BinaryReader reader)
        {
            var value = reader.ReadBytes(HashLength);
            if (value.Length != HashLength) throw new InvalidDataException("Hash truncado.");
            return value;
        }

        static byte[] Seal(Action<BinaryWriter> body)
        {
            byte[] payload = Pack(body), hash = Hash(payload);
            return Pack(w => { w.Write(payload); w.Write(hash); });
        }

        static T OpenSealed<T>(byte[] bytes, Func<BinaryReader, T> read)
        {
            if (bytes == null || bytes.Length <= HashLength || bytes.Length > Limit)
                throw new InvalidDataException("Envelope de estado inválido.");
            byte[] payload = bytes.Take(bytes.Length - HashLength).ToArray();
            if (!Hash(payload).SequenceEqual(SealHash(bytes))) throw new InvalidDataException("Checksum do registro inválido.");
            return Unpack(payload, read);
        }

        static void Preamble(BinaryWriter w, int magic, int version) { w.Write(magic); w.Write(version); }

        static int ReadVersion(BinaryReader r, int magic)
        {
            if (r.ReadInt32() != magic) throw new InvalidDataException("Tipo de registro incompatível.");
            int version = r.ReadInt32();
            if (version != PreviousResolvedVersion && version != ResolvedVersion)
                throw new InvalidDataException("Versão de registro incompatível.");
            return version;
        }

        static byte[] FrameHash(ResolvedFrame frame) => StateHash(frame.Version, frame.Configuration, frame.Tick, frame.Slots);
        static byte[] StateHash(int version, byte[] configuration, long tick, byte[][] slots) => Hash(Pack(w =>
        {
            w.Write(version);
            Blob(w, configuration);
            w.Write(tick);
            foreach (var slot in slots) Blob(w, slot);
        }));

        static void CheckFrameHash(ResolvedFrame frame)
        {
            if (!FrameHash(frame).SequenceEqual(frame.StateHash)) throw new InvalidDataException("Hash de estado divergente.");
        }
    }
}
