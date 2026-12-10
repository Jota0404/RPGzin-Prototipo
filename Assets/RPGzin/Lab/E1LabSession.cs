using System;
using System.Linq;
using RPGzin.Core;

namespace RPGzin.Lab
{
    internal sealed class E1LabSession
    {
        internal const int Seed = 32;
        internal const int ChoiceMilliseconds = 30000;
        internal const int DecisionMilliseconds = 60000;
        internal const int ExitX = 2, ExitY = 3;
        internal const string Direct = "lab-direta", Prepared = "lab-preparo", Heal = "lab-cura",
            Periodic = "lab-periodico", Lethal = "lab-letal", FireTotem = "lab-totem-fogo";

        sealed class SeedDice : IDice
        {
            internal long State { get; private set; }
            internal SeedDice(long state = Seed) => State = state;
            public int Roll(int sides)
            {
                State = State * 48271 % 2147483647;
                return (int)(State % sides) + 1;
            }
        }

        int sequence;
        readonly SeedDice dice;
        internal int CommandSequence => sequence;
        internal long DiceState => dice.State;
        internal DungeonGame Game { get; }
        internal E1NumericProfile Profile { get; }
        internal DungeonState Board => Game.View(0, true);

        internal E1LabSession(Func<long> now, ConfirmedCharacter prepared = null, E1AbilityPackage package = null,
            SchedulerTiming networkTiming = null, bool automaticFirstEncounter = false)
        {
            bool networkPreparation = networkTiming != null;
            var timing = networkTiming ?? new SchedulerTiming(now, ChoiceMilliseconds, DecisionMilliseconds);
            dice = new SeedDice();
            Game = new DungeonGame(dice, false, timing, E1NumericProfile.Experimental, heroLimit: 3);

            foreach (var wall in new[] { (1, 1), (5, 3), (5, 4), (5, 5) })
                Setup(new DungeonCommand { action = "tile", x = wall.Item1, y = wall.Item2, choice = "Wall" });

            AddHero(1, 1, 2, "mago", E1Class.Mage, 3);
            AddHero(2, 2, 2, "guerreiro", E1Class.Warrior, 1, prepared == null && !networkPreparation ? "elfo" : "humano");
            AddHero(3, 2, 4, "ranger", E1Class.Shaman, 3);
            AddEnemy(4, 2, "goblin", automatic: automaticFirstEncounter);
            AddEnemy(6, 4, "lobo", prepared == null && !networkPreparation ? 1 : 2);

            var mage = UnitFor(1);
            var shaman = UnitFor(3);
            Equip(mage, Skill(Direct, 2, 4), Skill(Prepared, 3, 4, prepared: true));
            Impact(mage, Direct, E1ImpactKind.Physical, 6);
            Impact(mage, Prepared, E1ImpactKind.Physical, 9);
            Equip(shaman, Skill(Heal, 2, 4, allies: true), Skill(Periodic, 2, 4, bonus: true),
                Skill(FireTotem, 2, 0, allies: true, bonus: true));
            Impact(shaman, Heal, E1ImpactKind.Healing, 9);
            AddPeriodic(shaman);
            Game.ConfigureAbilityEffects(shaman, FireTotem, new PlaceTotem(TotemElement.Fire, 2, 2, 2,
                Component(E1ImpactKind.Physical, 4, E1Delivery.Pulse)));

            foreach (var enemy in Board.actors.Where(a => a.monster))
            {
                Equip(enemy.id, Skill(Direct, 1, 4), Skill(Prepared, 2, 4, prepared: true), Skill(Lethal, 4, 4),
                    Skill(Periodic, 2, 4, bonus: true));
                Impact(enemy.id, Direct, E1ImpactKind.Physical, 7);
                Impact(enemy.id, Prepared, E1ImpactKind.Physical, 7);
                Impact(enemy.id, Lethal, E1ImpactKind.Physical, 90);
                AddPeriodic(enemy.id);
            }

            if (prepared != null)
            {
                InstallPrepared(prepared.Sheet, package, prepared.Bar.ToArray());
            }
            Setup(new DungeonCommand { action = "spawn", x = ExitX, y = ExitY });
            Game.ConfigureExperimentalRecovery();
            Profile = E1NumericProfile.Experimental;
            if (networkPreparation) return;
            Setup(new DungeonCommand { action = "begin" });
            if (prepared == null)
            {
                Setup(new DungeonCommand { action = "combat" });
                if (!Game.TryGetCombatNumericProfile(Board.encounters, out var profile) || profile.Id != Profile.Id)
                    throw new InvalidOperationException("O encontro de laboratório exige e1-num-0.");
            }
        }

        internal void InstallPrepared(E1PlayableProfile sheet, E1AbilityPackage package, string[] bar)
        {
            Game.ConfigureExperimentalMartial();
            if (package.ThreatRules != null) Game.ConfigureThreat(package.ThreatRules);
            Game.ConfigurePlayableProfile(UnitFor(2), sheet, new CombatResource(ResourceKind.Rage, 0, 100),
                package, bar);
        }

        internal E1LabSession(Func<long> now, string contentHash, LocalAdventureCheckpoint checkpoint)
        {
            dice = new SeedDice(checkpoint.DiceState);
            sequence = checkpoint.CommandSequence;
            Profile = E1NumericProfile.Experimental;
            Game = DungeonGame.RestoreResolved(checkpoint.Authority, Array.Empty<byte[]>(), contentHash, Profile, now, dice);
        }

        internal int UnitFor(ulong owner) => Board.actors.Single(a => !a.monster && a.owner == owner).id;

        void AddHero(ulong owner, int x, int y, string template, E1Class actorClass, int basicRange, string species = "elfo")
        {
            // The existing non-editor lobby command takes explicit starting coordinates from the host.
            Setup(new DungeonCommand { action = "hero", x = x, y = y, choice = template, species = species }, owner);
            int actor = UnitFor(owner);
            Game.SetE1Attributes(actor, actorClass, new E1AttributeInput(0, 0, 0, 2, 0));
            Basic(actor, basicRange);
        }

        void AddEnemy(int x, int y, string template, int encounter = 1, bool automatic = false)
        {
            Setup(new DungeonCommand { action = "monster", x = x, y = y, choice = template, value = encounter });
            int actor = Board.actors.Single(a => a.x == x && a.y == y).id;
            Game.SetE1Attributes(actor, E1Class.Npc, new E1AttributeInput(0, 0, 0, 1, 0), npcUsesMana: true);
            Basic(actor, 1);
            if (!automatic) Setup(new DungeonCommand { action = "auto", actor = actor });
        }

        void Basic(int actor, int range)
        {
            var kind = range == 1 ? E1ImpactKind.MeleeWeapon : E1ImpactKind.RangedWeapon;
            Game.ConfigureNumericCombat(actor, E1CombatComponent.WeaponBasic(kind, false,
                new E1Amount(3), new E1Amount(2)), range, hitBonus: 1000);
        }

        static AbilityDefinition Skill(string id, int cost, int range, bool prepared = false,
            bool allies = false, bool bonus = false) => new AbilityDefinition(id, ResourceKind.Mana, cost, range,
                bonus ? AbilityAction.Bonus : AbilityAction.Main, prepared, allies);

        void Equip(int actor, params AbilityDefinition[] abilities)
        {
            Game.TryGetE1Attributes(actor, out _, out var stats);
            Game.ConfigureAbilities(actor, new CombatResource(ResourceKind.Mana, stats.MaxMana, stats.MaxMana), abilities);
        }

        static E1CombatComponent Component(E1ImpactKind kind, int value, E1Delivery delivery = E1Delivery.Direct) =>
            new E1CombatComponent(kind, false, new E1Magnitude(new E1Amount(value)), delivery);

        void Impact(int actor, string id, E1ImpactKind kind, int value) =>
            Game.ConfigureAbilityEffects(actor, id, new NumericImpact(Component(kind, value)));

        void AddPeriodic(int actor) => Game.ConfigureAbilityEffects(actor, Periodic,
            new PeriodicDamage(PulseClock.Target, new E1CombatComponent(E1ImpactKind.Application, false),
                Component(E1ImpactKind.Physical, 4, E1Delivery.Pulse), 2, requiresSource: false));

        void Setup(DungeonCommand command, ulong sender = 0)
        {
            if (!Apply(sender, true, command, out string error))
                throw new InvalidOperationException($"{command.action}: {error}");
        }

        internal bool Send(ulong identity, DungeonCommand command, out string error) =>
            Apply(identity, identity == 0, command, out error);

        internal bool Send(ulong identity, bool master, DungeonCommand command, out string error) =>
            Apply(identity, master, command, out error);

        internal bool SendPlanned(DungeonCommand command, out string error) =>
            Apply(0, true, command, out error, expectedRevision: command.revision);

        bool Apply(ulong sender, bool master, DungeonCommand command, out string error, int? expectedRevision = null)
        {
            command.sequence = ++sequence;
            command.revision = expectedRevision ?? Game.Revision;
            command.commandId = $"lab-{sequence}";
            return Game.Apply(sender, master, command, out error);
        }

        internal bool PollDeadline() => Game.PollDeadline(Game.DeadlineToken);
    }
}
