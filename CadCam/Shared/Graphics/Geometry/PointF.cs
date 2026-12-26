using System;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    [Description("Expand to see X and Y value for point.")]
    [TypeConverter(typeof(PointFConverter))]
    [ProtoContract]
    internal struct PointF : IEquatable<PointF>
    {
        [ProtoMember(1)]
        private double x;

        [ProtoMember(2)]
        private double y;

        [NonSerialized]
        private static readonly object IsEmptyLocker = new();

        [NonSerialized]
        private static readonly object IsNullLocker = new();

        [NonSerialized]
        private static readonly object IsZeroLocker = new();

        [NonSerialized]
        public static readonly PointF Empty = CreateEmpty();

        [NonSerialized]
        private bool? localisEmpty;

        [NonSerialized]
        private bool? localisNull;

        [NonSerialized]
        private bool? localisZero;

        public double X
        {
            readonly get => x;
            set
            {
                x = value;
                ResetCachedFlags();
            }
        }

        public double Y
        {
            readonly get => y;
            set
            {
                y = value;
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
                    localisEmpty = double.IsNaN(x) && double.IsNaN(y);
                    return localisEmpty.Value;
                }
            }
        }

        [Browsable(false)]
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
                    localisNull = double.IsPositiveInfinity(x) && double.IsPositiveInfinity(y);
                    return localisNull.Value;
                }
            }
        }

        public bool IsZero
        {
            get
            {
                if (localisZero.HasValue)
                {
                    return localisZero.Value;
                }
                lock (IsZeroLocker)
                {
                    localisZero = x == 0.0 && y == 0.0;
                    return localisZero.Value;
                }
            }
        }

        [ProtoAfterDeserialization]
        private void ResetCachedFlags()
        {
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        internal void MarkEmpty()
        {
            localisEmpty = true;
        }

        private static PointF CreateEmpty()
        {
            PointF empty = new(double.NaN, double.NaN);
            empty.MarkEmpty();
            return empty;
        }

        public PointF(double xValue, double yValue)
        {
            x = xValue;
            y = yValue;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(PointF pointF)
        {
            x = pointF.x;
            y = pointF.y;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(SizeF sizeF)
        {
            x = sizeF.Width;
            y = sizeF.Height;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(System.Drawing.PointF pointF)
        {
            x = pointF.X;
            y = pointF.Y;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public static bool operator ==(PointF pointF, PointF otherPointF)
        {
            return pointF.Equals(otherPointF);
        }

        public static bool operator !=(PointF pointF, PointF otherPointF)
        {
            return !pointF.Equals(otherPointF);
        }

        public override readonly string ToString()
        {
            return $"{{X={x}, Y={y}}}";
        }

        public override readonly int GetHashCode()
        {
            return x.GetHashCode() + y.GetHashCode();
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is not null && (obj is PointF ? Equals((PointF)obj) : base.Equals(obj));
        }

        public readonly bool Equals(PointF pointF)
        {
            return x == pointF.x && y == pointF.y;
        }

        public static PointF Add(PointF pointF, SizeF sizeF)
        {
            return new PointF(pointF.x + sizeF.Width, pointF.y + sizeF.Height);
        }
    }
}
