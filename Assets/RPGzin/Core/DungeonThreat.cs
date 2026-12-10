using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public sealed class TurnTaunt : AbilityEffect
    {
        public readonly int Turns;

        public TurnTaunt(int turns)
        {
            if (turns <= 0) throw new ArgumentOutOfRangeException(nameof(turns));
            Turns = turns;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.ApplyTaunt(ability, Turns);
    }

    public sealed class E1ThreatRules
    {
        const string ExperimentalId = "e1-ameaca-0";
        public readonly string Id;
        public readonly int DamagePerHealth, HealingPerPoint;
        public static E1ThreatRules Experimental { get; } = new E1ThreatRules(ExperimentalId, 1, 2);

        public E1ThreatRules(string id, int damagePerHealth, int healingPerPoint)
        {
            if (string.IsNullOrWhiteSpace(id) || damagePerHealth <= 0 || healingPerPoint <= 0 ||
                (id == ExperimentalId && (damagePerHealth != 1 || healingPerPoint != 2)))
                throw new ArgumentException("Regras de ameaça inválidas.");
            Id = id;
            DamagePerHealth = damagePerHealth;
            HealingPerPoint = healingPerPoint;
        }
    }

    public sealed partial class DungeonGame
    {
        E1ThreatRules threatRules;
        readonly HashSet<int> tauntImmune = new HashSet<int>();
        readonly Dictionary<(int enemy, int hero), long> threat = new Dictionary<(int enemy, int hero), long>();
        readonly Dictionary<int, (int source, long activation, int remaining)> taunts =
            new Dictionary<int, (int source, long activation, int remaining)>();

        public void ConfigureExperimentalThreat(params int[] immuneEnemies) =>
            ConfigureThreat(E1ThreatRules.Experimental, immuneEnemies);

        // Host-only setup. Immunities are declared by the encounter and values by its content profile.
        public void ConfigureThreat(E1ThreatRules rules, params int[] immuneEnemies)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (immuneEnemies == null) throw new ArgumentNullException(nameof(immuneEnemies));
            var immune = (int[])immuneEnemies.Clone();
            if (!ApplyRuleInput(game => game.SetThreatRules(rules, immune)))
                throw new InvalidOperationException("Configure a ameaça e as imunidades durante a preparação.");
        }

        bool SetThreatRules(E1ThreatRules rules, int[] immune)
        {
            if (phase != "preparação" || immune.Any(id => Find(id)?.monster != true)) return false;
            threatRules = rules;
            tauntImmune.Clear();
            tauntImmune.UnionWith(immune);
            return true;
        }

        // Authority state. Do not expose hostile tables through the player's view.
        public (long Score, bool Forced) ThreatFor(int enemy, int hero)
        {
            lock (commandLock)
            {
                threat.TryGetValue((enemy, hero), out long score);
                return (score, taunts.TryGetValue(enemy, out var taunt) && taunt.source == hero && Find(hero)?.hp > 0);
            }
        }

        void AddThreat(int enemy, int hero, long amount)
        {
            if (amount <= 0) return;
            var key = (enemy, hero);
            threat.TryGetValue(key, out long current);
            threat[key] = current >= long.MaxValue - amount ? long.MaxValue : current + amount;
        }

        void RecordImpactThreat(DungeonActor source, DungeonActor target, E1CombatResult result)
        {
            if (threatRules == null || phase != "combate" || source.monster) return;
            if (target.monster)
            {
                if (target.encounter == encounters && target.hp > 0) AddThreat(target.id, source.id, (long)result.HealthLost * threatRules.DamagePerHealth);
                return;
            }

            int healingThreat = result.HealthRestored / threatRules.HealingPerPoint;
            if (healingThreat == 0) return;
            var enemies = actors.Where(a => a.monster && a.encounter == encounters && a.hp > 0 && CanSee(a, target))
                .OrderBy(a => a.id).ToArray();
            if (enemies.Length == 0) return;
            for (int i = 0; i < enemies.Length; ++i)
                AddThreat(enemies[i].id, source.id, healingThreat / enemies.Length + (i < healingThreat % enemies.Length ? 1 : 0));
        }

        internal void ApplyTaunt(AbilityEvent ability, int turns)
        {
            if (threatRules == null || tauntImmune.Contains(ability.Target)) return;
            long highest = threat.Where(entry => entry.Key.enemy == ability.Target &&
                    Find(entry.Key.hero)?.hp > 0)
                .Select(entry => entry.Value).DefaultIfEmpty().Max();
            threat[(ability.Target, ability.Actor)] = highest;
            taunts[ability.Target] = (ability.Actor, Activation, turns);
            RecordActorEffect(ability.Target, "provocação", ability.Ability.Id);
        }

        void CloseTaunt(int enemy)
        {
            if (!taunts.TryGetValue(enemy, out var taunt) || taunt.activation == Activation) return;
            if (taunt.remaining == 1)
            {
                taunts.Remove(enemy);
                RecordActorEffect(enemy, "provocação", "expiração");
            }
            else taunts[enemy] = (taunt.source, taunt.activation, taunt.remaining - 1);
        }

        readonly Dictionary<int, (int Id, int X, int Y)> enemyLastSeen =
            new Dictionary<int, (int Id, int X, int Y)>();

        void RefreshEnemyFocus()
        {
            if (phase != "combate" || threatRules == null) return;
            foreach (var enemy in actors)
            {
                if (!enemy.monster || enemy.encounter != encounters) continue;

                var focus = enemy.automatic && enemy.hp > 0 ? ThreatFocus(enemy) : null;
                if (focus != null && CanSee(enemy, focus))
                    enemyLastSeen[enemy.id] = (focus.id, focus.x, focus.y);
                else if (focus == null || !enemyLastSeen.TryGetValue(enemy.id, out var seen) || seen.Id != focus.id)
                    enemyLastSeen.Remove(enemy.id);
            }
        }

        DungeonActor ThreatFocus(DungeonActor enemy)
        {
            if (threatRules == null || !enemy.monster) return null;
            if (taunts.TryGetValue(enemy.id, out var taunt))
            {
                var source = Find(taunt.source);
                if (source?.hp > 0) return source;
            }

            // An automatic enemy can keep competing with its last observed focus.
            // Other candidates still enter the normal threat comparison only when visible.
            int remembered = enemy.automatic && enemyLastSeen.TryGetValue(enemy.id, out var seen) ? seen.Id : 0;
            DungeonActor best = null;
            long highest = 0;
            foreach (var candidate in actors)
            {
                if (candidate.monster || candidate.hp <= 0 || (candidate.id != remembered && !CanSee(enemy, candidate)) ||
                    !threat.TryGetValue((enemy.id, candidate.id), out long score) || score == 0)
                    continue;
                if (best != null && (score < highest || score == highest && best.id < candidate.id)) continue;
                highest = score;
                best = candidate;
            }
            return best;
        }

        bool ThreatAllows(DungeonActor actor, DungeonActor target)
        {
            var focus = ThreatFocus(actor);
            return focus == null || focus.id == target.id;
        }
    }
}
