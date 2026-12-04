using System;
using System.Collections.Generic;

namespace RPGzin.Core
{
    public sealed class PlayerProfile
    {
        public Guid Id { get; internal set; }
        public Guid Revision { get; internal set; }
        public Guid ActiveCharacterId { get; set; }
        public int TextScale { get; set; } = 100;
        public List<CharacterProfile> Characters { get; } = new List<CharacterProfile>();
    }

    public sealed class CharacterProfile
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PortraitId { get; set; } = "";
        public string AppearanceId { get; set; } = "";
        public string RaceId { get; set; }
        public string ClassId { get; set; }
        public int Level { get; set; } = 1;
        public long Experience { get; set; }
        public List<string> Unlocks { get; } = new List<string>();
        public Dictionary<string, int> Inventory { get; } = new Dictionary<string, int>(StringComparer.Ordinal);
        public Guid ActiveLoadoutId { get; internal set; }
        public List<SavedLoadout> Loadouts { get; } = new List<SavedLoadout>();
        internal List<string> RewardReceipts { get; } = new List<string>();
    }

    public sealed class SavedLoadout
    {
        public Guid Id { get; set; }
        public string RoleId { get; set; }
        public string SpecializationId { get; set; }
        public List<string> Equipment { get; } = new List<string>();
        public List<string> Abilities { get; } = new List<string>();
        public List<string> Talents { get; } = new List<string>();
        public List<string> Bar { get; } = new List<string>();
    }
}
