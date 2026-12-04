using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;

namespace RPGzin.Core
{
    internal static class ProfileFormat
    {
        internal const int Version = 1;
        internal const int ProfileVersion = 2;

        internal static XElement Write(PlayerProfile profile) => new XElement("profile",
            new XAttribute("id", profile.Id), new XAttribute("revision", profile.Revision),
            new XAttribute("textScale", profile.TextScale), new XAttribute("activeCharacter", profile.ActiveCharacterId),
            profile.Characters.Select(WriteCharacter));

        static XElement WriteCharacter(CharacterProfile c) => new XElement("character",
            new XAttribute("id", c.Id), new XAttribute("name", c.Name), new XAttribute("portrait", c.PortraitId),
            new XAttribute("appearance", c.AppearanceId), new XAttribute("race", c.RaceId),
            new XAttribute("class", c.ClassId), new XAttribute("level", c.Level),
            new XAttribute("experience", c.Experience), new XAttribute("activeLoadout", c.ActiveLoadoutId), WriteIds("unlocks", c.Unlocks),
            new XElement("inventory", c.Inventory.OrderBy(item => item.Key, StringComparer.Ordinal).Select(item =>
                new XElement("item", new XAttribute("id", item.Key), new XAttribute("quantity", item.Value)))),
            WriteIds("receipts", c.RewardReceipts), new XElement("loadouts", c.Loadouts.Select(WriteLoadout)));

        static XElement WriteLoadout(SavedLoadout l) => new XElement("loadout", new XAttribute("id", l.Id),
            new XAttribute("role", l.RoleId), new XAttribute("specialization", l.SpecializationId),
            WriteIds("equipment", l.Equipment), WriteIds("abilities", l.Abilities),
            WriteIds("talents", l.Talents), WriteIds("bar", l.Bar));

        static XElement WriteIds(string name, IEnumerable<string> ids) =>
            new XElement(name, ids.Select(id => new XElement("id", new XAttribute("value", id))));

        internal static PlayerProfile Read(XElement node) => Read(node, legacy: false);

        internal static PlayerProfile ReadLegacy(XElement node) => Read(node, legacy: true);

        static PlayerProfile Read(XElement node, bool legacy)
        {
            if (legacy) Attributes(node, "profile", "id", "revision", "textScale");
            else Attributes(node, "profile", "id", "revision", "textScale", "activeCharacter");
            var profile = new PlayerProfile
            {
                Id = GuidValue(node, "id"), Revision = GuidValue(node, "revision"),
                TextScale = (int)node.Attribute("textScale")
            };
            if (profile.TextScale <= 0) throw Invalid();
            profile.Characters.AddRange(node.Elements().Select(character => ReadCharacter(character, legacy)));
            profile.ActiveCharacterId = legacy
                ? profile.Characters.LastOrDefault(character => character.Loadouts.Count > 0)?.Id
                    ?? profile.Characters.FirstOrDefault()?.Id ?? Guid.Empty
                : OptionalGuid(node, "activeCharacter");
            if (profile.ActiveCharacterId != Guid.Empty &&
                !profile.Characters.Any(character => character.Id == profile.ActiveCharacterId)) throw Invalid();
            Distinct(profile.Characters.Select(character => character.Id));
            Distinct(profile.Characters.SelectMany(character => character.RewardReceipts));
            return profile;
        }

        static CharacterProfile ReadCharacter(XElement node, bool legacy)
        {
            var attributes = new[] { "id", "name", "portrait", "appearance", "race", "class", "level", "experience" };
            Attributes(node, "character", legacy ? attributes : attributes.Append("activeLoadout").ToArray());
            var fields = Fields(node, "unlocks", "inventory", "receipts", "loadouts");
            var c = new CharacterProfile
            {
                Id = GuidValue(node, "id"), Name = Value(node, "name"), PortraitId = (string)node.Attribute("portrait"),
                AppearanceId = (string)node.Attribute("appearance"), RaceId = Value(node, "race"),
                ClassId = Value(node, "class"), Level = (int)node.Attribute("level"),
                Experience = (long)node.Attribute("experience")
            };
            if (c.Level < 1 || c.Experience < 0) throw Invalid();
            c.Unlocks.AddRange(ReadIds(fields[0], "unlocks"));
            Attributes(fields[1], "inventory");
            foreach (var item in fields[1].Elements())
            {
                AttributeLeaf(item, "item", "id", "quantity");
                int quantity = (int)item.Attribute("quantity");
                if (quantity <= 0 || !c.Inventory.TryAdd(Value(item, "id"), quantity)) throw Invalid();
            }
            c.RewardReceipts.AddRange(ReadIds(fields[2], "receipts"));
            Attributes(fields[3], "loadouts");
            c.Loadouts.AddRange(fields[3].Elements().Select(ReadLoadout));
            Distinct(c.Loadouts.Select(loadout => loadout.Id));
            c.ActiveLoadoutId = legacy ? c.Loadouts.LastOrDefault()?.Id ?? Guid.Empty : OptionalGuid(node, "activeLoadout");
            if (c.ActiveLoadoutId != Guid.Empty && !c.Loadouts.Any(loadout => loadout.Id == c.ActiveLoadoutId)) throw Invalid();
            return c;
        }

        static SavedLoadout ReadLoadout(XElement node)
        {
            Attributes(node, "loadout", "id", "role", "specialization");
            var fields = Fields(node, "equipment", "abilities", "talents", "bar");
            var loadout = new SavedLoadout { Id = GuidValue(node, "id"), RoleId = Value(node, "role"),
                SpecializationId = Value(node, "specialization") };
            loadout.Equipment.AddRange(ReadIds(fields[0], "equipment"));
            loadout.Abilities.AddRange(ReadIds(fields[1], "abilities"));
            loadout.Talents.AddRange(ReadIds(fields[2], "talents"));
            loadout.Bar.AddRange(ReadIds(fields[3], "bar"));
            return loadout;
        }

        static string[] ReadIds(XElement node, string name)
        {
            Attributes(node, name);
            var ids = node.Elements().Select(item =>
            {
                AttributeLeaf(item, "id", "value");
                return Value(item, "value");
            }).ToArray();
            Distinct(ids);
            return ids;
        }

        static XElement[] Fields(XElement node, params string[] fields)
        {
            var elements = node.Elements().ToArray();
            if (!elements.Select(field => field.Name).SequenceEqual(fields.Select(name => (XName)name))) throw Invalid();
            return elements;
        }

        internal static void Attributes(XElement node, string name, params string[] attributes)
        {
            if (node == null || node.Name != name ||
                !new HashSet<XName>(node.Attributes().Select(a => a.Name)).SetEquals(attributes.Select(a => (XName)a)) ||
                node.Nodes().OfType<XText>().Any(text => !string.IsNullOrWhiteSpace(text.Value)))
                throw Invalid();
        }

        internal static void AttributeLeaf(XElement node, string name, params string[] attributes)
        {
            Attributes(node, name, attributes);
            if (node.HasElements) throw Invalid();
        }

        internal static Guid GuidValue(XElement node, string name)
        {
            var id = OptionalGuid(node, name);
            if (id == Guid.Empty) throw Invalid();
            return id;
        }

        static Guid OptionalGuid(XElement node, string name)
        {
            if (!Guid.TryParseExact(Value(node, name), "D", out var id)) throw Invalid();
            return id;
        }

        internal static string Value(XElement node, string name)
        {
            string value = (string)node.Attribute(name);
            if (string.IsNullOrWhiteSpace(value)) throw Invalid();
            return value;
        }

        static void Distinct<T>(IEnumerable<T> values)
        {
            var seen = new HashSet<T>();
            if (values.Any(value => !seen.Add(value))) throw Invalid();
        }

        internal static XElement Parse(Stream stream)
        {
            using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
            return XDocument.Load(reader).Root;
        }

        internal static string Hash(byte[] bytes)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }

        internal static ProfileStorageException Invalid() => new ProfileStorageException(ProfileStorageError.Corrupt);
    }
}
