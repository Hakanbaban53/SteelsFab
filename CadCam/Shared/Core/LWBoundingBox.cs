using System;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class LWBoundingBox
    {
        [ProtoMember(1)]
        public double Left { get; set; }

        [ProtoMember(2)]
        public double Top { get; set; }

        [ProtoMember(3)]
        public double Right { get; set; }

        [ProtoMember(4)]
        public double Bottom { get; set; }

        public static LWBoundingBox GetLWBoundingBox(RectangleF rectangleF_0)
        {
            rectangleF_0.Inflate(2.0, 2.0);
            LWBoundingBox lWBoundingBox = new();
            lWBoundingBox.Left = rectangleF_0.Left;
            lWBoundingBox.Top = rectangleF_0.Top;
            lWBoundingBox.Right = rectangleF_0.Right;
            lWBoundingBox.Bottom = rectangleF_0.Bottom;
            return lWBoundingBox;
        }
    }
}
