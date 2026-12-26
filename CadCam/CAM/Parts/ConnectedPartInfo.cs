using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Parts
{
    [ProtoContract]
    internal class ConnectedPartInfo : CommonCutPartInfo
    {
        [field: ProtoMember(1, AsReference = true)]
        [LegacyName("_lines")]
        public List<LineTool> Lines { get; set; } = [];

        [field: ProtoMember(2, AsReference = true)]
        [LegacyName("_realCamShapes")]
        public List<CAMShapeTool> RealCamShapes { get; set; } = [];

        public ConnectedPartInfo()
        {
        }

        public ConnectedPartInfo(CAMShapeTool camshapeTool0, Dictionary<IPartInfo, int> dictionary, List<CAMShapeTool> realCamShapes, List<LineTool> lines)
            : base(camshapeTool0, dictionary)
        {
            RealCamShapes = realCamShapes;
            Lines = lines;
        }

        public override object Clone()
        {
            ConnectedPartInfo connectedPartInfo = (ConnectedPartInfo)base.Clone();
            connectedPartInfo.RealCamShapes = [.. RealCamShapes];
            connectedPartInfo.Lines = [.. Lines];
            return connectedPartInfo;
        }
    }
}
