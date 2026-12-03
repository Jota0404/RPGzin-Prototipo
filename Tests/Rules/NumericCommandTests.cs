using System;
using System.Linq;
using RPGzin.Core;

static class NumericCommandTests
{
    sealed class Table
    {
        public readonly DungeonGame Game;
        public readonly int Hero, Enemy;
        int sequence;
        public DungeonCommand Last { get; private set; }

        public Table(params int[] rolls)
        {
            Game = new DungeonGame(new SequenceDice(rolls),
                timing: new SchedulerTiming(() => 0, recordReplay: true));
            Send("hero", sender: 7, choice: "mago");
            Send("monster", x: 2, y: 1, choice: "goblin");
            Hero = State.actors.Single(a => !a.monster).id;
            Enemy = State.actors.Single(a => a.monster).id;
            Game.SetE1Attributes(Hero, E1Class.Mage, new E1AttributeInput(0, 0, 0, 0, 0));
            Game.SetE1Attributes(Enemy, E1Class.Npc,
                new E1AttributeInput(0, 0, 0, 0, 0, canBlockWithShield: true, shieldBlockValue: 2), npcUsesMana: true);
            Game.ConfigureNumericCombat(Hero, Basic(4));
            Game.ConfigureNumericCombat(Enemy, Basic(4),
                defense: new E1Defense(canBlock: true, hasShield: true),
                resistances: new E1Resistances(fire: 60),
                shields: new[] { new E1Absorption(2, 1, new E1Amount(2)), new E1Absorption(1, 1, new E1Amount(3)) });
        }

        public DungeonState State => Game.View(0, true);
        public int Hp(int id) => State.actors.Single(a => a.id == id).hp;
        public int Mana(int id) => Game.TryGetResource(id, out var resource) ? resource.Current : -1;
        public void Start() { Send("begin"); Send("combat"); }
        public void Pass() => Send("turn", State.turnId);

        public bool Try(string action, int actor = 0, int target = 0, string choice = null, int x = 0,
            int y = 0, ulong sender = 0, int value = 0)
        {
            Last = new DungeonCommand { action = action, actor = actor, target = target, choice = choice,
                x = x, y = y, value = value, species = "humano", sequence = ++sequence,
                revision = Game.Revision, commandId = "numeric-command-" + sequence };
            return Game.Apply(sender, sender == 0, Last, out _);
        }

        public void Send(string action, int actor = 0, int target = 0, string choice = null, int x = 0,
            int y = 0, ulong sender = 0, int value = 0)
        {
            if (!Try(action, actor, target, choice, x, y, sender, value))
                throw new InvalidOperationException(action + " " + choice);
        }

        public void Configure(int actor, string id, AbilityEffect effect, bool prepared = false,
            bool ally = false, bool bonus = false, bool replaces = false)
        {
            Game.ConfigureAbilities(actor, new CombatResource(ResourceKind.Mana, 10, 10),
                new AbilityDefinition(id, ResourceKind.Mana, 2, 2, bonus ? AbilityAction.Bonus : AbilityAction.Main,
                    prepared, ally, replaces));
            Game.ConfigureAbilityEffects(actor, id, effect);
        }
    }

    static E1CombatComponent Basic(int average) => E1CombatComponent.WeaponBasic(E1ImpactKind.MeleeWeapon,
        true, new E1Amount(average), new E1Amount(1));

    static E1Magnitude Magnitude(int value) => new E1Magnitude(new E1Amount(value));

    public static void Run(Action<bool, string> check)
    {
        var strike = new Table(20, 1, 1, 501, 1, 3, 9501);
        strike.Start();
        strike.Send("attack", strike.Hero, strike.Enemy, sender: 7);
        var result = strike.Game.NumericResults.Single();
        check(result.Profile.Id == "e1-num-0" && result.Defense == E1DefenseOutcome.Block && result.Critical &&
            result.Raw.Equals(new E1Amount(16)) && result.Final == 9 && strike.Hp(strike.Enemy) == 9 &&
            result.Absorptions.Select(a => a.Before.Id).SequenceEqual(new long[] {1, 2}) &&
            strike.Game.HasRevengeOpportunity(strike.Enemy), "E1 comando básico: bloqueio, crítico e absorção ordenada");
        var repeated = strike.Last;
        repeated.sequence += 100;
        repeated.revision = strike.Game.Revision;
        check(!strike.Game.Apply(7, false, repeated, out _) && strike.Game.NumericResults.Count == 1 &&
            strike.State.damageEvents.Count == 1 && strike.Hp(strike.Enemy) == 9, "E1 reenvio de básico não duplica consequências");
        strike.Pass();
        strike.Send("attack", strike.Enemy, strike.Hero);
        check(strike.Game.NumericResults.Last().Outcome == E1Outcome.Miss && !strike.Game.BasicAvailable &&
            strike.Game.NumericResults.Last().Rolls.Count == 1 && strike.Hp(strike.Hero) == 20, "E1 erro consome o único básico");
        strike.Pass();
        check(!strike.Game.HasRevengeOpportunity(strike.Enemy), "E1 Revanche expira no fim da próxima ativação regular");

        var heal = new Table(20, 1, 1, 3);
        heal.Configure(heal.Hero, "cura-fixture", new NumericImpact(
            new E1CombatComponent(E1ImpactKind.Healing, true, Magnitude(20))), ally: true);
        heal.Start();
        heal.Send("hp", heal.Hero, value: -5);
        heal.Send("ability", heal.Hero, heal.Hero, "cura-fixture", sender: 7);
        result = heal.Game.NumericResults.Single();
        int events = heal.Game.AbilityEvents.Count;
        var duplicate = heal.Last;
        duplicate.sequence += 100;
        duplicate.revision = heal.Game.Revision;
        check(result.HealthRestored == 5 && result.Overheal == 25 && result.HitChance == null && result.Critical &&
            result.Rolls.Count == 2 && heal.Hp(heal.Hero) == 20 && heal.Mana(heal.Hero) == 8,
            "E1 cura crítica sem acerto aplica somente os PV faltantes");
        check(!heal.Game.Apply(7, false, duplicate, out _) && heal.Game.AbilityEvents.Count == events &&
            heal.Mana(heal.Hero) == 8 && heal.Game.NumericResults.Count == 1, "E1 reenvio de habilidade preserva eventos e saldo");
        heal.Send("hp", heal.Hero, value: -100);
        check(!heal.Try("ability", heal.Hero, heal.Hero, "cura-fixture", sender: 7) &&
            heal.Hp(heal.Hero) == 0, "E1 cura comum não ressuscita");

        var prepared = new Table(20, 1, 1, 3, 1, 3);
        prepared.Configure(prepared.Hero, "prep-fixture", new NumericImpact(
            new E1CombatComponent(E1ImpactKind.Magic, false, Magnitude(18),
                school: E1School.Fire, resistance: E1ResistanceMode.Reduced)), prepared: true);
        prepared.Configure(prepared.Enemy, "pulso-fixture", new PeriodicDamage(PulseClock.Target,
            new E1CombatComponent(E1ImpactKind.Application, false),
            new E1CombatComponent(E1ImpactKind.Physical, false, Magnitude(1), E1Delivery.Pulse),
            1, false));
        prepared.Start();
        prepared.Send("ability", prepared.Hero, prepared.Enemy, "prep-fixture");
        check(prepared.Game.NumericResults.Count == 0 && prepared.Mana(prepared.Hero) == 8,
            "E1 preparação só cobra no início e ainda não sorteia o impacto");
        prepared.Pass();
        prepared.Send("ability", prepared.Enemy, prepared.Hero, "pulso-fixture");
        // Pulso (variação 1,00), Vigor (1) e, em caso de falha, nenhuma conclusão.
        prepared.Pass();
        check(prepared.Game.NumericResults.Count == 2 && prepared.Game.NumericResults[1].Rolls.Single().Stage == E1RollStage.Variation &&
            prepared.Game.AbilityEvents.Last().Stage == AbilityStage.Cancelled && prepared.Hp(prepared.Hero) == 19,
            "E1 periódico testa acerto na aplicação e interrompe a preparação pelo dano efetivo");

        var complete = new Table(20, 1, 1, 3);
        complete.Configure(complete.Hero, "prep-fixture", new NumericImpact(
            new E1CombatComponent(E1ImpactKind.Magic, false, Magnitude(18),
                school: E1School.Fire, resistance: E1ResistanceMode.Reduced)), prepared: true);
        complete.Start();
        complete.Send("ability", complete.Hero, complete.Enemy, "prep-fixture");
        complete.Pass();
        complete.Pass();
        result = complete.Game.NumericResults.Single();
        check(result.AfterMitigation.Equals(new E1Amount(9)) && result.Final == 4 &&
            complete.Hp(complete.Enemy) == 14 && complete.Mana(complete.Hero) == 9 &&
            complete.State.actors.Single(a => a.id == complete.Hero).action &&
            complete.Game.AbilityEvents.Last().Stage == AbilityStage.Completed,
            "E1 conclusão aplica resistência e absorção uma vez e preserva a principal nova");

        var lethal = new Table(20, 1, 1, 3, 20);
        lethal.Configure(lethal.Hero, "prep-fixture", new NumericImpact(
            new E1CombatComponent(E1ImpactKind.Physical, false, Magnitude(1))), prepared: true);
        lethal.Configure(lethal.Enemy, "direto-fixture", new NumericImpact(
            new E1CombatComponent(E1ImpactKind.Physical, false, Magnitude(62))));
        lethal.Start();
        lethal.Send("ability", lethal.Hero, lethal.Enemy, "prep-fixture");
        lethal.Pass();
        lethal.Send("ability", lethal.Enemy, lethal.Hero, "direto-fixture");
        check(lethal.Game.NumericResults.Single().Overkill == 42 && lethal.Game.TurnTransitions.Single(t => t.Kind == "vigor")
            .Reason.Contains("CD 30") && lethal.Game.AbilityEvents.Last().Stage == AbilityStage.Cancelled,
            "E1 Vigor usa dano final antes do limite de PV, inclusive no golpe letal");

        var replay = prepared.Game.Replay();
        check(replay.NumericResults.Select(r => (r.Profile.Id, r.Outcome, r.Final, r.HealthAfter))
                .SequenceEqual(prepared.Game.NumericResults.Select(r => (r.Profile.Id, r.Outcome, r.Final, r.HealthAfter))) &&
            replay.NumericResults.SelectMany(r => r.Rolls).SequenceEqual(prepared.Game.NumericResults.SelectMany(r => r.Rolls)) &&
            replay.View(0, true).actors.Select(a => a.hp).SequenceEqual(prepared.State.actors.Select(a => a.hp)) &&
            replay.AbilityEvents.Select(e => e.Stage).SequenceEqual(prepared.Game.AbilityEvents.Select(e => e.Stage)),
            "E1 diário reproduz perfil, rolagens, resultados, PV e terminais");
    }
}
