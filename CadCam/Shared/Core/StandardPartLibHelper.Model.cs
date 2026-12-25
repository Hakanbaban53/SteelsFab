using SteelsFab.CadCam.Shared.ImportExport;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class StandardPartLibHelper
    {
        [ProtoContract]
        public class PartLibParameter
        {
            [ProtoMember(1)]
            public string Name { get; set; } = string.Empty;

            [ProtoMember(2)]
            public string Value { get; set; } = string.Empty;
        }

        [ProtoContract]
        public class PartLibObject
        {
            [ProtoMember(2)]
            public string Type { get; set; } = string.Empty;

            [field: ProtoMember(1, AsReference = true)]
            [LegacyName("_parameters")]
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

        [ProtoContract]
        public class PartLibShapeInput
        {
            [ProtoMember(1)]
            public string InputName { get; set; } = string.Empty;

            [ProtoMember(2)]
            public string InputDataType { get; set; } = string.Empty;

            [ProtoMember(3)]
            public string InputValue { get; set; } = string.Empty;
        }

        [ProtoContract]
        public class PartLibShapeBlock
        {
            [ProtoMember(1)]
            public string BlockName { get; set; } = string.Empty;

            [ProtoMember(2)]
            public string BlockFunction { get; set; } = string.Empty;

            [ProtoMember(3, AsReference = true)]
            public List<string> BlockParameters { get; set; } = [];
        }

        [ProtoContract]
        public class PartLibShape
        {
            [ProtoMember(1)]
            public string Name { get; set; } = string.Empty;

            [ProtoMember(2, AsReference = true)]
            public List<PartLibObject> LibObjects { get; set; } = [];

            [ProtoMember(3, AsReference = true)]
            public List<PartLibShapeInput> Inputs { get; set; } = [];

            [ProtoMember(4, AsReference = true)]
            public List<PartLibShapeBlock> Blocks { get; set; } = [];
        }

        public const string dtDouble = "double";

        public const string dtInt = "int";

        public static PartLibShape ReadPart(Stream input)
        {
            PartLibShape template = ProtobufDrawingFile.Read<PartLibShape>(input);
            return template?.LibObjects is not { Count: > 0 } || template.Inputs.Count == 0 || template.Blocks.Count == 0
                ? throw new InvalidDataException("The standard part template is incomplete.")
                : template;
        }

        public static void WritePart(Stream output, PartLibShape template)
        {
            ProtobufDrawingFile.Write(output, template);
        }
    }
}
