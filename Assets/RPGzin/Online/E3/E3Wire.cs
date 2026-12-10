using System;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RPGzin.Core;

namespace RPGzin.Online
{
    internal static class E3Wire
    {
        internal const int RequestBytes = 8192;
        internal const string Invalid = "Pedido com formato inválido.";
        internal const int Version = 4;

        internal static string Write(E3Request request)
        {
            var json = new JObject
            {
                ["version"] = Version, ["sequence"] = request.sequence,
                ["revision"] = request.revision, ["action"] = request.action
            };
            switch (request.action)
            {
                case "reward-claim": json["locator"] = request.locator; json["proof"] = request.proof; break;
                case "reward-ack": json["receipt"] = request.receipt; break;
                case "sheet": json["sheet"] = JToken.FromObject(request.sheet); break;
                case "move": json["actor"] = request.actor; json["x"] = request.x; json["y"] = request.y; break;
                case "ability": json["ability"] = request.ability; goto case "attack";
                case "attack": json["target"] = request.target; goto case "turn";
                case "share": case "view": case "choose": case "accept": case "nominate":
                case "turn": json["actor"] = request.actor; break;
            }
            return json.ToString(Formatting.None);
        }

        internal static bool TryRead(string text, out E3Request request)
        {
            request = null;
            if (string.IsNullOrEmpty(text) || Encoding.UTF8.GetByteCount(text) > RequestBytes || !ValidSyntax(text)) return false;
            try
            {
                using var reader = new JsonTextReader(new StringReader(text))
                    { MaxDepth = 6, DateParseHandling = DateParseHandling.None };
                var json = JObject.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                if (reader.Read() || !Integer(json["version"], Version, Version) ||
                    !Integer(json["sequence"], 1, int.MaxValue) || !Integer(json["revision"], 0, int.MaxValue) ||
                    !String(json["action"], 16)) return false;

                string action = (string)json["action"];
                string[] fields = action switch
                {
                    "reward-claim" => new[] { "locator", "proof" },
                    "reward-ack" => new[] { "receipt" },
                    "sheet" => new[] { "sheet" },
                    "move" => new[] { "actor", "x", "y" },
                    "attack" => new[] { "actor", "target" },
                    "ability" => new[] { "actor", "target", "ability" },
                    "share" or "view" or "choose" or "accept" or "nominate" or "turn" => new[] { "actor" },
                    "begin" or "combat" or "recover" or "play" or "retry" => Array.Empty<string>(),
                    _ => null
                };
                if (fields == null || !Shape(json, fields, 4)) return false;
                foreach (string field in fields)
                {
                    JToken value = json[field];
                    bool valid = field switch
                    {
                        "locator" or "proof" => value?.Type == JTokenType.String && RewardProof.IsHex((string)value),
                        "receipt" => String(value, 64) && ((string)value).Length == 64 &&
                            RewardProof.IsHex(((string)value).ToUpperInvariant()),
                        "sheet" => Sheet(value),
                        "x" => Integer(value, 0, DungeonGame.Width - 1),
                        "y" => Integer(value, 0, DungeonGame.Height - 1),
                        "ability" => String(value, 128),
                        _ => Integer(value, 1, int.MaxValue)
                    };
                    if (!valid) return false;
                }

                request = json.ToObject<E3Request>();
                return true;
            }
            catch (Exception error) when (error is JsonException || error is OverflowException || error is InvalidCastException)
            {
                return false;
            }
        }

        static bool ValidSyntax(string text)
        {
            bool quoted = false, escaped = false, number = false, leadingZero = false;
            char last = '\0';
            foreach (char character in text)
            {
                if (quoted)
                {
                    if (!escaped && character == '"') quoted = false;
                    escaped = !escaped && character == '\\';
                    continue;
                }
                if (character == '"') quoted = true;
                else if (character is >= '0' and <= '9')
                {
                    if (number && leadingZero) return false;
                    if (!number) leadingZero = character == '0';
                    number = true;
                    last = character;
                    continue;
                }
                else if (character is not ('{' or '}' or '[' or ']' or ':' or ',' or '-' or ' ' or '\t' or '\n' or '\r'))
                    return false;
                number = false;
                if ((character is '}' or ']') && last == ',') return false;
                if (!char.IsWhiteSpace(character)) last = character;
            }
            return !quoted;
        }

        static bool Sheet(JToken token)
        {
            if (!(token is JObject sheet) || !Shape(sheet,
                new[] { "profileId", "characterId", "loadoutId", "name", "race", "actorClass", "role", "gear", "bar" })) return false;
            return Identity(sheet["profileId"]) && Identity(sheet["characterId"]) && Identity(sheet["loadoutId"]) &&
                String(sheet["name"], 80) && Integer(sheet["race"], 0, (int)E1Race.Undead) &&
                Integer(sheet["actorClass"], (int)E1Class.Warrior, (int)E1Class.Warrior) &&
                Integer(sheet["role"], 0, Enum.GetValues(typeof(E1Role)).Length - 1) &&
                Integer(sheet["gear"], 0, Enum.GetValues(typeof(E1Gear)).Length - 1) &&
                sheet["bar"] is JArray bar && bar.Count is >= 1 and <= 32 && bar.All(entry => String(entry, 128)) &&
                bar.Values<string>().Distinct(StringComparer.Ordinal).Count() == bar.Count;
        }

        static bool Shape(JObject value, string[] required, int extra = 0) =>
            value.Count == required.Length + extra && required.All(field => value.Property(field) != null);
        static bool Identity(JToken value) => String(value, 36) &&
            Guid.TryParseExact((string)value, "D", out Guid parsed) && parsed != Guid.Empty;
        static bool Integer(JToken value, int min, int max) =>
            value?.Type == JTokenType.Integer && ((JValue)value).Value is long number && number >= min && number <= max;
        static bool String(JToken value, int max) => value?.Type == JTokenType.String &&
            (string)value is string text && text.Length <= max && !string.IsNullOrWhiteSpace(text) && !text.Any(char.IsControl);
    }
}
