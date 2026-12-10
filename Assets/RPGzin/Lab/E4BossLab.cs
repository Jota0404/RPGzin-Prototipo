using System;
using RPGzin.Core;

namespace RPGzin.Lab
{
    internal sealed class E4BossLab
    {
        internal const ulong Player = 7;
        internal const int Hero = 1, Boss = 2;
        internal const string Opening = "lab-chefe-impacto", Wounded = "lab-chefe-ruptura",
            Interrupt = "lab-chefe-interromper", Pressure = "lab-chefe-pressionar", Finish = "lab-chefe-finalizar";

        static readonly BossEncounterPolicy Policy = new BossEncounterPolicy(Opening, Wounded, woundedHealthPercent: 50);
        int sequence;

        internal DungeonGame Game { get; }
        internal DungeonState Board => Game.View(Player, false);

        internal E4BossLab(IDice dice, SchedulerTiming timing)
        {
            Game = new DungeonGame(dice, timing: timing);
            Setup(new DungeonCommand { action = "hero", choice = "guerreiro", species = "elfo", x = 2, y = 2 }, Player);
            Setup(new DungeonCommand { action = "monster", choice = "goblin", x = 4, y = 2 });
            Setup(new DungeonCommand { action = "tile", choice = nameof(Terrain.Wall), x = 3, y = 3 });

            var attributes = new E1AttributeInput(0, 0, 0, 0, 0);
            Game.SetE1Attributes(Hero, E1Class.Warrior, attributes);
            Game.SetE1Attributes(Boss, E1Class.Npc, attributes, npcUsesMana: true);
            Setup(new DungeonCommand { action = "hp", actor = Boss, value = 100 });
            Game.ConfigureExperimentalThreat();
            Game.ConfigureExperimentalRecovery();
            Game.ConfigureAbilities(Hero, new CombatResource(ResourceKind.Rage, 0, 100),
                PlayerAbility(Interrupt), PlayerAbility(Pressure), PlayerAbility(Finish));
            Game.ConfigureAbilityEffects(Hero, Interrupt, new TurnControl(1, preventsAction: true, interruptsPreparation: true));
            Impact(Hero, Pressure, 10);
            Impact(Hero, Finish, 30);

            Game.TryGetE1Attributes(Boss, out _, out var stats);
            Game.ConfigureAbilities(Boss, new CombatResource(ResourceKind.Mana, stats.MaxMana, stats.MaxMana),
                Telegraph(Opening), Telegraph(Wounded));
            Impact(Boss, Opening, 5);
            Impact(Boss, Wounded, 30);
            Setup(new DungeonCommand { action = "begin" });
        }

        static AbilityDefinition PlayerAbility(string id) =>
            new AbilityDefinition(id, ResourceKind.Rage, 0, 3, AbilityAction.Main, false, false);

        static AbilityDefinition Telegraph(string id) =>
            new AbilityDefinition(id, ResourceKind.Mana, 2, 2, AbilityAction.Main, true, false);

        void Impact(int actor, string ability, int health) =>
            Game.ConfigureAbilityEffects(actor, ability, new NumericImpact(new E1CombatComponent(
                E1ImpactKind.Physical, false, new E1Magnitude(new E1Amount(health)))));

        void Setup(DungeonCommand command, ulong sender = 0)
        {
            if (!Apply(sender, true, command, out string error))
                throw new InvalidOperationException(error);
        }

        internal bool Send(ulong sender, DungeonCommand command, out string error) =>
            Apply(sender, sender == 0, command, out error);

        bool Apply(ulong sender, bool master, DungeonCommand command, out string error, int? expectedRevision = null)
        {
            command.revision = expectedRevision ?? Game.Revision;
            command.sequence = ++sequence;
            command.commandId = $"lab-chefe-{sequence}";
            return Game.Apply(sender, master, command, out error);
        }

        internal static DungeonCommand PlanBossTurn(DungeonGame game) => game.PlanBossAbility(Boss, Policy);

        internal bool RunBossTurn()
        {
            var state = Game.View(0, true);
            if (state.phase != "combate" || state.turnId != Boss) return false;

            var plan = PlanBossTurn(Game);
            if (plan != null) Apply(0, true, plan, out _, expectedRevision: plan.revision);

            // A refused or unavailable signal passes through the ordinary turn command.
            return Send(0, new DungeonCommand { action = "turn", actor = Boss }, out _);
        }
    }
}
