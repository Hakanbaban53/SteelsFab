using System;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Graphics.Geometry
{
    [Serializable]
    [Description("Expand to see X and Y value for point.")]
    [TypeConverter(typeof(Class2123))]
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

        internal void Method_3()
        {
            localisEmpty = true;
        }

        private static PointF CreateEmpty()
        {
            PointF empty = new(double.NaN, double.NaN);
            empty.Method_3();
            return empty;
        }

        public PointF(double double0, double double1)
        {
            x = double0;
            y = double1;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(PointF pointF0)
        {
            x = pointF0.x;
            y = pointF0.y;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(SizeF sizeF0)
        {
            x = sizeF0.Width;
            y = sizeF0.Height;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(System.Drawing.PointF pointF0)
        {
            x = pointF0.X;
            y = pointF0.Y;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public static bool operator ==(PointF pointF_0, PointF pointF_1)
        {
            return pointF_0.Equals(pointF_1);
        }

        public static bool operator !=(PointF pointF_0, PointF pointF_1)
        {
            return !pointF_0.Equals(pointF_1);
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

        public readonly bool Equals(PointF pointF_0)
        {
            return x == pointF_0.x && y == pointF_0.y;
        }

        public static PointF Add(PointF pointF0, SizeF sizeF0)
        {
            return new PointF(pointF0.x + sizeF0.Width, pointF0.y + sizeF0.Height);
        }
    }
}
