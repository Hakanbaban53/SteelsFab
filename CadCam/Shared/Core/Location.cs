using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public struct Location(double double_0, double double_1)
    {
        [ProtoMember(1)]
        private double dblX = double_0;

        [ProtoMember(2)]
        private double dblY = double_1;

        public double X
        {
            readonly get => dblX; set => dblX = value;
        }

        public double Y
        {
            readonly get => dblY; set => dblY = value;
        }

        public readonly bool IsEmpty => dblX == double.MinValue && dblY == double.MaxValue;

        public static Location Empty => new(double.MinValue, double.MinValue);
    }
}
