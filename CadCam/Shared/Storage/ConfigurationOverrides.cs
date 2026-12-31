using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using SteelsFab.Data.Storage;
using ExceptionHelper = SteelsFab.Data.CommonHelpers.ExceptionHelper;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Reports;

namespace SteelsFab.CadCam.Shared.Storage
{
    internal static class ConfigurationOverrides
    {
        private const int DocumentVersion = 2;
        private static readonly ConcurrentDictionary<Type, ConfigurationSettingMember[]> members = new();
        private static readonly ConcurrentDictionary<Type, Func<object>> factories = new();
        private static readonly ConditionalWeakTable<object, ConcurrentDictionary<string, Snapshot>> snapshots = [];
        private static readonly StringComparer pathComparer = Path.DirectorySeparatorChar == '\\'
            ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

        public static T Load<T>(string legacyPath, Func<T> defaults) where T : class
        {
            return Load(legacyPath, defaults, path => ReadLegacyConfiguration<T>(path));
        }

        public static T Load<T>(string legacyPath, Func<T> defaults, Func<string, T?> readLegacy) where T : class
        {
            T? result = null;
            AtomicUserFile.Update(OverridePath(legacyPath), () => result = LoadCore(legacyPath, defaults, readLegacy));
            return result ?? throw new InvalidDataException("Settings did not contain an object.");
        }

        private static T LoadCore<T>(string legacyPath, Func<T> defaults, Func<string, T?> readLegacy) where T : class
        {
            T result = defaults();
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
                        Migrate(legacyPath, ".legacy.bak", path, new OverrideDocument { Values = changes });
                        return legacy;
                    }
                }
                T fresh = result;
                Remember(fresh, path, new Snapshot([]));
                return fresh;
            }

            OverrideDocument persisted;
            using (FileStream input = AtomicUserFile.OpenRead(path))
            {
                persisted = Read(input, typeof(T), path);
            }
            foreach (KeyValuePair<string, byte[]?> setting in persisted.Values.OrderBy(item => item.Key.Count(c => c == '.')))
            {
                try
                {
                    Apply(result, setting.Key.Split('.'), setting.Value);
                }
                catch (Exception error) when (IsValueError(error))
                {
                    LogFailure(path, setting.Key, error);
                }
            }
            Dictionary<string, byte[]?> loaded = [];
            Collect(result, defaults(), "", loaded);
            Remember(result, path, new Snapshot(persisted.Values, loaded));
            if (persisted.NeedsMigration)
            {
                Migrate(path, ".v1.bak", path, persisted);
            }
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
                    existing = Read(input, typeof(T), path);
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
                    (!File.Exists(path) && File.Exists(legacyPath)) || existing.NeedsMigration)
                {
                    if (existing.NeedsMigration)
                    {
                        Backup(path, ".v1.bak");
                    }
                    else if (!File.Exists(path) && File.Exists(legacyPath))
                    {
                        Backup(legacyPath, ".legacy.bak");
                    }
                    OverrideDocument document = new() { Values = merged, UnmigratedValues = existing.UnmigratedValues };
                    Write(path, document);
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

        internal static void Register<T>(Func<T> create, params ConfigurationSettingMember[] settings) where T : class
        {
            members[typeof(T)] = settings;
            factories[typeof(T)] = () => create();
        }

        private static T ReadLegacyConfiguration<T>(string path) where T : class
        {
            byte[] bytes = File.ReadAllBytes(path);
            return bytes.Length < 2 || bytes[0] != 'P' || bytes[1] != 'B'
                ? throw new InvalidDataException($"Unsupported legacy settings format in '{path}'.")
                : (T)ReadLegacyMessage(typeof(T), bytes[2..], [], path, 0);
        }

        internal static ConsumableCostInfo ReadLegacyPrices(string path)
        {
            using XmlReader reader = XmlReader.Create(path, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                MaxCharactersInDocument = 64 * 1024 * 1024
            });
            XElement root = XElement.Load(reader);
            if (root.Name.LocalName != nameof(ConsumableCostInfo))
            {
                throw new InvalidDataException("Unsupported consumable costs document.");
            }
            ConsumableCostInfo result = new();
            foreach (XElement value in root.Elements())
            {
                try
                {
                    ConfigurationSettingMember member = GetMembers(typeof(ConsumableCostInfo))
                        .FirstOrDefault(item => item.Name == value.Name.LocalName)
                        ?? throw new InvalidDataException($"Unknown consumable price '{value.Name}'.");
                    bool nil = (string?)value.Attribute(XName.Get("nil", "http://www.w3.org/2001/XMLSchema-instance")) == "true";
                    member.Set(result, member.Type == typeof(string)
                        ? nil ? null : value.Value : XmlConvert.ToDouble(value.Value));
                }
                catch (Exception error) when (IsValueError(error))
                {
                    LogFailure(path, value.Name.LocalName, error);
                }
            }
            return result;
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

        private static OverrideDocument Read(Stream input, Type root, string source)
        {
            using JsonDocument json = JsonDocument.Parse(input);
            JsonElement document = json.RootElement;
            if (document.ValueKind != JsonValueKind.Object ||
                !document.TryGetProperty("Version", out JsonElement versionValue) ||
                versionValue.ValueKind != JsonValueKind.Number ||
                !versionValue.TryGetInt32(out int version) || version is not (1 or DocumentVersion))
            {
                throw new InvalidDataException("Unsupported settings version.");
            }
            UserSettingsSchema.RequireObject(document, nameof(OverrideDocument.Values));
            OverrideDocument result = new() { NeedsMigration = version == 1 };
            if (document.TryGetProperty(nameof(OverrideDocument.UnmigratedValues), out JsonElement unresolved))
            {
                if (unresolved.ValueKind != JsonValueKind.Object)
                {
                    throw new InvalidDataException("UnmigratedValues must contain an object.");
                }
                foreach (JsonProperty value in unresolved.EnumerateObject())
                {
                    result.UnmigratedValues.Add(value.Name, value.Value.Clone());
                }
            }
            foreach (JsonProperty value in document.GetProperty(nameof(OverrideDocument.Values)).EnumerateObject())
            {
                if (version == DocumentVersion)
                {
                    result.Values[value.Name] = value.Value.ValueKind == JsonValueKind.Null
                        ? null : Encoding.UTF8.GetBytes(value.Value.GetRawText());
                    continue;
                }
                try
                {
                    Type type = ResolveMember(root, value.Name.Split('.')).Type;
                    byte[]? encoded = value.Value.ValueKind == JsonValueKind.Null ? null : value.Value.GetBytesFromBase64();
                    object? decoded = encoded == null ? null : ReadLegacyWrapper(type, encoded);
                    result.Values[value.Name] = Encode(decoded);
                }
                catch (Exception error) when (IsValueError(error))
                {
                    result.UnmigratedValues[value.Name] = value.Value.Clone();
                    LogFailure(source, value.Name, error);
                }
            }
            return result;
        }

        private static void Write(string path, OverrideDocument document)
        {
            AtomicUserFile.Replace(path, output =>
            {
                using Utf8JsonWriter writer = new(output);
                writer.WriteStartObject();
                writer.WriteNumber("Version", DocumentVersion);
                writer.WriteStartObject(nameof(OverrideDocument.Values));
                foreach (KeyValuePair<string, byte[]?> value in document.Values)
                {
                    writer.WritePropertyName(value.Key);
                    if (value.Value == null)
                    {
                        writer.WriteNullValue();
                    }
                    else
                    {
                        writer.WriteRawValue(value.Value);
                    }
                }
                writer.WriteEndObject();
                if (document.UnmigratedValues.Count != 0)
                {
                    writer.WriteStartObject(nameof(OverrideDocument.UnmigratedValues));
                    foreach (KeyValuePair<string, JsonElement> value in document.UnmigratedValues)
                    {
                        writer.WritePropertyName(value.Key);
                        value.Value.WriteTo(writer);
                    }
                    writer.WriteEndObject();
                }
                writer.WriteEndObject();
            });
        }

        private static void Backup(string path, string suffix)
        {
            string destination = path + suffix;
            int index = 0;
            while (File.Exists(destination))
            {
                if (File.ReadAllBytes(path).AsSpan().SequenceEqual(File.ReadAllBytes(destination)))
                {
                    return;
                }
                destination = path + suffix + "." + (++index).ToString(CultureInfo.InvariantCulture);
            }
            using FileStream source = AtomicUserFile.OpenRead(path);
            AtomicUserFile.Replace(destination, source.CopyTo);
        }

        private static void Migrate(string source, string suffix, string destination, OverrideDocument document)
        {
            try
            {
                Backup(source, suffix);
                Write(destination, document);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                // A read-only profile still needs its settings this session. A failed
                // backup must prevent the rewrite, not discard the successfully read values.
                LogFailure(source, "migration", error);
            }
        }

        private static bool IsValueError(Exception error)
        {
            return error is InvalidDataException or FormatException or OverflowException or JsonException or
                ArgumentException or InvalidOperationException or InvalidCastException or NotSupportedException or EndOfStreamException;
        }

        private static void LogFailure(string path, string key, Exception error)
        {
            ExceptionHelper.LogError(new InvalidDataException(
                $"Could not load setting '{key}' from '{path}'. The original value is preserved in the source file, migration backup, or UnmigratedValues.", error));
        }

        private static string OverridePath(string legacyPath)
        {
            return Path.GetFullPath(Path.ChangeExtension(legacyPath, ".overrides.json"));
        }

        private static void Collect(object value, object defaults, string scope, Dictionary<string, byte[]?> differences)
        {
            foreach (ConfigurationSettingMember member in GetMembers(value.GetType()))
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

                string path = scope + member.Tag.ToString(CultureInfo.InvariantCulture);
                if (current != null && original != null && current.GetType() == member.Type &&
                    original.GetType() == member.Type && CanSplit(member.Type))
                {
                    Collect(current, original, path + ".", differences);
                    continue;
                }

                byte[]? encoded = Encode(current);
                if (!EqualBytes(encoded, Encode(original)))
                {
                    differences[path] = encoded;
                }
            }
        }

        private static bool CanSplit(Type type)
        {
            return LegacyKind(type) == WireKind.Message && GetMembers(type).Length != 0;
        }

        private static void Apply(object target, string[] path, byte[]? value)
        {
            for (int index = 0; index < path.Length; index++)
            {
                if (!int.TryParse(path[index], out int tag))
                {
                    throw new InvalidDataException($"Invalid setting '{path[index]}'.");
                }

                ConfigurationSettingMember? member = GetMembers(target.GetType()).FirstOrDefault(m => m.Tag == tag) ?? throw new InvalidDataException($"Unknown setting '{string.Join(".", path)}'.");
                if (index == path.Length - 1)
                {
                    if (value == null && ScalarDefault(member.Type) != null)
                    {
                        throw new InvalidDataException($"Setting '{string.Join(".", path)}' cannot be null.");
                    }
                    member.Set(target, Decode(value));
                }
                else
                {
                    object? child = member.Get(target) ?? throw new InvalidDataException($"Setting parent '{string.Join(".", path)}' is null.");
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

        private static byte[]? Encode(object? value)
        {
            return value == null ? null : DrawingJson.Encode(value);
        }

        private static object? Decode(byte[]? bytes)
        {
            if (bytes == null)
            {
                return null;
            }
            using JsonDocument document = JsonDocument.Parse(bytes);
            return document.RootElement.ValueKind == JsonValueKind.Object ? DrawingJson.Decode(bytes)
                : throw new InvalidDataException("A setting must contain a JSON graph object.");
        }

        private static ConfigurationSettingMember[] GetMembers(Type type)
        {
            return members.GetOrAdd(type, resolved =>
                [.. DrawingJson.Members(resolved).Select(member =>
                    new ConfigurationSettingMember(member.Tag, member.Name, member.Type, member.Get, member.Set)).OrderBy(member => member.Tag)]);
        }

        private static ConfigurationSettingMember ResolveMember(Type type, string[] path)
        {
            ConfigurationSettingMember? result = null;
            foreach (string part in path)
            {
                if (!int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out int tag))
                {
                    throw new InvalidDataException($"Invalid setting path '{string.Join(".", path)}'.");
                }
                result = GetMembers(type).FirstOrDefault(member => member.Tag == tag)
                    ?? throw new InvalidDataException($"Unknown setting path '{string.Join(".", path)}'.");
                type = result.Type;
            }
            return result ?? throw new InvalidDataException("An empty setting path is invalid.");
        }

        // This is deliberately a settings-only protobuf reader, not a general serializer.
        // The closed wire-type/reference tables below were exported from 5011b48f's attributes.
        // No type names from disk, reflection, protobuf-net, or dynamic construction are used.
        private enum WireKind { Message, Collection, String, Double, Single, Integer, Boolean, Nullable }

        private static object? ScalarDefault(Type type)
        {
            return LegacyKind(type) switch
            {
                WireKind.Boolean => false,
                WireKind.Double => 0.0,
                WireKind.Single => 0.0f,
                WireKind.Integer => ParseInteger(type, 0),
                WireKind.Message or WireKind.Collection or WireKind.String or WireKind.Nullable => null,
                _ => null
            };
        }

        private static object ParseInteger(Type type, ulong value)
        {
            return type == typeof(int)
                ? unchecked((int)value)
                : type == typeof(long)
                ? unchecked((long)value)
                : DrawingJson.ParseScalar(type, unchecked((long)value).ToString(CultureInfo.InvariantCulture));
        }

        private static object? ReadLegacyWrapper(Type type, byte[] bytes)
        {
            if (bytes.Length > 64 * 1024 * 1024)
            {
                throw new InvalidDataException("A settings value is too large.");
            }
            WireReader reader = new(bytes);
            Dictionary<int, object> references = [];
            Type? itemType = CollectionItem(type);
            List<object?> items = [];
            object? result = ScalarDefault(type);
            while (reader.Read() is { } field)
            {
                if (field.Tag != 1)
                {
                    continue;
                }
                if (itemType != null)
                {
                    ReadItems(items, itemType, field, references, 0);
                }
                else
                {
                    result = ReadLegacyValue(type, field, references, 0);
                }
            }
            return itemType == null ? result : items.Count == 0 ? null : DrawingJson.CreateCollection(type, items);
        }

        private static object? ReadLegacyValue(Type type, WireField field, Dictionary<int, object> references, int depth)
        {
            if (depth > 64)
            {
                throw new InvalidDataException("Settings nesting limit exceeded.");
            }
            Type? nullable = NullableValue(type);
            if (nullable != null)
            {
                return ReadLegacyValue(nullable, field, references, depth);
            }
            switch (LegacyKind(type))
            {
                case WireKind.String:
                    field.Require(2);
                    return new UTF8Encoding(false, true).GetString(field.Bytes);
                case WireKind.Double:
                    field.Require(1);
                    return BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64LittleEndian(field.Bytes));
                case WireKind.Single:
                    field.Require(5);
                    return BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(field.Bytes));
                case WireKind.Boolean:
                    field.Require(0);
                    return field.Number != 0;
                case WireKind.Integer:
                    field.Require(0);
                    return ParseInteger(type, field.Number);
                case WireKind.Message:
                    field.Require(2);
                    return ReadLegacyMessage(type, field.Bytes, references, null, depth + 1);
                case WireKind.Collection:
                    field.Require(2);
                    return ReadLegacyCollection(type, field.Bytes, references, depth + 1);
                case WireKind.Nullable:
                    throw new InvalidDataException("Unsupported nullable settings value.");
                default:
                    throw new InvalidDataException("Unsupported settings value.");
            }
        }

        private static object ReadLegacyCollection(Type type, byte[] bytes, Dictionary<int, object> references, int depth)
        {
            Type item = CollectionItem(type) ?? throw new InvalidDataException("Unsupported settings collection.");
            List<object?> items = [];
            WireReader reader = new(bytes);
            while (reader.Read() is { } field)
            {
                if (field.Tag == 1)
                {
                    ReadItems(items, item, field, references, depth);
                }
            }
            return DrawingJson.CreateCollection(type, items);
        }

        private static void ReadItems(List<object?> items, Type type, WireField field, Dictionary<int, object> references, int depth)
        {
            // protobuf-net accepts both ordinary and packed repeated scalar fields.
            if (field.Wire == 2 && LegacyKind(type) is WireKind.Integer or WireKind.Double or WireKind.Single or WireKind.Boolean)
            {
                WireReader packed = new(field.Bytes);
                int wire = LegacyKind(type) switch
                {
                    WireKind.Double => 1,
                    WireKind.Single => 5,
                    WireKind.Message or WireKind.Collection or WireKind.String or WireKind.Integer or WireKind.Boolean or WireKind.Nullable => 0,
                    _ => throw new InvalidDataException("Unsupported packed settings value.")
                };
                while (!packed.End)
                {
                    items.Add(ReadLegacyValue(type, packed.ReadPayload(1, wire), references, depth));
                }
                return;
            }
            items.Add(ReadLegacyValue(type, field, references, depth));
        }

        private static object ReadLegacyMessage(Type type, byte[] bytes, Dictionary<int, object> references, string? file, int depth)
        {
            object target = factories.TryGetValue(type, out Func<object>? factory) ? factory() : DrawingJson.Create(type);
            ReadLegacyMembers(target, bytes, references, file, depth);
            return target;
        }

        private static void ReadLegacyMembers(object target, byte[] bytes, Dictionary<int, object> references, string? file, int depth)
        {
            if (depth > 64 || bytes.Length > 64 * 1024 * 1024)
            {
                throw new InvalidDataException("Settings size or nesting limit exceeded.");
            }
            Dictionary<int, List<object?>> lists = [];
            WireReader reader = new(bytes);
            while (!reader.End)
            {
                WireField field;
                try
                {
                    field = reader.Read() ?? throw new EndOfStreamException();
                }
                catch (Exception error) when (file != null && IsValueError(error))
                {
                    LogFailure(file, "unreadable protobuf field", error);
                    break;
                }
                try
                {
                    ConfigurationSettingMember member = GetMembers(target.GetType()).FirstOrDefault(item => item.Tag == field.Tag)
                        ?? throw new InvalidDataException($"Unknown settings tag {field.Tag}.");
                    if (CollectionItem(member.Type) is { } itemType)
                    {
                        if (!lists.TryGetValue(field.Tag, out List<object?>? values))
                        {
                            values = [];
                            lists.Add(field.Tag, values);
                        }
                        // On repeated fields AsReference applies to each reference-type item,
                        // not to the collection. Value-type items ignore AsReference.
                        if (ReferenceMember(target.GetType(), member.Tag) && LegacyKind(itemType) == WireKind.Message)
                        {
                            values.Add(ReadLegacyReference(itemType, field, references, depth));
                        }
                        else
                        {
                            ReadItems(values, itemType, field, references, depth);
                        }
                        member.Set(target, DrawingJson.CreateCollection(member.Type, values));
                    }
                    else if (ReferenceMember(target.GetType(), member.Tag))
                    {
                        member.Set(target, ReadLegacyReference(member.Type, field, references, depth));
                    }
                    else
                    {
                        member.Set(target, ReadLegacyValue(member.Type, field, references, depth));
                    }
                }
                catch (Exception error) when (file != null && IsValueError(error))
                {
                    LogFailure(file, field.Tag.ToString(CultureInfo.InvariantCulture), error);
                }
            }
        }

        private static object ReadLegacyReference(Type type, WireField field, Dictionary<int, object> references, int depth)
        {
            field.Require(2);
            WireReader reader = new(field.Bytes);
            int? newKey = null;
            byte[]? payload = null;
            while (reader.Read() is { } entry)
            {
                switch (entry.Tag)
                {
                    case 1:
                        entry.Require(0);
                        return references.TryGetValue(checked((int)entry.Number), out object? existing)
                            ? existing : throw new InvalidDataException("Unknown settings reference.");
                    case 2:
                        entry.Require(0);
                        newKey = checked((int)entry.Number);
                        break;
                    case 10:
                        entry.Require(2);
                        payload = entry.Bytes;
                        break;
                    case 3 or 4 or 8:
                        throw new InvalidDataException("Dynamic settings types are not allowed.");
                    default:
                        break;
                }
            }
            if (payload == null)
            {
                throw new InvalidDataException("Settings reference has no payload.");
            }
            object result;
            if (CollectionItem(type) != null)
            {
                result = ReadLegacyCollection(type, payload, references, depth + 1);
                if (newKey != null)
                {
                    references.Add(newKey.Value, result);
                }
            }
            else
            {
                result = DrawingJson.Create(type);
                if (newKey != null)
                {
                    references.Add(newKey.Value, result);
                }
                ReadLegacyMembers(result, payload, references, null, depth + 1);
            }
            return result;
        }

        private sealed record WireField(int Tag, int Wire, ulong Number, byte[] Bytes)
        {
            internal void Require(int wire)
            {
                if (Wire != wire)
                {
                    throw new InvalidDataException($"Invalid wire type {Wire} for settings tag {Tag}.");
                }
            }
        }

        private sealed class WireReader(byte[] bytes)
        {
            private int position;
            private int count;
            internal bool End => position == bytes.Length;

            private ulong Varint()
            {
                ulong value = 0;
                for (int shift = 0; shift < 70; shift += 7)
                {
                    if (End)
                    {
                        throw new EndOfStreamException();
                    }
                    byte next = bytes[position++];
                    if (shift == 63 && next > 1)
                    {
                        throw new InvalidDataException("Settings varint overflow.");
                    }
                    value |= (ulong)(next & 127) << shift;
                    if ((next & 128) == 0)
                    {
                        return value;
                    }
                }
                throw new InvalidDataException("Invalid settings varint.");
            }

            internal WireField? Read()
            {
                if (End)
                {
                    return null;
                }
                if (++count > 100000)
                {
                    throw new InvalidDataException("Too many settings fields.");
                }
                ulong key = Varint();
                int tag = checked((int)(key >> 3));
                return tag == 0 ? throw new InvalidDataException("Settings tag zero is invalid.") : ReadPayload(tag, (int)(key & 7));
            }

            internal WireField ReadPayload(int tag, int wire)
            {
                if (wire == 0)
                {
                    return new WireField(tag, wire, Varint(), []);
                }
                int size = wire switch
                {
                    1 => 8,
                    2 => checked((int)Varint()),
                    5 => 4,
                    _ => throw new InvalidDataException($"Unsupported settings wire type {wire}.")
                };
                if (size > bytes.Length - position)
                {
                    throw new EndOfStreamException();
                }
                byte[] payload = bytes.AsSpan(position, size).ToArray();
                position += size;
                return new WireField(tag, wire, 0, payload);
            }
        }

        private static Type? NullableValue(Type type)
        {
            return type == typeof(bool?) ? typeof(bool) : type == typeof(CommonEnums.FileExtension?) ? typeof(CommonEnums.FileExtension) : null;
        }

        private static Type? CollectionItem(Type type)
        {
            return type == typeof(List<double>)
                ? typeof(double)
                : type == typeof(List<BevelCuttingType>)
                ? typeof(BevelCuttingType)
                : type == typeof(List<NestingShape>) ? typeof(NestingShape) : null;
        }

        private static WireKind LegacyKind(Type type)
        {
            return type == typeof(string) ? WireKind.String
                : type == typeof(double) ? WireKind.Double
                : type == typeof(float) ? WireKind.Single
                : type == typeof(bool) ? WireKind.Boolean
                : NullableValue(type) != null ? WireKind.Nullable
                : CollectionItem(type) != null ? WireKind.Collection
                : type == typeof(int) || type == typeof(long) ||
                type == typeof(CommonEnums.ELanguare) || type == typeof(CommonEnums.EMeasurementUnit) ||
                type == typeof(CommonEnums.EUITheme) || type == typeof(BevelCuttingType) ||
                type == typeof(CommonEnums.ERotationDirection) || type == typeof(CommonEnums.RulerStyle) ||
                type == typeof(CommonEnums.SheetPosition) || type == typeof(CommonEnums.CuttingStrategy) ||
                type == typeof(CommonEnums.AxisDirection) || type == typeof(CommonEnums.CommonCutType) ||
                type == typeof(CommonEnums.FileExtension)
                ? WireKind.Integer
                : type == typeof(Configuration) || type == typeof(ConfigMeasurementUnitConverter) ||
                type == typeof(PdfExportSettings) || type == typeof(SnapPointSettings) ||
                type == typeof(LoopSetting) || type == typeof(BevelSetting) ||
                type == typeof(OffsetShapeCadParam) || type == typeof(RoundCornerLinesInputValues) ||
                type == typeof(ChamferInputValues) || type == typeof(StepLinesInputValues) ||
                type == typeof(ScaleInputParam) || type == typeof(LeadSettings) ||
                type == typeof(NestingShape) || type == typeof(ExtraInfo) ||
                type == typeof(MarkingOptionSettingValue) || type == typeof(ConsumableCostInfo) ||
                factories.ContainsKey(type)
                ? WireKind.Message
                : throw new InvalidDataException($"Unsupported settings type '{type}'.");
        }

        private static bool ReferenceMember(Type type, int tag)
        {
            return (type == typeof(Configuration) && tag is 60 or 62 or 63 or 72 or 74 or 78 or 79 or 80 or 81 or 82 or 87 or 88 or 100 or 123) ||
                (type == typeof(SnapPointSettings) && tag == 15);
        }

        private sealed class OverrideDocument
        {
            public Dictionary<string, byte[]?> Values { get; set; } = [];
            public Dictionary<string, JsonElement> UnmigratedValues { get; set; } = [];
            public bool NeedsMigration { get; init; }
        }
    }

    internal sealed class ConfigurationSettingMember(int tag, string name, Type type, Func<object, object?> get, Action<object, object?> set)
    {
        internal int Tag { get; } = tag;
        internal string Name { get; } = name;
        internal Type Type { get; } = type;
        internal object? Get(object target)
        {
            return get(target);
        }

        internal void Set(object target, object? value)
        {
            set(target, value);
        }
    }
}
