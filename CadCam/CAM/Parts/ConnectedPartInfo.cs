using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class ConnectedPartInfo : CommonCutPartInfo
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

        public ConnectedPartInfo(CAMShapeTool camshapeTool_0, Dictionary<IPartInfo, int> dictionary_0, List<CAMShapeTool> list_0, List<LineTool> list_1)
            : base(camshapeTool_0, dictionary_0)
        {
            _realCamShapes = list_0;
            _lines = list_1;
        }

        public override object Clone()
        {
            ConnectedPartInfo connectedPartInfo = base.Clone() as ConnectedPartInfo;
            connectedPartInfo.RealCamShapes = [.. _realCamShapes];
            connectedPartInfo.Lines = [.. _lines];
            return connectedPartInfo;
        }
    }
}
