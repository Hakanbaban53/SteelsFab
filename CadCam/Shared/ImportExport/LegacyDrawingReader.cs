using SteelsCAM.CadCam.Shared.Core;
using Avalonia;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Formats.Nrbf;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace SteelsCAM.CadCam.Shared.ImportExport
{
    /// <summary>
    /// Reads drawings saved in the binary format that came before protobuf. The payload is decoded
    /// as data: only drawing types are created and no constructor named by the file is run.
    /// </summary>
    internal sealed class LegacyDrawingReader
    {
        private const BindingFlags DeclaredInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private static readonly HashSet<Type> SupportedCollections = [typeof(List<>), typeof(Dictionary<,>), typeof(HashSet<>),
            typeof(System.Collections.ObjectModel.Collection<>), typeof(KeyValuePair<,>), typeof(Nullable<>)];

        private static readonly HashSet<Type> SupportedValues = [typeof(string), typeof(object), typeof(decimal), typeof(DateTime),
            typeof(TimeSpan), typeof(Color), typeof(Point), typeof(PointF), typeof(Size), typeof(SizeF), typeof(Rectangle), typeof(RectangleF)];

        private readonly Dictionary<SerializationRecordId, object> objects = [];
        private readonly Queue<Action> contents = new();
        private readonly List<Action> hashedContents = [];
        private readonly List<object> created = [];

        private LegacyDrawingReader()
        {
        }

        public static object Read(Stream stream)
        {
            SerializationRecord root = NrbfDecoder.Decode(stream, leaveOpen: true);
            LegacyDrawingReader reader = new();
            object result = reader.Materialize(root);

            // Objects are created empty and filled from a queue, so that long chains do not recurse.
            while (reader.contents.TryDequeue(out Action? fill))
            {
                fill();
            }
            // Hash codes can depend on members, so these wait until every member has been read.
            reader.hashedContents.ForEach(add => add());
            for (int index = reader.created.Count - 1; index >= 0; index--)
            {
                RunCallbacks<OnDeserializedAttribute>(reader.created[index]);
            }
            return result;
        }

        private object? Value(object? raw)
        {
            return raw is SerializationRecord record ? Materialize(record) : raw;
        }

        private object Materialize(SerializationRecord record)
        {
            if (record is PrimitiveTypeRecord primitive)
            {
                return primitive.Value;
            }
            if (objects.TryGetValue(record.Id, out object? existing))
            {
                return existing;
            }
            Type type = Resolve(record);
            return record switch
            {
                ArrayRecord array => ReadArray(array, type),
                ClassRecord instance when type.IsEnum => Enum.ToObject(type, instance.GetRawValue("value__")!),
                ClassRecord instance when type == typeof(LegacyDrawingFont) => ReadFont(instance),
                ClassRecord instance => ReadObject(instance, type),
                _ => throw new SerializationException($"Unsupported drawing record {record.RecordType}.")
            };
        }

        private static Type Resolve(SerializationRecord record)
        {
            string name = record.TypeName.FullName;
            string assembly = record.TypeName.AssemblyName?.FullName ?? typeof(object).Assembly.FullName!;
            Type? type = LegacyDrawingBinder.BindToType(assembly, name)
                ?? Type.GetType($"{name}, {assembly}", WithoutVersion, typeResolver: null, throwOnError: false);
            return type is not null && IsDrawingData(type)
                ? type
                : throw new SerializationException($"Unsupported drawing type {name}.");
        }

        private static Assembly WithoutVersion(AssemblyName name)
        {
            return Assembly.Load(new AssemblyName(name.Name!));
        }

        private static bool IsDrawingData(Type type)
        {
            if (type.IsArray)
            {
                return IsDrawingData(type.GetElementType()!);
            }
            if (type.IsGenericType && SupportedCollections.Contains(type.GetGenericTypeDefinition()))
            {
                return type.GetGenericArguments().All(IsDrawingData);
            }
            if (type.IsPrimitive || type.IsEnum || SupportedValues.Contains(type))
            {
                return true;
            }
            // Interfaces and base classes only appear as element types of a collection.
            return type.Assembly == typeof(LegacyDrawingReader).Assembly
                && !typeof(Delegate).IsAssignableFrom(type)
                && !typeof(AvaloniaObject).IsAssignableFrom(type);
        }

        private Array ReadArray(ArrayRecord record, Type type)
        {
            if (record is not SZArrayRecord<SerializationRecord> records)
            {
                Array values = record.GetArray(type);
                objects[record.Id] = values;
                return values;
            }
            SerializationRecord?[] items = records.GetArray();
            Array array = Array.CreateInstanceFromArrayType(type, items.Length);
            objects[record.Id] = array;
            contents.Enqueue(() =>
            {
                for (int index = 0; index < items.Length; index++)
                {
                    array.SetValue(Value(items[index]), index);
                }
            });
            return array;
        }

        private LegacyDrawingFont ReadFont(ClassRecord record)
        {
            object? style = Value(record.GetRawValue("Style"));
            if (style is not CadFontStyle fontStyle)
            {
                throw new SerializationException("Unsupported drawing font.");
            }
            string name = record.GetString("Name") ?? throw new SerializationException("Unsupported drawing font.");
            LegacyDrawingFont font = new(new CadFont(name, record.GetSingle("Size"), fontStyle));
            objects[record.Id] = font;
            return font;
        }

        private object ReadObject(ClassRecord record, Type type)
        {
            if (type == typeof(object))
            {
                return objects[record.Id] = new object();
            }
            if (type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(Dictionary<,>) || type.GetGenericTypeDefinition() == typeof(HashSet<>)))
            {
                return ReadHashed(record, type);
            }
            object instance = RuntimeHelpers.GetUninitializedObject(type);
            if (type.IsValueType)
            {
                // A structure is copied where it is used, so it has to be complete first.
                ReadMembers(record, instance);
                return instance;
            }
            objects[record.Id] = instance;
            created.Add(instance);
            RunCallbacks<OnDeserializingAttribute>(instance);
            contents.Enqueue(() => ReadMembers(record, instance));
            return instance;
        }

        private object ReadHashed(ClassRecord record, Type type)
        {
            bool dictionary = type.GetGenericTypeDefinition() == typeof(Dictionary<,>);
            object collection = Activator.CreateInstance(type)!;
            objects[record.Id] = collection;
            // The member is left out when the collection was empty.
            string member = dictionary ? "KeyValuePairs" : "Elements";
            if (!record.HasMember(member) || Value(record.GetRawValue(member)) is not Array items)
            {
                return collection;
            }
            MethodInfo add = type.GetMethod("Add")!;
            hashedContents.Add(() =>
            {
                foreach (object item in items)
                {
                    _ = add.Invoke(collection, dictionary
                        ? [item.GetType().GetProperty("Key")!.GetValue(item), item.GetType().GetProperty("Value")!.GetValue(item)]
                        : [item]);
                }
            });
            return collection;
        }

        private void ReadMembers(ClassRecord record, object instance)
        {
            Dictionary<string, FieldInfo> fields = Fields(instance.GetType());
            foreach (string member in record.MemberNames)
            {
                // A member of a base class can carry the name of that class before a plus sign.
                // Members that no longer exist are passed over.
                if (fields.TryGetValue(member, out FieldInfo? field)
                    || fields.TryGetValue(member[(member.IndexOf('+', StringComparison.Ordinal) + 1)..], out field))
                {
                    field.SetValue(instance, Value(record.GetRawValue(member)));
                }
            }
        }

        private static Dictionary<string, FieldInfo> Fields(Type type)
        {
            Dictionary<string, FieldInfo> fields = new(StringComparer.Ordinal);
            for (Type? current = type; current is not null && current != typeof(object) && current != typeof(ValueType); current = current.BaseType)
            {
                foreach (FieldInfo field in current.GetFields(DeclaredInstance).Where(field => !field.IsDefined(typeof(NonSerializedAttribute), inherit: false)))
                {
                    foreach (string name in Names(current, field))
                    {
                        _ = fields.TryAdd(name, field);
                        _ = fields.TryAdd($"{current.Name}+{name}", field);
                    }
                }
            }
            return fields;
        }

        /// <summary>The field's own name, followed by the names it was saved under before a rename.</summary>
        private static IEnumerable<string> Names(Type type, FieldInfo field)
        {
            yield return field.Name;
            const string suffix = ">k__BackingField";
            bool automatic = field.Name.EndsWith(suffix, StringComparison.Ordinal);
            MemberInfo member = automatic ? type.GetProperty(field.Name[1..^suffix.Length], DeclaredInstance)! : field;
            foreach (LegacyNameAttribute legacy in member.GetCustomAttributes<LegacyNameAttribute>())
            {
                // An automatic property may replace either a field or another automatic property.
                yield return legacy.Name;
                if (automatic)
                {
                    yield return $"<{legacy.Name}{suffix}";
                }
            }
        }

        private static void RunCallbacks<T>(object instance) where T : Attribute
        {
            Stack<Type> hierarchy = new();
            for (Type? current = instance.GetType(); current is not null; current = current.BaseType)
            {
                hierarchy.Push(current);
            }
            foreach (MethodInfo method in hierarchy.SelectMany(type => type.GetMethods(DeclaredInstance)).Where(method => method.IsDefined(typeof(T), inherit: false)))
            {
                _ = method.Invoke(instance, [default(StreamingContext)]);
            }
        }
    }

    /// <summary>A name that binary drawings used for a member before it was renamed.</summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
    internal sealed class LegacyNameAttribute(string name) : Attribute
    {
        public string Name { get; } = name;
    }
}
