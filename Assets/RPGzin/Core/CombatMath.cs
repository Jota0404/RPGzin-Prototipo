using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    public enum DamageAffinity { Normal, Resistant, Vulnerable, Immune }
    public sealed class DiceRoll
    {
        public int sides, modifier, total, choice;
        public int[] dice;
        public override string ToString() => (choice==0 ? string.Join(" + ", dice) : "["+string.Join(", ", dice)+"] usa "+(total-modifier)) + (modifier < 0 ? " - " + -modifier : " + " + modifier) + " = " + total;
    }
    public sealed class AttackResult
    {
        public DiceRoll attack, damage;
        public int natural, appliedDamage;
        public bool hit, critical;
    }
    public sealed class SavingThrowResult
    {
        public DiceRoll roll;
        public bool success;
        public int damage;
    }
    public static class CombatMath
    {
        public static DiceRoll Roll(IDice source, int count, int sides, int modifier=0)
        {
            if (source==null) throw new ArgumentNullException(nameof(source));
            if (count<1 || count>100 || sides<2 || sides>1000) throw new ArgumentOutOfRangeException();
            var roll = new DiceRoll { sides=sides, modifier=modifier, total=modifier, dice=new int[count] };
            for (int i=0;i<count;i++)
            {
                int value=source.Roll(sides);
                if (value<1 || value>sides) throw new InvalidOperationException("Dado fora do intervalo.");
                roll.dice[i]=value; roll.total+=value;
            }
            return roll;
        }
        public static DiceRoll D20(IDice source, int modifier, int advantage=0)
        {
            if (advantage < -1 || advantage > 1) throw new ArgumentOutOfRangeException(nameof(advantage));
            var r=Roll(source, advantage==0?1:2, 20, modifier);
            r.choice=advantage;
            r.total=(advantage==0?r.dice[0]:advantage>0?Math.Max(r.dice[0],r.dice[1]):Math.Min(r.dice[0],r.dice[1]))+modifier;
            return r;
        }
        public static int ApplyAffinity(int damage, DamageAffinity affinity)
        {
            if (damage<0) throw new ArgumentOutOfRangeException(nameof(damage));
            switch (affinity)
            {
                case DamageAffinity.Resistant: return damage/2;
                case DamageAffinity.Vulnerable: return checked(damage*2);
                case DamageAffinity.Immune: return 0;
                case DamageAffinity.Normal: return damage;
                default: throw new ArgumentOutOfRangeException(nameof(affinity));
            }
        }
        public static AttackResult Attack(IDice source, int attackBonus, int armor, int damageDice, int damageSides, int damageBonus, int advantage=0, DamageAffinity affinity=DamageAffinity.Normal)
        {
            var result=new AttackResult {attack=D20(source,attackBonus,advantage)};
            result.natural=result.attack.total-attackBonus;
            result.critical=result.natural==20;
            result.hit=result.natural!=1 && (result.critical || result.attack.total>=armor);
            if (result.hit)
            {
                result.damage=Roll(source, damageDice*(result.critical?2:1),damageSides,damageBonus);
                result.appliedDamage=ApplyAffinity(Math.Max(0,result.damage.total),affinity);
            }
            return result;
        }
        public static SavingThrowResult Save(IDice source,int bonus,int dc,int rawDamage,DamageAffinity affinity=DamageAffinity.Normal,int advantage=0)
        {
            if (rawDamage<0) throw new ArgumentOutOfRangeException(nameof(rawDamage));
            var result=new SavingThrowResult {roll=D20(source,bonus,advantage)};
            result.success=result.roll.total>=dc;
            result.damage=ApplyAffinity(result.success?rawDamage/2:rawDamage,affinity);
            return result;
        }
    }
}
