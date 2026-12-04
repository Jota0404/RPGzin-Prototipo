using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace RPGzin.Core
{
    public sealed class LocalAdventureCheckpoint
    {
        public Guid AdventureId { get; }
        public Guid ProfileId { get; }
        public Guid CharacterId { get; }
        public string CharacterName { get; }
        public byte[] Authority { get; }
        public int CommandSequence { get; }
        public long DiceState { get; }
        public string[] Bar { get; }
        public Guid Revision { get; internal set; }

        public LocalAdventureCheckpoint(Guid adventureId, Guid profileId, Guid characterId, string characterName,
            string[] bar, byte[] authority, int commandSequence, long diceState)
        {
            if (adventureId == Guid.Empty || profileId == Guid.Empty || characterId == Guid.Empty ||
                string.IsNullOrWhiteSpace(characterName) || bar == null || bar.Length == 0 ||
                bar.Any(string.IsNullOrWhiteSpace) || bar.Distinct(StringComparer.Ordinal).Count() != bar.Length ||
                authority == null || authority.Length == 0 || commandSequence < 0 || diceState <= 0 || diceState >= int.MaxValue)
                throw new ArgumentException(nameof(LocalAdventureCheckpoint));
            AdventureId = adventureId;
            ProfileId = profileId;
            CharacterId = characterId;
            CharacterName = characterName;
            CommandSequence = commandSequence;
            DiceState = diceState;
            Bar = (string[])bar.Clone();
            Authority = (byte[])authority.Clone();
        }

        internal XElement Write() => new XElement("checkpoint", new XAttribute("id", AdventureId),
            new XAttribute("profile", ProfileId), new XAttribute("character", CharacterId),
            new XAttribute("name", CharacterName), new XAttribute("revision", Revision),
            new XAttribute("authority", Convert.ToBase64String(Authority)), new XAttribute("command", CommandSequence),
            new XAttribute("dice", DiceState),
            Bar.Select(id => new XElement("ability", new XAttribute("id", id))));

        internal static LocalAdventureCheckpoint Read(XElement node)
        {
            ProfileFormat.Attributes(node, "checkpoint", "id", "profile", "character", "name",
                "revision", "authority", "command", "dice");
            var bar = node.Elements().Select(ability =>
            {
                ProfileFormat.AttributeLeaf(ability, "ability", "id");
                return ProfileFormat.Value(ability, "id");
            }).ToArray();

            try
            {
                return new LocalAdventureCheckpoint(ProfileFormat.GuidValue(node, "id"),
                    ProfileFormat.GuidValue(node, "profile"), ProfileFormat.GuidValue(node, "character"),
                    ProfileFormat.Value(node, "name"), bar, Convert.FromBase64String(ProfileFormat.Value(node, "authority")),
                    (int)node.Attribute("command"), (long)node.Attribute("dice"))
                {
                    Revision = ProfileFormat.GuidValue(node, "revision")
                };
            }
            catch (ArgumentException) { throw ProfileFormat.Invalid(); }
        }
    }

    public sealed partial class LocalProfileStore
    {
        string AdventurePath => Path.Combine(directory, "adventure.xml");

        public LocalAdventureCheckpoint ReadAdventure()
        {
            using var lease = Acquire();
            return ReadAdventureFile();
        }

        public LocalAdventureCheckpoint SaveAdventure(LocalAdventureCheckpoint checkpoint, Guid expectedAdventureRevision,
            Guid expectedProfileRevision = default)
        {
            using var lease = Acquire();
            var profile = LoadOrCreate();
            var previous = ReadAdventureFile();
            if ((previous?.Revision ?? Guid.Empty) != expectedAdventureRevision ||
                (expectedProfileRevision != Guid.Empty && expectedProfileRevision != profile.Revision))
                throw new ProfileStorageException(ProfileStorageError.StaleRevision);
            if (profile.Id != checkpoint.ProfileId || !profile.Characters.Any(hero => hero.Id == checkpoint.CharacterId))
                throw new InvalidDataException("adventure.character");
            if (previous != null && expectedProfileRevision == Guid.Empty &&
                (previous.AdventureId != checkpoint.AdventureId || previous.CharacterId != checkpoint.CharacterId))
                throw new InvalidDataException("adventure.instance");

            checkpoint.Revision = Guid.NewGuid();
            Write(AdventurePath, AdventurePath + ".bak", "adventureFile", checkpoint.Write());
            return checkpoint;
        }

        public LocalAdventureCheckpoint RestoreAdventureBackup()
        {
            using var lease = Acquire();
            LocalAdventureCheckpoint current;
            try { current = ReadAdventureFile(); }
            catch (ProfileStorageException) { current = null; }
            if (current != null) throw new ProfileStorageException(ProfileStorageError.HealthyFile);

            var backup = Read(AdventurePath + ".bak", "adventureFile", LocalAdventureCheckpoint.Read)
                ?? throw new ProfileStorageException(ProfileStorageError.NoBackup);
            backup.Revision = Guid.NewGuid();
            Write(AdventurePath, AdventurePath + ".rejected-" + Guid.NewGuid().ToString("N"),
                "adventureFile", backup.Write());
            return backup;
        }

        LocalAdventureCheckpoint ReadAdventureFile()
        {
            var checkpoint = Read(AdventurePath, "adventureFile", LocalAdventureCheckpoint.Read);
            if (checkpoint == null && Exists(AdventurePath + ".bak"))
                throw new ProfileStorageException(ProfileStorageError.RecoveryRequired);
            return checkpoint;
        }
    }
}
