using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public struct Location(double double0, double double1) : IEquatable<Location>
    {
        [ProtoMember(1)]
        private double dblX = double0;

        [ProtoMember(2)]
        private double dblY = double1;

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

        public override bool Equals(object? obj)
        {
            if (obj is null)
            {
                return false;
            }

            throw new NotImplementedException();
        }

        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }

        public static bool operator ==(Location left, Location right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Location left, Location right)
        {
            return !(left == right);
        }

        public bool Equals(Location other)
        {
            throw new NotImplementedException();
        }
    }
}
