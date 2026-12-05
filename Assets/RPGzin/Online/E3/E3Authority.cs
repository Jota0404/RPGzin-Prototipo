using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using RPGzin.Core;
using RPGzin.Lab;

namespace RPGzin.Online
{
    internal enum E3Role { Player, Master }

    internal sealed class E3Capacity
    {
        internal const int MinConnections = 2, DefaultConnections = 3, MaxMasterConnections = 1, CharacterSlots = 3;
        internal const int MaxConnections = CharacterSlots + MaxMasterConnections;
        internal int Connections { get; }
        internal int RelayGuestConnections => Connections - 1; // The allocation already includes the host.

        internal E3Capacity(int connections)
        {
            if (connections < MinConnections || connections > MaxConnections)
                throw new ArgumentOutOfRangeException(nameof(connections));
            Connections = connections;
        }
    }

    [Serializable]
    internal sealed class E3Sheet
    {
        public string profileId, characterId, loadoutId, name;
        public int race, actorClass, role, gear;
        public string[] bar;

        internal static E3Sheet From(ConfirmedCharacter character) => new E3Sheet
        {
            profileId = character.ProfileId.ToString("D"), characterId = character.CharacterId.ToString("D"),
            loadoutId = character.LoadoutId.ToString("D"), name = character.Name, bar = character.Bar.ToArray(),
            race = (int)character.Sheet.Race, actorClass = (int)character.Sheet.Class,
            role = (int)character.Sheet.Role, gear = (int)character.Sheet.Gear
        };

        internal bool TryRead(E1AbilityPackage package, out E1PlayableProfile sheet)
        {
            sheet = new E1PlayableProfile((E1Race)race, (E1Class)actorClass, (E1Role)role, (E1Gear)gear);
            return Identity(profileId) && Identity(characterId) && Identity(loadoutId) &&
                !string.IsNullOrWhiteSpace(name) && name.Length <= 80 && !name.Any(char.IsControl) &&
                sheet.Class == E1Class.Warrior && bar != null && bar.Length > 0 && bar.Length <= 32 &&
                bar.All(id => !string.IsNullOrEmpty(id) && id.Length <= 128) &&
                bar.Distinct(StringComparer.Ordinal).Count() == bar.Length && package.IsPlayableSelection(sheet, bar);
        }

        static bool Identity(string id) => Guid.TryParseExact(id, "D", out var value) && value != Guid.Empty;
    }

    [Serializable]
    internal sealed class E3Request
    {
        public int sequence, revision, actor, x, y, target;
        public string action, ability;
        public E3Sheet sheet;
    }

    [Serializable]
    internal sealed class E3Actor
    {
        public int id, x, y;
        public string name, health;
        public bool monster, controlled;
    }

    [Serializable]
    internal sealed class E3Snapshot
    {
        public E3Role role;
        public string phase, error, pause;
        public int revision, connections, maxConnections, characterSlots, activeActor, turn, nominated, actionActor;
        public long decisionMilliseconds;
        public bool masterPresent, sheetAdmitted;
        public int acknowledged;
        public E3Diagnostics[] diagnostics;
        public int[] ownedActors, eligible, controllerCandidates;
        public E3Actor[] actors;
        public DungeonTile[] tiles, spawns;
        public DungeonCastNotice[] casting;
        public string[] history, actionBar;
        public E3Sheet[] ownedSheets;
        internal E3Sheet OwnSheet => ownedSheets.FirstOrDefault();
    }

    [Serializable]
    internal sealed class E3Diagnostics
    {
        public long sentBytes, receivedBytes, receivedCommands, accepted, rejected, departures, returns;
    }

    internal sealed class E3Authority
    {
        sealed class Participant
        {
            internal E3Role Role;
            internal readonly HashSet<ulong> Slots = new HashSet<ulong>();
            internal ulong Active, Identity;
            internal bool Connected, Returning;
            internal string ReturnTicket;
            internal int Sequence, Vote;
        }

        internal const string Full = "Sala no limite de conexões.";
        internal const string Denied = "Comando reservado ao Mestre.";
        internal const string NotOwned = "Ator fora do controle desta conexão.";
        internal const string InvalidReturn = "Credencial de retorno inválida ou sessão indisponível.";
        const ulong Mage = 1, Warrior = 2, Shaman = 3;
        readonly Dictionary<ulong, Participant> participants = new Dictionary<ulong, Participant>();
        readonly Dictionary<string, Participant> absent = new Dictionary<string, Participant>(StringComparer.Ordinal);
        readonly Dictionary<ulong, int> actorsBySlot;
        readonly E3Capacity capacity;
        readonly E1LabSession lab;
        readonly E1AbilityPackage package;
        readonly string masterInvite;
        readonly E3PauseClock clock;
        E3Sheet admitted;
        bool masterInviteUsed;
        string publishedPause = "";

        internal E3Authority(E3Capacity capacity, E1AbilityPackage package, Func<long> now,
            E3Role hostRole, string masterInvite, string auditContentHash,
            long choiceMilliseconds = 10000, long decisionMilliseconds = 60000)
        {
            this.capacity = capacity;
            this.package = package;
            this.masterInvite = masterInvite;
            clock = new E3PauseClock(now);
            var timing = new SchedulerTiming(clock.Advance, choiceMilliseconds, decisionMilliseconds);
            lab = new E1LabSession(clock.Advance, networkTiming: timing);
            actorsBySlot = new[] { Mage, Warrior, Shaman }.ToDictionary(slot => slot, lab.UnitFor);
            if (auditContentHash != null) lab.Game.StartResolvedJournal(auditContentHash);
            var host = new Participant { Role = hostRole };
            participants.Add(0, host);
            if (hostRole == E3Role.Player) Assign(host, Mage);
        }

        internal DungeonGame Game => lab.Game;
        int ActorFor(ulong slot) => actorsBySlot[slot];
        bool MasterPresent => participants.Values.Any(p => p.Connected && p.Role == E3Role.Master);
        bool Preparing => lab.Board.phase == "preparação";
        string Pause => clock.MasterMissing ? "master" : clock.PlayerPause ? "player" : "";
        static void Assign(Participant participant, ulong slot)
        {
            participant.Slots.Add(slot);
            if (participant.Active == 0) participant.Active = slot;
        }

        internal string Reserve(ulong connection, string invite, string returnTicket = null)
        {
            if (returnTicket != null)
            {
                if (!IsTicket(returnTicket) || !absent.Remove(returnTicket, out var original)) return InvalidReturn;
                original.Returning = true;
                participants.Add(connection, original);
                return null;
            }
            if (participants.Count + absent.Count >= capacity.Connections) return Full;
            bool wantsMaster = !string.IsNullOrEmpty(invite);
            if (wantsMaster && (masterInviteUsed || masterInvite == null || invite != masterInvite ||
                participants.Values.Count(p => p.Role == E3Role.Master) >= E3Capacity.MaxMasterConnections))
                return "Convite de Mestre indisponível.";
            participants.Add(connection, new Participant { Identity = connection, Role = wantsMaster ? E3Role.Master : E3Role.Player });
            return null;
        }

        internal (string Ticket, bool Returned) Connected(ulong connection)
        {
            var participant = participants[connection];
            bool returned = participant.Returning;
            participant.Returning = false;
            participant.Connected = true;
            if (connection != 0) participant.ReturnTicket ??= NewTicket();
            if (participant.Role == E3Role.Master)
            {
                masterInviteUsed = true;
                clock.SetMasterMissing(false);
            }
            else if (returned) clock.SetPlayerMissing(participant.Identity, false);
            ClearVotes();
            FillOpenSlots();
            return (participant.ReturnTicket, returned);
        }

        internal void Disconnected(ulong connection)
        {
            if (!participants.Remove(connection, out var participant)) return;
            bool wasConnected = participant.Connected;
            participant.Connected = false;
            participant.Returning = false;
            if (participant.ReturnTicket != null) absent.Add(participant.ReturnTicket, participant);
            ClearVotes();
            if (!wasConnected) return;
            if (participant.Role == E3Role.Master) clock.SetMasterMissing(true);
            else if (participant.Slots.Count != 0) clock.SetPlayerMissing(participant.Identity, true);
        }

        internal static bool IsTicket(string value) => value?.Length == 64 &&
            value.All(c => c >= '0' && c <= '9' || c >= 'A' && c <= 'F');

        static string NewTicket()
        {
            using var source = RandomNumberGenerator.Create();
            var bytes = new byte[32];
            source.GetBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "");
        }

        void ClearVotes()
        {
            foreach (var participant in participants.Values) participant.Vote = 0;
        }

        void FillOpenSlots()
        {
            if (admitted == null || !Preparing) return;
            var available = new[] { Mage, Shaman }.Where(slot =>
                !participants.Values.Concat(absent.Values).Any(p => p.Slots.Contains(slot)));
            var waiting = participants.Values.Where(p => p.Connected && p.Role == E3Role.Player && p.Active == 0);
            foreach (var entry in waiting.Zip(available, (participant, slot) => (participant, slot)).ToArray())
                Assign(entry.participant, entry.slot);
        }

        internal bool Poll()
        {
            clock.Advance();
            string before = publishedPause;
            publishedPause = Pause;
            bool changed = publishedPause.Length == 0 && lab.PollDeadline();
            if (changed) clock.SetCombat(lab.Board.phase == "combate");
            return changed || before != publishedPause;
        }

        internal string Execute(ulong connection, E3Request request)
        {
            if (!participants.TryGetValue(connection, out var sender) || !sender.Connected ||
                request == null || request.sequence <= sender.Sequence)
                return "Pedido indisponível ou repetido.";
            if (request.revision != Game.Revision) return "A mesa mudou; tente novamente.";

            clock.Advance();
            string error = Apply(sender, request);
            if (error == null) sender.Sequence = request.sequence;
            return error;
        }

        string Apply(Participant sender, E3Request request)
        {
            bool master = sender.Role == E3Role.Master;
            if (Pause.Length != 0 && request.action != "view") return "Mesa pausada.";
            switch (request.action)
            {
                case "sheet": return Admit(sender, request.sheet);
                case "share": return Vote(sender, request.actor);
                case "view":
                    ulong slot = sender.Slots.FirstOrDefault(candidate => ActorFor(candidate) == request.actor);
                    if (slot == 0) return NotOwned;
                    sender.Active = slot;
                    return null;
                case "begin":
                case "combat":
                case "choose":
                case "recover":
                    if (!master) return Denied;
                    if (request.action == "begin" && admitted == null) return "Aguarde a ficha confirmada.";
                    break;
                case "move":
                case "attack":
                case "ability":
                case "turn":
                case "accept":
                    if (master)
                    {
                        if (request.action == "accept" || !lab.Board.actors.Any(a => a.id == request.actor && a.monster))
                            return NotOwned;
                    }
                    else if (!sender.Slots.Any(owned => ActorFor(owned) == request.actor)) return NotOwned;
                    break;
                case "nominate":
                    if (!master && !Game.View(sender.Active, false).eligible.Contains(request.actor)) return NotOwned;
                    break;
                default: return "Comando indisponível nesta bancada.";
            }

            ulong actorOwner = sender.Slots.FirstOrDefault(slot => ActorFor(slot) == request.actor);
            ulong identity = master ? 0 : actorOwner != 0 ? actorOwner : sender.Active;
            if (!master && identity == 0) return NotOwned;
            if (request.target > 0 && !Game.View(identity, master).actors.Any(a => a.id == request.target))
                return "Ação indisponível.";
            if (request.action == "ability" && !Game.TryGetInstalledAbility(request.actor, request.ability, out _))
                return "Ação indisponível.";
            var command = new DungeonCommand
            {
                action = request.action, actor = request.actor, target = request.target,
                x = request.x, y = request.y, choice = request.ability
            };
            bool accepted = lab.Send(identity, master, command, out var error);
            clock.SetCombat(lab.Board.phase == "combate");
            return accepted ? null : error;
        }

        string Admit(Participant sender, E3Sheet sheet)
        {
            if (sender.Role != E3Role.Player || !Preparing || admitted != null || sender.Slots.Count != 0)
                return "Vaga da ficha persistente indisponível.";
            if (sheet == null || !sheet.TryRead(package, out var profile)) return "Ficha inelegível.";
            lab.InstallPrepared(profile, package, sheet.bar);
            admitted = sheet;
            Assign(sender, Warrior);
            ClearVotes();
            FillOpenSlots();
            return null;
        }

        string Vote(Participant sender, int actor)
        {
            if (!Preparing || sender.Role != E3Role.Player ||
                participants.Values.Concat(absent.Values).Any(p => p.Slots.Contains(Shaman)))
                return "Controle adicional indisponível.";
            var group = participants.Values.Where(p => p.Connected && p.Role == E3Role.Player).ToArray();
            var candidate = group.SingleOrDefault(p => p.Active != 0 && ActorFor(p.Active) == actor);
            if (candidate == null || group.Length < 2) return "O grupo precisa autorizar o controle adicional.";
            sender.Vote = actor;
            if (group.All(p => p.Vote == actor))
            {
                Assign(candidate, Shaman);
                ClearVotes();
            }
            return null;
        }

        internal E3Snapshot Project(ulong connection, string error)
        {
            var recipient = participants[connection];
            bool master = recipient.Role == E3Role.Master;
            var view = Game.View(recipient.Active, master);
            bool preparation = view.phase == "preparação";
            int[] owned = recipient.Slots.Select(ActorFor).OrderBy(id => id).ToArray();
            int warriorId = ActorFor(Warrior);
            var ownSheet = recipient.Slots.Contains(Warrior) ? admitted : null;
            int active = recipient.Active == 0 ? 0 : ActorFor(recipient.Active);
            int actionActor = master ? (view.actors.Any(a => a.id == view.turnId && a.monster) ? view.turnId : 0) : active;
            var visible = view.actors.Where(a => master || (preparation ? owned.Contains(a.id) : true));
            return new E3Snapshot
            {
                role = recipient.Role, phase = view.phase, error = error, revision = view.revision, pause = Pause,
                decisionMilliseconds = Game.RemainingDecisionMilliseconds,
                connections = participants.Values.Count(p => p.Connected), maxConnections = capacity.Connections,
                characterSlots = E3Capacity.CharacterSlots, masterPresent = MasterPresent, sheetAdmitted = admitted != null,
                ownedActors = owned, activeActor = active, actionActor = actionActor,
                actionBar = view.phase == "combate" && actionActor != 0 && actionActor == view.turnId
                    ? (actionActor == warriorId && ownSheet != null ? ownSheet.bar : Game.InstalledAbilityIds(actionActor))
                    : Array.Empty<string>(),
                ownedSheets = ownSheet == null ? Array.Empty<E3Sheet>() : new[] { ownSheet },
                turn = view.turnId, eligible = view.eligible.ToArray(), nominated = view.nominated,
                tiles = preparation && !master ? Array.Empty<DungeonTile>() : view.tiles.ToArray(),
                spawns = view.spawns.ToArray(), casting = view.casting.ToArray(), history = view.history.ToArray(),
                controllerCandidates = preparation && !master && !participants.Values.Any(p => p.Slots.Contains(Shaman))
                    ? participants.Values.Where(p => p.Connected && p.Role == E3Role.Player && p.Active != 0)
                        .Select(p => ActorFor(p.Active)).OrderBy(id => id).ToArray() : Array.Empty<int>(),
                actors = visible.Select(a => new E3Actor
                {
                    id = a.id, name = a.id == warriorId && admitted != null ? admitted.name : a.name,
                    x = preparation && !master ? -1 : a.x, y = preparation && !master ? -1 : a.y,
                    monster = a.monster, controlled = owned.Contains(a.id),
                    health = master || (a.owner == recipient.Active && !a.monster) ? $"{a.hp}/{a.maxHp}" : a.health
                }).ToArray()
            };
        }
    }
}
