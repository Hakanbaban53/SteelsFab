using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public struct Location
    {
        [ProtoMember(1)]
        private double dblX;

        [ProtoMember(2)]
        private double dblY;

        public double X
        {
            get
            {
                return dblX;
            }
            set
            {
                dblX = value;
            }
        }

        public double Y
        {
            get
            {
                return dblY;
            }
            set
            {
                dblY = value;
            }
        }

        public bool IsEmpty
        {
            get
            {
                if (dblX == double.MinValue)
                {
                    return dblY == double.MaxValue;
                }
                return false;
            }
        }

        public static Location Empty => new(double.MinValue, double.MinValue);

        public Location(double double_0, double double_1)
        {
            dblX = double_0;
            dblY = double_1;
        }
    }
}
