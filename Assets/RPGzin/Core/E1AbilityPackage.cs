using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace RPGzin.Core
{
    public sealed class E1AbilityPackage
    {
        internal readonly struct Entry
        {
            public readonly AbilityDefinition Ability;
            public readonly AbilityEffect[] Effects;
            public readonly int Cooldown;
            readonly E1Class? requiredClass;
            readonly E1Role? requiredRole;

            public Entry(AbilityDefinition ability, AbilityEffect[] effects, int cooldown, E1Class? requiredClass, E1Role? requiredRole)
            {
                Ability = ability;
                Effects = effects;
                Cooldown = cooldown;
                this.requiredClass = requiredClass;
                this.requiredRole = requiredRole;
            }

            public bool Matches(E1PlayableProfile profile) => requiredClass == profile.Class && requiredRole == profile.Role;

            public Entry Snapshot() => new Entry(Ability, (AbilityEffect[])Effects.Clone(), Cooldown, requiredClass, requiredRole);
        }

        readonly Dictionary<string, Entry> entries;

        public string Id { get; }
        public string Provenance { get; }
        public E1ThreatRules ThreatRules { get; }

        E1AbilityPackage(string id, string provenance, Dictionary<string, Entry> entries, E1ThreatRules threatRules)
        {
            Id = id;
            Provenance = provenance;
            this.entries = entries;
            ThreatRules = threatRules;
        }

        public static E1AbilityPackage Read(Stream source)
        {
            using var reader = XmlReader.Create(source, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 65536
            });
            var root = XDocument.Load(reader).Root;
            RequireShape(root, "abilities", true, "schema", "id", "provenance");
            if (Required(root, "schema") != "1") throw Invalid(root, "versão incompatível");
            var definitions = new Dictionary<string, Entry>(StringComparer.Ordinal);
            E1ThreatRules threatRules = null;
            foreach (var node in root.Elements())
            {
                if (node.Name == "threat")
                {
                    RequireShape(node, "threat", false, "profile", "damagePerHealth", "healingPerPoint");
                    if (threatRules != null) throw Invalid(node, "perfil de ameaça repetido");
                    threatRules = new E1ThreatRules(Required(node, "profile"), Number(node, "damagePerHealth"),
                        Number(node, "healingPerPoint"));
                    continue;
                }
                RequireShape(node, "ability", true, "id", "resource", "cost", "range", "action", "allies",
                    "prepared", "replacesBasic", "cooldown", "class", "role", "stance");
                E1Stance? stance = node.Attribute("stance") != null ? Choice<E1Stance>(node, "stance") : null;
                var ability = new AbilityDefinition(Required(node, "id"), Choice<ResourceKind>(node, "resource"),
                    Number(node, "cost"), Number(node, "range"), Choice<AbilityAction>(node, "action"),
                    Flag(node, "prepared"), Flag(node, "allies"), Flag(node, "replacesBasic"), stance);
                E1Class? actorClass = node.Attribute("class") != null ? Choice<E1Class>(node, "class") : null;
                E1Role? role = node.Attribute("role") != null ? Choice<E1Role>(node, "role") : null;
                if (actorClass.HasValue != role.HasValue) throw Invalid(node, "declare classe e papel juntos");
                var effects = node.Elements().Select(ReadEffect).ToArray();
                var entry = new Entry(ability, effects, Number(node, "cooldown", 0), actorClass, role);
                if (effects.Length == 0 || !definitions.TryAdd(ability.Id, entry))
                    throw Invalid(node, "habilidade repetida ou sem efeitos");
            }
            if (definitions.Count == 0) throw Invalid(root, "pacote vazio");
            return new E1AbilityPackage(Required(root, "id"), Required(root, "provenance"), definitions, threatRules);
        }

        public bool Contains(string id) => id != null && entries.ContainsKey(id);

        public IReadOnlyList<string> PlayableAbilities(E1PlayableProfile profile) => entries.Values
            .Where(entry => entry.Matches(profile)).Select(entry => entry.Ability.Id)
            .OrderBy(id => id, StringComparer.Ordinal).ToArray();

        internal static bool IsPlayableSelection(E1PlayableProfile profile, IEnumerable<Entry> selected) =>
            profile.IsCompatible && selected.All(entry => entry.Matches(profile));

        public bool IsPlayableSelection(E1PlayableProfile profile, IReadOnlyList<string> abilities) =>
            abilities.Count > 0 && abilities.All(Contains) &&
            IsPlayableSelection(profile, abilities.Select(id => entries[id]));

        Entry Select(string id)
        {
            if (id == null || !entries.TryGetValue(id, out var entry))
                throw new ArgumentException("Habilidade ausente do pacote.", nameof(id));
            return entry.Snapshot();
        }

        internal Entry[] SelectLoadout(string[] abilities)
        {
            if (abilities == null) throw new ArgumentNullException(nameof(abilities));
            if (abilities.Length == 0) throw new ArgumentException("Selecione pelo menos uma habilidade.", nameof(abilities));
            return abilities.Select(Select).ToArray();
        }

        static AbilityEffect ReadEffect(XElement node)
        {
            switch (node.Name.LocalName)
            {
                case "impact":
                    RequireShape(node, "impact", false, "kind", "power", "critical", "school", "resistance");
                    return new NumericImpact(new E1CombatComponent(Choice<E1ImpactKind>(node, "kind"),
                        Flag(node, "critical"), new E1Magnitude(new E1Amount(Number(node, "power", 0))),
                        school: Choice<E1School>(node, "school", E1School.None),
                        resistance: Choice<E1ResistanceMode>(node, "resistance", E1ResistanceMode.None)));
                case "control":
                    RequireShape(node, "control", false, "turns", "preventsAction", "interruptsPreparation",
                        "preventsDefense", "roots", "movementCost");
                    return new TurnControl(Number(node, "turns"), Flag(node, "preventsAction"),
                        Flag(node, "interruptsPreparation"), Flag(node, "preventsDefense"), Flag(node, "roots"),
                        new E1Amount(Number(node, "movementCost", 1)));
                case "totem":
                    RequireShape(node, "totem", false, "element", "health", "range", "pulses",
                        "kind", "power", "school", "resistance");
                    return new PlaceTotem(Choice<TotemElement>(node, "element"), Number(node, "health"), Number(node, "range"),
                        Number(node, "pulses"), new E1CombatComponent(Choice<E1ImpactKind>(node, "kind"), false,
                            new E1Magnitude(new E1Amount(Number(node, "power"))), E1Delivery.Pulse,
                            Choice<E1School>(node, "school", E1School.None),
                            Choice<E1ResistanceMode>(node, "resistance", E1ResistanceMode.None)));
                case "absorption":
                    RequireShape(node, "absorption", false, "points");
                    return new GrantAbsorption(Number(node, "points"));
                case "rage":
                    RequireShape(node, "rage", false, "amount");
                    return new GrantRage(Number(node, "amount"));
                case "stance":
                    RequireShape(node, "stance", false, "value");
                    return new AdoptStance(Choice<E1Stance>(node, "value"));
                case "taunt":
                    RequireShape(node, "taunt", false, "turns");
                    return new TurnTaunt(Number(node, "turns"));
                default: throw Invalid(node, "efeito desconhecido");
            }
        }

        static void RequireShape(XElement node, string name, bool children, params string[] attributes)
        {
            if (node.Name != name || (!children && node.HasElements) ||
                node.Nodes().OfType<XText>().Any(t => !string.IsNullOrWhiteSpace(t.Value)) ||
                node.Attributes().Any(a => a.Name.Namespace != XNamespace.None || !attributes.Contains(a.Name.LocalName)))
                throw Invalid(node, "estrutura ou atributo desconhecido");
        }

        static string Required(XElement node, string key)
        {
            var value = (string)node.Attribute(key);
            if (string.IsNullOrWhiteSpace(value)) throw Invalid(node, $"atributo obrigatório {key}");
            return value;
        }

        static int Number(XElement node, string key, int? fallback = null)
        {
            if (fallback.HasValue && node.Attribute(key) == null) return fallback.Value;
            try { return (int)node.Attribute(key); }
            catch (Exception e) when (e is FormatException || e is OverflowException || e is ArgumentNullException)
            { throw Invalid(node, $"inteiro inválido em {key}"); }
        }

        static bool Flag(XElement node, string key)
        {
            try { return (bool?)node.Attribute(key) ?? false; }
            catch (FormatException) { throw Invalid(node, $"booleano inválido em {key}"); }
        }

        static T Choice<T>(XElement node, string key, T? fallback = null) where T : struct, Enum
        {
            if (fallback.HasValue && node.Attribute(key) == null) return fallback.Value;
            var raw = Required(node, key);
            if (!Enum.TryParse<T>(raw, out var value) || value.ToString() != raw || !Enum.IsDefined(typeof(T), value))
                throw Invalid(node, $"valor inválido em {key}");
            return value;
        }

        static FormatException Invalid(XElement node, string problem) =>
            new FormatException($"{node.Name}: {problem}.");
    }

    public sealed partial class DungeonGame
    {
        public void InstallAbilityPackage(int actor, CombatResource resource, E1AbilityPackage package, params string[] abilities)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));
            var selected = package.SelectLoadout(abilities);
            if (!ApplyRuleInput(game => !game.playableProfiles.ContainsKey(actor) && game.SetPackageAbilities(actor, resource, selected)))
                throw new InvalidOperationException("Instale o pacote em uma ficha existente durante a preparação.");
        }

        bool SetPackageAbilities(int actor, CombatResource resource, E1AbilityPackage.Entry[] selected)
        {
            if (phase != "preparação" || Find(actor) == null) return false;
            foreach (var entry in selected)
            {
                if (entry.Cooldown < 0) throw new ArgumentException("Recarga negativa.");
                ValidateAbilityEffects(actor, entry.Ability, entry.Effects);
            }

            SetAbilities(actor, resource, selected.Select(entry => entry.Ability).ToArray());
            foreach (var key in effectsByAbility.Keys.Where(key => key.Item1 == actor).ToArray()) effectsByAbility.Remove(key);
            foreach (var key in cooldownLengths.Keys.Where(key => key.actor == actor).ToArray()) cooldownLengths.Remove(key);
            automaticAbilities.Remove(actor);
            foreach (var entry in selected)
            {
                effectsByAbility[(actor, entry.Ability.Id)] = entry.Effects;
                cooldownLengths[(actor, entry.Ability.Id)] = entry.Cooldown;
            }
            return true;
        }
    }
}
