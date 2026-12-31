using SteelsFab.Pipe.Geometry;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SteelsFab.Pipe.Editors
{
    internal sealed class PipeDraft
    {
        public int Version { get; set; } = 1;
        public bool IsConnection { get; set; }
        public int Editor { get; set; }
        public double[] Values { get; set; } = [];
        public List<VesselRadialPipes> Branches { get; set; } = [];
    }

    internal static partial class PipeDraftFile
    {

        internal static void Save(string path, PipeDraft draft)
        {
            if (draft == null || string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("A pipe draft and path are required.");
            }

            Validate(draft);
            string fullPath = Path.GetFullPath(path);
            _ = Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            string temporary = fullPath + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllText(temporary, JsonSerializer.Serialize(draft, PipeDraftJsonContext.Default.PipeDraft));
                if (File.Exists(fullPath))
                {
                    File.Replace(temporary, fullPath, null);
                }
                else
                {
                    File.Move(temporary, fullPath);
                }
            }
            finally
            {
                File.Delete(temporary);
            }
        }

        internal static PipeDraft Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("The pipe draft does not exist.", path);
            }

            PipeDraft draft;
            try
            {
                draft = JsonSerializer.Deserialize(File.ReadAllText(path), PipeDraftJsonContext.Default.PipeDraft)
                    ?? throw new InvalidDataException("The pipe draft is empty.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("The pipe draft is not valid JSON.", error);
            }
            Validate(draft);
            return draft;
        }

        private static void Validate(PipeDraft draft)
        {
            bool editorValid = draft.IsConnection ? draft.Editor is >= 0 and <= 3 : draft.Editor is >= 1 and <= 12;
            if (draft.Version != 1 || !editorValid || draft.Values == null || draft.Values.Length > 64 ||
                draft.Branches == null || draft.Branches.Count > 99 || draft.Branches.Any(branch =>
                    !Finite(branch.B) || !Finite(branch.C) || !Finite(branch.D) || !Finite(branch.Vz) || !Finite(branch.Ang)))
            {
                throw new InvalidDataException("The pipe draft contains unsupported or invalid values.");
            }

            if (draft.Values.Any(value => !Finite(value)))
            {
                throw new InvalidDataException("The pipe draft contains a non-finite dimension.");
            }

            static bool Finite(double value)
            {
                return !double.IsNaN(value) && !double.IsInfinity(value);
            }
        }
        [JsonSourceGenerationOptions(WriteIndented = true, IncludeFields = true)]
        [JsonSerializable(typeof(PipeDraft))]
        private sealed partial class PipeDraftJsonContext : JsonSerializerContext;

    }
}
