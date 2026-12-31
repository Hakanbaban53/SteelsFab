using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.ImportExport
{
    /// <summary>Versioned, allowlisted graph storage, preserving shared objects and cycles without reflection.</summary>
    internal static partial class DrawingJson
    {
        private const string FormatName = "SteelsFab.Json";
        private const int FormatVersion = 1;
        private static readonly Dictionary<Type, DrawingCodec> codecs = [];
        private static readonly Dictionary<string, DrawingCodec> names = new(StringComparer.Ordinal);

        static DrawingJson()
        {
            RegisterScalar<bool>("bool", value => value ? "true" : "false", bool.Parse);
            RegisterScalar<short>("int16", value => value.ToString(CultureInfo.InvariantCulture),
                value => short.Parse(value, CultureInfo.InvariantCulture));
            RegisterScalar<int>("int32", value => value.ToString(CultureInfo.InvariantCulture),
                value => int.Parse(value, CultureInfo.InvariantCulture));
            RegisterScalar<long>("int64", value => value.ToString(CultureInfo.InvariantCulture),
                value => long.Parse(value, CultureInfo.InvariantCulture));
            RegisterScalar<float>("float32", value => value.ToString("R", CultureInfo.InvariantCulture),
                value => float.Parse(value, CultureInfo.InvariantCulture));
            RegisterScalar<double>("float64", value => value.ToString("R", CultureInfo.InvariantCulture),
                value => double.Parse(value, CultureInfo.InvariantCulture));
            RegisterScalar<string>("string", value => value, value => value);
            RegisterScalar<System.Drawing.Color>("color",
                value => value.IsEmpty ? "empty" : value.IsNamedColor ? "name:" + value.Name
                    : "argb:" + value.ToArgb().ToString(CultureInfo.InvariantCulture),
                value => value == "empty" ? System.Drawing.Color.Empty
                    : value.StartsWith("name:", StringComparison.Ordinal) ? System.Drawing.Color.FromName(value[5..])
                    : System.Drawing.Color.FromArgb(int.Parse(value.AsSpan(5), CultureInfo.InvariantCulture)));
            RegisterScalar<System.Drawing.SizeF>("sheet-size",
                value => value.Width.ToString("R", CultureInfo.InvariantCulture) + "|" + value.Height.ToString("R", CultureInfo.InvariantCulture),
                value =>
                {
                    string[] dimensions = value.Split('|');
                    return dimensions.Length != 2 ? throw new InvalidDataException("Invalid sheet size.")
                        : new System.Drawing.SizeF(float.Parse(dimensions[0], CultureInfo.InvariantCulture),
                            float.Parse(dimensions[1], CultureInfo.InvariantCulture));
                });
            RegisterContracts();
        }

        static partial void RegisterContracts();

        internal static byte[] Encode(object? value)
        {
            using MemoryStream stream = new();
            Serialize(stream, value);
            return stream.ToArray();
        }

        internal static object? Decode(byte[] bytes)
        {
            using MemoryStream stream = new(bytes, writable: false);
            return Deserialize<object>(stream);
        }

        internal static T DeepClone<T>(T value)
        {
            using MemoryStream stream = new();
            Serialize(stream, value);
            stream.Position = 0;
            return Deserialize<T>(stream);
        }

        internal static void Serialize<T>(Stream stream, T value)
        {
            ArgumentNullException.ThrowIfNull(stream);
            GraphWriter writer = new();
            DrawingDocument document = new()
            {
                Format = FormatName,
                Version = FormatVersion,
                Root = writer.Value(value, typeof(T)),
                Objects = writer.Objects
            };
            JsonSerializer.Serialize(stream, document, DrawingJsonContext.Default.DrawingDocument);
        }

        /// <summary>Writes the same document gzip-compressed. Sheets repeat many member names and coordinates.</summary>
        internal static void SerializeCompressed<T>(Stream stream, T value)
        {
            using GZipStream compressed = new(stream, CompressionLevel.Optimal, leaveOpen: true);
            Serialize(compressed, value);
        }

        /// <summary>Reads plain or compressed documents, recognized by the gzip signature.</summary>
        internal static T Deserialize<T>(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            if (!stream.CanSeek)
            {
                using MemoryStream copy = new();
                stream.CopyTo(copy);
                copy.Position = 0;
                return Deserialize<T>(copy);
            }
            try
            {
                long start = stream.Position;
                Span<byte> signature = stackalloc byte[2];
                _ = stream.ReadAtLeast(signature, signature.Length, throwOnEndOfStream: false);
                bool compressed = signature is [0x1F, 0x8B];
                stream.Position = start;
                using GZipStream? unpacked = compressed ? new(stream, CompressionMode.Decompress, leaveOpen: true) : null;
                DrawingDocument document = JsonSerializer.Deserialize(unpacked ?? stream, DrawingJsonContext.Default.DrawingDocument)
                    ?? throw new InvalidDataException("The drawing is empty.");
                if (document.Format != FormatName || document.Version != FormatVersion || document.Root == null
                    || document.Objects == null)
                {
                    throw new InvalidDataException(LocalizedText.GetRequired("Drawing.UnsupportedNativeFormat"));
                }
                GraphReader reader = new(document.Objects);
                object? result = reader.Value(document.Root);
                reader.Complete();
                return result is T typed ? typed
                    : result == null && default(T) == null ? default!
                    : throw new InvalidDataException("The document contains a different kind of record.");
            }
            catch (Exception error) when (error is JsonException or InvalidDataException or FormatException or OverflowException
                or InvalidCastException or KeyNotFoundException or ArgumentException)
            {
                throw new InvalidDataException(LocalizedText.GetRequired("Drawing.UnsupportedNativeFormat"), error);
            }
        }

        internal static IReadOnlyList<DrawingMember> Members(Type type)
        {
            return GetCodec(type).Members;
        }

        internal static IEnumerable<Type> StoredObjectTypes =>
            codecs.Values.Where(codec => codec.Format == null && codec.Enumerate == null && codec.Entries == null)
                .Select(codec => codec.Type);

        internal static object Create(Type type)
        {
            return GetCodec(type).Create(new DrawingNode());
        }

        internal static object ParseScalar(Type type, string text)
        {
            DrawingCodec codec = GetCodec(type);
            return codec.Parse != null ? codec.Parse(text) : throw new InvalidDataException("The setting is not a scalar.");
        }

        internal static object CreateCollection(Type type, IReadOnlyList<object?> values)
        {
            DrawingCodec codec = GetCodec(type);
            object collection = codec.Create(new DrawingNode { Items = [.. values.Select(_ => new DrawingValue())] });
            if (codec.Fill == null)
            {
                throw new InvalidDataException("The setting is not a collection.");
            }
            codec.Fill(collection, values);
            return collection;
        }

        private static DrawingCodec GetCodec(Type type)
        {
            return codecs.TryGetValue(type, out DrawingCodec? codec) ? codec
                : throw new InvalidDataException("Unsupported drawing record: " + type.FullName);
        }

        private static void Add(DrawingCodec codec)
        {
            codecs.Add(codec.Type, codec);
            names.Add(codec.Name, codec);
        }

        private static void ValidateReadOnly(object? current, object? stored)
        {
            if (!ReferenceEquals(current, stored) && !Equals(current, stored))
            {
                throw new InvalidDataException("The document contains inconsistent read-only drawing data.");
            }
        }

        private static void RegisterScalar<T>(string name, Func<T, string> format, Func<string, T> parse) where T : notnull
        {
            Add(new DrawingCodec(typeof(T), name, _ => throw new InvalidDataException("A scalar has no object record."))
            {
                Format = value => format((T)value),
                Parse = text => parse(text)
            });
        }

        private static void RegisterObject<T>(string name, Func<T> create, DrawingMember[] members,
            Action<object>? before = null, Action<object>? after = null, Action<object>? initialize = null) where T : notnull
        {
            Add(new DrawingCodec(typeof(T), name, _ => create())
            {
                Members = members,
                Before = before,
                After = after,
                Initialize = initialize
            });
        }

        private static void RegisterCollection<TCollection, TItem>(string name, Func<int, TCollection> create,
            Func<TCollection, IEnumerable<TItem>> enumerate, Action<TCollection, IReadOnlyList<object?>> fill)
            where TCollection : notnull
        {
            Add(new DrawingCodec(typeof(TCollection), name, node => create(node.Items?.Count ?? 0))
            {
                Enumerate = value => enumerate((TCollection)value).Select(item => (object?)item),
                ItemType = typeof(TItem),
                Fill = (collection, values) => fill((TCollection)collection, values)
            });
        }

        private static void RegisterDictionary<TMap, TKey, TValue>(string name, Func<TMap> create,
            Func<TMap, IEnumerable<KeyValuePair<TKey, TValue>>> enumerate, Action<TMap, TKey, TValue> add)
            where TMap : notnull
        {
            Add(new DrawingCodec(typeof(TMap), name, _ => create())
            {
                Entries = value => enumerate((TMap)value).Select(pair => new KeyValuePair<object?, object?>(pair.Key, pair.Value)),
                KeyType = typeof(TKey),
                ItemType = typeof(TValue),
                AddEntry = (map, key, value) => add((TMap)map, (TKey)key!, (TValue)value!)
            });
        }

        private sealed class GraphWriter
        {
            private readonly Dictionary<object, int> references = new(ReferenceEqualityComparer.Instance);
            private int depth;
            internal List<DrawingNode> Objects { get; } = [];

            internal DrawingValue Value(object? value, Type declaredType)
            {
                if (value == null)
                {
                    return new DrawingValue();
                }
                if (!codecs.TryGetValue(value.GetType(), out DrawingCodec? codec))
                {
                    codec = GetCodec(declaredType);
                }
                if (codec.Format != null)
                {
                    return new DrawingValue { Type = codec.Name, Text = codec.Format(value) };
                }
                if (references.TryGetValue(value, out int reference))
                {
                    return new DrawingValue { Reference = reference };
                }
                if (++depth > 1024)
                {
                    throw new InvalidDataException("The drawing graph is too deeply nested.");
                }
                DrawingNode node = new() { Id = Objects.Count + 1, Type = codec.Name };
                references.Add(value, node.Id);
                Objects.Add(node);
                codec.Before?.Invoke(value);
                if (codec.Entries != null)
                {
                    node.Entries = [.. codec.Entries(value).Select(pair => new DrawingEntry
                    {
                        Key = Value(pair.Key, codec.KeyType!),
                        Value = Value(pair.Value, codec.ItemType!)
                    })];
                }
                else if (codec.Enumerate != null)
                {
                    node.Items = [.. codec.Enumerate(value).Select(item => Value(item, codec.ItemType!))];
                }
                else
                {
                    node.Fields = codec.Members.ToDictionary(member => member.Key,
                        member => Value(member.Get(value), member.Type), StringComparer.Ordinal);
                }
                depth--;
                return new DrawingValue { Reference = node.Id };
            }
        }

        private sealed class GraphReader
        {
            private readonly IReadOnlyList<DrawingNode> nodes;
            private readonly DrawingCodec[] contracts;
            private readonly object[] objects;
            private readonly byte[] states;
            private int depth;

            internal GraphReader(IReadOnlyList<DrawingNode> nodes)
            {
                this.nodes = nodes;
                contracts = new DrawingCodec[nodes.Count];
                objects = new object[nodes.Count];
                states = new byte[nodes.Count];
                for (int index = 0; index < nodes.Count; index++)
                {
                    DrawingNode node = nodes[index];
                    if (node == null || node.Id != index + 1 || node.Type == null || !names.TryGetValue(node.Type, out DrawingCodec? codec)
                        || codec.Format != null)
                    {
                        throw new InvalidDataException("Invalid drawing object identifier or type.");
                    }
                    contracts[index] = codec;
                    objects[index] = codec.Create(node);
                    codec.Initialize?.Invoke(objects[index]);
                }
            }

            internal object? Value(DrawingValue value)
            {
                if (value == null)
                {
                    throw new InvalidDataException("Invalid null drawing value.");
                }
                if (value.Reference is { } reference)
                {
                    if (reference < 1 || reference > nodes.Count || value.Type != null || value.Text != null)
                    {
                        throw new InvalidDataException("Invalid drawing reference.");
                    }
                    Populate(reference - 1);
                    return objects[reference - 1];
                }
                return value.Type == null
                    ? value.Text == null ? null : throw new InvalidDataException("An untyped drawing value is invalid.")
                    : names.TryGetValue(value.Type, out DrawingCodec? codec) && codec.Parse != null && value.Text != null
                        ? codec.Parse(value.Text) : throw new InvalidDataException("Unsupported drawing scalar.");
            }

            private void Populate(int index)
            {
                if (states[index] != 0)
                {
                    return;
                }
                if (++depth > 1024)
                {
                    throw new InvalidDataException("The drawing graph is too deeply nested.");
                }
                states[index] = 1;
                DrawingCodec codec = contracts[index];
                DrawingNode node = nodes[index];
                object target = objects[index];
                if (codec.AddEntry != null)
                {
                    if (node.Entries == null || node.Items != null || node.Fields != null)
                    {
                        throw new InvalidDataException("Invalid drawing dictionary.");
                    }
                    foreach (DrawingEntry entry in node.Entries)
                    {
                        if (entry == null)
                        {
                            throw new InvalidDataException("Invalid null drawing dictionary entry.");
                        }
                        codec.AddEntry(target, Value(entry.Key), Value(entry.Value));
                    }
                }
                else if (codec.Fill != null)
                {
                    if (node.Items == null || node.Entries != null || node.Fields != null)
                    {
                        throw new InvalidDataException("Invalid drawing collection.");
                    }
                    codec.Fill(target, [.. node.Items.Select(Value)]);
                }
                else
                {
                    if (node.Fields == null || node.Items != null || node.Entries != null
                        || node.Fields.Count != codec.Members.Length)
                    {
                        throw new InvalidDataException("The drawing contains missing or unsupported fields.");
                    }
                    foreach (DrawingMember member in codec.Members)
                    {
                        member.Set(target, Value(node.Fields[member.Key]));
                    }
                }
                states[index] = 2;
                depth--;
            }

            internal void Complete()
            {
                for (int index = 0; index < nodes.Count; index++)
                {
                    if (states[index] != 2)
                    {
                        throw new InvalidDataException("The drawing contains an unreachable object.");
                    }
                }
                for (int index = nodes.Count - 1; index >= 0; index--)
                {
                    contracts[index].After?.Invoke(objects[index]);
                }
            }
        }

        private sealed class DrawingCodec(Type type, string name, Func<DrawingNode, object> create)
        {
            internal Type Type { get; } = type;
            internal string Name { get; } = name;
            internal Func<DrawingNode, object> Create { get; } = create;
            internal DrawingMember[] Members { get; init; } = [];
            internal Action<object>? Before { get; init; }
            internal Action<object>? After { get; init; }
            internal Action<object>? Initialize { get; init; }
            internal Func<object, string>? Format { get; init; }
            internal Func<string, object>? Parse { get; init; }
            internal Type? KeyType { get; init; }
            internal Type? ItemType { get; init; }
            internal Func<object, IEnumerable<object?>>? Enumerate { get; init; }
            internal Action<object, IReadOnlyList<object?>>? Fill { get; init; }
            internal Func<object, IEnumerable<KeyValuePair<object?, object?>>>? Entries { get; init; }
            internal Action<object, object?, object?>? AddEntry { get; init; }
        }
    }

    internal sealed class DrawingMember(int tag, string name, string key, Type type, Func<object, object?> get, Action<object, object?> set)
    {
        internal int Tag { get; } = tag;
        internal string Name { get; } = name;
        internal string Key { get; } = key;
        internal Type Type { get; } = type;
        internal Func<object, object?> Get { get; } = get;
        internal Action<object, object?> Set { get; } = set;
    }

    internal sealed class DrawingDocument
    {
        public string? Format { get; set; }
        public int Version { get; set; }
        public DrawingValue? Root { get; set; }
        public List<DrawingNode> Objects { get; set; } = [];
    }

    internal sealed class DrawingNode
    {
        public int Id { get; set; }
        public string? Type { get; set; }
        public Dictionary<string, DrawingValue>? Fields { get; set; }
        public List<DrawingValue>? Items { get; set; }
        public List<DrawingEntry>? Entries { get; set; }
    }

    internal sealed class DrawingValue
    {
        public int? Reference { get; set; }
        public string? Type { get; set; }
        public string? Text { get; set; }
    }

    internal sealed class DrawingEntry
    {
        public DrawingValue Key { get; set; } = new();
        public DrawingValue Value { get; set; } = new();
    }

    [JsonSourceGenerationOptions(DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow)]
    [JsonSerializable(typeof(DrawingDocument))]
    internal sealed partial class DrawingJsonContext : JsonSerializerContext
    {
    }
}
