using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class LWBoundingBox
    {
        [ProtoMember(1)]
        public double Left { get; set; }

        [ProtoMember(2)]
        public double Top { get; set; }

        [ProtoMember(3)]
        public double Right { get; set; }

        [ProtoMember(4)]
        public double Bottom { get; set; }

        public static LWBoundingBox GetLWBoundingBox(RectangleF rectangleF0)
        {
            rectangleF0.Inflate(2.0, 2.0);
            LWBoundingBox lWBoundingBox = new()
            {
                Left = rectangleF0.Left,
                Top = rectangleF0.Top,
                Right = rectangleF0.Right,
                Bottom = rectangleF0.Bottom
            };
            return lWBoundingBox;
        }
    }
}
