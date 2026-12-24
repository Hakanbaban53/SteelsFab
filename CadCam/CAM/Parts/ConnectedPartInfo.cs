using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    internal class ConnectedPartInfo : CommonCutPartInfo
    {
        [ProtoMember(1, AsReference = true)]
        private List<LineTool> _lines = [];

        [ProtoMember(2, AsReference = true)]
        private List<CAMShapeTool> _realCamShapes = [];

        public List<LineTool> Lines
        {
            get => _lines; set => _lines = value;
        }

        public List<CAMShapeTool> RealCamShapes
        {
            get => _realCamShapes; set => _realCamShapes = value;
        }

        public ConnectedPartInfo()
        {
        }

        public ConnectedPartInfo(CAMShapeTool camshapeTool0, Dictionary<IPartInfo, int> dictionary0, List<CAMShapeTool> list0, List<LineTool> list1)
            : base(camshapeTool0, dictionary0)
        {
            _realCamShapes = list0;
            _lines = list1;
        }

        public override object Clone()
        {
            ConnectedPartInfo connectedPartInfo = (ConnectedPartInfo)base.Clone();
            connectedPartInfo.RealCamShapes = [.. _realCamShapes];
            connectedPartInfo.Lines = [.. _lines];
            return connectedPartInfo;
        }
    }
}
