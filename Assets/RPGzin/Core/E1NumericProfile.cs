using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    public enum E1Class { Warrior, Paladin, Shaman, Mage, Npc }

    public readonly struct E1AttributeInput
    {
        public readonly int Strength, Agility, Stamina, Intellect, Spirit, Level;
        public readonly int EquipmentArmor, ArmorEffects, ShieldBlockValue, ExtraAttackPower;
        public readonly int SpellPower, HealingPower, DodgeBonus, PhysicalCriticalBonus, SpellCriticalBonus;
        public readonly bool CanBlockWithShield;

        // Chance modifiers are signed basis points. Armor effects may reduce equipment armor.
        public E1AttributeInput(int strength, int agility, int stamina, int intellect, int spirit, int level = 1,
            int equipmentArmor = 0, int armorEffects = 0, bool canBlockWithShield = false, int shieldBlockValue = 0,
            int extraAttackPower = 0, int spellPower = 0, int healingPower = 0,
            int dodgeBonus = 0, int physicalCriticalBonus = 0, int spellCriticalBonus = 0)
        {
            Strength = strength;
            Agility = agility;
            Stamina = stamina;
            Intellect = intellect;
            Spirit = spirit;
            Level = level;
            EquipmentArmor = equipmentArmor;
            ArmorEffects = armorEffects;
            CanBlockWithShield = canBlockWithShield;
            ShieldBlockValue = shieldBlockValue;
            ExtraAttackPower = extraAttackPower;
            SpellPower = spellPower;
            HealingPower = healingPower;
            DodgeBonus = dodgeBonus;
            PhysicalCriticalBonus = physicalCriticalBonus;
            SpellCriticalBonus = spellCriticalBonus;
        }
    }

    public sealed class E1ClassCoefficients
    {
        public readonly int AttackPowerBase, AttackPowerPerStrength, StrengthPerBlock;
        public readonly int ArmorPerAgility, AgilityPerInitiative, StaminaPerPreparationBonus;
        public readonly int HealthBase, HealthPerStamina, ManaBase, ManaPerIntellect, ManaRegenBase, SpiritPerManaRegen;
        public readonly int DodgeBase, DodgePerAgility, PhysicalCriticalBase, PhysicalCriticalPerAgility;
        public readonly int SpellCriticalBase, SpellCriticalPerIntellect;

        public E1ClassCoefficients(int attackPowerPerStrength = 2, int attackPowerBase = 0, int strengthPerBlock = 20,
            int armorPerAgility = 2, int agilityPerInitiative = 10, int staminaPerPreparationBonus = 10,
            int healthBase = 20, int healthPerStamina = 2, int manaBase = 10, int manaPerIntellect = 2,
            int manaRegenBase = 1, int spiritPerManaRegen = 20, int dodgeBase = 500, int dodgePerAgility = 5,
            int physicalCriticalBase = 500, int physicalCriticalPerAgility = 5,
            int spellCriticalBase = 500, int spellCriticalPerIntellect = 5)
        {
            if (strengthPerBlock <= 0 || agilityPerInitiative <= 0 || staminaPerPreparationBonus <= 0 ||
                spiritPerManaRegen <= 0 || healthBase < 1 || attackPowerPerStrength < 0 || attackPowerBase < 0 ||
                armorPerAgility < 0 || healthPerStamina < 0 || manaBase < 0 || manaPerIntellect < 0 || manaRegenBase < 0 ||
                dodgeBase < 0 || dodgeBase > 10000 || dodgePerAgility < 0 || physicalCriticalBase < 0 ||
                physicalCriticalBase > 10000 || physicalCriticalPerAgility < 0 || spellCriticalBase < 0 ||
                spellCriticalBase > 10000 || spellCriticalPerIntellect < 0)
                throw new ArgumentOutOfRangeException(nameof(E1ClassCoefficients), "Coeficientes numéricos inválidos.");

            AttackPowerPerStrength = attackPowerPerStrength;
            AttackPowerBase = attackPowerBase;
            StrengthPerBlock = strengthPerBlock;
            ArmorPerAgility = armorPerAgility;
            AgilityPerInitiative = agilityPerInitiative;
            StaminaPerPreparationBonus = staminaPerPreparationBonus;
            HealthBase = healthBase;
            HealthPerStamina = healthPerStamina;
            ManaBase = manaBase;
            ManaPerIntellect = manaPerIntellect;
            ManaRegenBase = manaRegenBase;
            SpiritPerManaRegen = spiritPerManaRegen;
            DodgeBase = dodgeBase;
            DodgePerAgility = dodgePerAgility;
            PhysicalCriticalBase = physicalCriticalBase;
            PhysicalCriticalPerAgility = physicalCriticalPerAgility;
            SpellCriticalBase = spellCriticalBase;
            SpellCriticalPerIntellect = spellCriticalPerIntellect;
        }
    }

    public readonly struct E1DerivedStats
    {
        public readonly int AttackPower, Armor, BlockValue, MaxHealth, MaxMana, ManaRegen;
        public readonly int InitiativeBonus, PreparationBonus;
        public readonly long RequestedDodge, RequestedPhysicalCritical, RequestedSpellCritical;
        public readonly bool UsesMana;

        internal E1DerivedStats(E1AttributeInput input, E1ClassCoefficients rules, bool usesMana)
        {
            UsesMana = usesMana;
            // Widen before multiplying. Check the result before returning an int.
            checked
            {
                AttackPower = (int)((long)rules.AttackPowerBase + (long)rules.AttackPowerPerStrength * input.Strength + input.ExtraAttackPower);
                Armor = (int)Math.Max(0L, input.EquipmentArmor + (long)rules.ArmorPerAgility * input.Agility + input.ArmorEffects);
                BlockValue = input.CanBlockWithShield ? (int)((long)input.ShieldBlockValue + input.Strength / rules.StrengthPerBlock) : 0;
                MaxHealth = (int)((long)rules.HealthBase + (long)rules.HealthPerStamina * input.Stamina);
                MaxMana = usesMana ? (int)((long)rules.ManaBase + (long)rules.ManaPerIntellect * input.Intellect) : 0;
                ManaRegen = usesMana ? (int)((long)rules.ManaRegenBase + input.Spirit / rules.SpiritPerManaRegen) : 0;
                InitiativeBonus = input.Agility / rules.AgilityPerInitiative;
                PreparationBonus = input.Stamina / rules.StaminaPerPreparationBonus;
                long maxD20Bonus = int.MaxValue - 20L;
                if (InitiativeBonus > maxD20Bonus || PreparationBonus > maxD20Bonus)
                    throw new OverflowException("Bônus sem margem para o d20.");

                RequestedDodge = rules.DodgeBase + (long)rules.DodgePerAgility * input.Agility + input.DodgeBonus;
                RequestedPhysicalCritical = rules.PhysicalCriticalBase +
                    (long)rules.PhysicalCriticalPerAgility * input.Agility + input.PhysicalCriticalBonus;
                RequestedSpellCritical = rules.SpellCriticalBase +
                    (long)rules.SpellCriticalPerIntellect * input.Intellect + input.SpellCriticalBonus;
            }
        }
    }

    public sealed class E1NumericProfile
    {
        const string ExperimentalId = "e1-num-0";
        static readonly E1ClassCoefficients standard = new E1ClassCoefficients();
        static readonly E1ClassCoefficients mage = new E1ClassCoefficients(attackPowerPerStrength: 1);
        public static E1NumericProfile Experimental { get; } = new E1NumericProfile(ExperimentalId);

        readonly Dictionary<E1Class, E1ClassCoefficients> coefficients = new Dictionary<E1Class, E1ClassCoefficients>();
        public string Id { get; }
        public E1CombatRules Combat { get; }
        public int MovementPoints { get; }

        public E1NumericProfile(string id, IReadOnlyDictionary<E1Class, E1ClassCoefficients> classOverrides = null,
            E1CombatRules combat = null, int movementPoints = 6)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Identificador obrigatório.", nameof(id));
            Id = id;
            if (movementPoints < 0) throw new ArgumentOutOfRangeException(nameof(movementPoints));
            if (Id == ExperimentalId && (movementPoints != 6 || combat != null || (classOverrides != null && classOverrides.Count > 0)))
                throw new ArgumentException("Uma calibração exige um novo identificador de perfil.", nameof(id));
            Combat = combat ?? new E1CombatRules();
            MovementPoints = movementPoints;
            if (classOverrides == null) return;
            foreach (var entry in classOverrides)
            {
                if (!Enum.IsDefined(typeof(E1Class), entry.Key) || entry.Value == null)
                    throw new ArgumentException("Configuração de classe inválida.", nameof(classOverrides));
                coefficients.Add(entry.Key, entry.Value);
            }
        }

        public E1DerivedStats Derive(E1Class actorClass, E1AttributeInput input, bool npcUsesMana = false)
        {
            if (!Enum.IsDefined(typeof(E1Class), actorClass) || (npcUsesMana && actorClass != E1Class.Npc))
                throw new ArgumentOutOfRangeException(nameof(actorClass));
            if (input.Level < 1 || input.Strength < 0 || input.Agility < 0 || input.Stamina < 0 ||
                input.Intellect < 0 || input.Spirit < 0 || input.EquipmentArmor < 0 || input.ShieldBlockValue < 0 ||
                input.ExtraAttackPower < 0 || input.SpellPower < 0 || input.HealingPower < 0)
                throw new ArgumentOutOfRangeException(nameof(input), "Atributos ou valores estruturais inválidos.");

            bool usesMana = npcUsesMana || actorClass == E1Class.Mage || actorClass == E1Class.Paladin || actorClass == E1Class.Shaman;
            if (!coefficients.TryGetValue(actorClass, out var rules)) rules = actorClass == E1Class.Mage ? mage : standard;
            return new E1DerivedStats(input, rules, usesMana);
        }
    }
}
