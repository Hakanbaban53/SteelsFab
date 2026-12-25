using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;

namespace SteelsFab.Localization
{
    /// <summary>Looks up translated strings in the shared application resources.</summary>
    public static class LocalizedText
    {
        private static readonly ResourceManager Strings = new("SteelsFab.Localization.Strings", typeof(LocalizedText).Assembly);
        // ResourceManager caches fallback sets under the culture originally requested.
        private static readonly ResourceManager ExactStrings = new("SteelsFab.Localization.Strings", typeof(LocalizedText).Assembly);

        /// <summary>Reads a translation using the requested culture or the current UI culture.</summary>
        /// <returns>The translated string, or <see langword="null"/> if the key is absent.</returns>
        public static string? Get(string key, CultureInfo? culture = null)
        {
            return Strings.GetString(key, culture);
        }

        /// <summary>Reads a translation for a key that must exist in the shared resources.</summary>
        /// <exception cref="MissingManifestResourceException">The key is absent from the resource catalog.</exception>
        public static string GetRequired(string key, CultureInfo? culture = null)
        {
            return Get(key, culture) ?? throw new MissingManifestResourceException(key);
        }

        /// <summary>Reads a section with the specified culture's entries overlaid on the neutral defaults.</summary>
        public static IReadOnlyDictionary<string, string> GetSection(string section, CultureInfo culture)
        {
            ArgumentNullException.ThrowIfNull(culture);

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
            ResourceSet? resources = ExactStrings.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
            if (resources == null)
            {
                yield break;
            }

            foreach (DictionaryEntry entry in resources)
            {
                if (entry.Key is string key && key.StartsWith(prefix, StringComparison.Ordinal) && entry.Value is string value)
                {
                    yield return new KeyValuePair<string, string>(key[prefix.Length..], value);
                }
            }
        }

        /// <summary>Creates a resource manager that looks up translations within a section and can fall back to shared assets.</summary>
        public static ResourceManager ForSection(string section, ResourceManager? assets = null)
        {
            return new SectionResourceManager(section, assets);
        }

        private sealed class SectionResourceManager(string section, ResourceManager? assets) : ResourceManager
        {
            public override string? GetString(string name)
            {
                return GetString(name, null);
            }

            public override string? GetString(string name, CultureInfo? culture)
            {
                return Get(section + "." + name, culture);
            }

            public override object? GetObject(string name)
            {
                return GetObject(name, null);
            }

            public override object? GetObject(string name, CultureInfo? culture)
            {
                return GetString(name, culture) ?? assets?.GetObject(name, culture);
            }
        }
    }
}
