using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    public enum E1Stance { Battle, Defensive }

    public sealed class AdoptStance : AbilityEffect
    {
        public readonly E1Stance Stance;

        public AdoptStance(E1Stance stance)
        {
            if (!Enum.IsDefined(typeof(E1Stance), stance)) throw new ArgumentOutOfRangeException(nameof(stance));
            Stance = stance;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.SetMartialStance(ability.Actor, Stance);
    }

    public sealed class GrantRage : AbilityEffect
    {
        readonly int amount;

        public GrantRage(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            this.amount = amount;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.GainRage(ability.Actor, amount);
    }

    public sealed partial class DungeonGame
    {
        bool experimentalMartial;
        readonly Dictionary<int, E1Stance> stances = new Dictionary<int, E1Stance>();

        public void ConfigureExperimentalMartial()
        {
            if (!ApplyRuleInput(game => game.EnableExperimentalMartial()))
                throw new InvalidOperationException("Configure raiva e posturas durante a preparação.");
        }

        bool EnableExperimentalMartial()
        {
            if (phase != "preparação") return false;
            experimentalMartial = true;
            return true;
        }

        public E1Stance StanceOf(int actor)
        {
            lock (commandLock) return MartialStance(actor);
        }

        E1Stance MartialStance(int actor) => stances.TryGetValue(actor, out var stance) ? stance : E1Stance.Battle;

        internal void SetMartialStance(int actor, E1Stance stance)
        {
            stances[actor] = stance;
            RecordActorEffect(actor, "postura", stance.ToString());
        }

        bool MartialWarrior(int id) => experimentalMartial &&
            numericActors.TryGetValue(id, out var sheet) && sheet.actorClass == E1Class.Warrior;

        internal void GainRage(int id, int amount)
        {
            if (phase != "combate" || Find(id)?.hp is not > 0 || !MartialWarrior(id) ||
                !loadouts.TryGetValue(id, out var loadout) || loadout.Resource.Kind != ResourceKind.Rage) return;
            var balance = loadout.Resource;
            int credit = Math.Min(amount, balance.Maximum - balance.Current);
            if (credit == 0) return;
            loadout.Resource = new CombatResource(balance.Kind, balance.Current + credit, balance.Maximum);
            RecordActorEffect(id, "raiva", loadout.Resource.Current.ToString());
        }

        bool MartialAllows(DungeonActor actor, DungeonActor target, AbilityDefinition ability)
        {
            if (ability.RequiredStance.HasValue && (!MartialWarrior(actor.id) || MartialStance(actor.id) != ability.RequiredStance.Value))
                return false;

            if (effectsByAbility.TryGetValue((actor.id, ability.Id), out var effects))
                foreach (var effect in effects)
                {
                    if ((effect is AdoptStance || effect is GrantRage) && actor != target) return false;
                    if (effect is AdoptStance stance && MartialStance(actor.id) == stance.Stance) return false;
                }
            return true;
        }

        void ResetMartial()
        {
            if (!experimentalMartial) return;
            stances.Clear();
            foreach (var (actor, loadout) in loadouts)
                if (MartialWarrior(actor) && loadout.Resource.Kind == ResourceKind.Rage)
                    loadout.Resource = new CombatResource(ResourceKind.Rage, 0, loadout.Resource.Maximum);
        }
    }
}
