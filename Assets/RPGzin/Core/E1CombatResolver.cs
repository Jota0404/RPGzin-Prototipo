using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    // Built by the authority from current snapshots. Preparation validates every possible
    // numeric branch before the executor spends resources or asks for random values.
    public sealed class E1PreparedImpact
    {
        internal readonly E1NumericProfile Profile;
        internal readonly E1CombatComponent Component;
        internal readonly E1Combatant Target;
        internal readonly int SourceId;
        internal readonly E1PreparedImpact Application;
        internal readonly bool Immune;
        internal readonly int? HitChance, BinaryChance, CriticalChance;
        internal readonly E1DefenseTable Defenses;
        internal readonly E1Amount Center, Retained, CriticalMultiplier;
        internal readonly E1Absorption[] Absorptions;

        internal E1PreparedImpact(E1Combatant source, E1Combatant target, E1CombatComponent component,
            E1Amount center, E1Absorption[] absorptions, int hitBonus, int hitPenalty, bool immune, E1PreparedImpact application)
        {
            Profile = source.Profile;
            Component = component;
            SourceId = source.Id;
            Target = target;
            Absorptions = absorptions;
            Immune = immune && component.Kind != E1ImpactKind.Healing;
            var rules = Profile.Combat;

            bool healing = component.Kind == E1ImpactKind.Healing;
            bool direct = component.Delivery == E1Delivery.Direct;
            Application = application;
            if (direct && !healing)
                HitChance = Chance((long)rules.Hit + hitBonus - hitPenalty);
            if (component.IsWeapon && !target.Defense.PreventsDefense)
            {
                var defense = target.Defense;
                bool melee = component.Kind == E1ImpactKind.MeleeWeapon && defense.CanDefend;
                Defenses = new E1DefenseTable(melee ? Chance(target.Stats.RequestedDodge) : 0,
                    melee && defense.CanParry && defense.HasParryWeapon ? Chance((long)rules.Parry + defense.ParryBonus) : 0,
                    defense.CanBlock && defense.HasShield ? Chance((long)rules.Block + defense.BlockBonus) : 0);
            }

            int level = source.Attributes.Level;
            E1Amount reduction = default;
            if (component.IsPhysical && !component.IgnoresArmor)
                reduction = Reduction(target.Stats.Armor, rules.ArmorBase, rules.ArmorPerLevel, level, rules.ReductionCap);
            if (component.Resistance == E1ResistanceMode.Reduced ||
                (component.Resistance == E1ResistanceMode.Binary && application == null))
            {
                var resistance = Reduction(target.Resistances.For(component.School), rules.ResistanceBase,
                    rules.ResistancePerLevel, level, rules.ReductionCap);
                if (component.Resistance == E1ResistanceMode.Binary)
                    BinaryChance = resistance.Multiply(new E1Amount(10000)).FloorInt();
                else
                    reduction = resistance;
            }
            Retained = new E1Amount(1).Subtract(reduction);
            CriticalMultiplier = component.IsPhysical ? rules.PhysicalCritical : rules.SpellCritical;
            if (component.CanCrit)
                CriticalChance = Chance(component.IsPhysical ? source.Stats.RequestedPhysicalCritical : source.Stats.RequestedSpellCritical);
            Center = center;
        }

        static int Chance(long requested) => (int)Math.Max(0L, Math.Min(10000L, requested));

        static E1Amount Reduction(int points, int @base, int perLevel, int level, int cap)
        {
            var ratio = new E1Amount(points, checked(points + (long)@base + (long)perLevel * level));
            var limit = new E1Amount(cap, 10000);
            return ratio.CompareTo(limit) > 0 ? limit : ratio;
        }
    }

    public static class E1CombatResolver
    {
        // The authority can check its configured source/component pairs before the encounter.
        // Prepare repeats the bound with the current source and also checks target-specific arithmetic.
        public static void ValidateDefinition(E1CombatComponent component, E1Combatant source)
            => CheckedCenter(component, source);

        static E1Amount CheckedCenter(E1CombatComponent component, E1Combatant source)
        {
            if (component == null) throw new ArgumentNullException(nameof(component));
            if (source == null) throw new ArgumentNullException(nameof(source));
            var center = component.Center(source);
            var rules = source.Profile.Combat;
            var multiplier = component.IsPhysical ? rules.PhysicalCritical : rules.SpellCritical;
            for (int i = 0; i < 5; i++)
            {
                var varied = center.Multiply(Factor(i));
                varied.FloorInt();
                if (component.CanCrit) varied.Multiply(multiplier).FloorInt();
            }
            return center;
        }

        public static E1PreparedImpact Prepare(E1CombatComponent component, E1Combatant source, E1Combatant target,
            IReadOnlyList<E1Absorption> absorptions = null, int hitBonus = 0, int hitPenalty = 0,
            bool immune = false, E1PreparedImpact application = null)
        {
            var center = CheckedCenter(component, source);
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (!ReferenceEquals(source.Profile, target.Profile) || target.Health == 0)
                throw new ArgumentException("Perfil ou alvo inválido.", nameof(target));
            ValidateApplication(component, source, target, application);

            var shields = new E1Absorption[absorptions?.Count ?? 0];
            var ids = new HashSet<long>();
            for (int i = 0; i < shields.Length; i++)
            {
                var shield = absorptions[i];
                if (shield.Id <= 0 || !ids.Add(shield.Id))
                    throw new ArgumentException("Absorção inválida ou duplicada.", nameof(absorptions));
                shields[i] = shield;
            }
            Array.Sort(shields, (left, right) => left.ApplicationOrder != right.ApplicationOrder
                ? left.ApplicationOrder.CompareTo(right.ApplicationOrder)
                : left.Id.CompareTo(right.Id));

            var impact = new E1PreparedImpact(source, target, component, center, shields, hitBonus, hitPenalty, immune, application);
            ValidateMagnitude(impact);
            return impact;
        }

        static void ValidateApplication(E1CombatComponent component, E1Combatant source, E1Combatant target,
            E1PreparedImpact application)
        {
            if (component.Delivery != E1Delivery.Linked)
            {
                if (application != null) throw new ArgumentException("Componente independente recebeu uma aplicação vinculada.");
                return;
            }

            if (application == null || !application.Component.IsApplication ||
                !ReferenceEquals(application.Profile, source.Profile) ||
                application.SourceId != source.Id || application.Target.Id != target.Id)
                throw new ArgumentException("A aplicação vinculada não pertence a este par de participantes.", nameof(application));
            if (component.Kind != E1ImpactKind.Magic) return;
            bool sharesBinary = application.Component.Resistance == E1ResistanceMode.Binary;
            if ((component.Resistance == E1ResistanceMode.Binary) != sharesBinary ||
                (sharesBinary && component.School != application.Component.School))
                throw new ArgumentException("Resistência mágica incompatível com a aplicação compartilhada.");
        }

        static E1Amount Factor(int index) => new E1Amount(90 + index * 5, 100);

        static void ValidateMagnitude(E1PreparedImpact impact)
        {
            if (impact.Component.IsApplication) return;
            // Check all five exact fractions, whose denominators need not grow monotonically.
            for (int i = 0; i < 5; i++)
            {
                if (impact.CriticalChance != 10000)
                    ValidateVariation(impact, Factor(i), critical: false);
                if (impact.CriticalChance.GetValueOrDefault() > 0)
                    ValidateVariation(impact, Factor(i), critical: true);
            }
        }

        static void ValidateVariation(E1PreparedImpact impact, E1Amount variation, bool critical)
        {
            if (impact.Defenses.Normal > 0 || impact.Defenses.Block == 0)
                Calculate(impact, variation, critical, blocked: false);
            if (impact.Defenses.Block > 0)
                Calculate(impact, variation, critical, blocked: true);
        }

        static (E1Amount beforeCritical, E1Amount raw, E1Amount mitigated, E1Amount blocked,
            E1Amount absorbed, int final) Calculate(E1PreparedImpact impact, E1Amount variation,
                bool critical, bool blocked, List<E1AbsorptionUse> uses = null)
        {
            var beforeCritical = impact.Center.Multiply(variation);
            var raw = critical ? beforeCritical.Multiply(impact.CriticalMultiplier) : beforeCritical;
            var mitigated = raw.Multiply(impact.Retained);
            var block = blocked ? Min(mitigated, new E1Amount(impact.Target.Stats.BlockValue)) : default;
            var afterBlock = mitigated.Subtract(block);
            var remaining = afterBlock;
            if (impact.Component.Kind != E1ImpactKind.Healing)
            {
                foreach (var shield in impact.Absorptions)
                {
                    if (remaining.Numerator == 0) break;
                    var consumed = Min(remaining, shield.Remaining);
                    if (consumed.Numerator == 0) continue;
                    var use = new E1AbsorptionUse(shield, consumed);
                    uses?.Add(use);
                    remaining = remaining.Subtract(consumed);
                }
            }

            return (beforeCritical, raw, mitigated, block, afterBlock.Subtract(remaining), remaining.FloorInt());
        }

        static E1Amount Min(E1Amount left, E1Amount right) => left.CompareTo(right) <= 0 ? left : right;

        public static E1CombatResult Resolve(E1PreparedImpact impact, IDice dice, E1CombatResult application = null)
        {
            if (dice == null) throw new ArgumentNullException(nameof(dice));
            return Evaluate(impact, new RollReader(dice), application);
        }

        public static E1CombatResult Replay(E1PreparedImpact impact, IReadOnlyList<E1CombatRoll> recorded,
            E1CombatResult application = null)
        {
            if (recorded == null) throw new ArgumentNullException(nameof(recorded));
            var reader = new RollReader(recorded);
            var result = Evaluate(impact, reader, application);
            if (reader.Rolls.Count != recorded.Count)
                throw new ArgumentException("O registro contém rolagens excedentes.", nameof(recorded));
            return result;
        }

        static E1CombatResult Evaluate(E1PreparedImpact impact, RollReader reader, E1CombatResult application)
        {
            if (impact == null) throw new ArgumentNullException(nameof(impact));
            if (!ReferenceEquals(impact.Application, application?.Impact))
                throw new ArgumentException("Resultado de aplicação ausente ou incompatível.", nameof(application));
            var defense = E1DefenseOutcome.NotTested;
            var uses = new List<E1AbsorptionUse>();
            E1CombatResult End(E1Outcome outcome) => new E1CombatResult(impact, outcome, defense, false,
                default, default, default, default, default, default, 0, uses, reader.Rolls);

            if (impact.Immune) return End(E1Outcome.Immune);
            if (application != null && !application.Applied)
                return End(application.Outcome);
            if (impact.HitChance.HasValue && !reader.Test(E1RollStage.Hit, impact.HitChance.Value))
                return End(E1Outcome.Miss);

            if (impact.Component.IsWeapon)
            {
                var table = impact.Defenses;
                defense = table.Classify(table.IsDeterministic ? 0 : reader.Take(E1RollStage.Defense));
                if (defense == E1DefenseOutcome.Dodge) return End(E1Outcome.Dodged);
                if (defense == E1DefenseOutcome.Parry) return End(E1Outcome.Parried);
            }
            if (impact.BinaryChance.HasValue && reader.Test(E1RollStage.BinaryResistance, impact.BinaryChance.Value))
                return End(E1Outcome.Resisted);
            if (impact.Component.IsApplication) return End(E1Outcome.Applied);

            bool critical = impact.CriticalChance.HasValue && reader.Test(E1RollStage.Critical, impact.CriticalChance.Value);
            var variation = Factor(reader.Take(E1RollStage.Variation));
            var amounts = Calculate(impact, variation, critical, defense == E1DefenseOutcome.Block, uses);
            return new E1CombatResult(impact, E1Outcome.Applied, defense, critical, variation, amounts.beforeCritical,
                amounts.raw, amounts.mitigated, amounts.blocked, amounts.absorbed, amounts.final, uses, reader.Rolls);
        }

        sealed class RollReader
        {
            readonly IDice dice;
            readonly IReadOnlyList<E1CombatRoll> recorded;
            internal readonly List<E1CombatRoll> Rolls = new List<E1CombatRoll>(5);

            internal RollReader(IDice dice) { this.dice = dice; }
            internal RollReader(IReadOnlyList<E1CombatRoll> recorded) { this.recorded = recorded; }

            internal bool Test(E1RollStage stage, int chance) => chance == 10000 || chance > 0 && Take(stage) < chance;

            internal int Take(E1RollStage stage)
            {
                int range = stage == E1RollStage.Variation ? 5 : 10000;
                E1CombatRoll roll;
                if (recorded != null)
                {
                    if (Rolls.Count >= recorded.Count || recorded[Rolls.Count].Stage != stage)
                        throw new ArgumentException("A etapa esperada está ausente do registro de rolagens.");
                    roll = recorded[Rolls.Count];
                }
                else
                {
                    int value = dice.Roll(range);
                    if (value < 1 || value > range) throw new InvalidOperationException("Resultado de dado fora do intervalo.");
                    roll = new E1CombatRoll(stage, value - 1);
                }
                if (roll.Value < 0 || roll.Value >= range) throw new ArgumentException("Rolagem registrada fora do intervalo.");
                Rolls.Add(roll);
                return roll.Value;
            }
        }
    }
}
