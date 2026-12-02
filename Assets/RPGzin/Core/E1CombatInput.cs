using System;

namespace RPGzin.Core
{
    public enum E1ImpactKind { MeleeWeapon, RangedWeapon, Physical, Magic, Healing, Application, Control }
    public enum E1Delivery { Direct, Pulse, Linked }
    public enum E1School { None, Fire, Frost, Nature, Arcane, Shadow, Holy }
    public enum E1ResistanceMode { None, Reduced, Binary }

    public readonly struct E1Magnitude
    {
        public readonly E1Amount Base, AttackPower, SpellPower, HealingPower;

        public E1Magnitude(E1Amount @base, E1Amount attackPower = default,
            E1Amount spellPower = default, E1Amount healingPower = default)
        {
            Base = @base;
            AttackPower = attackPower;
            SpellPower = spellPower;
            HealingPower = healingPower;
        }

        internal E1Amount Center(E1Combatant source) => Base
            .Add(AttackPower.Multiply(new E1Amount(source.Stats.AttackPower)))
            .Add(SpellPower.Multiply(new E1Amount(source.Attributes.SpellPower)))
            .Add(HealingPower.Multiply(new E1Amount(source.Attributes.HealingPower)));
    }

    public sealed class E1CombatComponent
    {
        public readonly E1ImpactKind Kind;
        public readonly E1Delivery Delivery;
        public readonly E1School School;
        public readonly E1ResistanceMode Resistance;
        public readonly bool CanCrit, IgnoresArmor;
        internal bool IsWeapon => Kind == E1ImpactKind.MeleeWeapon || Kind == E1ImpactKind.RangedWeapon;
        internal bool IsPhysical => IsWeapon || Kind == E1ImpactKind.Physical;
        internal bool IsApplication => Kind == E1ImpactKind.Application || Kind == E1ImpactKind.Control;

        readonly E1Magnitude magnitude;
        readonly E1Amount? weaponDps;
        internal bool IsWeaponBasic => weaponDps.HasValue;

        public E1CombatComponent(E1ImpactKind kind, bool canCrit, E1Magnitude magnitude = default,
            E1Delivery delivery = E1Delivery.Direct, E1School school = E1School.None,
            E1ResistanceMode resistance = E1ResistanceMode.None, bool ignoresArmor = false)
        {
            if (!Enum.IsDefined(typeof(E1ImpactKind), kind) || !Enum.IsDefined(typeof(E1Delivery), delivery) ||
                !Enum.IsDefined(typeof(E1School), school) || !Enum.IsDefined(typeof(E1ResistanceMode), resistance))
                throw new ArgumentException("Classificação de componente inválida.");

            bool weapon = kind == E1ImpactKind.MeleeWeapon || kind == E1ImpactKind.RangedWeapon;
            bool physical = weapon || kind == E1ImpactKind.Physical;
            bool control = kind == E1ImpactKind.Control;
            bool application = kind == E1ImpactKind.Application || control;
            bool magic = kind == E1ImpactKind.Magic;
            if ((weapon || application) && delivery != E1Delivery.Direct ||
                kind == E1ImpactKind.Healing && delivery == E1Delivery.Linked ||
                ignoresArmor && !physical ||
                application && (canCrit || magnitude.Base.Numerator != 0 || magnitude.AttackPower.Numerator != 0 ||
                    magnitude.SpellPower.Numerator != 0 || magnitude.HealingPower.Numerator != 0))
                throw new ArgumentException("Entrega ou magnitude incompatível com o componente.");

            if (magic && (school == E1School.None || resistance == E1ResistanceMode.None ||
                    delivery == E1Delivery.Pulse && resistance == E1ResistanceMode.Binary) ||
                control && resistance != E1ResistanceMode.Binary ||
                application && ((school == E1School.None) != (resistance == E1ResistanceMode.None) ||
                    resistance == E1ResistanceMode.Reduced) ||
                !magic && !application && (school != E1School.None || resistance != E1ResistanceMode.None))
                throw new ArgumentException("Escola ou modo de resistência incompatível com o componente.");

            Kind = kind;
            Delivery = delivery;
            School = school;
            Resistance = resistance;
            CanCrit = canCrit;
            IgnoresArmor = ignoresArmor;
            this.magnitude = magnitude;
        }

        E1CombatComponent(E1ImpactKind kind, bool canCrit, E1Amount weaponDps)
            : this(kind, canCrit)
        {
            this.weaponDps = weaponDps;
        }

        public static E1CombatComponent WeaponBasic(E1ImpactKind kind, bool canCrit,
            E1Amount averageWeaponDamage, E1Amount swingSeconds)
        {
            if (kind != E1ImpactKind.MeleeWeapon && kind != E1ImpactKind.RangedWeapon)
                throw new ArgumentException("O básico normalizado exige uma arma física.", nameof(kind));
            if (swingSeconds.Numerator == 0) throw new ArgumentOutOfRangeException(nameof(swingSeconds));
            return new E1CombatComponent(kind, canCrit, averageWeaponDamage.Divide(swingSeconds));
        }

        internal E1Amount Center(E1Combatant source)
        {
            if (!weaponDps.HasValue) return magnitude.Center(source);
            var rules = source.Profile.Combat;
            return weaponDps.Value.Multiply(rules.BasicDpsFactor)
                .Add(new E1Amount(source.Stats.AttackPower).Multiply(rules.BasicAttackPowerFactor));
        }
    }

    public readonly struct E1Defense
    {
        public readonly bool CanDefend, CanParry, HasParryWeapon, CanBlock, HasShield, PreventsDefense;
        public readonly int ParryBonus, BlockBonus;

        public E1Defense(bool canDefend = true, bool canParry = false, bool hasParryWeapon = false,
            bool canBlock = false, bool hasShield = false, bool preventsDefense = false, int parryBonus = 0, int blockBonus = 0)
        {
            CanDefend = canDefend;
            CanParry = canParry;
            HasParryWeapon = hasParryWeapon;
            CanBlock = canBlock;
            HasShield = hasShield;
            PreventsDefense = preventsDefense;
            ParryBonus = parryBonus;
            BlockBonus = blockBonus;
        }
    }

    public readonly struct E1Resistances
    {
        readonly int fire, frost, nature, arcane, shadow;

        public E1Resistances(int fire = 0, int frost = 0, int nature = 0, int arcane = 0, int shadow = 0)
        {
            if (fire < 0 || frost < 0 || nature < 0 || arcane < 0 || shadow < 0)
                throw new ArgumentOutOfRangeException(nameof(E1Resistances));
            this.fire = fire;
            this.frost = frost;
            this.nature = nature;
            this.arcane = arcane;
            this.shadow = shadow;
        }

        internal int For(E1School school)
        {
            switch (school)
            {
                case E1School.Fire: return fire;
                case E1School.Frost: return frost;
                case E1School.Nature: return nature;
                case E1School.Arcane: return arcane;
                case E1School.Shadow: return shadow;
                default: return 0; // Holy and nonmagical effects have no resistance.
            }
        }
    }

    public sealed class E1Combatant
    {
        public readonly int Id, Health;
        public readonly E1NumericProfile Profile;
        public readonly E1AttributeInput Attributes;
        public readonly E1DerivedStats Stats;
        public readonly E1Defense Defense;
        public readonly E1Resistances Resistances;

        public E1Combatant(int id, E1NumericProfile profile, E1Class actorClass, E1AttributeInput attributes, int health,
            E1Defense? defense = null, E1Resistances resistances = default, bool npcUsesMana = false)
        {
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            // Keep the shield eligibility used by N1 and the equipment/capabilities used by N2 in sync.
            Defense = defense ?? new E1Defense(canDefend: true);
            if (attributes.CanBlockWithShield != (Defense.CanBlock && Defense.HasShield))
                throw new ArgumentException("Escudo e capacidade de bloqueio incompatíveis com a ficha.", nameof(defense));
            Stats = profile.Derive(actorClass, attributes, npcUsesMana);
            if (id <= 0 || health < 0 || health > Stats.MaxHealth)
                throw new ArgumentOutOfRangeException(nameof(health), "Participante ou saldo de PV inválido.");
            Id = id;
            Health = health;
            Attributes = attributes;
            Resistances = resistances;
        }
    }

    public readonly struct E1Absorption
    {
        public readonly long Id, ApplicationOrder;
        public readonly E1Amount Remaining;

        public E1Absorption(long id, long applicationOrder, E1Amount remaining)
        {
            if (id <= 0 || applicationOrder < 0) throw new ArgumentOutOfRangeException(nameof(id));
            Id = id;
            ApplicationOrder = applicationOrder;
            Remaining = remaining;
        }
    }
}
