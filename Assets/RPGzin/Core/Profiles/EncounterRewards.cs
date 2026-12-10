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

    // The host keeps delivery state only. Character data and the applied receipt stay on the client.
    internal sealed class HostedReward
    {
        internal readonly EncounterReward Award;
        internal readonly string Key;
        internal readonly bool Settled;

        internal HostedReward(EncounterReward award, string key, bool settled = false)
        {
            Award = award;
            Key = key;
            Settled = settled;
        }

        internal XElement Write() => new XElement("delivery", new XAttribute("key", Key),
            new XAttribute("settled", Settled), Award.Write());

        internal static HostedReward Read(XElement node)
        {
            if (node.Name != "delivery" || node.Attributes().Count() != 2 ||
                node.Elements().Count() != 1 || !RewardProof.IsHex((string)node.Attribute("key")) ||
                !bool.TryParse((string)node.Attribute("settled"), out bool settled))
                throw ProfileFormat.Invalid();
            return new HostedReward(EncounterReward.Read(node.Elements().Single()),
                (string)node.Attribute("key"), settled);
        }
    }

    internal static class RewardProof
    {
        internal static bool IsHex(string value) => value?.Length == 64 &&
            value.All(c => c >= '0' && c <= '9' || c >= 'A' && c <= 'F');

        internal static string Key(string ticket) => Hash("reward-key/" + ticket);
        internal static string Locator(string key) => Hash("reward-locator/" + key);
        internal static string Sign(string key, string challenge)
        {
            using var mac = new System.Security.Cryptography.HMACSHA256(Encoding.UTF8.GetBytes(key));
            return Hex(mac.ComputeHash(Encoding.UTF8.GetBytes("reward-claim/" + challenge)));
        }

        internal static bool Matches(string expected, string supplied) =>
            IsHex(supplied) && System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(supplied));

        static string Hash(string value)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return Hex(sha.ComputeHash(Encoding.UTF8.GetBytes(value)));
        }

        static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "");
    }

    public sealed partial class LocalProfileStore
    {
        string HostRewards => Path.Combine(directory, "host-rewards");
        string RewardKeys => Path.Combine(directory, "reward-keys");

        internal Guid OpenRewardHost()
        {
            using var lease = Acquire();
            Directory.CreateDirectory(HostRewards);
            string path = Path.Combine(HostRewards, "identity.xml");
            var saved = Read(path, "rewardHost", node =>
            {
                ProfileFormat.AttributeLeaf(node, "host", "id");
                ProfileFormat.GuidValue(node, "id");
                return node;
            });
            if (saved != null) return ProfileFormat.GuidValue(saved, "id");
            var host = Guid.NewGuid();
            Write(path, null, "rewardHost", new XElement("host", new XAttribute("id", host)));
            return host;
        }

        internal void SaveRewardKey(Guid host, Guid profile, Guid character, string key)
        {
            using var lease = Acquire();
            var local = LoadOrCreate();
            if (local.Id != profile || !local.Characters.Any(c => c.Id == character) ||
                host == Guid.Empty || !RewardProof.IsHex(key))
                throw new InvalidDataException("reward.owner");
            string folder = RewardKeyFolder(host, profile, character);
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, RewardProof.Locator(key) + ".xml");
            if (!Exists(path))
                Write(path, null, "rewardKey", new XElement("key", new XAttribute("value", key)));
        }

        internal string[] ReadRewardKeys(Guid host, Guid profile, Guid character)
        {
            using var lease = Acquire();
            string folder = RewardKeyFolder(host, profile, character);
            if (!Directory.Exists(folder)) return Array.Empty<string>();
            return Directory.GetFiles(folder, "*.xml").OrderBy(path => path, StringComparer.Ordinal).Select(path =>
            {
                var node = Read(path, "rewardKey", value =>
                {
                    ProfileFormat.AttributeLeaf(value, "key", "value");
                    return value;
                });
                string key = (string)node?.Attribute("value");
                if (!RewardProof.IsHex(key) || Path.GetFileNameWithoutExtension(path) != RewardProof.Locator(key))
                    throw ProfileFormat.Invalid();
                return key;
            }).ToArray();
        }

        // Completed entries keep the original identity, including when the host loses its ACK response.
        internal HostedReward HoldReward(EncounterReward award, string key)
        {
            using var lease = Acquire();
            string path = HostedRewardPath(RewardProof.Locator(key));
            var previous = Read(path, "hostedReward", HostedReward.Read);
            if (previous != null)
            {
                if (previous.Key != key || !XNode.DeepEquals(previous.Award.Write(), award.Write()))
                    throw new InvalidDataException("reward.conflict");
                return previous;
            }
            var pending = new HostedReward(award, key);
            Write(path, null, "hostedReward", pending.Write());
            return pending;
        }

        internal HostedReward ClaimReward(string locator, string challenge, string proof)
        {
            using var lease = Acquire();
            var saved = Read(HostedRewardPath(locator), "hostedReward", HostedReward.Read);
            return saved != null && RewardProof.Matches(RewardProof.Sign(saved.Key, challenge), proof)
                ? saved : null;
        }

        internal HostedReward SettleReward(HostedReward offered)
        {
            using var lease = Acquire();
            string path = HostedRewardPath(RewardProof.Locator(offered.Key));
            var saved = Read(path, "hostedReward", HostedReward.Read);
            if (saved == null || saved.Key != offered.Key || saved.Award.Id != offered.Award.Id)
                throw new InvalidDataException("reward.conflict");
            if (saved.Settled) return saved;
            var completed = new HostedReward(saved.Award, saved.Key, settled: true);
            Write(path, null, "hostedReward", completed.Write());
            return completed;
        }

        string HostedRewardPath(string locator)
        {
            if (!RewardProof.IsHex(locator)) throw new ArgumentException(nameof(locator));
            return Path.Combine(HostRewards, locator + ".xml");
        }

        string RewardKeyFolder(Guid host, Guid profile, Guid character) =>
            Path.Combine(RewardKeys, host.ToString("N"), profile.ToString("N"), character.ToString("N"));
    }
}
