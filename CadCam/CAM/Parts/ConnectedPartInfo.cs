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
        private List<LineTool> _lines = new();

        [ProtoMember(2, AsReference = true)]
        private List<CAMShapeTool> _realCamShapes = new();

        public List<LineTool> Lines
        {
            get
            {
                return _lines;
            }
            set
            {
                _lines = value;
            }
        }

        public List<CAMShapeTool> RealCamShapes
        {
            get
            {
                return _realCamShapes;
            }
            set
            {
                _realCamShapes = value;
            }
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
            connectedPartInfo.RealCamShapes = new List<CAMShapeTool>();
            connectedPartInfo.RealCamShapes.AddRange(_realCamShapes);
            connectedPartInfo.Lines = new List<LineTool>();
            connectedPartInfo.Lines.AddRange(_lines);
            return connectedPartInfo;
        }
    }
}
