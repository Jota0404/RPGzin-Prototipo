using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public sealed class NumericImpact : AbilityEffect
    {
        public readonly E1CombatComponent Component;

        public NumericImpact(E1CombatComponent component)
        {
            if (component == null || component.Delivery != E1Delivery.Direct)
                throw new ArgumentException("Declare um componente direto.", nameof(component));
            Component = component;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability)
            => game.ResolveNumericAbility(ability, Component);
    }

    public sealed class GrantAbsorption : AbilityEffect
    {
        readonly int points;

        public GrantAbsorption(int points)
        {
            if (points <= 0) throw new ArgumentOutOfRangeException(nameof(points));
            this.points = points;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.AddTemporaryAbsorption(ability.Target, points);
    }

    public sealed partial class DungeonGame
    {
        sealed class NumericEquipment
        {
            public E1CombatComponent Basic;
            public int Range;
            public E1Defense Defense;
            public E1Resistances Resistances;
            public int HitBonus, HitPenalty;
            public HashSet<E1School> ImmuneSchools;
        }

        readonly Dictionary<int, NumericEquipment> numericEquipment = new Dictionary<int, NumericEquipment>();
        readonly Dictionary<int, List<E1Absorption>> absorptions = new Dictionary<int, List<E1Absorption>>();
        readonly HashSet<(int target, long shield)> temporaryAbsorptions = new HashSet<(int target, long shield)>();
        readonly Dictionary<int, long> revenge = new Dictionary<int, long>();
        readonly List<E1CombatResult> numericResults = new List<E1CombatResult>();

        // Authority journal results. Targets and rolls may include hidden participants.
        public IReadOnlyList<E1CombatResult> NumericResults => numericResults.AsReadOnly();
        public bool HasRevengeOpportunity(int actor)
        {
            lock (commandLock) return revenge.ContainsKey(actor);
        }

        public void ConfigureNumericCombat(int actor, E1CombatComponent basic = null, int range = 1,
            E1Defense? defense = null, E1Resistances resistances = default,
            int hitBonus = 0, int hitPenalty = 0, IEnumerable<E1School> immuneSchools = null,
            params E1Absorption[] shields)
        {
            if (range < 1 || (basic != null && !basic.IsWeaponBasic) || shields == null)
                throw new ArgumentException("Declare arma, alcance e absorções válidos.");
            var copy = shields.ToArray();
            if (copy.Any(s => s.Id <= 0) || copy.Select(s => s.Id).Distinct().Count() != copy.Length)
                throw new ArgumentException("Absorções inválidas.", nameof(shields));
            var immunities = new HashSet<E1School>(immuneSchools ?? Array.Empty<E1School>());
            if (immunities.Any(school => !Enum.IsDefined(typeof(E1School), school) || school == E1School.None))
                throw new ArgumentException("Escola de imunidade inválida.", nameof(immuneSchools));
            var equipment = new NumericEquipment { Basic = basic, Range = range,
                Defense = defense ?? new E1Defense(canDefend: true), Resistances = resistances,
                HitBonus = hitBonus, HitPenalty = hitPenalty, ImmuneSchools = immunities };
            if (!ApplyRuleInput(game => game.SetNumericCombat(actor, equipment, copy)))
                throw new InvalidOperationException("Configuração de combate indisponível.");
        }

        bool SetNumericCombat(int id, NumericEquipment equipment, E1Absorption[] shields)
        {
            if (phase != "preparação" || !HasNumericSheet(Find(id)))
                throw new InvalidOperationException("Configure uma ficha numérica existente durante a preparação.");
            var unit = NumericFighter(Find(id), equipment);
            if (equipment.Basic != null) E1CombatResolver.ValidateDefinition(equipment.Basic, unit);
            numericEquipment[id] = equipment;
            absorptions[id] = shields.ToList();
            return true;
        }

        bool HasNumericSheet(DungeonActor actor) => actor != null && numericActors.ContainsKey(actor.id);

        E1Combatant NumericFighter(DungeonActor actor, NumericEquipment equipment = null)
        {
            var sheet = numericActors[actor.id];
            if (equipment == null) numericEquipment.TryGetValue(actor.id, out equipment);
            var raw = equipment?.Defense ?? new E1Defense(canDefend: true,
                canBlock: sheet.input.CanBlockWithShield, hasShield: sheet.input.CanBlockWithShield);
            var defense = new E1Defense(raw.CanDefend, raw.CanParry, raw.HasParryWeapon, raw.CanBlock, raw.HasShield,
                raw.PreventsDefense || controls.Any(c => c.Target == actor.id && c.Definition.PreventsDefense),
                raw.ParryBonus, raw.BlockBonus);
            var profile = combatNumericProfiles.TryGetValue(encounters, out var frozen) ? frozen : numericProfile;
            return new E1Combatant(actor.id, profile, sheet.actorClass, sheet.input, actor.hp, defense,
                equipment?.Resistances ?? default, sheet.actorClass == E1Class.Npc && sheet.stats.UsesMana);
        }

        E1PreparedImpact PrepareNumeric(DungeonActor source, DungeonActor target, E1CombatComponent component)
        {
            absorptions.TryGetValue(target.id, out var shields);
            numericEquipment.TryGetValue(source.id, out var offense);
            numericEquipment.TryGetValue(target.id, out var protection);
            bool immune = component.Kind != E1ImpactKind.Healing && protection != null &&
                protection.ImmuneSchools.Contains(component.School);
            return E1CombatResolver.Prepare(component, NumericFighter(source), NumericFighter(target), shields,
                offense?.HitBonus ?? 0, offense?.HitPenalty ?? 0, immune);
        }

        void ValidateNumericEncounter()
        {
            var units = actors.Where(actor => HasNumericSheet(actor)).ToArray();
            foreach (var source in units)
            {
                if (numericEquipment.TryGetValue(source.id, out var equipment) && equipment.Basic != null)
                    foreach (var target in units.Where(unit => unit.hp > 0 && unit.monster != source.monster))
                        PrepareNumeric(source, target, equipment.Basic);
                if (loadouts.TryGetValue(source.id, out var loadout))
                    foreach (var ability in loadout.Abilities.Values)
                    {
                        foreach (var target in units.Where(unit => unit.hp > 0 &&
                            ((unit.monster == source.monster) == ability.TargetsAllies)))
                            if (!AbilityProfileValid(source, target, ability))
                                throw new ArgumentException("Fixture legada em habilidade de ficha numérica.");
                        if (!effectsByAbility.TryGetValue((source.id, ability.Id), out var effects)) continue;
                        foreach (var totem in effects.OfType<PlaceTotem>())
                        {
                            bool healing = totem.Component.Kind == E1ImpactKind.Healing;
                            foreach (var target in units.Where(unit => unit.hp > 0 && (unit.monster == source.monster) == healing))
                                PrepareNumeric(source, target, totem.Component);
                        }
                    }
            }
        }

        int BasicRange(DungeonActor actor) => HasNumericSheet(actor)
            ? numericEquipment.TryGetValue(actor.id, out var equipment) && equipment.Basic != null ? equipment.Range : 0
            : actor.kind == "ranger" ? 10 : 1;

        bool TryPrepareBasic(DungeonActor actor, DungeonActor target, out E1PreparedImpact impact)
        {
            impact = null;
            if (HasNumericSheet(actor) != HasNumericSheet(target)) return false;
            if (!HasNumericSheet(actor)) return true;
            if (!numericEquipment.TryGetValue(actor.id, out var equipment) || equipment.Basic == null) return false;
            impact = PrepareNumeric(actor, target, equipment.Basic);
            return true;
        }

        bool AbilityProfileValid(DungeonActor actor, DungeonActor target, AbilityDefinition ability)
        {
            if (HasNumericSheet(actor) != HasNumericSheet(target)) return false;
            if (!effectsByAbility.TryGetValue((actor.id, ability.Id), out var effects)) return true;
            foreach (var effect in effects)
            {
                if (effect is NumericImpact impact)
                    PrepareNumeric(actor, target, impact.Component);
                if (effect is PeriodicDamage pulse)
                {
                    if (HasNumericSheet(actor) != (pulse.Component != null)) return false;
                    if (pulse.Component == null) continue;
                    PrepareNumeric(actor, target, pulse.Application);
                    PrepareNumeric(actor, target, pulse.Component);
                }
            }
            return true;
        }

        E1CombatResult ResolveNumeric(E1PreparedImpact impact)
        {
            var result = E1CombatResolver.Resolve(impact, dice);
            numericResults.Add(result);
            var target = Find(result.TargetId);
            var source = Find(result.SourceId);
            if (result.EnablesRevenge) revenge[target.id] = Activation;
            if (result.Absorptions.Count > 0)
            {
                var shields = absorptions[target.id];
                foreach (var use in result.Absorptions)
                {
                    int index = shields.FindIndex(shield => shield.Id == use.Before.Id);
                    if (use.Remaining.Numerator == 0)
                    {
                        shields.RemoveAt(index);
                        temporaryAbsorptions.Remove((target.id, use.Before.Id));
                    }
                    else shields[index] = new E1Absorption(use.Before.Id, use.Before.ApplicationOrder, use.Remaining);
                }
            }
            if (result.DamageFinal > 0) Damage(target, result.DamageFinal);
            if (result.HealthRestored > 0) target.hp = result.HealthAfter;
            RecordImpactThreat(source, target, result);
            if (result.HealthLost > 0) GainRage(target.id, 1);
            if (result.Component.Kind == E1ImpactKind.Healing)
                Animate("cura", source.x, source.y, target.x, target.y);
            if (!result.Component.IsApplication)
                LogVisible($"{source.name} → {target.name}: {result.Outcome}, {result.Final}.", source, target);
            return result;
        }

        internal void AddTemporaryAbsorption(int target, int points)
        {
            if (!absorptions.TryGetValue(target, out var shields))
                absorptions.Add(target, shields = new List<E1Absorption>());
            long id;
            do id = ++effectId; while (shields.Any(shield => shield.Id == id));
            long previous = shields.Select(shield => shield.ApplicationOrder).DefaultIfEmpty().Max();
            long order = previous == long.MaxValue ? previous : previous + 1;
            shields.Add(new E1Absorption(id, order, new E1Amount(points)));
            temporaryAbsorptions.Add((target, id));
        }

        void DiscardTemporaryAbsorptions()
        {
            foreach (var (target, id) in temporaryAbsorptions)
                absorptions[target].RemoveAll(shield => shield.Id == id);
            temporaryAbsorptions.Clear();
        }

        internal void ResolveNumericAbility(AbilityEvent ability, E1CombatComponent component)
            => ResolveNumeric(PrepareNumeric(Find(ability.Actor), Find(ability.Target), component));
    }
}
