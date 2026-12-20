using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    public partial class StandardPartLibHelper
    {
        [Serializable]
        [ProtoContract]
        public class PartLibParameter
        {
            [ProtoMember(1)]
            public string Name { get; set; }

            [ProtoMember(2)]
            public string Value { get; set; }
        }

        [Serializable]
        [ProtoContract]
        public class PartLibObject
        {
            [ProtoMember(1, AsReference = true)]
            private List<PartLibParameter> _parameters = new();

            [ProtoMember(2)]
            public string Type { get; set; }

            public List<PartLibParameter> Parameters
            {
                get
                {
                    return _parameters;
                }
                set
                {
                    _parameters = value;
                }
            }

            public PartLibParameter GetParamByName(string name)
            {
                return Parameters.First((PartLibParameter p) => p.Name.ToLowerInvariant() == name.ToLowerInvariant());
            }
        }

        public enum ObjectType
        {
            Circle = 1,
            CirclesOnOrbit,
            Arc,
            Line
        }

        [Serializable]
        [ProtoContract]
        public class PartLibShapeInput
        {
            [ProtoMember(1)]
            public string InputName { get; set; }

            [ProtoMember(2)]
            public string InputDataType { get; set; }

            [ProtoMember(3)]
            public string InputValue { get; set; }
        }

        [Serializable]
        [ProtoContract]
        public class PartLibShapeBlock
        {
            [ProtoMember(1)]
            public string BlockName { get; set; }

            [ProtoMember(2)]
            public string BlockFunction { get; set; }

            [ProtoMember(3, AsReference = true)]
            public List<string> BlockParameters { get; set; }
        }

        [Serializable]
        [ProtoContract]
        public class PartLibShape
        {
            [ProtoMember(1)]
            public string Name { get; set; }

            [ProtoMember(2, AsReference = true)]
            public List<PartLibObject> LibObjects { get; set; }

            [ProtoMember(3, AsReference = true)]
            public List<PartLibShapeInput> Inputs { get; set; }

            [ProtoMember(4, AsReference = true)]
            public List<PartLibShapeBlock> Blocks { get; set; }
        }

        public const string dtDouble = "double";

        public const string dtInt = "int";

        public static PartLibShape ReadPart(Stream input)
        {
            PartLibShape template = ProtobufDrawingFile.Read<PartLibShape>(input);
            if (template?.LibObjects is not { Count: > 0 } || template.Inputs == null || template.Blocks == null)
            {
                throw new InvalidDataException("The standard part template is incomplete.");
            }

            return template;
        }

        public static void WritePart(Stream output, PartLibShape template) => ProtobufDrawingFile.Write(output, template);
    }
}
