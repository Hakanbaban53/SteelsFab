using SteelsFab.CadCam.Shared.Graphics.Geometry;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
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

        public static LWBoundingBox GetLWBoundingBox(RectangleF boundingBox)
        {
            boundingBox.Inflate(2.0, 2.0);
            LWBoundingBox lWBoundingBox = new()
            {
                Left = boundingBox.Left,
                Top = boundingBox.Top,
                Right = boundingBox.Right,
                Bottom = boundingBox.Bottom
            };
            return lWBoundingBox;
        }
    }
}
