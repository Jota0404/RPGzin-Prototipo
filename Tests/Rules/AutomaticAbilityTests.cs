using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using RPGzin.Core;

static class AutomaticAbilityTests
{
    const int DecisionMilliseconds = 100;

    // Use the laboratory mage's lab-direta definition on both sides.
    static readonly AbilityDefinition Direct = new AbilityDefinition(RPGzin.Lab.E1LabSession.Direct,
        ResourceKind.Mana, 2, 4, AbilityAction.Main, prepared: false, targetsAllies: false);

    sealed class Tape : IDice
    {
        static readonly (int sides, int value)[] Rolls = { (20, 20), (20, 1), (10000, 1), (5, 3) };
        public int Used { get; private set; }

        public int Roll(int sides)
        {
            if (Used == Rolls.Length || Rolls[Used].sides != sides)
                throw new InvalidOperationException("E1-A.06: sorteio inesperado na fixture.");
            return Rolls[Used++].value;
        }
    }

    sealed class Table
    {
        public readonly DungeonGame Game;
        public readonly int Caster, Target;
        public readonly Tape Dice = new Tape();
        public readonly ulong Sender;
        int sequence;
        long now;
        readonly bool machine;
        public string Error { get; private set; }

        public Table(bool machine, bool wall = false, bool ownSide = false, int distance = 2, int mana = 10)
        {
            this.machine = machine;
            Sender = machine ? 0UL : 7UL;
            Game = new DungeonGame(Dice, timing: new SchedulerTiming(() => now,
                decisionMilliseconds: DecisionMilliseconds, machineMilliseconds: DecisionMilliseconds, recordReplay: true),
                numericProfile: E1NumericProfile.Experimental);
            // The caster receives the first initiative roll in both runs.
            void AddPlayer() => Send(7, Command("hero", choice: "mago"));
            void AddEnemy() => Send(0, Command("monster", choice: "lobo", x: 1 + distance, y: 1));
            if (machine) { AddEnemy(); AddPlayer(); }
            else { AddPlayer(); AddEnemy(); }
            if (wall) Send(0, Command("tile", choice: "Wall", x: 2, y: 1));
            Caster = 1;
            Target = ownSide ? Caster : 2;
            var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
            Game.SetE1Attributes(machine ? 2 : 1, E1Class.Mage, attributes);
            Game.SetE1Attributes(machine ? 1 : 2, E1Class.Npc, attributes, npcUsesMana: true);
            Game.ConfigureAbilities(Caster, new CombatResource(ResourceKind.Mana, mana, 10), Direct);
            Game.ConfigureAbilityEffects(Caster, Direct.Id, new NumericImpact(
                new E1CombatComponent(E1ImpactKind.Physical, false, new E1Magnitude(new E1Amount(6)))));
            if (machine) Game.ConfigureAutomaticAbility(Caster, Direct.Id, Target);
            Send(0, Command("begin"));
            Send(0, Command("combat"));
        }

        public DungeonState State => Game.View(0, true);
        public bool HasMain => State.actors.Single(a => a.id == Caster).action;
        public int Mana => Balance(Game, Caster);

        public DungeonCommand Command(string action, int actor = 0, string choice = null, int target = 0, int x = 0, int y = 0) =>
            new DungeonCommand { action = action, actor = actor, choice = choice, target = target, x = x, y = y,
                species = "elfo", sequence = ++sequence, revision = Game.Revision, commandId = $"paridade-{sequence}" };

        public DungeonCommand Use() => machine
            ? Command("runauto", Caster, "ignorar", target: Caster)
            : Command("ability", Caster, Direct.Id, Target);

        public bool Apply(ulong sender, DungeonCommand command, int elapsed = 25)
        {
            now += elapsed;
            bool accepted = Game.Apply(sender, sender == 0, command, out string error);
            Error = error;
            return accepted;
        }

        public void Send(ulong sender, DungeonCommand command)
        {
            if (!Apply(sender, command))
                throw new InvalidOperationException($"{command.action}: {Error}");
        }
    }

    static int Balance(DungeonGame game, int actor) =>
        game.TryGetResource(actor, out var resource) ? resource.Current : -1;

    static (string Profile, E1ImpactKind Kind, E1Outcome Outcome, E1DefenseOutcome Defense,
        bool Critical, E1Amount Raw, int Final, int HealthBefore, int HealthAfter) Impact(E1CombatResult r) =>
        (r.Profile.Id, r.Component.Kind, r.Outcome, r.Defense, r.Critical, r.Raw, r.Final, r.HealthBefore, r.HealthAfter);

    static (string Id, AbilityStage Stage, ResourceKind Resource, int Current, int Maximum) SkillEvent(AbilityEvent e) => (e.Ability.Id, e.Stage, e.Balance.Kind, e.Balance.Current, e.Balance.Maximum);

    static void CheckReplay(Table t, Action<bool, string> check, string side)
    {
        int used = t.Dice.Used;
        var replay = t.Game.Replay();
        var state = replay.View(0, true);
        check(t.Dice.Used == used && replay.Revision == t.Game.Revision && replay.DeadlineToken == t.Game.DeadlineToken &&
            Balance(replay, t.Caster) == t.Mana &&
            state.actors.Select(a => (a.id, a.hp, a.action)).SequenceEqual(t.State.actors.Select(a => (a.id, a.hp, a.action))) &&
            state.damageEvents.Select(e => (e.x, e.y, e.amount)).SequenceEqual(t.State.damageEvents.Select(e => (e.x, e.y, e.amount))) &&
            state.history.SequenceEqual(t.State.history) &&
            replay.TurnTransitions.Select(e => (e.Encounter, e.Round, e.Actor, e.Kind, e.Reason))
                .SequenceEqual(t.Game.TurnTransitions.Select(e => (e.Encounter, e.Round, e.Actor, e.Kind, e.Reason))) &&
            replay.AbilityEvents.Select(e => (e.Sender, e.CommandId, e.Sequence, e.Actor, e.Target, e.Revision, SkillEvent(e)))
                .SequenceEqual(t.Game.AbilityEvents.Select(e => (e.Sender, e.CommandId, e.Sequence, e.Actor, e.Target, e.Revision, SkillEvent(e)))) &&
            replay.NumericResults.Select(r => (r.SourceId, r.TargetId, Impact(r)))
                .SequenceEqual(t.Game.NumericResults.Select(r => (r.SourceId, r.TargetId, Impact(r)))) &&
            replay.NumericResults.SelectMany(r => r.Rolls).SequenceEqual(t.Game.NumericResults.SelectMany(r => r.Rolls)),
            $"E1-A.06 {side}: diário reproduz estado, turno, eventos e rolagens sem consultar a fonte original");
    }

    static void RejectUnchanged(Table t, DungeonCommand command, string error, string scenario, Action<bool, string> check)
    {
        var state = t.State;
        int mana = t.Mana, dice = t.Dice.Used, effects = t.Game.AbilityEvents.Count, impacts = t.Game.NumericResults.Count;
        int transitions = t.Game.TurnTransitions.Count;
        long token = t.Game.DeadlineToken;
        bool main = t.HasMain;
        check(!t.Apply(t.Sender, command, elapsed: 0) && t.Error == error && t.Game.Revision == state.revision &&
            t.State.turnId == state.turnId && t.Game.DeadlineToken == token && t.Game.TurnTransitions.Count == transitions &&
            t.Mana == mana && t.HasMain == main && t.Dice.Used == dice &&
            t.Game.AbilityEvents.Count == effects && t.Game.NumericResults.Count == impacts &&
            t.State.actors.Select(a => a.hp).SequenceEqual(state.actors.Select(a => a.hp)) &&
            t.State.damageEvents.Count == state.damageEvents.Count, $"E1-A.06 {scenario}: rejeita sem efeitos nem gasto");
    }

    static void CheckMachineFallback(Table table, string scenario, Action<bool, string> check)
    {
        var state = table.State;
        int mana = table.Mana, rolls = table.Dice.Used, effects = table.Game.AbilityEvents.Count;
        int impacts = table.Game.NumericResults.Count, transitions = table.Game.TurnTransitions.Count;
        check(table.Apply(table.Sender, table.Use(), elapsed: 0) && table.Game.Revision == state.revision + 1 &&
            table.State.turnId != table.Caster && table.Mana == mana && table.Dice.Used == rolls &&
            table.Game.AbilityEvents.Count == effects && table.Game.NumericResults.Count == impacts &&
            table.State.actors.Select(a => (a.x, a.y, a.hp)).SequenceEqual(state.actors.Select(a => (a.x, a.y, a.hp))) &&
            table.Game.TurnTransitions.Skip(transitions).Count(e => e.Actor == table.Caster && e.Kind == "alternativa") == 1,
            $"IA-04 executor recusa a habilidade {scenario}, sem gasto ou efeito, e máquina passa uma vez");
    }

    static string PlatformTrace(DungeonGame game)
    {
        var state = game.View(0, true);
        return JsonSerializer.Serialize(new
        {
            state.revision, state.encounters, state.round, state.turnId, state.phase,
            actors = state.actors.OrderBy(a => a.id).Select(a => new
                { a.id, a.x, a.y, a.hp, a.maxHp, a.initiative, a.action, Mana = Balance(game, a.id) }),
            turns = game.TurnTransitions.Select(e => new { e.Activation, e.Encounter, e.Round, e.Actor, e.Kind, e.Reason }),
            abilities = game.AbilityEvents.Select(e => new
                { e.Sender, e.CommandId, e.Sequence, e.Actor, e.Target, e.Revision, Id = e.Ability.Id,
                  e.Stage, e.Balance.Kind, e.Balance.Current, e.Balance.Maximum }),
            results = game.NumericResults.Select(r => new
                { Profile = r.Profile.Id, r.SourceId, r.TargetId, r.Component.Kind, r.Outcome, r.Defense, r.Critical,
                  RawNumerator = r.Raw.Numerator, RawDenominator = r.Raw.Denominator, r.Final,
                  r.HealthBefore, r.HealthAfter, Rolls = r.Rolls.Select(d => new { d.Stage, d.Range, d.Value }) }),
            damage = state.damageEvents.Select(e => new { e.x, e.y, e.amount })
        });
    }

    public static void WritePlatformTrace(string path)
    {
        string Execute(bool automatic)
        {
            var table = new Table(automatic);
            var command = table.Use();
            table.Send(table.Sender, command);
            command.sequence += 100;
            command.revision = table.Game.Revision;
            if (table.Apply(table.Sender, command))
                throw new InvalidOperationException("ARQ-06: reenvio de habilidade aceito.");
            string recorded = PlatformTrace(table.Game);
            if (!string.Equals(recorded, PlatformTrace(table.Game.Replay()), StringComparison.Ordinal))
                throw new InvalidOperationException("ARQ-06: o diário divergiu da execução.");
            return recorded;
        }

        File.WriteAllText(path, "{\"schemaVersion\":1,\"player\":" + Execute(false) +
            ",\"machine\":" + Execute(true) + "}");
    }

    public static void Run(Action<bool, string> check)
    {
        var player = new Table(machine: false);
        var machine = new Table(machine: true);
        foreach (var (table, side) in new[] { (player, "jogador"), (machine, "máquina") })
        {
            check(table.State.turnId == table.Caster && table.Mana == 10 && table.HasMain && table.Dice.Used == 2 &&
                table.State.actors.All(a => a.hp == 20),
                $"E1-A.06 {side}: começa com uma principal, mana 10 e ambos com 20 PV");
            var use = table.Use();
            check(table.Apply(table.Sender, use, elapsed: DecisionMilliseconds - 1),
                $"E1-A.06 {side}: comando recebido um milissegundo antes do limite");
            check(!table.HasMain && table.Mana == 8 && table.Game.AbilityEvents.Select(e => e.Stage)
                .SequenceEqual(new[] { AbilityStage.Started, AbilityStage.Completed }) &&
                table.Game.AbilityEvents.All(e => e.Sender == table.Sender && e.CommandId == use.commandId &&
                    e.Sequence == use.sequence && e.Revision == table.Game.Revision &&
                    e.Actor == table.Caster && e.Target == table.Target && e.Balance.Current == 8),
                $"E1-A.06 {side}: usa a principal e cobra 2 de mana em um comando com início e conclusão");
            check(table.Game.NumericResults.Single().Profile.Id == "e1-num-0" &&
                table.Game.NumericResults.Single().HealthLost == 6 && table.State.damageEvents.Single().amount == 6 &&
                table.State.actors.Single(a => a.id == table.Target).hp == 14 && table.Dice.Used == 4,
                $"E1-A.06 {side}: um impacto de 6 PV e duas rolagens de resolução");
            use.sequence += 100;
            use.revision = table.Game.Revision;
            RejectUnchanged(table, use, "Identificador inválido ou repetido.", $"{side} com ID reenviado", check);
            CheckReplay(table, check, side);
        }
        check(Equals(Impact(player.Game.NumericResults.Single()), Impact(machine.Game.NumericResults.Single())) &&
            player.Game.NumericResults.Single().Rolls.SequenceEqual(machine.Game.NumericResults.Single().Rolls) &&
            player.Game.AbilityEvents.Select(SkillEvent).SequenceEqual(machine.Game.AbilityEvents.Select(SkillEvent)),
            "E1-A.06 paridade: mesmo resultado numérico, dados e sequência de eventos nos dois caminhos");

        foreach (bool auto in new[] { false, true })
        {
            string side = auto ? "máquina" : "jogador";
            var timeout = new Table(auto);
            check(!timeout.Apply(timeout.Sender, timeout.Use(), elapsed: DecisionMilliseconds) &&
                timeout.State.turnId == timeout.Target && timeout.Mana == 10 && timeout.Dice.Used == 2 &&
                timeout.Game.AbilityEvents.Count == 0 && timeout.Game.NumericResults.Count == 0 &&
                timeout.Game.TurnTransitions.Any(e => e.Actor == timeout.Caster && e.Kind == "encerramento" && e.Reason == "prazo"),
                $"E1-A.06 {side}: prazo vence na igualdade e encerra sem executar habilidade");
            CheckReplay(timeout, check, $"{side} no limite do prazo");

            void Refusal(Table table, string error, string scenario)
            {
                if (auto) CheckMachineFallback(table, scenario, check);
                else RejectUnchanged(table, table.Use(), error, $"jogador {scenario}", check);
            }

            var invalid = new Table(auto, wall: true);
            Refusal(invalid, "Alvo inválido.", "com visão obstruída");
            CheckReplay(invalid, check, $"{side} com alvo inválido");

            Refusal(new Table(auto, distance: 5), "Alvo inválido.", "fora do alcance");
            Refusal(new Table(auto, ownSide: true), "Alvo inválido.", "com alvo do próprio lado");
            Refusal(new Table(auto, mana: 0), "Saldo insuficiente.", "sem mana");
        }

        var busy = new Table(machine: true);
        busy.Send(0, busy.Command("ability", busy.Caster, Direct.Id, busy.Target));
        check(!busy.HasMain && busy.Mana >= Direct.Cost, "E1-A.06 máquina: ação já gasta, com mana suficiente");
        CheckMachineFallback(busy, "sem principal", check);
    }
}
