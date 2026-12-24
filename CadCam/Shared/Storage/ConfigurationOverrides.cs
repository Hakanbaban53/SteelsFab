using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ImportExport;
using System.Diagnostics;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using SteelsCAM.Data.Storage;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Storage
{
    internal static class ConfigurationOverrides
    {
        private const int DocumentVersion = 1;
        private static readonly ConcurrentDictionary<Type, SettingMember[]> members = new();
        private static readonly ConditionalWeakTable<object, ConcurrentDictionary<string, Snapshot>> snapshots = [];
        private static readonly StringComparer pathComparer = Path.DirectorySeparatorChar == '\\'
            ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

        public static T Load<T>(string legacyPath, Func<T> defaults) where T : class
        {
            return Load(legacyPath, defaults, ReadLegacyConfiguration<T>);
        }

        public static T Load<T>(string legacyPath, Func<T> defaults, Func<string, T?> readLegacy) where T : class
        {
            string path = OverridePath(legacyPath);
            if (!File.Exists(path))
            {
                if (File.Exists(legacyPath))
                {
                    T? legacy = readLegacy(legacyPath);
                    if (legacy != null)
                    {
                        Dictionary<string, byte[]?> changes = [];
                        Collect(legacy, defaults(), "", changes);
                        Remember(legacy, path, new Snapshot(changes));
                        return legacy;
                    }
                }
                T fresh = defaults();
                Remember(fresh, path, new Snapshot([]));
                return fresh;
            }

            using FileStream input = AtomicUserFile.OpenRead(path);
            OverrideDocument persisted = Read(input);
            T result = defaults();
            foreach (KeyValuePair<string, byte[]?> setting in persisted.Values.OrderBy(item => item.Key.Count(c => c == '.')))
            {
                Apply(result, setting.Key.Split('.'), setting.Value);
            }
            Dictionary<string, byte[]?> loaded = [];
            Collect(result, defaults(), "", loaded);
            Remember(result, path, new Snapshot(persisted.Values, loaded));
            return result;
        }

        public static void Save<T>(string legacyPath, T value, T defaults) where T : class
        {
            string path = OverridePath(legacyPath);
            Dictionary<string, byte[]?> differences = [];
            Collect(value, defaults, "", differences);
            if (!File.Exists(path) && !File.Exists(legacyPath) && differences.Count == 0)
            {
                return;
            }

            AtomicUserFile.Update(path, () =>
            {
                _ = TryGetSnapshot(value, path, out Snapshot? snapshot);
                OverrideDocument existing = new();
                if (File.Exists(path))
                {
                    using FileStream input = AtomicUserFile.OpenRead(path);
                    existing = Read(input);
                }
                else if (snapshot is { } durableSnapshot && File.Exists(legacyPath))
                {
                    existing.Values = new Dictionary<string, byte[]?>(durableSnapshot.Durable);
                }

                Dictionary<string, byte[]?> merged = differences;
                Dictionary<string, byte[]?> saved = differences;
                if (snapshot is { } currentSnapshot)
                {
                    merged = new Dictionary<string, byte[]?>(existing.Values);
                    saved = new Dictionary<string, byte[]?>(currentSnapshot.Durable);
                    string[] edits = [.. currentSnapshot.View.Keys.Union(differences.Keys).Where(key => !SameValue(currentSnapshot.View, differences, key))];
                    foreach (string key in edits)
                    {
                        if (!SameValue(currentSnapshot.Durable, existing.Values, key) && !SameValue(differences, existing.Values, key))
                        {
                            throw Conflict(key);
                        }

                        bool relatedValueChanged = currentSnapshot.Durable.Keys.Union(existing.Values.Keys)
                            .Any(other => IsRelated(key, other) && !SameValue(currentSnapshot.Durable, existing.Values, other));
                        if (relatedValueChanged)
                        {
                            throw Conflict(key);
                        }
                    }
                    foreach (string key in edits)
                    {
                        ApplyChange(merged, differences, key);
                        ApplyChange(saved, differences, key);
                    }
                }
                if (merged.Count != existing.Values.Count || merged.Keys.Any(key => !SameValue(merged, existing.Values, key)) ||
                    (!File.Exists(path) && File.Exists(legacyPath)))
                {
                    OverrideDocument document = new() { Values = merged };
                    AtomicUserFile.Replace(path, output => JsonSerializer.Serialize(output, document));
                }

                Remember(value, path, new Snapshot(saved, differences));
            });
        }

        public static void ApplySessionValues(string legacyPath, Configuration value, Configuration defaults, Action apply,
            Configuration? savedValue = null)
        {
            string path = OverridePath(legacyPath);
            Dictionary<string, byte[]?> before = [];
            Collect(value, defaults, "", before);
            apply();
            Dictionary<string, byte[]?> after = [];
            Collect(value, defaults, "", after);
            _ = TryGetSnapshot(value, path, out Snapshot? snapshot);
            snapshot ??= new Snapshot(before);

            Dictionary<string, byte[]?> view = new(snapshot.View);
            Dictionary<string, byte[]?> durable = new(snapshot.Durable);
            Snapshot? saved = null;
            if (savedValue != null)
            {
                _ = TryGetSnapshot(savedValue, path, out saved);
            }
            foreach (string key in before.Keys.Union(after.Keys).Where(key => !SameValue(before, after, key)))
            {
                ApplyChange(view, after, key);
                if (saved != null)
                {
                    ApplyChange(durable, saved.Durable, key);
                }
            }
            Remember(value, path, new Snapshot(durable, view));
        }

        public static void TrackDraft(string legacyPath, Configuration source, Configuration draft)
        {
            string path = OverridePath(legacyPath);
            if (TryGetSnapshot(source, path, out Snapshot? snapshot) && snapshot is not null)
            {
                Remember(draft, path, snapshot);
            }
        }

        private static T ReadLegacyConfiguration<T>(string path) where T : class
        {
            using FileStream input = AtomicUserFile.OpenRead(path);
            return !ProtobufDrawingFile.ReadHeader(input)
                ? throw new InvalidDataException($"Unsupported legacy settings format in '{path}'.")
                : Serializer.Deserialize<T>(input);
        }

        private static IOException Conflict(string key)
        {
            return new($"Setting {key} was changed by another instance.");
        }

        private static bool IsRelated(string first, string second)
        {
            return first.StartsWith(second + ".", StringComparison.Ordinal) ||
            second.StartsWith(first + ".", StringComparison.Ordinal);
        }

        private static void ApplyChange(Dictionary<string, byte[]?> target, Dictionary<string, byte[]?> values, string key)
        {
            if (values.TryGetValue(key, out byte[]? bytes))
            {
                target[key] = bytes;
            }
            else
            {
                _ = target.Remove(key);
            }
        }

        private static bool TryGetSnapshot(object value, string path, [NotNullWhen(true)] out Snapshot? snapshot)
        {
            snapshot = null;
            if (!snapshots.TryGetValue(value, out ConcurrentDictionary<string, Snapshot>? profiles) ||
                !profiles.TryGetValue(path, out Snapshot? stored) || stored is null)
            {
                return false;
            }

            snapshot = stored;
            return true;
        }

        private static void Remember(object value, string path, Snapshot snapshot)
        {
            snapshots.GetValue(value, _ => new ConcurrentDictionary<string, Snapshot>(pathComparer))[path] = snapshot;
        }

        private sealed class Snapshot(Dictionary<string, byte[]?> durable, Dictionary<string, byte[]?>? view = null)
        {
            public Dictionary<string, byte[]?> Durable { get; } = durable;
            public Dictionary<string, byte[]?> View { get; } = view ?? durable;
        }

        private static OverrideDocument Read(Stream input)
        {
            JsonElement document = UserSettingsSchema.ReadCurrentDocument(input, DocumentVersion);
            UserSettingsSchema.RequireObject(document, nameof(OverrideDocument.Values));
            return document.Deserialize<OverrideDocument>() ?? throw new InvalidDataException("Settings must contain an object.");
        }

        private static string OverridePath(string legacyPath)
        {
            return Path.GetFullPath(Path.ChangeExtension(legacyPath, ".overrides.json"));
        }

        private static void Collect(object value, object defaults, string scope, Dictionary<string, byte[]?> differences)
        {
            foreach (SettingMember member in GetMembers(value.GetType()))
            {
                // These values are resolved from the active catalog on every load when enabled.
                if (value is Configuration configuration &&
                    (member.Name == "mLeadCuttingOffset" ||
                     (member.Name == "mCuttingOffset" && configuration.UseOffsetFromDatabase) ||
                     ((member.Name == "mDefaultLeadSettings" || member.Name == "mAlternativeLeadSettings") &&
                      configuration.UseLeadSettingsFromDatabase)))
                {
                    continue;
                }

                object? current = member.Get(value);
                object? original = member.Get(defaults);
                if (Equals(current, original))
                {
                    continue;
                }

                string path = scope + member.Tag.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (current != null && original != null && current.GetType() == member.Type &&
                    original.GetType() == member.Type && CanSplit(member.Type))
                {
                    Collect(current, original, path + ".", differences);
                    continue;
                }

                byte[]? encoded = Encode(member.Type, current);
                if (!EqualBytes(encoded, Encode(member.Type, original)))
                {
                    differences[path] = encoded;
                }
            }
        }

        private static bool CanSplit(Type type)
        {
            return type.IsClass
            && !typeof(IEnumerable).IsAssignableFrom(type)
            && !GetMembers(type).Any(member => member.Type.IsAssignableFrom(type))
            && type.IsDefined(typeof(ProtoContractAttribute), inherit: false)
            && GetMembers(type).Length != 0;
        }

        private static void Apply(object target, string[] path, byte[]? value)
        {
            for (int index = 0; index < path.Length; index++)
            {
                if (!int.TryParse(path[index], out int tag))
                {
                    throw new InvalidDataException($"Invalid setting '{path[index]}'.");
                }

                SettingMember? member = GetMembers(target.GetType()).FirstOrDefault(m => m.Tag == tag);
                if (member == null)
                {
                    return;
                }

                if (index == path.Length - 1)
                {
                    if (value == null && member.Type.IsValueType && Nullable.GetUnderlyingType(member.Type) == null)
                    {
                        throw new InvalidDataException($"Setting '{string.Join(".", path)}' cannot be null.");
                    }
                    member.Set(target, Decode(member.Type, value));
                }
                else
                {
                    object? child = member.Get(target);
                    if (child == null)
                    {
                        return;
                    }
                    target = child;
                }
            }
        }

        private static bool EqualBytes(byte[]? left, byte[]? right)
        {
            return ReferenceEquals(left, right) || (left != null && right != null && left.SequenceEqual(right));
        }

        private static bool SameValue(Dictionary<string, byte[]?> left, Dictionary<string, byte[]?> right, string key)
        {
            bool present = left.TryGetValue(key, out byte[]? leftBytes);
            return present == right.TryGetValue(key, out byte[]? rightBytes) && (!present || EqualBytes(leftBytes, rightBytes));
        }

        private static byte[]? Encode(Type type, object? value)
        {
            if (value == null)
            {
                return null;
            }

            using MemoryStream output = new();
            ISettingValue? holder = (ISettingValue?)Activator.CreateInstance(typeof(SettingValue<>).MakeGenericType(type));
            (holder ?? throw new UnreachableException("holder has no value.")).Value = value;
            Serializer.NonGeneric.Serialize(output, holder);
            return output.ToArray();
        }

        private static object? Decode(Type type, byte[]? bytes)
        {
            if (bytes == null)
            {
                return null;
            }

            using MemoryStream input = new(bytes);
            ISettingValue holder = (ISettingValue)Serializer.NonGeneric.Deserialize(typeof(SettingValue<>).MakeGenericType(type), input);
            return holder.Value;
        }

        private static SettingMember[] GetMembers(Type type)
        {
            return members.GetOrAdd(type, resolved =>
            [.. resolved.GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Select(member => (Member: member, Attribute: member.GetCustomAttribute<ProtoMemberAttribute>()))
                .Where(pair => pair.Attribute != null)
                .Select(pair => new SettingMember(pair.Member, (pair.Attribute ?? throw new UnreachableException("Attribute has no value.")).Tag))
                .OrderBy(member => member.Tag)]);
        }

        private sealed class SettingMember(MemberInfo member, int tag)
        {
            private readonly FieldInfo? field = member as FieldInfo;
            private readonly PropertyInfo? property = member as PropertyInfo;
            private PropertyInfo Property => property ?? throw new UnreachableException("A setting is a field or a property.");
            public int Tag { get; } = tag;
            public string Name => field?.Name ?? Property.Name;
            public Type Type => field?.FieldType ?? Property.PropertyType;

            public object? Get(object target)
            {
                return field != null ? field.GetValue(target) : Property.GetValue(target);
            }

            public void Set(object target, object? value)
            {
                if (field != null)
                {
                    field.SetValue(target, value);
                }
                else
                {
                    Property.SetValue(target, value);
                }
            }
        }

        private interface ISettingValue
        {
            object? Value { get; set; }
        }

        [ProtoContract]
        private sealed class SettingValue<T> : ISettingValue
        {
            public SettingValue() { }

            [ProtoMember(1)]
            public T? Data { get; set; }

            object? ISettingValue.Value
            {
                get => Data;
                set => Data = (T?)value;
            }
        }

        private sealed class OverrideDocument
        {
            public int Version { get; set; } = DocumentVersion;
            public Dictionary<string, byte[]?> Values { get; set; } = [];
        }
    }
}
