using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace RPGzin.Core
{
    public sealed class EncounterReward
    {
        public Guid AdventureId { get; }
        public int EncounterNumber { get; }
        public Guid ProfileId { get; }
        public Guid CharacterId { get; }
        public string DefinitionId { get; }
        public int Experience { get; }
        public string ItemId { get; }
        public int Quantity { get; }

        public EncounterReward(Guid adventureId, int encounterNumber, Guid profileId, Guid characterId,
            string definitionId, int experience, string itemId = "", int quantity = 0)
        {
            if (adventureId == Guid.Empty || encounterNumber <= 0 || profileId == Guid.Empty ||
                characterId == Guid.Empty || string.IsNullOrWhiteSpace(definitionId) || experience < 0 || quantity < 0 ||
                (quantity == 0 ? itemId != "" : string.IsNullOrWhiteSpace(itemId)) || (experience == 0 && quantity == 0))
                throw new ArgumentException(nameof(EncounterReward));
            AdventureId = adventureId;
            EncounterNumber = encounterNumber;
            ProfileId = profileId;
            CharacterId = characterId;
            DefinitionId = definitionId;
            Experience = experience;
            ItemId = itemId;
            Quantity = quantity;
        }

        internal string Id => ProfileFormat.Hash(Encoding.UTF8.GetBytes(
            $"{AdventureId:D}/{EncounterNumber.ToString(CultureInfo.InvariantCulture)}/{ProfileId:D}/{DefinitionId}"));

        internal XElement Write() => new XElement("intent", new XAttribute("instance", AdventureId),
            new XAttribute("encounter", EncounterNumber), new XAttribute("profile", ProfileId),
            new XAttribute("character", CharacterId), new XAttribute("definition", DefinitionId),
            new XAttribute("experience", Experience), new XAttribute("item", ItemId), new XAttribute("quantity", Quantity));

        internal static EncounterReward Read(XElement node)
        {
            ProfileFormat.AttributeLeaf(node, "intent", "instance", "encounter", "profile",
                "character", "definition", "experience", "item", "quantity");
            try
            {
                return new EncounterReward(ProfileFormat.GuidValue(node, "instance"), (int)node.Attribute("encounter"),
                    ProfileFormat.GuidValue(node, "profile"), ProfileFormat.GuidValue(node, "character"),
                    ProfileFormat.Value(node, "definition"), (int)node.Attribute("experience"),
                    (string)node.Attribute("item"), (int)node.Attribute("quantity"));
            }
            catch (ArgumentException) { throw ProfileFormat.Invalid(); }
        }
    }

    public sealed partial class LocalProfileStore
    {
        string RewardDirectory => Path.Combine(directory, "rewards");

        // Intent files are retained so restoring an earlier profile can replay any missing receipts.
        public bool GrantReward(EncounterReward award)
        {
            if (award == null) throw new ArgumentNullException(nameof(award));
            using var lease = Acquire();
            var profile = LoadOrCreate();
            if (profile.Id != award.ProfileId) throw new InvalidDataException("reward.profile");
            Directory.CreateDirectory(RewardDirectory);
            string path = Path.Combine(RewardDirectory, award.Id + ".xml");
            var existing = ReadReward(path);
            if (existing != null)
            {
                if (!XNode.DeepEquals(existing.Write(), award.Write()))
                    throw new InvalidDataException("reward.conflict");
                return ApplyReward(profile, existing, commit: true);
            }

            // Validate the entire grant before putting it into the recovery journal.
            ApplyReward(profile, award, commit: false);
            Write(path, null, "rewardFile", award.Write());
            Commit(profile);
            return true;
        }

        PlayerProfile RecoverRewards(PlayerProfile profile, bool commit = true)
        {
            if (!Directory.Exists(RewardDirectory)) return profile;
            bool changed = false;
            foreach (var path in Directory.GetFiles(RewardDirectory, "*.xml").OrderBy(path => path, StringComparer.Ordinal))
            {
                var award = ReadReward(path) ?? throw ProfileFormat.Invalid();
                if (award.ProfileId == profile.Id) changed |= ApplyReward(profile, award, commit: false);
            }
            if (changed && commit) Commit(profile);
            return profile;
        }

        static EncounterReward ReadReward(string path)
        {
            var award = Read(path, "rewardFile", EncounterReward.Read);
            if (award != null && Path.GetFileNameWithoutExtension(path) != award.Id) throw ProfileFormat.Invalid();
            return award;
        }

        bool ApplyReward(PlayerProfile profile, EncounterReward award, bool commit)
        {
            var character = profile.Characters.SingleOrDefault(item => item.Id == award.CharacterId)
                ?? throw new InvalidDataException("reward.character");
            if (character.RewardReceipts.Contains(award.Id)) return false;

            long experience = checked(character.Experience + award.Experience);
            if (award.Quantity > 0)
            {
                character.Inventory.TryGetValue(award.ItemId, out int current);
                character.Inventory[award.ItemId] = checked(current + award.Quantity);
            }
            character.Experience = experience;
            character.RewardReceipts.Add(award.Id);
            if (commit) Commit(profile);
            return true;
        }
    }
}
