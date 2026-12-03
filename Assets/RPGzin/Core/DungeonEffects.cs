using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    // Content is installed by the authority before exploration. Clients send only ability and target IDs.
    public abstract class AbilityEffect
    {
        internal abstract void Apply(DungeonGame game, AbilityEvent ability);
    }

    public enum PulseClock { Source, Target }
    public enum TotemElement { Earth, Fire, Water, Air }

    public sealed class PeriodicDamage : AbilityEffect
    {
        internal readonly PulseClock Clock;
        internal readonly int Amount, Pulses, SourceDamage;
        internal readonly bool RequiresSource;
        internal readonly TotemElement? Totem;
        internal readonly E1CombatComponent Component, Application;

        public PeriodicDamage(PulseClock clock, E1CombatComponent application, E1CombatComponent component,
            int pulses, bool requiresSource, TotemElement? totem = null)
            : this(clock, 1, pulses, requiresSource, totem: totem)
        {
            if (application == null || application.Kind != E1ImpactKind.Application ||
                component == null || component.Delivery != E1Delivery.Pulse || component.Kind == E1ImpactKind.Healing)
                throw new ArgumentException("Declare a aplicação hostil e o componente do pulso.");
            Application = application;
            Component = component;
        }

        public PeriodicDamage(PulseClock clock, int amount, int pulses, bool requiresSource,
            int sourceDamage = 0, TotemElement? totem = null)
        {
            if (!Enum.IsDefined(typeof(PulseClock), clock) || amount <= 0 || pulses < 1 || sourceDamage < 0)
                throw new ArgumentOutOfRangeException();
            if (totem.HasValue && (!Enum.IsDefined(typeof(TotemElement), totem.Value) ||
                clock != PulseClock.Source || !requiresSource))
                throw new ArgumentException("Um pulso de totem depende do totem e usa o relógio do invocador.");
            Clock = clock;
            Amount = amount;
            Pulses = pulses;
            RequiresSource = requiresSource;
            SourceDamage = sourceDamage;
            Totem = totem;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.AddPeriodic(ability, this);
    }

    public sealed class DestroyTotem : AbilityEffect
    {
        readonly TotemElement element;
        public DestroyTotem(TotemElement element)
        {
            if (!Enum.IsDefined(typeof(TotemElement), element)) throw new ArgumentOutOfRangeException(nameof(element));
            this.element = element;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.RemoveTotem(ability.Target, element);
    }

    public sealed class TurnControl : AbilityEffect
    {
        internal readonly int Duration;
        internal readonly bool PreventsAction, InterruptsPreparation, PreventsDefense, Roots;
        internal readonly int MovementCost;
        public TurnControl(int duration, bool preventsAction, bool interruptsPreparation,
            bool preventsDefense = false, bool roots = false, E1Amount? movementCostMultiplier = null)
        {
            if (duration < 1) throw new ArgumentOutOfRangeException(nameof(duration));
            Duration = duration;
            PreventsAction = preventsAction;
            InterruptsPreparation = interruptsPreparation;
            PreventsDefense = preventsDefense;
            Roots = roots;
            var multiplier = movementCostMultiplier ?? new E1Amount(1);
            if (multiplier.Numerator == 0) throw new ArgumentOutOfRangeException(nameof(movementCostMultiplier));
            MovementCost = checked((int)(multiplier.Numerator / multiplier.Denominator +
                (multiplier.Numerator % multiplier.Denominator == 0 ? 0 : 1)));
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.AddControl(ability, this);
    }

    public sealed class ForcedStep : AbilityEffect
    {
        // The data specifies one adjacent displacement; blocked cells do not count as movement.
        readonly int dx, dy;
        public ForcedStep(int dx, int dy)
        {
            if (dx < -1 || dx > 1 || dy < -1 || dy > 1 || (dx == 0 && dy == 0))
                throw new ArgumentOutOfRangeException();
            this.dx = dx;
            this.dy = dy;
        }
        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.Displace(ability.Target, dx, dy);
    }

    public sealed partial class DungeonGame
    {
        sealed class Pulse
        {
            public int Source, Target, Remaining;
            public long Id;
            public PeriodicDamage Definition;
            public int Owner => Definition.Clock == PulseClock.Source ? Source : Target;
        }

        sealed class Control
        {
            public int Target, Remaining;
            public long AppliedDuring;
            public TurnControl Definition;
        }

        readonly List<Pulse> pulses = new List<Pulse>();
        readonly List<Control> controls = new List<Control>();
        readonly Dictionary<(int, string), AbilityEffect[]> effectsByAbility = new Dictionary<(int, string), AbilityEffect[]>();
        readonly Dictionary<int, (int vigor, int regen)> clockStats = new Dictionary<int, (int, int)>();
        readonly Dictionary<(int actor, string ability), int> cooldownLengths = new Dictionary<(int, string), int>();
        readonly Dictionary<(int actor, string ability), int> cooldowns = new Dictionary<(int, string), int>();
        long effectId;

        public void ConfigureTurnStats(int actor, int vigorBonus, int manaPerRegularTurn)
        {
            ApplyRuleInput(game =>
            {
                game.SetTurnStats(actor, vigorBonus, manaPerRegularTurn);
                return true;
            });
        }

        void SetTurnStats(int actor, int vigorBonus, int manaPerRegularTurn)
        {
            if (phase != "preparação" || Find(actor) == null || numericActors.ContainsKey(actor))
                throw new InvalidOperationException();
            if (manaPerRegularTurn < 0) throw new ArgumentOutOfRangeException(nameof(manaPerRegularTurn));
            clockStats[actor] = (vigorBonus, manaPerRegularTurn);
        }

        AbilityDefinition ConfiguredAbility(int actor, string id)
        {
            if (phase != "preparação" || !loadouts.TryGetValue(actor, out var loadout) ||
                !loadout.Abilities.TryGetValue(id, out var ability)) throw new InvalidOperationException();
            return ability;
        }

        public void ConfigureAbilityEffects(int actor, string abilityId, params AbilityEffect[] effects)
        {
            if (effects == null) throw new ArgumentNullException(nameof(effects));
            var definitions = effects.ToArray();
            ApplyRuleInput(game =>
            {
                game.SetAbilityEffects(actor, abilityId, definitions);
                return true;
            });
        }

        void SetAbilityEffects(int actor, string abilityId, AbilityEffect[] effects)
        {
            var ability = ConfiguredAbility(actor, abilityId);
            ValidateAbilityEffects(actor, ability, effects);
            effectsByAbility[(actor, abilityId)] = effects;
        }

        void ValidateAbilityEffects(int actor, AbilityDefinition ability, AbilityEffect[] effects)
        {
            if (effects.Any(effect => effect == null)) throw new ArgumentException(nameof(effects));
            if (effects.OfType<TurnTaunt>().Any() && (!experimentalThreat || Find(actor).monster || ability.TargetsAllies))
                throw new ArgumentException("Provocação exige o perfil de ameaça, um personagem e um alvo hostil.");
            if (effects.OfType<GrantAbsorption>().Any() && (!ability.TargetsAllies || !HasNumericSheet(Find(actor))))
                throw new ArgumentException("Absorção exige ficha numérica e alvo aliado.");
            if (effects.Any(effect => effect is GrantRage || effect is AdoptStance) &&
                (!MartialWarrior(actor) || !ability.TargetsAllies || ability.Prepared || ability.Resource != ResourceKind.Rage))
                throw new ArgumentException("Técnica marcial exige guerreiro, alvo próprio e raiva.");
            if (effects.OfType<AdoptStance>().Any() && ability.Action != AbilityAction.Bonus)
                throw new ArgumentException("Trocar postura exige ação bônus.");
            var totems = effects.OfType<PlaceTotem>().ToArray();
            if (totems.Length > 1 || (totems.Length == 1 && (!ability.TargetsAllies || ability.Action != AbilityAction.Bonus ||
                ability.Resource != ResourceKind.Mana || ability.Cost == 0 ||
                !numericActors.TryGetValue(actor, out var shaman) || shaman.actorClass != E1Class.Shaman)))
                throw new ArgumentException("Colocar um totem exige xamã, alvo próprio, bônus e mana.");
            if (totems.Length == 1) E1CombatResolver.ValidateDefinition(totems[0].Component, NumericFighter(Find(actor)));

            var impacts = effects.OfType<NumericImpact>().ToArray();
            var numericPulses = effects.OfType<PeriodicDamage>().Count(pulse => pulse.Component != null);
            if (impacts.Length + numericPulses > 1)
                throw new ArgumentException("A fixture declara uma resolução numérica por alvo.");
            foreach (var impact in impacts)
            {
                if (!HasNumericSheet(Find(actor)) || (impact.Component.Kind == E1ImpactKind.Healing) != ability.TargetsAllies)
                    throw new ArgumentException("Componente numérico incompatível com a habilidade.");
                E1CombatResolver.ValidateDefinition(impact.Component, NumericFighter(Find(actor)));
            }
            foreach (var pulse in effects.OfType<PeriodicDamage>())
            {
                if (pulse.Component != null)
                {
                    if (!HasNumericSheet(Find(actor))) throw new ArgumentException("Pulso requer ficha numérica.");
                    E1CombatResolver.ValidateDefinition(pulse.Component, NumericFighter(Find(actor)));
                }
                if (ability.TargetsAllies) throw new ArgumentException("Dano exige um alvo hostil.");
                if (pulse.Totem.HasValue && (ability.Action != AbilityAction.Bonus ||
                    ability.Resource != ResourceKind.Mana || ability.Cost <= 0))
                    throw new ArgumentException("Colocar um totem exige bônus e mana.");
            }
        }

        public void ConfigureAbilityClock(int actor, string abilityId, int turns)
        {
            ApplyRuleInput(game =>
            {
                game.ConfiguredAbility(actor, abilityId);
                if (turns < 0) throw new ArgumentOutOfRangeException(nameof(turns));
                game.cooldownLengths[(actor, abilityId)] = turns;
                return true;
            });
        }

        public int CooldownRemaining(int actor, string abilityId)
            => cooldowns.TryGetValue((actor, abilityId), out var turns) ? turns : 0;

        void StartCooldown(AbilityEvent start)
        {
            var key = (start.Actor, start.Ability.Id);
            if (cooldownLengths.TryGetValue(key, out var turns) && turns > 0) cooldowns[key] = turns;
        }

        void ApplyAbilityEffects(AbilityEvent completed)
        {
            if (!effectsByAbility.TryGetValue((completed.Actor, completed.Ability.Id), out var effects)) return;
            int before = numericResults.Count;
            var primary = effects.FirstOrDefault(effect => effect is NumericImpact ||
                effect is PeriodicDamage pulse && pulse.Component != null);
            primary?.Apply(this, completed);
            if (numericResults.Count > before && !numericResults[before].Applied) return;
            foreach (var effect in effects)
                if (effect != primary && (primary == null || Find(completed.Target).hp > 0)) effect.Apply(this, completed);
        }

        internal void AddPeriodic(AbilityEvent ability, PeriodicDamage definition)
        {
            if (definition.Application != null &&
                !ResolveNumeric(PrepareNumeric(Find(ability.Actor), Find(ability.Target), definition.Application)).Applied) return;
            if (definition.Totem.HasValue) RemoveTotem(ability.Actor, definition.Totem.Value);
            pulses.Add(new Pulse { Source = ability.Actor, Target = ability.Target, Definition = definition,
                Id = ++effectId, Remaining = definition.Pulses });
        }

        internal void RemoveTotem(int owner, TotemElement element)
            => pulses.RemoveAll(p => p.Source == owner && p.Definition.Totem == element);

        internal void AddControl(AbilityEvent ability, TurnControl definition)
        {
            controls.Add(new Control { Target = ability.Target, Definition = definition, Remaining = definition.Duration,
                AppliedDuring = turnId == ability.Target ? Activation : -1 });
            if (definition.InterruptsPreparation) ResolvePreparation(Find(ability.Target));
        }

        internal void Displace(int id, int dx, int dy)
        {
            var actor = Find(id);
            int x = actor.x + dx, y = actor.y + dy;
            if (!FreeDestination(actor, x, y) ||
                !GridMovement.CanStep(actor.x, actor.y, x, y, (nx, ny) => Traversable(actor, nx, ny))) return;
            MoveActor(actor, x, y);
        }

        bool IsPrevented(int id) => controls.Any(c => c.Target == id && c.Definition.PreventsAction);

        void RecordActorEffect(int actor, string kind, string detail)
            => transitions.Add(new TurnTransition(Activation, encounters, round, actor, kind, detail));

        void CloseDurations(int id)
        {
            foreach (var control in controls)
                if (control.Target == id && control.AppliedDuring != Activation)
                {
                    control.Remaining--;
                    RecordActorEffect(id, "duração", control.Remaining.ToString());
                }
            controls.RemoveAll(c => c.Remaining == 0);
        }

        void ForgetDeadEffectTarget(int actor)
        {
            pulses.RemoveAll(p => p.Target == actor ||
                (p.Source == actor && p.Definition.RequiresSource && !p.Definition.Totem.HasValue));
            controls.RemoveAll(c => c.Target == actor);
            DropFieldTotems(actor);
            revenge.Remove(actor);
        }

        void TestPreparationDamage(DungeonActor actor, int amount)
        {
            if (!loadouts.TryGetValue(actor.id, out var loadout) || loadout.Pending == null) return;
            var stats = TurnStats(actor.id);
            int dc = Math.Min(30, Math.Max(10, amount / 2));
            var roll = CombatMath.D20(dice, stats.vigor);
            RecordActorEffect(actor.id, "vigor", roll + ", CD " + dc);
            LogVisible(actor.name + " Vigor: " + roll + ", CD " + dc + ".", actor);
            if (roll.total < dc) ResolvePreparation(actor);
        }

        void RegularEffects(DungeonActor actor)
        {
            // Freeze membership, then revalidate dependencies after each indivisible effect.
            var intervals = pulses.Where(p => p.Owner == actor.id)
                .Select(p => (Order: p.Id, Pulse: p, Totem: (FieldTotem)null));
            var field = fieldTotems.Values.Where(t => t.Owner == actor.id)
                .Select(t => (t.Order, Pulse: (Pulse)null, Totem: t));
            foreach (var due in intervals.Concat(field).OrderBy(effect => effect.Order).ToArray())
            {
                if (due.Totem != null)
                {
                    ResolveTotemPulse(due.Totem);
                    if (EndIfFinished()) return;
                    continue;
                }
                var pulse = due.Pulse;
                if (!pulses.Contains(pulse)) continue;
                var source = Find(pulse.Source);
                var target = Find(pulse.Target);
                var data = pulse.Definition;
                // For a totem, presence of the totem instance itself is the dependency.
                if (target.hp <= 0 || (data.RequiresSource && !data.Totem.HasValue && source.hp <= 0))
                {
                    pulses.Remove(pulse);
                    continue;
                }
                RecordActorEffect(target.id, "pulso", pulse.Id.ToString());
                LogVisible("Pulso " + pulse.Id + " em " + target.name + ".", target);
                if (data.Component == null) Damage(target, data.Amount);
                else ResolveNumeric(PrepareNumeric(source, target, data.Component));
                if (data.SourceDamage > 0 && source.hp > 0) Damage(source, data.SourceDamage);
                if (--pulse.Remaining == 0) pulses.Remove(pulse);
                if (EndIfFinished()) return;
            }
            if (actor.hp <= 0) return;
            ResolvePreparation(actor, complete: true);
            if (EndIfFinished() || actor.hp <= 0) return;
            var stats = TurnStats(actor.id);
            if (loadouts.TryGetValue(actor.id, out var loadout) && loadout.Resource.Kind == ResourceKind.Mana)
            {
                var balance = loadout.Resource;
                int gain = Math.Min(balance.Maximum - balance.Current, stats.regen);
                loadout.Resource = new CombatResource(balance.Kind, balance.Current + gain, balance.Maximum);
                RecordActorEffect(actor.id, "mana", loadout.Resource.Current.ToString());
            }
            foreach (var key in cooldowns.Keys.Where(k => k.actor == actor.id).OrderBy(k => k.ability, StringComparer.Ordinal).ToArray())
            {
                int remaining = --cooldowns[key];
                RecordActorEffect(actor.id, "recarga", key.ability + " " + remaining);
                if (remaining == 0) cooldowns.Remove(key);
            }
        }

        void ClearEncounterEffects()
        {
            pulses.Clear();
            fieldTotems.Clear();
            controls.Clear();
            revenge.Clear();
            DiscardTemporaryAbsorptions();
        }
    }
}
