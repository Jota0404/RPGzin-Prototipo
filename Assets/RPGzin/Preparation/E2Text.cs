using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace RPGzin.Preparation
{
    internal sealed class E2Text
    {
        readonly Dictionary<string, string> portuguese;
        readonly bool pseudo;

        internal E2Text(Stream ptBr, string locale)
        {
            portuguese = ProfileText(ptBr);
            pseudo = locale == "qps-ploc";
        }

        internal bool Has(string key) => portuguese.ContainsKey(key);

        internal string Get(string key, params object[] arguments)
        {
            string source = portuguese.TryGetValue(key, out var value) ? value : "[" + key + "]";
            string formatted = string.Format(CultureInfo.GetCultureInfo("pt-BR"), source, arguments);
            return pseudo && !key.StartsWith("board.marker.", StringComparison.Ordinal) ? "⟦" + formatted + " · " + formatted + "⟧" : formatted;
        }

        static Dictionary<string, string> ProfileText(Stream stream) =>
            System.Xml.Linq.XDocument.Load(stream).Root.Elements("text")
                .ToDictionary(entry => (string)entry.Attribute("id"), entry => entry.Value, StringComparer.Ordinal);
    }
}
