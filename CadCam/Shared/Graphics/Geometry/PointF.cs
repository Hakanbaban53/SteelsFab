using System;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsCAM.DrawingGeometry
{
    [Serializable]
    [Description("Expand to see X and Y value for point.")]
    [TypeConverter(typeof(Class2123))]
    [ProtoContract]
    public struct PointF
    {
        [ProtoMember(1)]
        private double x;

        [ProtoMember(2)]
        private double y;

        [NonSerialized]
        private static readonly object IsEmptyLocker;

        [NonSerialized]
        private bool? localisEmpty;

        [NonSerialized]
        private static readonly object IsNullLocker;

        [NonSerialized]
        private bool? localisNull;

        [NonSerialized]
        private static readonly object IsZeroLocker;

        [NonSerialized]
        private bool? localisZero;

        public static readonly PointF Empty;

        public double X
        {
            readonly get => x;
            set
            {
                x = value;
                method_0();
            }
        }

        public double Y
        {
            readonly get => y;
            set
            {
                y = value;
                method_0();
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
        private void method_0()
        {
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        internal void method_3()
        {
            localisEmpty = true;
        }

        static PointF()
        {
            IsEmptyLocker = new object();
            IsNullLocker = new object();
            IsZeroLocker = new object();
            Empty = new PointF(double.NaN, double.NaN);
            Empty.method_3();
        }

        public PointF(double double_0, double double_1)
        {
            x = double_0;
            y = double_1;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(PointF pointF_0)
        {
            x = pointF_0.x;
            y = pointF_0.y;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(SizeF sizeF_0)
        {
            x = sizeF_0.Width;
            y = sizeF_0.Height;
            localisEmpty = null;
            localisZero = null;
            localisNull = null;
        }

        public PointF(System.Drawing.PointF pointF_0)
        {
            x = pointF_0.X;
            y = pointF_0.Y;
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

        public override bool Equals(object obj)
        {
            return obj is PointF ? Equals((PointF)obj) : base.Equals(obj);
        }

        public readonly bool Equals(PointF pointF_0)
        {
            return x == pointF_0.x && y == pointF_0.y;
        }

        public static PointF Add(PointF pointF_0, SizeF sizeF_0)
        {
            return new PointF(pointF_0.x + sizeF_0.Width, pointF_0.y + sizeF_0.Height);
        }
    }
}
