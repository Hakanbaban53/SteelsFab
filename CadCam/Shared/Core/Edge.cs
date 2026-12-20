using System;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class Edge
    {
        [ProtoMember(1)]
        private RectangleF mBoundingBox = RectangleF.Null;

        [ProtoMember(2, AsReference = true)]
        private LWBoundingBox mlwBoundingBox;

        [ProtoMember(3)]
        public UnitPoint StartPoint { get; set; }

        [ProtoMember(4)]
        public UnitPoint EndPoint { get; set; }

        public RectangleF BoundingBox
        {
            get
            {
                if (mBoundingBox.IsNull)
                {
                    mBoundingBox = ScreenUtils.GetRect(StartPoint, EndPoint);
                }
                return mBoundingBox;
            }
        }

        public LWBoundingBox LWBoundingBox
        {
            get
            {
                if (mlwBoundingBox == null)
                {
                    mlwBoundingBox = LWBoundingBox.GetLWBoundingBox(BoundingBox);
                }
                return mlwBoundingBox;
            }
        }

        public void Add(UnitPoint unitPoint_0)
        {
            StartPoint = StartPoint.Add(unitPoint_0);
            EndPoint = EndPoint.Add(unitPoint_0);
        }
    }
}
