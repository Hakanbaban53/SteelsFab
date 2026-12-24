using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal struct Location(double double0, double double1) : IEquatable<Location>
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

        public override readonly bool Equals(object? obj)
        {
            return obj is Location other && Equals(other);
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(dblX, dblY);
        }

        public static bool operator ==(Location left, Location right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Location left, Location right)
        {
            return !(left == right);
        }

        public readonly bool Equals(Location other)
        {
            return dblX.Equals(other.dblX) && dblY.Equals(other.dblY);
        }
    }
}
