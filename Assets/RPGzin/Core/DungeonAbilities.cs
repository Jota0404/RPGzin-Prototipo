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
        public readonly E1Stance? RequiredStance;
        public readonly bool Prepared, TargetsAllies, ReplacesBasic;

        public AbilityDefinition(string id, ResourceKind resource, int cost, int range,
            AbilityAction action, bool prepared, bool targetsAllies, bool replacesBasic = false, E1Stance? requiredStance = null)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException(nameof(id));
            if (!Enum.IsDefined(typeof(ResourceKind), resource)) throw new ArgumentOutOfRangeException(nameof(resource));
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (range < 0) throw new ArgumentOutOfRangeException(nameof(range));
            if (!Enum.IsDefined(typeof(AbilityAction), action) || (prepared && action != AbilityAction.Main))
                throw new ArgumentException(nameof(action));
            if (requiredStance.HasValue && !Enum.IsDefined(typeof(E1Stance), requiredStance.Value))
                throw new ArgumentException(nameof(requiredStance));
            RequiredStance = requiredStance;
            Id = id;
            Resource = resource;
            Cost = cost;
            Range = range;
            Action = action;
            Prepared = prepared;
            TargetsAllies = targetsAllies;
            ReplacesBasic = replacesBasic;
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
        readonly Dictionary<int, (string ability, int target)> automaticAbilities =
            new Dictionary<int, (string ability, int target)>();
        readonly List<AbilityEvent> abilityEvents = new List<AbilityEvent>();

        // Authoritative rules API only. Events may identify hidden participants.
        public IReadOnlyList<AbilityEvent> AbilityEvents => abilityEvents.AsReadOnly();

        public void ConfigureAbilities(int actor, CombatResource resource, params AbilityDefinition[] abilities)
        {
            var copy = (AbilityDefinition[])abilities.Clone();
            if (!ApplyRuleInput(game => !game.playableProfiles.ContainsKey(actor) && game.SetAbilities(actor, resource, copy)))
                throw new InvalidOperationException("Configuração de habilidades fora da preparação.");
        }

        // The deterministic fixture selects one intent during setup. The executor still validates
        // its target and costs at execution time. Recording setup also restores the intent on replay.
        internal void ConfigureAutomaticAbility(int actor, string ability, int target)
        {
            if (!ApplyRuleInput(game => game.SetAutomaticAbility(actor, ability, target)))
                throw new InvalidOperationException("Configure a escolha automática na preparação, com uma habilidade equipada.");
        }

        bool SetAutomaticAbility(int actor, string ability, int target)
        {
            var unit = Find(actor);
            if (phase != "preparação" || unit?.monster != true || !HasNumericSheet(unit) ||
                ability == null || !loadouts.TryGetValue(actor, out var loadout) ||
                !loadout.Abilities.ContainsKey(ability) || Find(target) == null)
                return false;
            automaticAbilities[actor] = (ability, target);
            return true;
        }

        bool SetAbilities(int actor, CombatResource resource, AbilityDefinition[] abilities)
        {
            if (phase != "preparação" || Find(actor) == null)
                throw new InvalidOperationException("Configure um participante existente durante a preparação.");
            if (numericActors.TryGetValue(actor, out var sheet) &&
                (sheet.stats.UsesMana != (resource.Kind == ResourceKind.Mana) ||
                    (sheet.stats.UsesMana && resource.Maximum != sheet.stats.MaxMana)))
                throw new ArgumentException("Recurso incompatível com a ficha numérica.", nameof(resource));
            var definitions = abilities.ToDictionary(a => a.Id, StringComparer.Ordinal);
            if (definitions.Values.Any(a => a.Resource != resource.Kind))
                throw new ArgumentException("Habilidade incompatível com o recurso do participante.", nameof(abilities));
            loadouts[actor] = new AbilityLoadout { Resource = resource, Abilities = definitions };
            return true;
        }

        public bool TryGetResource(int actor, out CombatResource resource)
        {
            bool found = loadouts.TryGetValue(actor, out var loadout);
            resource = found ? loadout.Resource : default;
            return found;
        }

        public bool TryGetInstalledAbility(int actor, string id, out AbilityDefinition ability)
        {
            lock (commandLock)
            {
                ability = null;
                return loadouts.TryGetValue(actor, out var loadout) && loadout.Abilities.TryGetValue(id, out ability);
            }
        }

        public string[] InstalledAbilityIds(int actor)
        {
            lock (commandLock)
                return loadouts.TryGetValue(actor, out var loadout)
                    ? loadout.Abilities.Keys.OrderBy(id => id, StringComparer.Ordinal).ToArray()
                    : Array.Empty<string>();
        }

        public bool TargetWithinAbilityReach(int actor, int target, AbilityDefinition ability)
        {
            lock (commandLock)
            {
                var source = Find(actor);
                var destination = Find(target);
                return source != null && destination != null && WithinAbilityReach(source, destination, ability);
            }
        }

        bool WithinAbilityReach(DungeonActor actor, DungeonActor target, AbilityDefinition ability) =>
            Distance(actor.x, actor.y, target.x, target.y) <= ability.Range && CanSee(actor, target);

        bool AbilityTargetValid(DungeonActor actor, DungeonActor target, AbilityDefinition ability, int encounter)
        {
            return target != null && target.hp > 0 && (!target.monster || target.encounter == encounter)
                && (actor.monster == target.monster) == ability.TargetsAllies
                && (ability.TargetsAllies || ThreatAllows(actor, target))
                && WithinAbilityReach(actor, target, ability);
        }

        bool CanUseBasic(DungeonActor actor) => BasicAvailable &&
            (!loadouts.TryGetValue(actor.id, out var loadout) || loadout.Pending == null);

        void ConsumeBasic(DungeonActor actor)
        {
            BasicAvailable = false;
            actor.attacks = 0;
            actor.attackCommitted = true;
        }

        bool StartAbility(ulong sender, bool master, DungeonActor actor, DungeonCommand command, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(command.commandId) || command.commandId.Length > 128 ||
                string.IsNullOrWhiteSpace(command.choice) || command.target <= 0 || command.actor <= 0)
                return Reject(out error, "Comando de habilidade incompleto.");
            bool opening = phase == "exploração";
            if (!CanAct(sender, master, actor, !opening)) return Reject(out error);
            if (!loadouts.TryGetValue(actor.id, out var loadout) ||
                !loadout.Abilities.TryGetValue(command.choice, out var ability))
                return Reject(out error, "Habilidade indisponível.");
            if (ability.Prepared && loadout.Pending != null) return Reject(out error);
            int encounter = opening ? NextEncounterNumber() : encounters;
            if (opening && (ability.TargetsAllies || encounter > 3 || (actor.monster && actor.encounter != encounter)))
                return Reject(out error);
            if (CooldownRemaining(actor.id, ability.Id) > 0) return Reject(out error);
            if (!AbilityTargetValid(actor, Find(command.target), ability, encounter) ||
                !AbilityProfileValid(actor, Find(command.target), ability)) return Reject(out error, "Alvo inválido.");
            if (actor.id != command.target && effectsByAbility.TryGetValue((actor.id, ability.Id), out var effects) &&
                effects.OfType<PlaceTotem>().Any()) return Reject(out error, "Coloque o totem na sua posição.");
            if (!MartialAllows(actor, Find(command.target), ability)) return Reject(out error, "Postura ou alvo incompatível.");
            bool main = ability.Action == AbilityAction.Main;
            if (!opening && (main ? !actor.action : !actor.bonus)) return Reject(out error);
            if (ability.ReplacesBasic && !opening && actor.attackCommitted) return Reject(out error);
            if (ability.ReplacesBasic && loadout.Pending != null) return Reject(out error);
            var balance = loadout.Resource;
            if (opening && balance.Kind == ResourceKind.Rage && MartialWarrior(actor.id))
                balance = new CombatResource(balance.Kind, 0, balance.Maximum);
            if (balance.Current < ability.Cost) return Reject(out error, "Saldo insuficiente.");

            // All fallible checks precede initiative rolls and the exceptional activation.
            if (opening) BeginEncounter(actor);
            if (ability.ReplacesBasic) ConsumeBasic(actor);
            loadout.Resource = new CombatResource(balance.Kind, balance.Current - ability.Cost, balance.Maximum);
            if (main) actor.action = false;
            else actor.bonus = false;
            var start = new AbilityEvent(sender, command.commandId, command.sequence, actor.id, command.target, revision + 1,
                ability, AbilityStage.Started, loadout.Resource);
            abilityEvents.Add(start);
            StartCooldown(start);
            if (ability.Prepared) loadout.Pending = start;
            else FinishAbility(loadout, start, AbilityStage.Completed);
            return true;
        }

        void FinishAbility(AbilityLoadout loadout, AbilityEvent start, AbilityStage stage)
        {
            if (loadout.Pending == start) loadout.Pending = null;
            abilityEvents.Add(new AbilityEvent(start.Sender, start.CommandId, start.Sequence, start.Actor, start.Target,
                revision + 1, start.Ability, stage, loadout.Resource));
            if (start.Ability.Prepared) RecordActorEffect(start.Actor, "preparação", start.CommandId + " " + stage);
            if (stage == AbilityStage.Completed) ApplyAbilityEffects(start);
        }

        void ResolvePreparation(DungeonActor actor, bool complete = false)
        {
            if (!loadouts.TryGetValue(actor.id, out var loadout) || loadout.Pending == null) return;
            var start = loadout.Pending;
            var target = Find(start.Target);
            bool valid = complete && actor.hp > 0 && AbilityTargetValid(actor, target, start.Ability, encounters) &&
                MartialAllows(actor, target, start.Ability) && AbilityProfileValid(actor, target, start.Ability);
            FinishAbility(loadout, start, valid ? AbilityStage.Completed : AbilityStage.Cancelled);
        }
    }
}
