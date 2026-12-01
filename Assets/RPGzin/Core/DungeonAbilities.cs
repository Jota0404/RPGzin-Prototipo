using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public enum ResourceKind { Mana, Rage }
    public enum AbilityAction { Main, Bonus }
    public enum AbilityStage { Started, Completed, Cancelled }

    public readonly struct CombatResource
    {
        public ResourceKind Kind { get; }
        public int Current { get; }
        public int Maximum { get; }

        public CombatResource(ResourceKind kind, int current, int maximum)
        {
            if (!Enum.IsDefined(typeof(ResourceKind), kind)) throw new ArgumentOutOfRangeException(nameof(kind));
            if (maximum < 0) throw new ArgumentOutOfRangeException(nameof(maximum));
            if (current < 0 || current > maximum) throw new ArgumentOutOfRangeException(nameof(current));
            Kind = kind;
            Current = current;
            Maximum = maximum;
        }
    }

    // Trusted encounter content. Costs and targeting never come from the command.
    public sealed class AbilityDefinition
    {
        public readonly string Id;
        public readonly ResourceKind Resource;
        public readonly int Cost, Range;
        public readonly AbilityAction Action;
        public readonly bool Prepared, TargetsAllies;

        public AbilityDefinition(string id, ResourceKind resource, int cost, int range,
            AbilityAction action, bool prepared, bool targetsAllies)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException(nameof(id));
            if (!Enum.IsDefined(typeof(ResourceKind), resource)) throw new ArgumentOutOfRangeException(nameof(resource));
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (range < 0) throw new ArgumentOutOfRangeException(nameof(range));
            if (!Enum.IsDefined(typeof(AbilityAction), action) || (prepared && action != AbilityAction.Main))
                throw new ArgumentException(nameof(action));
            Id = id;
            Resource = resource;
            Cost = cost;
            Range = range;
            Action = action;
            Prepared = prepared;
            TargetsAllies = targetsAllies;
        }
    }

    public sealed class AbilityEvent
    {
        public readonly ulong Sender;
        public readonly string CommandId;
        public readonly int Sequence, Actor, Target, Revision;
        public readonly AbilityDefinition Ability;
        public readonly AbilityStage Stage;
        public readonly CombatResource Balance;

        internal AbilityEvent(ulong sender, string commandId, int sequence, int actor, int target, int revision,
            AbilityDefinition ability, AbilityStage stage, CombatResource balance)
        {
            Sender = sender;
            CommandId = commandId;
            Sequence = sequence;
            Actor = actor;
            Target = target;
            Revision = revision;
            Ability = ability;
            Stage = stage;
            Balance = balance;
        }
    }

    public sealed partial class DungeonGame
    {
        sealed class AbilityLoadout
        {
            public CombatResource Resource;
            public Dictionary<string, AbilityDefinition> Abilities;
            public AbilityEvent Pending;
        }

        readonly Dictionary<int, AbilityLoadout> loadouts = new Dictionary<int, AbilityLoadout>();
        readonly HashSet<(ulong sender, string commandId)> startedCommands = new HashSet<(ulong, string)>();
        readonly List<AbilityEvent> abilityEvents = new List<AbilityEvent>();

        // Authoritative rules API only. Events may identify hidden participants.
        public IReadOnlyList<AbilityEvent> AbilityEvents => abilityEvents.AsReadOnly();

        public void ConfigureAbilities(int actor, CombatResource resource, params AbilityDefinition[] abilities)
        {
            if (phase != "preparação" || Find(actor) == null)
                throw new InvalidOperationException("Configure um participante existente durante a preparação.");
            var definitions = abilities.ToDictionary(a => a.Id, StringComparer.Ordinal);
            if (definitions.Values.Any(a => a.Resource != resource.Kind))
                throw new ArgumentException("Habilidade incompatível com o recurso do participante.", nameof(abilities));
            loadouts[actor] = new AbilityLoadout { Resource = resource, Abilities = definitions };
        }

        public bool TryGetResource(int actor, out CombatResource resource)
        {
            bool found = loadouts.TryGetValue(actor, out var loadout);
            resource = found ? loadout.Resource : default;
            return found;
        }

        bool AbilityTargetValid(DungeonActor actor, DungeonActor target, AbilityDefinition ability)
        {
            return target != null && target.hp > 0 && (!target.monster || target.encounter == encounters)
                && (actor.monster == target.monster) == ability.TargetsAllies
                && Distance(actor.x, actor.y, target.x, target.y) <= ability.Range && CanSee(actor, target);
        }

        bool StartAbility(ulong sender, bool master, DungeonActor actor, DungeonCommand command, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(command.commandId) || command.commandId.Length > 128 ||
                string.IsNullOrWhiteSpace(command.choice) || command.target <= 0 || command.actor <= 0)
                return Reject(out error, "Comando de habilidade incompleto.");
            if (startedCommands.Contains((sender, command.commandId))) return Reject(out error, "Pedido repetido.");
            if (!CanAct(sender, master, actor, true)) return Reject(out error);
            if (!loadouts.TryGetValue(actor.id, out var loadout) ||
                !loadout.Abilities.TryGetValue(command.choice, out var ability))
                return Reject(out error, "Habilidade indisponível.");
            if (ability.Prepared && loadout.Pending != null) return Reject(out error);
            if (!AbilityTargetValid(actor, Find(command.target), ability)) return Reject(out error, "Alvo inválido.");
            bool main = ability.Action == AbilityAction.Main;
            if (main ? !actor.action || actor.attackCommitted : !actor.bonus) return Reject(out error);
            var balance = loadout.Resource;
            if (balance.Current < ability.Cost) return Reject(out error, "Saldo insuficiente.");

            loadout.Resource = new CombatResource(balance.Kind, balance.Current - ability.Cost, balance.Maximum);
            if (main) { actor.action = false; actor.attacks = 0; }
            else actor.bonus = false;
            var start = new AbilityEvent(sender, command.commandId, command.sequence, actor.id, command.target, revision + 1,
                ability, AbilityStage.Started, loadout.Resource);
            startedCommands.Add((sender, command.commandId));
            abilityEvents.Add(start);
            if (ability.Prepared) loadout.Pending = start;
            else FinishAbility(loadout, start, AbilityStage.Completed);
            return true;
        }

        void FinishAbility(AbilityLoadout loadout, AbilityEvent start, AbilityStage stage)
        {
            loadout.Pending = null;
            abilityEvents.Add(new AbilityEvent(start.Sender, start.CommandId, start.Sequence, start.Actor, start.Target,
                revision + 1, start.Ability, stage, loadout.Resource));
        }

        void ResolvePreparation(DungeonActor actor, bool complete = false)
        {
            if (!loadouts.TryGetValue(actor.id, out var loadout) || loadout.Pending == null) return;
            var start = loadout.Pending;
            bool valid = complete && actor.hp > 0 && AbilityTargetValid(actor, Find(start.Target), start.Ability);
            FinishAbility(loadout, start, valid ? AbilityStage.Completed : AbilityStage.Cancelled);
        }
    }
}
