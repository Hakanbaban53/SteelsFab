using System;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    [ProtoContract(SkipConstructor = true)]
    internal struct SizeF : IEquatable<SizeF>
    {
        [NonSerialized]
        private static readonly object IsEmptyLocker = new();

        [NonSerialized]
        private static readonly object IsNaNLocker = new();

        [NonSerialized]
        private static readonly object IsNullLocker = new();

        [NonSerialized]
        public static readonly SizeF Empty = CreateEmpty();

        [ProtoMember(1)]
        private double width;

        [ProtoMember(2)]
        private double height;

        [NonSerialized]
        private bool? localisEmpty;

        [NonSerialized]
        private bool? localisNaN;

        [NonSerialized]
        private bool? localisNull;

        public double Width
        {
            readonly get => width;
            set
            {
                width = value;
                ResetCachedFlags();
            }
        }

        public double Height
        {
            readonly get => height;
            set
            {
                height = value;
                ResetCachedFlags();
            }
        }

        public bool IsEmpty
        {
            get
            {
                if (localisEmpty.HasValue)
                {
                    return localisEmpty.Value;
                }
                lock (IsEmptyLocker)
                {
                    localisEmpty = width == 0.0 && height == 0.0;
                    return localisEmpty.Value;
                }
            }
        }

        public bool IsZero => IsEmpty;

        public bool IsNaN
        {
            get
            {
                if (localisNaN.HasValue)
                {
                    return localisNaN.Value;
                }
                lock (IsNaNLocker)
                {
                    localisNaN = double.IsNaN(width) && double.IsNaN(height);
                    return localisNaN.Value;
                }
            }
        }

        public bool IsNull
        {
            get
            {
                if (localisNull.HasValue)
                {
                    return localisNull.Value;
                }
                lock (IsNullLocker)
                {
                    localisNull = double.IsPositiveInfinity(width) && double.IsPositiveInfinity(height);
                    return localisNull.Value;
                }
            }
        }

        [ProtoAfterDeserialization]
        private void ResetCachedFlags()
        {
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        internal void MarkEmpty()
        {
            localisEmpty = true;
        }

        private static SizeF CreateEmpty()
        {
            SizeF empty = new(0.0, 0.0);
            empty.MarkEmpty();
            return empty;
        }

        public SizeF(PointF pointF)
        {
            width = pointF.X;
            height = pointF.Y;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        public SizeF(System.Drawing.SizeF sizeF)
        {
            width = sizeF.Width;
            height = sizeF.Height;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        public SizeF(double widthValue, double heightValue)
        {
            width = widthValue;
            height = heightValue;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        public static bool operator ==(SizeF sizeF, SizeF otherSizeF)
        {
            return sizeF.Equals(otherSizeF);
        }

        public static bool operator !=(SizeF sizeF, SizeF otherSizeF)
        {
            return !sizeF.Equals(otherSizeF);
        }

        public override readonly string ToString()
        {
            return $"{{Width={width}, Height={height}}}";
        }

        public override readonly int GetHashCode()
        {
            return width.GetHashCode() + height.GetHashCode();
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is not null && (obj is SizeF ? Equals((SizeF)obj) : base.Equals(obj));
        }

        public readonly bool Equals(SizeF sizeF)
        {
            return width == sizeF.width && height == sizeF.height;
        }
    }
}
