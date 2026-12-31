using SteelsFab.CadCam.Shared.ImportExport;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class StandardPartLibHelper
    {
        public class PartLibParameter
        {
            public string Name { get; set; } = string.Empty;

            public string Value { get; set; } = string.Empty;
        }

        public class PartLibObject
        {
            public string Type { get; set; } = string.Empty;

            public List<PartLibParameter> Parameters { get; set; } = [];

            public PartLibParameter GetParamByName(string name)
            {
                return Parameters.First(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            }
        }

        public enum ObjectType
        {
            Circle = 1,
            CirclesOnOrbit,
            Arc,
            Line
        }

        public class PartLibShapeInput
        {
            public string InputName { get; set; } = string.Empty;

            public string InputDataType { get; set; } = string.Empty;

            public string InputValue { get; set; } = string.Empty;
        }

        public class PartLibShapeBlock
        {
            public string BlockName { get; set; } = string.Empty;

            public string BlockFunction { get; set; } = string.Empty;

            public List<string> BlockParameters { get; set; } = [];
        }

        public class PartLibShape
        {
            public string Name { get; set; } = string.Empty;

            public List<PartLibObject> LibObjects { get; set; } = [];

            public List<PartLibShapeInput> Inputs { get; set; } = [];

            public List<PartLibShapeBlock> Blocks { get; set; } = [];
        }

        public static PartLibShape ReadPart(Stream input)
        {
            PartLibShape template = DrawingJson.Deserialize<PartLibShape>(input);
            return template?.LibObjects is not { Count: > 0 } || template.Inputs.Count == 0 || template.Blocks.Count == 0
                ? throw new InvalidDataException("The standard part template is incomplete.")
                : template;
        }

        public static void WritePart(Stream output, PartLibShape template)
        {
            DrawingJson.Serialize(output, template);
        }
    }
}
