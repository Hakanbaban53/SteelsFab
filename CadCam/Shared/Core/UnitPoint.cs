using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.ComponentModel;
using System.Xml;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [LocalizedDescription("Expand_to_see_Line_Points")]
    [TypeConverter(typeof(PropertyTypeConverter))]
    [ProtoContract]
    internal partial struct UnitPoint : IEquatable<UnitPoint>
    {
        [NonSerialized]
        private static readonly object IsEmptyLocker = new();

        [NonSerialized]
        private static readonly object IsNaNLocker = new();

        [NonSerialized]
        private static readonly object IsNullLocker = new();

        [NonSerialized]
        private static readonly object IsZeroLocker = new();

        [NonSerialized]
        public static readonly UnitPoint Empty = CreateEmpty();

        [NonSerialized]
        public static readonly UnitPoint Null = CreateNull();

        [ProtoMember(1)]
        private double mdblX;

        [ProtoMember(2)]
        private double mdblY;

        [NonSerialized]
        private bool? localisEmpty;

        [NonSerialized]
        private bool? localisNaN;

        [NonSerialized]
        private bool? localisNull;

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

        private static UnitPoint CreateEmpty()
        {
            UnitPoint empty = new(double.NaN, double.NaN);
            empty.Method_5();
            return empty;
        }

        private static UnitPoint CreateNull()
        {
            UnitPoint missing = new(double.PositiveInfinity, double.PositiveInfinity);
            missing.Method_6();
            return missing;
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

        public readonly bool IsEqual(UnitPoint unitPoint)
        {
            return this.EqualsInPrecision4(unitPoint);
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public readonly string PosAsString()
        {
            return $"[{X:f4}, {Y:f4}]";
        }

        public readonly bool IsConnected(UnitPoint unitPoint)
        {
            return unitPoint.XWhole == XWhole && unitPoint.YWhole == YWhole;
        }

        public readonly bool IsConnected(UnitPoint unitPoint, double double0)
        {
            return PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, XWhole, YWhole, bool0: true) <= double0;
        }

        public readonly bool IsConnected(UnitPoint unitPoint, double arrangeTolerance, ref double distance)
        {
            distance = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, XWhole, YWhole, bool0: true);
            return distance <= arrangeTolerance;
        }

        public static bool IsConnected(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double correctionTolerance)
        {
            return Math.Abs(firstUnitPoint.X - secondUnitPoint.X) <= correctionTolerance && Math.Abs(firstUnitPoint.Y - secondUnitPoint.Y) <= correctionTolerance;
        }

        public UnitPoint Add(UnitPoint unitPoint)
        {
            XWhole += unitPoint.XWhole;
            YWhole += unitPoint.YWhole;
            return this;
        }

        public UnitPoint Subtract(UnitPoint unitPoint)
        {
            XWhole -= unitPoint.XWhole;
            YWhole -= unitPoint.YWhole;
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

        public readonly UnitPoint Difference(UnitPoint unitPoint)
        {
            return new UnitPoint(XWhole - unitPoint.XWhole, YWhole - unitPoint.YWhole);
        }

        public readonly double Distance(UnitPoint unitPoint)
        {
            double num = XWhole - unitPoint.XWhole;
            double num2 = YWhole - unitPoint.YWhole;
            return Math.Sqrt((num * num) + (num2 * num2));
        }

        public readonly double Dot(UnitPoint unitPoint)
        {
            return (XWhole * unitPoint.XWhole) + (YWhole * unitPoint.YWhole);
        }

        public readonly UnitPoint Orthogonal()
        {
            return new UnitPoint(YWhole, 0.0 - XWhole);
        }

        public readonly double DistanceToLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double num = secondUnitPoint.Difference(firstUnitPoint).SquaredLength();
            if (!double.IsFinite(num) || num <= double.Epsilon)
            {
                return Distance(firstUnitPoint);
            }

            double double_ = (((XWhole - firstUnitPoint.XWhole) * (secondUnitPoint.XWhole - firstUnitPoint.XWhole)) + ((YWhole - firstUnitPoint.YWhole) * (secondUnitPoint.YWhole - firstUnitPoint.YWhole))) / num;
            UnitPoint unitPoint = secondUnitPoint.Difference(firstUnitPoint);
            unitPoint.Scale(double_);
            UnitPoint otherUnitPoint = firstUnitPoint.Clone();
            _ = otherUnitPoint.Add(unitPoint);
            return Distance(otherUnitPoint);
        }

        public readonly bool Equals(UnitPoint other)
        {
            return this == other;
        }
    }
}
