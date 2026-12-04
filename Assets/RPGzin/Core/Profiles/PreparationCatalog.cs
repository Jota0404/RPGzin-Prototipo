using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public enum PreparationIssue
    {
        RaceOrClassUnavailable, RoleUnavailable, ChooseEquipment, UnknownEquipment, UnownedEquipment,
        ChooseAbility, UnknownAbility, LockedAbility, IncompatibleSelection, InvalidBar, UnsupportedTalents
    }

    public sealed class PreparationCatalog
    {
        public const string PackageId = "brasas-da-vigia";
        public E1AbilityPackage Package { get; }

        public PreparationCatalog(E1AbilityPackage package)
        {
            Package = package ?? throw new ArgumentNullException(nameof(package));
            if (Package.Id != PackageId) throw new ArgumentException(nameof(package));
        }

        // These specialization IDs label the approved warrior roles. Eligibility stays in E1.
        public static string Specialization(E1Role role) => role switch
        {
            E1Role.Damage => "arms",
            E1Role.Tank => "protection",
            _ => null
        };

        public IReadOnlyList<string> Abilities(E1Race race, E1Role role) =>
            Package.PlayableAbilities(new E1PlayableProfile(race, E1Class.Warrior, role, default));

        public void InstallWarriorFixture(CharacterProfile character)
        {
            if (character.ClassId != nameof(E1Class.Warrior) || !Choice(character.RaceId, out E1Race race))
                throw new ArgumentException(nameof(character));
            foreach (E1Role role in new[] { E1Role.Damage, E1Role.Tank })
            {
                foreach (E1Gear gear in Enum.GetValues(typeof(E1Gear)))
                {
                    if (new E1PlayableProfile(race, E1Class.Warrior, role, gear).IsCompatible)
                        character.Inventory.TryAdd(gear.ToString(), 1);
                }
                foreach (string ability in Abilities(race, role))
                {
                    if (!character.Unlocks.Contains(ability)) character.Unlocks.Add(ability);
                }
            }
        }

        internal IReadOnlyList<(PreparationIssue, string)> Validate(CharacterProfile character, SavedLoadout loadout,
            out E1PlayableProfile sheet)
        {
            var issues = new List<(PreparationIssue, string)>();
            bool hasRace = Choice(character.RaceId, out E1Race race);
            bool hasClass = Choice(character.ClassId, out E1Class actorClass) && actorClass == E1Class.Warrior;
            if (!hasRace || !hasClass) issues.Add((PreparationIssue.RaceOrClassUnavailable, null));

            bool hasRole = Choice(loadout.RoleId, out E1Role role) &&
                Specialization(role) is string specialization && specialization == loadout.SpecializationId;
            if (!hasRole) issues.Add((PreparationIssue.RoleUnavailable, loadout.RoleId));

            E1Gear gear = default;
            bool hasGear = false;
            if (loadout.Equipment.Count != 1) issues.Add((PreparationIssue.ChooseEquipment, null));
            else
            {
                string id = loadout.Equipment[0];
                hasGear = Choice(id, out gear);
                if (!hasGear) issues.Add((PreparationIssue.UnknownEquipment, id));
                else if (!character.Inventory.ContainsKey(id)) issues.Add((PreparationIssue.UnownedEquipment, id));
            }

            if (loadout.Abilities.Count == 0) issues.Add((PreparationIssue.ChooseAbility, null));
            foreach (string id in loadout.Abilities)
            {
                if (!Package.Contains(id)) issues.Add((PreparationIssue.UnknownAbility, id));
                else if (!character.Unlocks.Contains(id)) issues.Add((PreparationIssue.LockedAbility, id));
            }

            sheet = new E1PlayableProfile(race, actorClass, role, gear);
            if (hasRace && hasClass && hasRole && hasGear &&
                (!sheet.IsCompatible || (loadout.Abilities.Count > 0 && loadout.Abilities.All(Package.Contains)
                    && !Package.IsPlayableSelection(sheet, loadout.Abilities))))
                issues.Add((PreparationIssue.IncompatibleSelection, null));

            var selected = new HashSet<string>(loadout.Abilities, StringComparer.Ordinal);
            if (selected.Count != loadout.Abilities.Count || loadout.Bar.Count != selected.Count ||
                loadout.Bar.Distinct(StringComparer.Ordinal).Count() != loadout.Bar.Count ||
                !selected.SetEquals(loadout.Bar))
                issues.Add((PreparationIssue.InvalidBar, null));
            if (loadout.Talents.Count != 0) issues.Add((PreparationIssue.UnsupportedTalents, null));
            return issues.AsReadOnly();
        }

        static bool Choice<T>(string id, out T value) where T : struct, Enum =>
            Enum.TryParse(id, out value) && value.ToString() == id && Enum.IsDefined(typeof(T), value);
    }
}
