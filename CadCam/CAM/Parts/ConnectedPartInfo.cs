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

        public ConnectedPartInfo(CAMShapeTool camshapeTool0, Dictionary<IPartInfo, int> dictionary0, List<CAMShapeTool> list0, List<LineTool> list1)
            : base(camshapeTool0, dictionary0)
        {
            RealCamShapes = list0;
            Lines = list1;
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
