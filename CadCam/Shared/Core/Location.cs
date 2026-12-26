using SteelsFab.CadCam.Shared.ImportExport;
using System;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal struct Location(double minValue, double initialY) : IEquatable<Location>
    {
        [field: ProtoMember(1)]
        [LegacyName("dblX")]
        public double X { readonly get; set; } = minValue;

        [field: ProtoMember(2)]
        [LegacyName("dblY")]
        public double Y { readonly get; set; } = initialY;

        public readonly bool IsEmpty => X == double.MinValue && Y == double.MaxValue;

        public static Location Empty => new(double.MinValue, double.MinValue);

        public override readonly bool Equals(object? obj)
        {
            return obj is Location other && Equals(other);
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(X, Y);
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
            return X.Equals(other.X) && Y.Equals(other.Y);
        }
    }
}
