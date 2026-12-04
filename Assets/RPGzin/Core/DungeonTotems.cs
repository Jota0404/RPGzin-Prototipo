using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public sealed class PlaceTotem : AbilityEffect
    {
        public readonly TotemElement Element;
        public readonly int Health, Range, Pulses;
        public readonly E1CombatComponent Component;

        public PlaceTotem(TotemElement element, int health, int range, int pulses, E1CombatComponent component)
        {
            if (!Enum.IsDefined(typeof(TotemElement), element) || health < 1 || health > 20 || range < 1 || pulses < 1)
                throw new ArgumentOutOfRangeException();
            if (component?.Delivery != E1Delivery.Pulse ||
                (component.Kind != E1ImpactKind.Healing && component.Kind != E1ImpactKind.Physical && component.Kind != E1ImpactKind.Magic))
                throw new ArgumentException("Declare o componente de dano ou cura de cada pulso.", nameof(component));
            Element = element;
            Health = health;
            Range = range;
            Pulses = pulses;
            Component = component;
        }

        internal override void Apply(DungeonGame game, AbilityEvent ability) => game.InstallTotem(ability.Actor, this);
    }

    public readonly struct E1TotemState
    {
        public readonly int Id, Owner, X, Y, Health, PulsesRemaining;
        public readonly TotemElement Element;

        internal E1TotemState(int id, int owner, int x, int y, int health, int remaining, TotemElement element)
        {
            Id = id;
            Owner = owner;
            X = x;
            Y = y;
            Health = health;
            PulsesRemaining = remaining;
            Element = element;
        }
    }

    public sealed partial class DungeonGame
    {
        sealed class FieldTotem
        {
            public int Id, Owner, X, Y, Health, Remaining;
            public long Order;
            public PlaceTotem Definition;
        }

        readonly Dictionary<(int owner, TotemElement element), FieldTotem> fieldTotems =
            new Dictionary<(int owner, TotemElement element), FieldTotem>();

        // Authority state. Totems need visibility filtering before inclusion in a player snapshot.
        public IReadOnlyList<E1TotemState> FieldTotems
        {
            get
            {
                lock (commandLock) return fieldTotems.Values.OrderBy(t => t.Id).Select(t =>
                    new E1TotemState(t.Id, t.Owner, t.X, t.Y, t.Health, t.Remaining, t.Definition.Element)).ToArray();
            }
        }

        internal void InstallTotem(int owner, PlaceTotem definition)
        {
            var actor = Find(owner);
            fieldTotems[(owner, definition.Element)] = new FieldTotem
            {
                Id = nextId++, Owner = owner, X = actor.x, Y = actor.y, Definition = definition,
                Order = ++effectId, Health = definition.Health, Remaining = definition.Pulses
            };
        }

        void ResolveTotemPulse(FieldTotem totem)
        {
            var key = (totem.Owner, totem.Definition.Element);
            if (!fieldTotems.TryGetValue(key, out var current) || current != totem) return;
            var source = Find(totem.Owner);
            if (source.hp <= 0) return;
            bool healing = totem.Definition.Component.Kind == E1ImpactKind.Healing;
            var targets = actors.Where(a => a.hp > 0 && (!a.monster || a.encounter == encounters) &&
                (a.monster == source.monster) == healing && HasNumericSheet(a) &&
                Distance(totem.X, totem.Y, a.x, a.y) <= totem.Definition.Range &&
                map.HasLineOfSight(totem.X, totem.Y, a.x, a.y)).OrderBy(a => a.id).ToArray();

            foreach (var target in targets)
            {
                RecordActorEffect(target.id, "totem", totem.Id.ToString());
                ResolveNumeric(PrepareNumeric(source, target, totem.Definition.Component));
            }
            if (--totem.Remaining == 0) fieldTotems.Remove(key);
        }

        bool AttackTotem(DungeonActor actor, int id)
        {
            var totem = fieldTotems.Values.FirstOrDefault(t => t.Id == id);
            if (totem == null || Find(totem.Owner).monster == actor.monster || ThreatFocus(actor) != null || !CanUseBasic(actor) ||
                Distance(actor.x, actor.y, totem.X, totem.Y) > BasicRange(actor) || !CanSeeCell(actor, totem.X, totem.Y) ||
                !numericEquipment.TryGetValue(actor.id, out var equipment) || equipment.Basic == null)
                return false;

            var source = NumericFighter(actor);
            var target = new E1Combatant(totem.Id, source.Profile, E1Class.Npc, new E1AttributeInput(0, 0, 0, 0, 0),
                totem.Health, new E1Defense(canDefend: false));
            var impact = E1CombatResolver.Prepare(equipment.Basic, source, target, null, equipment.HitBonus, equipment.HitPenalty);
            ConsumeBasic(actor);
            var result = E1CombatResolver.Resolve(impact, dice);
            numericResults.Add(result);
            totem.Health = result.HealthAfter;
            if (totem.Health == 0) fieldTotems.Remove((totem.Owner, totem.Definition.Element));
            RecordActorEffect(actor.id, "ataque a totem", totem.Id.ToString());
            return true;
        }

        void DropFieldTotems(int owner)
        {
            foreach (var key in fieldTotems.Keys.Where(key => key.owner == owner).ToArray())
                fieldTotems.Remove(key);
        }
    }
}
