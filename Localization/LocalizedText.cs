using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;

namespace SteelsCAM.Localization
{
    public static class LocalizedText
    {
        private static readonly ResourceManager Strings = new("SteelsCAM.Localization.Strings", typeof(LocalizedText).Assembly);
        // ResourceManager caches fallback sets under the culture originally requested.
        private static readonly ResourceManager ExactStrings = new("SteelsCAM.Localization.Strings", typeof(LocalizedText).Assembly);

        public static string Get(string key, CultureInfo culture = null)
        {
            return Strings.GetString(key, culture);
        }

        public static IReadOnlyDictionary<string, string> GetSection(string section, CultureInfo culture)
        {
            Dictionary<string, string> entries = new(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> entry in ReadSection(section, CultureInfo.InvariantCulture))
            {
                entries.Add(entry.Key, entry.Value);
            }

            if (!culture.Equals(CultureInfo.InvariantCulture))
            {
                foreach (KeyValuePair<string, string> entry in ReadSection(section, culture))
                {
                    entries[entry.Key] = entry.Value;
                }
            }

            return entries;
        }

        private static IEnumerable<KeyValuePair<string, string>> ReadSection(string section, CultureInfo culture)
        {
            string prefix = section + ".";
            ResourceSet resources = ExactStrings.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
            if (resources == null)
            {
                yield break;
            }

            foreach (DictionaryEntry entry in resources)
            {
                string key = (string)entry.Key;
                if (key.StartsWith(prefix, StringComparison.Ordinal))
                {
                    yield return new KeyValuePair<string, string>(key[prefix.Length..], (string)entry.Value);
                }
            }
        }

        public static ResourceManager ForSection(string section, ResourceManager assets = null)
        {
            return new SectionResourceManager(section, assets);
        }

        private sealed class SectionResourceManager(string section, ResourceManager assets) : ResourceManager
        {
            public override string GetString(string name)
            {
                return GetString(name, null);
            }

            public override string GetString(string name, CultureInfo culture)
            {
                return Get(section + "." + name, culture);
            }

            public override object GetObject(string name)
            {
                return GetObject(name, null);
            }

            public override object GetObject(string name, CultureInfo culture)
            {
                return (object)GetString(name, culture) ?? assets?.GetObject(name, culture);
            }
        }
    }
}
