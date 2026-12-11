using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using RPGzin.Core;

sealed class MatrixDice : IDice
{
    static readonly int[] Initiatives = { 20, 1, 17 };
    uint state;
    int initiative;

    internal MatrixDice(int seed) => state = (uint)seed;

    public int Roll(int sides)
    {
        // The scripted actors retain their initiative. Impact rolls vary by seed
        // inside the hit band so every scenario reaches its intended branch.
        if (sides == 20) return Initiatives[initiative++ % Initiatives.Length];
        state = unchecked(state * 1664525u + 1013904223u);
        return sides == 10000 ? 1001 + (int)(state % 7000) : 1 + (int)(state % (uint)sides);
    }
}

static class E4Matrix
{
    static readonly int[] Seeds = { 1, 7, 19, 32, 97, 509, 858, 1081 };
    enum Scenario { Corredor, FocoBloqueado, AmeaçaConcorrente, SemAlvo, Recusa, Relógio, MapaAberto }

    internal sealed record Decision(string Kind, bool Accepted, int Revisions, int Steps, int Effects, int Falls);
    internal sealed record Sample(string Scenario, int Seed, int Width, int Height, int Actors, Decision Decision, double Milliseconds);
    internal sealed record Proof(string Scenario, int Seed, string State, string Events, string Replay,
        int Rounds, long Dice, Decision[] Decisions);

    internal sealed class Recorder
    {
        readonly string scenario;
        readonly int seed;
        readonly List<Sample> samples;
        readonly List<Decision> decisions = new();
        internal DungeonGame Game { get; private set; }
        byte[] initial;
        int width, height, actors;

        internal Recorder(string scenario, int seed, List<Sample> samples)
        {
            this.scenario = scenario;
            this.seed = seed;
            this.samples = samples;
        }

        internal void Begin(DungeonGame game, bool alreadyRecording = true)
        {
            Game = game;
            if (!alreadyRecording) Game.StartResolvedJournal(ResolvedJournalTests.Content);
            initial = Game.CaptureResolvedCheckpoint();
            var board = Game.View(0, true);
            (width, height, actors) = (board.width, board.height, board.actors.Count);
        }

        internal bool Measure(string kind, Func<bool> action)
        {
            int beforeRevision = Game.Revision;
            int transitions = Game.TurnTransitions.Count;
            int effects = Game.AbilityEvents.Count + Game.NumericResults.Count;
            long start = Stopwatch.GetTimestamp();
            bool accepted = action();
            double elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

            var added = Game.TurnTransitions.Skip(transitions).ToArray();
            var decision = new Decision(kind, accepted, Game.Revision - beforeRevision,
                added.Count(turn => turn.Kind == "movimento"),
                Game.AbilityEvents.Count + Game.NumericResults.Count - effects,
                added.Count(turn => turn.Kind == "alternativa"));
            decisions.Add(decision);
            samples?.Add(new Sample(scenario, seed, width, height, actors, decision, elapsed));
            return accepted;
        }

        internal Proof Seal()
        {
            byte[][] events = Game.ResolvedEvents().ToArray();
            string state = Game.ResolvedStateHash();
            var restored = DungeonGame.RestoreResolved(initial, events, ResolvedJournalTests.Content,
                now: () => 0, expectedStateHash: state);
            var replay = Game.Replay();
            string expected = Trace(Game, includeHistory: true);
            Require(expected == Trace(replay, includeHistory: true), "Replay de entradas divergente.");
            Require(Trace(Game, includeHistory: false) == Trace(restored, includeHistory: false),
                "Redução autoritativa divergente.");

            using var chain = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            foreach (byte[] entry in events) chain.AppendData(SHA256.HashData(entry));
            return new Proof(scenario, seed, state, Convert.ToHexString(chain.GetHashAndReset()), expected,
                Game.View(0, true).round, Game.RandomDraws, decisions.ToArray());
        }
    }

    static string Trace(DungeonGame game, bool includeHistory)
    {
        var board = game.View(0, true);
        byte[] trace = JsonSerializer.SerializeToUtf8Bytes(new
        {
            board.revision, board.phase, board.encounters, board.round, board.turnId,
            Actors = board.actors.Select(a => new { a.id, a.x, a.y, a.hp, a.movement }),
            Casts = board.casting.Select(c => new { c.actor, c.ability, c.readyRound }),
            Rewards = game.RewardedEncounters,
            Turns = includeHistory ? game.TurnTransitions.Select(t => new { t.Activation, t.Encounter, t.Round, t.Actor, t.Kind, t.Reason }) : null,
            Abilities = includeHistory ? game.AbilityEvents.Select(e => new { e.Actor, e.Target, Id = e.Ability.Id, e.Stage }) : null,
            Impacts = includeHistory ? game.NumericResults.Select(r => new { r.SourceId, r.TargetId, r.HealthLost, r.HealthRestored,
                Rolls = r.Rolls.Select(d => new { d.Stage, d.Range, d.Value }) }) : null
        });
        return Convert.ToHexString(SHA256.HashData(trace));
    }

    internal static void Run(string replayPath, string timingPath)
    {
        var cases = Enum.GetValues<Scenario>();
        RunCase("campanha", 32, null, recorder => DirectorTests.RunPilot(32, recorder));
        foreach (var scenario in cases) RunCase(scenario.ToString(), 32, null, recorder => Tactical(scenario, 32, recorder));

        var measurements = new List<Sample>();
        var proofs = new List<Proof>();
        foreach (int seed in Seeds)
        {
            Pair("campanha", seed, recorder => DirectorTests.RunPilot(seed, recorder));
            foreach (var scenario in cases) Pair(scenario.ToString(), seed, recorder => Tactical(scenario, seed, recorder));
        }

        void Pair(string name, int seed, Action<Recorder> scenario)
        {
            try
            {
                var first = RunCase(name, seed, measurements, scenario);
                var second = RunCase(name, seed, measurements, scenario);
                Require(JsonSerializer.Serialize(first) == JsonSerializer.Serialize(second), "As duas execuções divergiram.");
                proofs.Add(first);
            }
            catch (Exception error)
            {
                throw new InvalidOperationException($"Matriz E4: {name}, semente {seed}.", error);
            }
        }

        File.WriteAllBytes(replayPath, JsonSerializer.SerializeToUtf8Bytes(new
            { Version = 1, Profile = E1NumericProfile.Experimental.Id, Seeds, Cases = proofs }));
        using var csv = new StreamWriter(timingPath);
        csv.WriteLine("cenario,semente,largura,altura,atores,decisao,aceita,revisoes,passos,efeitos,recusas,ms");
        foreach (var sample in measurements)
        {
            var row = sample.Decision;
            csv.WriteLine(FormattableString.Invariant(
                $"{sample.Scenario},{sample.Seed},{sample.Width},{sample.Height},{sample.Actors},{row.Kind},{row.Accepted},{row.Revisions},{row.Steps},{row.Effects},{row.Falls},{sample.Milliseconds:F6}"));
        }

        foreach (var group in measurements.GroupBy(m => (m.Scenario, m.Decision.Kind)))
        {
            var sorted = group.Select(m => m.Milliseconds).Order().ToArray();
            double Percentile(double percent) => sorted[(int)Math.Ceiling(sorted.Length * percent) - 1];
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{group.Key.Scenario}/{group.Key.Kind}: n={sorted.Length}, p50={Percentile(.50):F3} ms, p95={Percentile(.95):F3} ms, max={sorted[^1]:F3} ms"));
        }
        Console.WriteLine($"Matriz E4: {proofs.Count} casos, {measurements.Count} chamadas medidas.");
    }

    static Proof RunCase(string name, int seed, List<Sample> samples, Action<Recorder> scenario)
    {
        var recorder = new Recorder(name, seed, samples);
        try
        {
            scenario(recorder);
            return recorder.Seal();
        }
        catch (Exception error)
        {
            throw new InvalidOperationException($"Cenário {name}, semente {seed}.", error);
        }
    }

    static void Require(bool allowed, string reason)
    {
        if (!allowed) throw new InvalidOperationException(reason);
    }

    static void Tactical(Scenario scenario, int seed, Recorder recorder)
    {
        const int Hero = 1, Enemy = 2, OtherHero = 3;
        long now = 0;
        bool large = scenario == Scenario.MapaAberto;
        bool compete = scenario == Scenario.AmeaçaConcorrente;
        bool blocked = scenario == Scenario.FocoBloqueado || compete;
        bool hidden = scenario == Scenario.SemAlvo;
        var game = new DungeonGame(new MatrixDice(seed), editorSession: large,
            timing: new SchedulerTiming(() => now, machineMilliseconds: 25, recordReplay: true));
        int sequence = 0;
        bool Send(DungeonCommand command, ulong sender = 0, bool setup = false, bool planned = false)
        {
            command.sequence = ++sequence;
            command.commandId = $"e4-matriz-{sequence}";
            if (!planned) command.revision = game.Revision;
            return game.Apply(sender, setup || sender == 0, command, out _);
        }
        void Must(string action, int actor = 0, int target = 0, int x = 0, int y = 0,
            string choice = null, ulong sender = 0, bool setup = false) =>
            Require(Send(new DungeonCommand { action = action, actor = actor, target = target, x = x, y = y,
                choice = choice, species = "elfo" }, sender, setup), action);

        if (large)
        {
            var floor = new DungeonCommand { action = "floorarea", x = 1, y = 1, endX = 30, endY = 22, choice = "Floor" };
            Require(Send(floor), "mapa");
            Must("spawn", x: 18, y: 12);
        }

        int row = blocked ? 1 : 2;
        int heroX = blocked ? 1 : hidden ? 6 : scenario == Scenario.Corredor ? 8 : 4;
        Must("hero", x: heroX, y: row, choice: "guerreiro", sender: 7, setup: !large);
        Must("monster", x: large ? 8 : blocked ? 3 : hidden ? 3 : 2, y: large ? 12 : row, choice: "goblin");
        if (blocked) Must("hero", x: 2, y: 1, choice: "guerreiro", sender: 8, setup: true);
        if (blocked || scenario == Scenario.Corredor)
            for (int x = 1; x < DungeonGame.Width - 1; x++)
            {
                if (!blocked) Must("tile", x: x, y: 1, choice: "Wall");
                Must("tile", x: x, y: row + 1, choice: "Wall");
            }
        if (hidden)
        {
            for (int y = 1; y < DungeonGame.Height - 1; y++) Must("tile", x: 4, y: y, choice: "Wall");
            Must("tile", x: 4, y: row, choice: "ClosedDoor");
        }

        var stats = new E1AttributeInput(0, 0, 0, 0, 0);
        game.SetE1Attributes(Hero, E1Class.Warrior, stats);
        game.SetE1Attributes(Enemy, E1Class.Npc, stats, npcUsesMana: scenario == Scenario.Recusa);
        if (blocked) game.SetE1Attributes(OtherHero, E1Class.Warrior, stats);
        game.ConfigureExperimentalThreat();
        game.ConfigureNumericCombat(Enemy,
            E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon, false, new E1Amount(2), new E1Amount(1)));
        if (blocked)
        {
            const string threat = "matriz-ameaça";
            game.ConfigureAbilities(Hero, new CombatResource(ResourceKind.Rage, 0, 100),
                new AbilityDefinition(threat, ResourceKind.Rage, 0, 4, AbilityAction.Main, false, false));
            game.ConfigureAbilityEffects(Hero, threat, new NumericImpact(
                new E1CombatComponent(E1ImpactKind.Physical, false, new E1Magnitude(new E1Amount(3)))));
            if (compete)
            {
                const string taunt = "matriz-provocar";
                game.ConfigureAbilities(OtherHero, new CombatResource(ResourceKind.Rage, 0, 100),
                    new AbilityDefinition(taunt, ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false));
                game.ConfigureAbilityEffects(OtherHero, taunt, new TurnTaunt(1));
            }
        }
        if (scenario == Scenario.Recusa)
        {
            const string ability = "matriz-sem-mana";
            game.ConfigureAbilities(Enemy, new CombatResource(ResourceKind.Mana, 0, 10),
                new AbilityDefinition(ability, ResourceKind.Mana, 10, 3, AbilityAction.Main, false, false));
            game.ConfigureAutomaticAbility(Enemy, ability, Hero);
        }

        recorder.Begin(game, alreadyRecording: false);
        Must("begin");
        Must("combat");

        if (blocked)
        {
            if (game.View(0, true).turnId == 0)
            {
                Must("nominate", Hero, sender: 7);
                Must("accept", Hero, sender: 7);
            }
            Must("ability", Hero, Enemy, choice: "matriz-ameaça", sender: 7);
            Must("turn", Hero, sender: 7);
            if (compete) Must("ability", OtherHero, Enemy, choice: "matriz-provocar", sender: 8);
            Must("turn", OtherHero, sender: 8);
        }
        else Must("turn", Hero, sender: 7);

        bool RunEnemy() => recorder.Measure("turno", () =>
        {
            var plan = game.PlanAdventure(AdventureDirective.Advance);
            return plan != null && Send(plan, planned: true);
        });

        if (scenario == Scenario.Relógio)
        {
            long token = game.DeadlineToken;
            for (int poll = 0; poll < 3; poll++)
                Require(!recorder.Measure("aguardar", () => game.PollDeadline(token)), "O relógio adiantou o turno.");
            now = 25;
            Require(recorder.Measure("expirar", () => game.PollDeadline(token)) &&
                !game.PollDeadline(token) && game.View(0, true).turnId == Hero, "O prazo não encerrou uma vez.");
            return;
        }

        int before = game.NumericResults.Count;
        Require(RunEnemy(), "Despacho automático rejeitado.");
        bool hit = game.NumericResults.Count > before;
        Require(hit == (compete || scenario == Scenario.Corredor) &&
            (!compete || game.NumericResults.Last().TargetId == OtherHero), "O alvo ou o resultado não respeitou o cenário.");
        if (scenario == Scenario.Recusa)
            Require(game.TurnTransitions.Count(t => t.Kind == "alternativa") == 1 && game.AbilityEvents.Count == 0,
                "A recusa precisa produzir passagem única sem efeito.");
        if (hidden)
        {
            for (int repeat = 0; repeat < 2; repeat++)
            {
                Must("turn", Hero, sender: 7);
                Require(RunEnemy(), "A espera precisa devolver o turno.");
            }
            Require(game.TurnTransitions.All(t => t.Kind != "movimento") && game.NumericResults.Count == 0,
                "Repetir sem alvo alterou a posição ou aplicou dano.");
        }
        if (large)
            Require(game.TurnTransitions.Count(t => t.Kind == "movimento") == E1NumericProfile.Experimental.MovementPoints,
                "A aproximação no mapa aberto precisa respeitar o saldo de movimento.");
        if (!blocked) Require(game.View(0, true).turnId == Hero, "A decisão não devolveu o turno.");
    }
}
