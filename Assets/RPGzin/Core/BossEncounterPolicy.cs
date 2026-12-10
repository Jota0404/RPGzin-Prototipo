using System;

namespace RPGzin.Core
{
    internal sealed class BossEncounterPolicy
    {
        readonly string openingAbility, woundedAbility;
        readonly int woundedHealthPercent;

        internal BossEncounterPolicy(string openingAbility, string woundedAbility, int woundedHealthPercent)
        {
            if (string.IsNullOrWhiteSpace(openingAbility) || string.IsNullOrWhiteSpace(woundedAbility) ||
                openingAbility == woundedAbility || woundedHealthPercent <= 0 || woundedHealthPercent >= 100)
                throw new ArgumentException("Fases do chefe inválidas.");

            this.openingAbility = openingAbility;
            this.woundedAbility = woundedAbility;
            this.woundedHealthPercent = woundedHealthPercent;
        }

        internal string AbilityFor(int health, int maximumHealth) =>
            health * 100L <= maximumHealth * (long)woundedHealthPercent ? woundedAbility : openingAbility;
    }

    public sealed partial class DungeonGame
    {
        // The lab supplies immutable encounter data. Pending casts belong to the
        // common executor and keep their declared ability across phase changes.
        internal DungeonCommand PlanBossAbility(int actorId, BossEncounterPolicy policy)
        {
            lock (commandLock)
            {
                var actor = Find(actorId);
                if (phase != "combate" || turnId != actorId || actor?.monster != true || !actor.automatic ||
                    actor.hp <= 0 || IsPrevented(actorId) || !actor.action ||
                    !loadouts.TryGetValue(actorId, out var loadout) || loadout.Pending != null)
                    return null;

                string abilityId = policy.AbilityFor(actor.hp, actor.maxHp);
                if (!loadout.Abilities.TryGetValue(abilityId, out var ability) || !ability.Prepared ||
                    ability.TargetsAllies)
                    return null;

                var observation = ObserveMonster(actorId);
                var focus = ThreatFocus(actor);
                var decision = ObservedEnemyPolicy.Decide(observation, focus?.id, null, 0, ability.Range);
                if (!decision.AttackTarget.HasValue) return null;
                return new DungeonCommand { action = "ability", actor = actorId, target = decision.AttackTarget.Value,
                    choice = abilityId, revision = revision };
            }
        }
    }
}
