using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using RPGzin.Core;

static class ResolvedJournalTests
{
    internal const string Content = "97946a65d7639906f60fac1382ee621f51f80b767ca31d8c671cfaa0c733f059";

    sealed class ForbiddenDice : IDice
    {
        public int Roll(int sides) => throw new InvalidOperationException("ARQ-08: restauração tentou sortear.");
    }

    internal sealed class Proof
    {
        readonly DungeonGame live;
        readonly byte[] initial;

        public Proof(DungeonGame game)
        {
            live = game;
            live.StartResolvedJournal(Content);
            initial = live.CaptureResolvedCheckpoint();
        }

        public (byte[] bytes, int eventCount) Checkpoint()
        {
            byte[] bytes = live.CaptureResolvedCheckpoint();
            return (bytes, live.ResolvedEvents().Count);
        }

        public DungeonGame Verify((byte[] bytes, int eventCount) midpoint, Func<DungeonGame, bool> observation,
            Action<bool, string> check, string description)
        {
            var events = live.ResolvedEvents();
            var all = DungeonGame.RestoreResolved(initial, events, Content, now: () => 0, dice: new ForbiddenDice());
            var suffix = DungeonGame.RestoreResolved(midpoint.bytes, events.Skip(midpoint.eventCount), Content,
                now: () => 0, dice: new ForbiddenDice());
            check(live.ResolvedStateHash() == all.ResolvedStateHash() && all.ResolvedStateHash() == suffix.ResolvedStateHash() &&
                observation(all) && observation(suffix), "ARQ-08 três caminhos: " + description);
            return suffix;
        }
    }

    static int Mana(DungeonGame game, int id) => game.TryGetResource(id, out var balance) ? balance.Current : -1;
    static DungeonActor Actor(DungeonGame game, int id) => game.View(0, true).actors.Single(a => a.id == id);

    static bool Invalid(Action action)
    {
        try { action(); return false; }
        catch (InvalidDataException) { return true; }
    }

    // Used only for negative format tests that need to reach semantic checks after checksum validation.
    static byte[] Reseal(byte[] bytes, Action<byte[]> change)
    {
        var copy = (byte[])bytes.Clone();
        change(copy);
        var checksum = SHA256.HashData(copy.AsSpan(0, copy.Length - 32));
        checksum.CopyTo(copy, copy.Length - 32);
        return copy;
    }

    internal static void VerifyVersion2(string path, Action<bool, string> check)
    {
        using var reader = new BinaryReader(File.OpenRead(path));
        if (reader.ReadString() != "rpgzin-arq08-fixture-v1" || reader.ReadString() != Content)
            throw new InvalidDataException("Fixture ARQ-08 desconhecida.");

        string hash = reader.ReadString();
        byte[] Segment() => reader.ReadBytes(reader.ReadInt32());
        byte[] initial = Segment(), midpoint = Segment();
        int prefix = reader.ReadInt32(), count = reader.ReadInt32();
        var events = Enumerable.Range(0, count).Select(_ => Segment()).ToArray();
        if (BitConverter.ToInt32(initial, 4) != 2)
            throw new InvalidDataException("A prova requer uma fixture da revisão v2.");

        DungeonGame Restore(byte[] checkpoint, byte[][] suffix) => DungeonGame.RestoreResolved(checkpoint,
            suffix, Content, now: () => 0, dice: new ForbiddenDice(), expectedStateHash: hash);
        var full = Restore(initial, events);
        var fromMiddle = Restore(midpoint, events.Skip(prefix).ToArray());
        byte[] migrated = full.CaptureResolvedCheckpoint();
        check(BitConverter.ToInt32(migrated, 4) == 3 && full.ResolvedStateHash() == fromMiddle.ResolvedStateHash() &&
            full.View(0, true).turnId == 1 && Actor(full, 2).hp == 14 && Mana(full, 1) == 8 &&
            Invalid(() => DungeonGame.RestoreResolved(initial, events, Content, expectedStateHash: new string('0', 64))) &&
            Invalid(() => DungeonGame.RestoreResolved(migrated, events, Content)),
            "ARQ-08 v2 restaura diário completo e sufixo, valida o hash antigo e emite checkpoint v3");

        check(full.Apply(7, false, new DungeonCommand { action = "turn", actor = 1, sequence = 1000,
            revision = full.Revision }, out _) &&
            DungeonGame.RestoreResolved(migrated, full.ResolvedEvents(), Content, now: () => 0,
                dice: new ForbiddenDice(), expectedStateHash: full.ResolvedStateHash()).View(0, true).turnId == 2,
            "ARQ-08 continuação de v2 gravada e reduzida em uma nova cadeia v3");
    }

    public static void Run(Action<bool, string> check, string evidencePath = null)
    {
        DungeonGame.ValidateAuthoritySchema();
        const int hero = 1, foe = 2;
        const string skill = "preparo-arq08";
        long now = 100, restoredNow = 1000;
        int sequence = 0;
        var game = new DungeonGame(new SequenceDice(20, 1, 501, 3),
            timing: new SchedulerTiming(() => now, decisionMilliseconds: 60, machineMilliseconds: 25));
        game.StartResolvedJournal(Content);
        byte[] initial = game.CaptureResolvedCheckpoint();

        DungeonCommand Command(DungeonGame authority, string action, int actor = 0, int target = 0, string choice = null,
            int x = 0, int y = 0) => new DungeonCommand
            {
                action = action, actor = actor, target = target, choice = choice, x = x, y = y,
                species = "elfo", sequence = ++sequence, revision = authority.Revision, commandId = "arq08-" + sequence
            };

        void Send(DungeonCommand command, ulong sender = 0)
        {
            if (!game.Apply(sender, sender == 0, command, out string error)) throw new InvalidOperationException(error);
        }

        Send(Command(game, "hero", choice: "mago"), 7);
        Send(Command(game, "monster", choice: "lobo", x: 3, y: 1));
        Send(Command(game, "tile", choice: "Wall", x: 3, y: 3));
        Send(Command(game, "erase", x: 3, y: 3));
        var editorCopy = DungeonGame.RestoreResolved(initial, game.ResolvedEvents(), Content, now: () => now,
            dice: new ForbiddenDice());
        var undo = Command(game, "undo");
        check(game.Apply(0, true, undo, out _) && editorCopy.Apply(0, true, undo, out _) &&
            editorCopy.View(0, true).tiles.Single(t => t.x == 3 && t.y == 3).kind == "Wall",
            "ARQ-08 reconstitui grade de preparação e histórico autoritativo de desfazer");

        var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(hero, E1Class.Mage, attributes);
        game.SetE1Attributes(foe, E1Class.Npc, attributes);
        game.ConfigureAbilities(hero, new CombatResource(ResourceKind.Mana, 10, 10),
            new AbilityDefinition(skill, ResourceKind.Mana, 3, 3, AbilityAction.Main, prepared: true, targetsAllies: false));
        game.ConfigureAbilityEffects(hero, skill, new NumericImpact(new E1CombatComponent(E1ImpactKind.Physical,
            false, new E1Magnitude(new E1Amount(6)))));
        game.ConfigureAbilityClock(hero, skill, 2);
        Send(Command(game, "begin"));
        Send(Command(game, "combat"));
        now = 115;
        var prepare = Command(game, "ability", hero, foe, skill);
        Send(prepare, 7);
        long heroDeadline = game.DeadlineToken;
        now = 159;
        byte[] checkpoint = game.CaptureResolvedCheckpoint();
        var prefix = game.ResolvedEvents().ToArray();

        // A passive checkpoint captures elapsed monotonic time even without a command at that instant.
        var fork = DungeonGame.RestoreResolved(checkpoint, Array.Empty<byte[]>(), Content, now: () => restoredNow,
            dice: new SequenceDice(501, 3));
        check(fork.ResolvedStateHash() == game.ResolvedStateHash() &&
            fork.View(7, false).actors.Single(a => a.id == hero).initiative == 20 &&
            Mana(fork, hero) == 7 && !Actor(fork, hero).action && fork.CooldownRemaining(hero, skill) == 2 &&
            fork.DeadlineToken == heroDeadline && fork.RandomDraws == 2 && fork.AbilityEvents.Count == 0 &&
            fork.View(0, true).history.Count == 0 && fork.NumericResults.Count == 0,
            "ARQ-08 checkpoint conserva iniciativa, orçamento, recarga e mana sem importar apresentação");

        long pauseClock = 2000, resumedClock = 3000;
        var paused = DungeonGame.RestoreResolved(checkpoint, Array.Empty<byte[]>(), Content, now: () => pauseClock,
            dice: new ForbiddenDice());
        bool disconnected = paused.SetDisconnected(7, true);
        pauseClock += 10;
        var resumed = DungeonGame.RestoreResolved(paused.CaptureResolvedCheckpoint(), Array.Empty<byte[]>(), Content,
            now: () => resumedClock, dice: new ForbiddenDice());
        resumedClock += 20;
        bool stayedPaused = !resumed.PollDeadline(heroDeadline) && resumed.View(0, true).turnId == hero;
        bool reconnected = resumed.SetDisconnected(7, false) && !resumed.PollDeadline(heroDeadline);
        resumedClock++;
        check(disconnected && stayedPaused && reconnected && resumed.PollDeadline(heroDeadline) &&
            resumed.View(0, true).turnId == foe, "ARQ-08 restaura pausa lógica e conserva o prazo depois da retomada");

        var duplicate = Command(game, "ability", hero, foe, skill);
        duplicate.commandId = prepare.commandId;
        int before = fork.Revision;
        check(!fork.Apply(7, false, duplicate, out var error) && error.Contains("repetido") &&
            !game.Apply(7, false, duplicate, out _) && fork.Revision == before && Mana(fork, hero) == 7 &&
            !fork.PollDeadline(heroDeadline) && !game.PollDeadline(heroDeadline),
            "ARQ-08 preserva deduplicação e o último milissegundo do relógio");
        restoredNow++;
        now++;
        check(fork.PollDeadline(heroDeadline) && game.PollDeadline(heroDeadline) && !fork.PollDeadline(heroDeadline) &&
            fork.View(0, true).turnId == foe && fork.ResolvedStateHash() == game.ResolvedStateHash(),
            "ARQ-08 prazo restaurado vence na igualdade e invalida callback anterior");

        var pass = Command(game, "turn", foe);
        Send(pass);
        check(fork.Apply(0, true, pass, out _) && Actor(fork, foe).hp == 14 && Mana(fork, hero) == 8 &&
            Actor(fork, hero).action && fork.CooldownRemaining(hero, skill) == 1 &&
            fork.AbilityEvents.Single().Stage == AbilityStage.Completed && fork.AbilityEvents.Single().CommandId == prepare.commandId &&
            fork.NumericResults.Single().HealthLost == 6 && fork.RandomDraws == 4 && fork.ResolvedStateHash() == game.ResolvedStateHash(),
            "ARQ-08 continuidade conclui preparo uma vez, recupera mana e preserva a nova principal");

        var events = game.ResolvedEvents().ToArray();
        var all = DungeonGame.RestoreResolved(initial, events.Concat(new[] { events.Last() }), Content, dice: new ForbiddenDice());
        var suffix = DungeonGame.RestoreResolved(checkpoint, events.Skip(prefix.Length - 1), Content, dice: new ForbiddenDice());
        check(game.ResolvedStateHash() == all.ResolvedStateHash() && all.ResolvedStateHash() == suffix.ResolvedStateHash() &&
            suffix.View(0, true).round == 2 && suffix.View(0, true).turnId == hero && Actor(all, foe).hp == 14 &&
            Mana(suffix, hero) == 8 && suffix.CooldownRemaining(hero, skill) == 1 && suffix.NumericResults.Count == 0,
            "ARQ-08 execução, eventos completos e checkpoint com sufixo chegam aos mesmos valores e hash");

        byte[] corrupt = (byte[])events.Last().Clone();
        corrupt[corrupt.Length / 2] ^= 1;
        check(Invalid(() => DungeonGame.RestoreResolved(initial, events.Skip(1), Content)) &&
            Invalid(() => DungeonGame.RestoreResolved(initial, new[] { events[1], events[0] }, Content)) &&
            Invalid(() => DungeonGame.RestoreResolved(initial, events.Take(events.Length - 1), Content,
                expectedStateHash: game.ResolvedStateHash())) &&
            Invalid(() => DungeonGame.RestoreResolved(checkpoint, new[] { events[0] }, Content)) &&
            Invalid(() => DungeonGame.RestoreResolved(initial, events.Take(events.Length - 1).Append(corrupt), Content)) &&
            Invalid(() => DungeonGame.RestoreResolved(checkpoint.Take(checkpoint.Length - 1).ToArray(), Array.Empty<byte[]>(), Content)),
            "ARQ-08 rejeita lacuna, ordem incorreta, prefixo antigo, evento corrompido e checkpoint truncado");
        check(Invalid(() => DungeonGame.RestoreResolved(initial, events, new string('a', 64))) &&
            Invalid(() => DungeonGame.RestoreResolved(initial, events, Content, new E1NumericProfile("incompatível"))) &&
            Invalid(() => DungeonGame.RestoreResolved(Reseal(initial, bytes => bytes[4] = 255), events, Content)) &&
            Invalid(() => DungeonGame.RestoreResolved(initial, events.Append(Reseal(events.Last(), bytes => bytes[48] ^= 1)), Content)) &&
            Invalid(() => DungeonGame.RestoreResolved(initial, events.Take(events.Length - 1)
                .Append(Reseal(events.Last(), bytes => bytes[88] ^= 1)), Content)),
            "ARQ-08 valida conteúdo, perfil, versão, duplicata conflitante e hash final");

        if (evidencePath != null)
        {
            using var evidence = new BinaryWriter(File.Create(evidencePath));
            evidence.Write("rpgzin-arq08-fixture-v1");
            evidence.Write(Content);
            evidence.Write(game.ResolvedStateHash());
            void Segment(byte[] bytes) { evidence.Write(bytes.Length); evidence.Write(bytes); }
            Segment(initial);
            Segment(checkpoint);
            evidence.Write(prefix.Length);
            evidence.Write(events.Length);
            foreach (byte[] entry in events) Segment(entry);
            Console.WriteLine($"ARQ-08 estado={game.ResolvedStateHash()} eventos={events.Length} checkpoint={prefix.Length}");
        }
    }
}
