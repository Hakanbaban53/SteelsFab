using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class Edge
    {
        [ProtoMember(1)]
        private RectangleF mBoundingBox = RectangleF.Null;

        [ProtoMember(2, AsReference = true)]
        private LWBoundingBox? mlwBoundingBox;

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
                mlwBoundingBox ??= LWBoundingBox.GetLWBoundingBox(BoundingBox);
                return mlwBoundingBox;
            }
        }

        public void Add(UnitPoint unitPoint0)
        {
            StartPoint = StartPoint.Add(unitPoint0);
            EndPoint = EndPoint.Add(unitPoint0);
        }
    }
}
