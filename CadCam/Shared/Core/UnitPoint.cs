using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.ComponentModel;
using System.Xml;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [LocalizedDescription("Expand_to_see_Line_Points")]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    [ProtoContract]
    internal partial struct UnitPoint : IEquatable<UnitPoint>
    {
        [NonSerialized]
        public static readonly UnitPoint Empty;

        [NonSerialized]
        public static readonly UnitPoint Null;

        [ProtoMember(1)]
        private double mdblX;

        [ProtoMember(2)]
        private double mdblY;

        [NonSerialized]
        private static readonly object IsEmptyLocker;

        [NonSerialized]
        private bool? localisEmpty;

        [NonSerialized]
        private static readonly object IsNaNLocker;

        [NonSerialized]
        private bool? localisNaN;

        [NonSerialized]
        private static readonly object IsNullLocker;

        [NonSerialized]
        private bool? localisNull;

        [NonSerialized]
        private static readonly object IsZeroLocker;

        [NonSerialized]
        private bool? localisZero;

        [Browsable(false)]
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
                    localisEmpty = double.IsNaN(X) && double.IsNaN(Y);
                    return localisEmpty.Value;
                }
            }
        }

        [Browsable(false)]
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
                    localisNaN = double.IsNaN(mdblX) && double.IsNaN(mdblY);
                    return localisNaN.Value;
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
                    localisNull = double.IsPositiveInfinity(X) && double.IsPositiveInfinity(Y);
                    return localisNull.Value;
                }
            }
        }

        [Browsable(false)]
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
                    localisZero = X == 0.0 && Y == 0.0;
                    return localisZero.Value;
                }
            }
        }

        [DisplayName("X")]
        [Bindable(true)]
        [Browsable(true)]
        [LocalizedDescription("X_point_of_line")]
        [TypeConverter(typeof(DecimalValueConverter))]
        public double X
        {
            readonly get => Math.Round(mdblX, 6);
            set
            {
                mdblX = value;
                ResetCachedFlags();
            }
        }

        [DisplayName("Y")]
        [TypeConverter(typeof(DecimalValueConverter))]
        [Bindable(true)]
        [LocalizedDescription("Y_point_of_line")]
        [Browsable(true)]
        public double Y
        {
            readonly get => Math.Round(mdblY, 6);
            set
            {
                mdblY = value;
                ResetCachedFlags();
            }
        }

        [Browsable(false)]
        [Bindable(true)]
        [LocalizedDisplayName("XWhole")]
        [LocalizedDescription("X_point_of_line_with_full_precision_value")]
        [TypeConverter(typeof(DecimalValueConverter))]
        public double XWhole
        {
            readonly get => mdblX;
            set
            {
                mdblX = value;
                ResetCachedFlags();
            }
        }

        [Browsable(false)]
        [LocalizedDescription("Y_point_of_line_with_full_precision_value")]
        [LocalizedDisplayName("YWhole")]
        [TypeConverter(typeof(DecimalValueConverter))]
        [Bindable(true)]
        public double YWhole
        {
            readonly get => mdblY;
            set
            {
                mdblY = value;
                ResetCachedFlags();
            }
        }

        [Browsable(false)]
        public readonly PointF Point => new(Math.Round(mdblX, 6), Math.Round(0.0 - mdblY, 6));

        [ProtoAfterDeserialization]
        private void ResetCachedFlags()
        {
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
            localisZero = null;
        }

        internal void Method_5()
        {
            localisEmpty = true;
        }

        internal void Method_6()
        {
            localisNull = true;
        }

        public static bool operator !=(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return !(unitPoint_0 == unitPoint_1);
        }

        public static bool operator ==(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return unitPoint_0.X == unitPoint_1.X ? unitPoint_0.Y == unitPoint_1.Y : unitPoint_0.IsEmpty && unitPoint_1.IsEmpty;
        }

        public static UnitPoint operator +(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            unitPoint_0.XWhole += unitPoint_1.XWhole;
            unitPoint_0.YWhole += unitPoint_1.YWhole;
            return unitPoint_0;
        }

        public static UnitPoint Multiply(UnitPoint point, SizeF scale)
        {
            return point * scale;
        }

        public static UnitPoint Multiply(UnitPoint point, double scale)
        {
            return point * scale;
        }

        public static UnitPoint Divide(UnitPoint point, double divisor)
        {
            return point / divisor;
        }

        public static UnitPoint operator *(UnitPoint unitPoint_0, SizeF sizeF_0)
        {
            unitPoint_0.X *= sizeF_0.Width;
            unitPoint_0.Y *= sizeF_0.Height;
            return unitPoint_0;
        }

        public static UnitPoint operator *(UnitPoint unitPoint_0, double double_0)
        {
            unitPoint_0.X *= double_0;
            unitPoint_0.Y *= double_0;
            return unitPoint_0;
        }

        public static UnitPoint operator /(UnitPoint unitPoint_0, double double_0)
        {
            unitPoint_0.X /= double_0;
            unitPoint_0.Y /= double_0;
            return unitPoint_0;
        }

        public static UnitPoint operator -(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            unitPoint_0.XWhole -= unitPoint_1.XWhole;
            unitPoint_0.YWhole -= unitPoint_1.YWhole;
            return unitPoint_0;
        }

        static UnitPoint()
        {
            IsEmptyLocker = new object();
            IsNaNLocker = new object();
            IsNullLocker = new object();
            IsZeroLocker = new object();
            UnitPoint empty = new(double.NaN, double.NaN);
            empty.Method_5();
            Empty = empty;
            UnitPoint missing = new(double.PositiveInfinity, double.PositiveInfinity);
            missing.Method_6();
            Null = missing;
        }

        public UnitPoint(double double0, double double1)
        {
            mdblX = double0;
            mdblY = double1;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
            localisZero = null;
        }

        public UnitPoint(PointF pointF0)
        {
            mdblX = pointF0.X;
            mdblY = pointF0.Y;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
            localisZero = null;
        }

        public UnitPoint(UnitPoint unitPoint0)
        {
            mdblX = unitPoint0.XWhole;
            mdblY = unitPoint0.YWhole;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
            localisZero = null;
        }

        public override readonly string ToString()
        {
            return $"{{X={XmlConvert.ToString(Math.Round(X, 6))}, Y={XmlConvert.ToString(Math.Round(Y, 6))}}}";
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is not null && obj is UnitPoint && this == (UnitPoint)obj;
        }

        public readonly bool IsEqual(UnitPoint unitPoint0)
        {
            return this.EqualsInPrecision4(unitPoint0);
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public readonly string PosAsString()
        {
            return $"[{X:f4}, {Y:f4}]";
        }

        public readonly bool IsConnected(UnitPoint unitPoint0)
        {
            return unitPoint0.XWhole == XWhole && unitPoint0.YWhole == YWhole;
        }

        public readonly bool IsConnected(UnitPoint unitPoint0, double double0)
        {
            return PointHelper.Distance(unitPoint0.XWhole, unitPoint0.YWhole, XWhole, YWhole, bool0: true) <= double0;
        }

        public readonly bool IsConnected(UnitPoint unitPoint0, double double0, ref double double1)
        {
            double1 = PointHelper.Distance(unitPoint0.XWhole, unitPoint0.YWhole, XWhole, YWhole, bool0: true);
            return double1 <= double0;
        }

        public static bool IsConnected(UnitPoint unitPoint0, UnitPoint unitPoint1, double double0)
        {
            return Math.Abs(unitPoint0.X - unitPoint1.X) <= double0 && Math.Abs(unitPoint0.Y - unitPoint1.Y) <= double0;
        }

        public UnitPoint Add(UnitPoint unitPoint0)
        {
            XWhole += unitPoint0.XWhole;
            YWhole += unitPoint0.YWhole;
            return this;
        }

        public UnitPoint Subtract(UnitPoint unitPoint0)
        {
            XWhole -= unitPoint0.XWhole;
            YWhole -= unitPoint0.YWhole;
            return this;
        }

        public bool IsNullOrEmpty()
        {
            return IsEmpty || IsNull;
        }

        public readonly UnitPoint Clone()
        {
            return this;
        }

        public UnitPoint Normalize()
        {
            double num = Length();
            if (!double.IsFinite(num) || num <= double.Epsilon)
            {
                XWhole = 0.0;
                YWhole = 0.0;
                return this;
            }
            XWhole /= num;
            YWhole /= num;
            return this;
        }

        public void Negate()
        {
            XWhole = 0.0 - XWhole;
            YWhole = 0.0 - YWhole;
        }

        public readonly double SquaredLength()
        {
            return (XWhole * XWhole) + (YWhole * YWhole);
        }

        public readonly double Length()
        {
            return Math.Sqrt((XWhole * XWhole) + (YWhole * YWhole));
        }

        public void Scale(double double0)
        {
            XWhole *= double0;
            YWhole *= double0;
        }

        public readonly UnitPoint Difference(UnitPoint unitPoint0)
        {
            return new UnitPoint(XWhole - unitPoint0.XWhole, YWhole - unitPoint0.YWhole);
        }

        public readonly double Distance(UnitPoint unitPoint0)
        {
            double num = XWhole - unitPoint0.XWhole;
            double num2 = YWhole - unitPoint0.YWhole;
            return Math.Sqrt((num * num) + (num2 * num2));
        }

        public readonly double Dot(UnitPoint unitPoint0)
        {
            return (XWhole * unitPoint0.XWhole) + (YWhole * unitPoint0.YWhole);
        }

        public readonly UnitPoint Orthogonal()
        {
            return new UnitPoint(YWhole, 0.0 - XWhole);
        }

        public readonly double DistanceToLine(UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            double num = unitPoint1.Difference(unitPoint0).SquaredLength();
            if (!double.IsFinite(num) || num <= double.Epsilon)
            {
                return Distance(unitPoint0);
            }

            double double_ = (((XWhole - unitPoint0.XWhole) * (unitPoint1.XWhole - unitPoint0.XWhole)) + ((YWhole - unitPoint0.YWhole) * (unitPoint1.YWhole - unitPoint0.YWhole))) / num;
            UnitPoint unitPoint_2 = unitPoint1.Difference(unitPoint0);
            unitPoint_2.Scale(double_);
            UnitPoint unitPoint_3 = unitPoint0.Clone();
            _ = unitPoint_3.Add(unitPoint_2);
            return Distance(unitPoint_3);
        }

        public readonly bool Equals(UnitPoint other)
        {
            return this == other;
        }
    }
}
