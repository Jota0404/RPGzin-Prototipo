using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    public enum E1Outcome { Applied, Immune, Miss, Dodged, Parried, Resisted }
    public enum E1DefenseOutcome { NotTested, Normal, Dodge, Parry, Block }
    public enum E1RollStage { Hit, Defense, BinaryResistance, Critical, Variation }

    public readonly struct E1CombatRoll
    {
        public readonly E1RollStage Stage;
        public readonly int Value;
        public int Range => Stage == E1RollStage.Variation ? 5 : 10000;

        // Zero-based, like the probability intervals in the contract.
        public E1CombatRoll(E1RollStage stage, int value)
        {
            Stage = stage;
            Value = value;
        }
    }

    public readonly struct E1DefenseTable
    {
        public readonly int Dodge, Parry, Block;
        public int Normal => 10000 - Dodge - Parry - Block;

        internal E1DefenseTable(int dodge, int parry, int block)
        {
            Dodge = dodge;
            Parry = Math.Min(parry, 10000 - Dodge);
            Block = Math.Min(block, 10000 - Dodge - Parry);
        }

        internal bool IsDeterministic => Dodge == 10000 || Parry == 10000 || Block == 10000 || Normal == 10000;

        internal E1DefenseOutcome Classify(int value)
        {
            if (value < Dodge) return E1DefenseOutcome.Dodge;
            if (value < Dodge + Parry) return E1DefenseOutcome.Parry;
            if (value < Dodge + Parry + Block) return E1DefenseOutcome.Block;
            return E1DefenseOutcome.Normal;
        }
    }

    public readonly struct E1AbsorptionUse
    {
        public readonly E1Absorption Before;
        public readonly E1Amount Consumed, Remaining;

        internal E1AbsorptionUse(E1Absorption before, E1Amount consumed)
        {
            Before = before;
            Consumed = consumed;
            Remaining = before.Remaining.Subtract(consumed);
        }
    }

    public sealed class E1CombatResult
    {
        internal readonly E1PreparedImpact Impact;
        public readonly E1NumericProfile Profile;
        public readonly E1CombatComponent Component;
        public readonly int SourceId, TargetId, HealthBefore, HealthAfter;
        public readonly E1Outcome Outcome;
        public readonly E1DefenseOutcome Defense;
        public readonly bool Critical;
        public readonly int? HitChance, BinaryResistanceChance, CriticalChance;
        public readonly E1DefenseTable DefenseChances;
        public readonly E1Amount Center, Variation, BeforeCritical, Raw, AfterMitigation, Blocked, Absorbed;
        public readonly int Final, Effective, Excess;
        public readonly IReadOnlyList<E1AbsorptionUse> Absorptions;
        public readonly IReadOnlyList<E1CombatRoll> Rolls;

        public bool Applied => Outcome == E1Outcome.Applied;
        public int DamageFinal => Component.Kind == E1ImpactKind.Healing ? 0 : Final;
        public int HealthLost => Math.Max(0, HealthBefore - HealthAfter);
        public int Overkill => Component.Kind == E1ImpactKind.Healing ? 0 : Excess;
        public int HealingFinal => Component.Kind == E1ImpactKind.Healing ? Final : 0;
        public int HealthRestored => Math.Max(0, HealthAfter - HealthBefore);
        public int Overheal => Component.Kind == E1ImpactKind.Healing ? Excess : 0;
        public bool EnablesRevenge => Defense == E1DefenseOutcome.Dodge || Defense == E1DefenseOutcome.Parry ||
            Defense == E1DefenseOutcome.Block;

        internal E1CombatResult(E1PreparedImpact impact, E1Outcome outcome, E1DefenseOutcome defense,
            bool critical, E1Amount variation, E1Amount beforeCritical, E1Amount raw, E1Amount afterMitigation,
            E1Amount blocked, E1Amount absorbed, int final, List<E1AbsorptionUse> absorptions, List<E1CombatRoll> rolls)
        {
            Impact = impact;
            Profile = impact.Profile;
            Component = impact.Component;
            SourceId = impact.SourceId;
            TargetId = impact.Target.Id;
            HealthBefore = impact.Target.Health;
            Outcome = outcome;
            Defense = defense;
            Critical = critical;
            HitChance = impact.HitChance;
            BinaryResistanceChance = impact.BinaryChance;
            CriticalChance = impact.CriticalChance;
            DefenseChances = impact.Defenses;
            Center = impact.Center;
            Variation = variation;
            BeforeCritical = beforeCritical;
            Raw = raw;
            AfterMitigation = afterMitigation;
            Blocked = blocked;
            Absorbed = absorbed;
            Final = final;

            bool healing = Component.Kind == E1ImpactKind.Healing;
            int available = healing ? impact.Target.Stats.MaxHealth - HealthBefore : HealthBefore;
            Effective = Math.Min(Final, available);
            HealthAfter = healing ? HealthBefore + Effective : HealthBefore - Effective;
            Excess = Final - Effective;
            Absorptions = absorptions.AsReadOnly();
            Rolls = rolls.AsReadOnly();
        }
    }
}
