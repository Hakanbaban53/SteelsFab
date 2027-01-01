using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal static partial class DrawingJson
    {
        private const int LongestSharedName = 256;
        // Collected here first, so a record with dozens of fields does not grow its own list step by step.
        [ThreadStatic]
        private static List<KeyValuePair<string, DrawingValue>>? fieldBuffer;
        private static readonly string?[] sharedNames = new string?[4096];

        /// <summary>A sheet repeats a few hundred type and field names millions of times, so the last name in each slot is reused.</summary>
        private static string? ReadName(ref Utf8JsonReader reader)
        {
            if (reader.TokenType is not (JsonTokenType.PropertyName or JsonTokenType.String)
                || reader.HasValueSequence || reader.ValueSpan.Length > LongestSharedName)
            {
                return reader.GetString();
            }
            Span<char> buffer = stackalloc char[LongestSharedName];
            ReadOnlySpan<char> name = buffer[..reader.CopyString(buffer)];
            ref string? slot = ref sharedNames[string.GetHashCode(name, StringComparison.Ordinal) & (sharedNames.Length - 1)];
            string? shared = slot;
            return shared != null && name.SequenceEqual(shared) ? shared : slot = name.ToString();
        }

        internal sealed class NameConverter : JsonConverter<string?>
        {
            public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                return ReadName(ref reader);
            }

            public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
            {
                throw new NotSupportedException();
            }
        }

        internal sealed class ValueConverter : JsonConverter<DrawingValue>
        {
            public override DrawingValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                return ReadValue(ref reader);
            }

            public override void Write(Utf8JsonWriter writer, DrawingValue value, JsonSerializerOptions options)
            {
                throw new NotSupportedException();
            }
        }

        internal sealed class FieldsConverter : JsonConverter<KeyValuePair<string, DrawingValue>[]>
        {
            public override KeyValuePair<string, DrawingValue>[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                RequireObject(ref reader);
                List<KeyValuePair<string, DrawingValue>> fields = fieldBuffer ??= [];
                fields.Clear();
                while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                {
                    string key = ReadName(ref reader)!;
                    _ = reader.Read();
                    fields.Add(new(key, ReadValue(ref reader)));
                }
                return [.. fields];
            }

            public override void Write(Utf8JsonWriter writer, KeyValuePair<string, DrawingValue>[] value, JsonSerializerOptions options)
            {
                throw new NotSupportedException();
            }
        }

        private static DrawingValue ReadValue(ref Utf8JsonReader reader)
        {
            RequireObject(ref reader);
            int? reference = null;
            string? type = null;
            string? text = null;
            (bool Reference, bool Type, bool Text) seen = default;
            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                if (reader.ValueTextEquals("Reference"u8) && !seen.Reference)
                {
                    seen.Reference = reader.Read();
                    reference = reader.TokenType == JsonTokenType.Null ? null : reader.GetInt32();
                }
                else if (reader.ValueTextEquals("Type"u8) && !seen.Type)
                {
                    seen.Type = reader.Read();
                    type = ReadName(ref reader);
                }
                else if (reader.ValueTextEquals("Text"u8) && !seen.Text)
                {
                    seen.Text = reader.Read();
                    text = reader.GetString();
                }
                else
                {
                    throw new JsonException("Unknown or repeated drawing value property.");
                }
            }
            return new DrawingValue(reference, type, text);
        }

        private static void RequireObject(ref Utf8JsonReader reader)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException("A drawing record must be an object.");
            }
        }
    }
}
