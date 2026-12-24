using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.ImportExport
{
    [Serializable]
    [ProtoContract]
    internal sealed class DxfLinePattern
    {
        private DxfLinePattern()
        {
        }

        internal DxfLinePattern(string name, double[] segments)
        {
            Name = name;
            Segments = segments;
        }

        [ProtoMember(1)]
        internal string Name { get; private set; } = string.Empty;

        [ProtoMember(2)]
        internal double[] Segments { get; private set; } = [];

        internal const string ByLayer = "BYLAYER";
        internal const string ByBlock = "BYBLOCK";
        internal const string Continuous = "CONTINUOUS";
    }
}
