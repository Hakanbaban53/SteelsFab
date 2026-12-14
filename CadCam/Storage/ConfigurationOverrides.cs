using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using SteelsCAM.Data.Storage;
using ProtoBuf;

namespace SteelsCAM.CadCam;

internal static class ConfigurationOverrides
{
    private const int DocumentVersion = 1;
    private static readonly ConcurrentDictionary<Type, SettingMember[]> members = new();
    private static readonly ConditionalWeakTable<object, ConcurrentDictionary<string, Snapshot>> snapshots = new();
    private static readonly StringComparer pathComparer = Path.DirectorySeparatorChar == '\\'
        ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    public static T Load<T>(string legacyPath, Func<T> defaults) where T : class =>
        Load(legacyPath, defaults, ReadLegacyConfiguration<T>);

    public static T Load<T>(string legacyPath, Func<T> defaults, Func<string, T> readLegacy) where T : class
    {
        string path = OverridePath(legacyPath);
        if (!File.Exists(path))
        {
            if (File.Exists(legacyPath))
            {
                var legacy = readLegacy(legacyPath);
                if (legacy != null)
                {
                    var changes = new Dictionary<string, byte[]>();
                    Collect(legacy, defaults(), "", changes);
                    Remember(legacy, path, new Snapshot(changes));
                    return legacy;
                }
            }
            var fresh = defaults();
            Remember(fresh, path, new Snapshot(new Dictionary<string, byte[]>()));
            return fresh;
        }

        using var input = AtomicUserFile.OpenRead(path);
        var persisted = Read(input);
        var result = defaults();
        foreach (var setting in persisted.Values.OrderBy(item => item.Key.Count(c => c == '.')))
        {
            Apply(result, setting.Key.Split('.'), setting.Value);
        }
        var loaded = new Dictionary<string, byte[]>();
        Collect(result, defaults(), "", loaded);
        Remember(result, path, new Snapshot(persisted.Values, loaded));
        return result;
    }

    public static void Save<T>(string legacyPath, T value, T defaults) where T : class
    {
        string path = OverridePath(legacyPath);
        var differences = new Dictionary<string, byte[]>();
        Collect(value, defaults, "", differences);
        if (!File.Exists(path) && !File.Exists(legacyPath) && differences.Count == 0)
        {
            return;
        }

        AtomicUserFile.Update(path, () =>
        {
            bool hasSnapshot = TryGetSnapshot(value, path, out var snapshot);
            var existing = new OverrideDocument();
            if (File.Exists(path))
            {
                using var input = AtomicUserFile.OpenRead(path);
                existing = Read(input);
            }
            else if (hasSnapshot && File.Exists(legacyPath))
            {
                existing.Values = new Dictionary<string, byte[]>(snapshot.Durable);
            }

            var merged = differences;
            var saved = differences;
            if (hasSnapshot)
            {
                merged = new Dictionary<string, byte[]>(existing.Values);
                saved = new Dictionary<string, byte[]>(snapshot.Durable);
                string[] edits = snapshot.View.Keys.Union(differences.Keys)
                    .Where(key => !SameValue(snapshot.View, differences, key)).ToArray();
                foreach (string key in edits)
                {
                    if (!SameValue(snapshot.Durable, existing.Values, key) && !SameValue(differences, existing.Values, key))
                    {
                        throw Conflict(key);
                    }

                    bool relatedValueChanged = snapshot.Durable.Keys.Union(existing.Values.Keys)
                        .Any(other => IsRelated(key, other) && !SameValue(snapshot.Durable, existing.Values, other));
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
                var document = new OverrideDocument { Values = merged };
                AtomicUserFile.Replace(path, output => JsonSerializer.Serialize(output, document));
            }

            Remember(value, path, new Snapshot(saved, differences));
        });
    }

    public static void ApplySessionValues(string legacyPath, Configuration value, Configuration defaults, Action apply,
        Configuration savedValue = null)
    {
        string path = OverridePath(legacyPath);
        var before = new Dictionary<string, byte[]>();
        Collect(value, defaults, "", before);
        apply();
        var after = new Dictionary<string, byte[]>();
        Collect(value, defaults, "", after);
        if (!TryGetSnapshot(value, path, out var snapshot))
        {
            snapshot = new Snapshot(before);
        }

        var view = new Dictionary<string, byte[]>(snapshot.View);
        var durable = new Dictionary<string, byte[]>(snapshot.Durable);
        Snapshot saved = null;
        if (savedValue != null)
        {
            TryGetSnapshot(savedValue, path, out saved);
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
        if (TryGetSnapshot(source, path, out var snapshot))
        {
            Remember(draft, path, snapshot);
        }
    }

    private static T ReadLegacyConfiguration<T>(string path) where T : class
    {
        using var input = AtomicUserFile.OpenRead(path);
        if (input.ReadByte() != 'P' || input.ReadByte() != 'B')
        {
            throw new InvalidDataException($"Unsupported legacy settings format in '{path}'.");
        }

        return Serializer.Deserialize<T>(input);
    }

    private static IOException Conflict(string key) =>
        new IOException($"Setting {key} was changed by another instance.");

    private static bool IsRelated(string first, string second) =>
        first.StartsWith(second + ".", StringComparison.Ordinal) ||
        second.StartsWith(first + ".", StringComparison.Ordinal);

    private static void ApplyChange(Dictionary<string, byte[]> target, Dictionary<string, byte[]> values, string key)
    {
        if (values.TryGetValue(key, out var bytes))
        {
            target[key] = bytes;
        }
        else
        {
            target.Remove(key);
        }
    }

    private static bool TryGetSnapshot(object value, string path, out Snapshot snapshot)
    {
        snapshot = null;
        return snapshots.TryGetValue(value, out var profiles) && profiles.TryGetValue(path, out snapshot);
    }

    private static void Remember(object value, string path, Snapshot snapshot) =>
        snapshots.GetValue(value, _ => new ConcurrentDictionary<string, Snapshot>(pathComparer))[path] = snapshot;

    private sealed class Snapshot
    {
        public Dictionary<string, byte[]> Durable { get; }
        public Dictionary<string, byte[]> View { get; }

        public Snapshot(Dictionary<string, byte[]> durable, Dictionary<string, byte[]> view = null)
        {
            Durable = durable;
            View = view ?? durable;
        }
    }

    private static OverrideDocument Read(Stream input)
    {
        var document = UserSettingsSchema.ReadCurrentDocument(input, DocumentVersion);
        UserSettingsSchema.RequireObject(document, nameof(OverrideDocument.Values));
        return document.Deserialize<OverrideDocument>();
    }

    private static string OverridePath(string legacyPath) => Path.GetFullPath(Path.ChangeExtension(legacyPath, ".overrides.json"));

    private static void Collect(object value, object defaults, string scope, Dictionary<string, byte[]> differences)
    {
        foreach (var member in GetMembers(value.GetType()))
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

            object current = member.Get(value);
            object original = member.Get(defaults);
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

            byte[] encoded = Encode(member.Type, current);
            if (!EqualBytes(encoded, Encode(member.Type, original)))
            {
                differences[path] = encoded;
            }
        }
    }

    private static bool CanSplit(Type type) => type.IsClass
        && !typeof(IEnumerable).IsAssignableFrom(type)
        && !GetMembers(type).Any(member => member.Type.IsAssignableFrom(type))
        && type.IsDefined(typeof(ProtoContractAttribute), inherit: false)
        && GetMembers(type).Length != 0;

    private static void Apply(object target, string[] path, byte[] value)
    {
        for (int index = 0; index < path.Length; index++)
        {
            if (!int.TryParse(path[index], out int tag))
            {
                throw new InvalidDataException($"Invalid setting '{path[index]}'.");
            }

            var member = GetMembers(target.GetType()).FirstOrDefault(m => m.Tag == tag);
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
                target = member.Get(target);
                if (target == null)
                {
                    return;
                }
            }
        }
    }

    private static bool EqualBytes(byte[] left, byte[] right) =>
        ReferenceEquals(left, right) || (left != null && right != null && left.SequenceEqual(right));

    private static bool SameValue(Dictionary<string, byte[]> left, Dictionary<string, byte[]> right, string key)
    {
        bool present = left.TryGetValue(key, out var leftBytes);
        return present == right.TryGetValue(key, out var rightBytes) && (!present || EqualBytes(leftBytes, rightBytes));
    }

    private static byte[] Encode(Type type, object value)
    {
        if (value == null)
        {
            return null;
        }

        using var output = new MemoryStream();
        var holder = (ISettingValue)Activator.CreateInstance(typeof(SettingValue<>).MakeGenericType(type));
        holder.Value = value;
        Serializer.NonGeneric.Serialize(output, holder);
        return output.ToArray();
    }

    private static object Decode(Type type, byte[] bytes)
    {
        if (bytes == null)
        {
            return null;
        }

        using var input = new MemoryStream(bytes);
        var holder = (ISettingValue)Serializer.NonGeneric.Deserialize(typeof(SettingValue<>).MakeGenericType(type), input);
        return holder.Value;
    }

    private static SettingMember[] GetMembers(Type type) => members.GetOrAdd(type, resolved =>
        resolved.GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Select(member => (Member: member, Attribute: member.GetCustomAttribute<ProtoMemberAttribute>()))
            .Where(pair => pair.Attribute != null)
            .Select(pair => new SettingMember(pair.Member, pair.Attribute.Tag))
            .OrderBy(member => member.Tag)
            .ToArray());

    private sealed class SettingMember
    {
        private readonly FieldInfo field;
        private readonly PropertyInfo property;
        public int Tag { get; }
        public string Name => field?.Name ?? property.Name;
        public Type Type => field?.FieldType ?? property.PropertyType;

        public SettingMember(MemberInfo member, int tag)
        {
            field = member as FieldInfo;
            property = member as PropertyInfo;
            Tag = tag;
        }

        public object Get(object target) => field != null ? field.GetValue(target) : property.GetValue(target);

        public void Set(object target, object value)
        {
            if (field != null) field.SetValue(target, value);
            else property.SetValue(target, value);
        }
    }

    private interface ISettingValue
    {
        object Value { get; set; }
    }

    [ProtoContract]
    private sealed class SettingValue<T> : ISettingValue
    {
        public SettingValue() { }

        [ProtoMember(1)]
        public T Data { get; set; }

        object ISettingValue.Value
        {
            get => Data;
            set => Data = (T)value;
        }
    }

    private sealed class OverrideDocument
    {
        public int Version { get; set; } = DocumentVersion;
        public Dictionary<string, byte[]> Values { get; set; } = new();
    }
}
