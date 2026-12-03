using System;

namespace RPGzin.Core
{
    public sealed class E1CombatRules
    {
        public readonly int Hit, Parry, Block, ReductionCap;
        public readonly int ArmorBase, ArmorPerLevel, ResistanceBase, ResistancePerLevel;
        public readonly E1Amount PhysicalCritical, SpellCritical, BasicDpsFactor, BasicAttackPowerFactor;

        public E1CombatRules(int hit = 9500, int parry = 500, int block = 500, int reductionCap = 7500,
            int armorBase = 100, int armorPerLevel = 20, int resistanceBase = 50, int resistancePerLevel = 10,
            int physicalCriticalPercent = 200, int spellCriticalPercent = 150,
            int basicDpsMultiplier = 2, int basicAttackPowerDivisor = 20)
        {
            if (hit < 0 || hit > 10000 || parry < 0 || parry > 10000 || block < 0 || block > 10000 ||
                reductionCap < 0 || reductionCap > 10000 || armorBase <= 0 || resistanceBase <= 0 ||
                armorPerLevel < 0 || resistancePerLevel < 0 || physicalCriticalPercent < 100 ||
                spellCriticalPercent < 100 || basicDpsMultiplier <= 0 || basicAttackPowerDivisor <= 0)
                throw new ArgumentOutOfRangeException(nameof(E1CombatRules), "Parâmetros de combate inválidos.");

            Hit = hit;
            Parry = parry;
            Block = block;
            ReductionCap = reductionCap;
            ArmorBase = armorBase;
            ArmorPerLevel = armorPerLevel;
            ResistanceBase = resistanceBase;
            ResistancePerLevel = resistancePerLevel;
            PhysicalCritical = new E1Amount(physicalCriticalPercent, 100);
            SpellCritical = new E1Amount(spellCriticalPercent, 100);
            BasicDpsFactor = new E1Amount(basicDpsMultiplier);
            BasicAttackPowerFactor = new E1Amount(1, basicAttackPowerDivisor);
        }
    }
}
