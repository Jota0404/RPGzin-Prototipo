using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGzin.Core
{
    public enum E1Race { Human, Dwarf, Gnome, NightElf, Orc, Tauren, Troll, Undead }
    public enum E1Role { Tank, Healer, Damage }
    public enum E1Gear { WeaponAndShield, TwoHandedWeapon, CasterFocus }

    public readonly struct E1PlayableProfile
    {
        public readonly E1Race Race;
        public readonly E1Class Class;
        public readonly E1Role Role;
        public readonly E1Gear Gear;

        public E1PlayableProfile(E1Race race, E1Class actorClass, E1Role role, E1Gear gear)
        {
            Race = race;
            Class = actorClass;
            Role = role;
            Gear = gear;
        }

        public bool IsCompatible
        {
            get
            {
                if (!Enum.IsDefined(typeof(E1Race), Race)) return false;

                switch (Class)
                {
                    case E1Class.Paladin:
                        return (Race == E1Race.Human || Race == E1Race.Dwarf) &&
                            Role == E1Role.Tank && Gear == E1Gear.WeaponAndShield;
                    case E1Class.Shaman:
                        return (Race == E1Race.Orc || Race == E1Race.Tauren || Race == E1Race.Troll) &&
                            Role == E1Role.Healer && Gear == E1Gear.CasterFocus;
                    case E1Class.Mage:
                        return (Race == E1Race.Human || Race == E1Race.Gnome || Race == E1Race.Troll || Race == E1Race.Undead) &&
                            Role == E1Role.Damage && Gear == E1Gear.CasterFocus;
                    case E1Class.Warrior:
                        return (Role == E1Role.Tank && Gear == E1Gear.WeaponAndShield) ||
                            (Role == E1Role.Damage && Gear == E1Gear.TwoHandedWeapon);
                    default:
                        return false;
                }
            }
        }
    }

    public sealed partial class DungeonGame
    {
        readonly Dictionary<int, E1PlayableProfile> playableProfiles =
            new Dictionary<int, E1PlayableProfile>();

        public void ConfigurePlayableProfile(int actor, E1PlayableProfile profile, CombatResource resource,
            E1AbilityPackage package, params string[] abilities)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));
            var selected = package.SelectLoadout(abilities);
            if (!ApplyRuleInput(game => game.SetPlayableProfile(actor, profile, resource, selected)))
                throw new InvalidOperationException("Ficha experimental indisponível para este participante.");
        }

        bool SetPlayableProfile(int actor, E1PlayableProfile profile, CombatResource resource, E1AbilityPackage.Entry[] selected)
        {
            if (phase != "preparação" || Find(actor)?.monster != false || !profile.IsCompatible ||
                !numericActors.TryGetValue(actor, out var sheet) || sheet.actorClass != profile.Class ||
                !selected.All(entry => entry.Matches(profile)))
                return false;

            SetPackageAbilities(actor, resource, selected);
            playableProfiles[actor] = profile;
            return true;
        }

        public bool TryGetPlayableProfile(int actor, out E1PlayableProfile profile)
        {
            lock (commandLock) return playableProfiles.TryGetValue(actor, out profile);
        }
    }
}
