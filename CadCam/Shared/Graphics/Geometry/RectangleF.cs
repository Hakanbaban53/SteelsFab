using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    [ProtoContract]
    internal struct RectangleF : IEquatable<RectangleF>
    {
        public static readonly RectangleF Empty = new(0.0, 0.0, 0.0, 0.0);

        public static readonly RectangleF Null = new(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity);
        [ProtoMember(2)]
        private PointF pt;

        [ProtoMember(3)]
        private SizeF sz;

        [field: ProtoMember(1)]
        [LegacyName("id")]
        public int ID { readonly get; set; }

        public double X
        {
            readonly get => pt.X; set => pt.X = value;
        }

        public double Y
        {
            readonly get => pt.Y; set => pt.Y = value;
        }

        public double Width
        {
            readonly get => sz.Width; set => sz.Width = value;
        }

        public double Height
        {
            readonly get => sz.Height; set => sz.Height = value;
        }

        public readonly double Bottom => pt.Y + sz.Height;

        public readonly double Left => pt.X;

        public readonly double Top => pt.Y;

        public readonly double Right => pt.X + sz.Width;

        public PointF Location
        {
            readonly get => pt; set => pt = value;
        }

        public SizeF Size
        {
            readonly get => sz; set => sz = value;
        }

        public bool IsEmpty => pt.IsEmpty && sz.IsEmpty;

        public bool IsNaN => sz.IsNaN;

        public bool IsZero => pt.IsZero && sz.IsZero;

        public bool IsNull => pt.IsNull && sz.IsNull;

        public RectangleF(double left, double top, double rectangleWidth, double rectangleHeight)
        {
            ID = int.MinValue;
            pt = new PointF(left, top);
            sz = new SizeF(rectangleWidth, rectangleHeight);
        }

        public RectangleF(PointF pointF0, SizeF sizeF0)
        {
            ID = int.MinValue;
            pt = pointF0;
            sz = sizeF0;
        }

        public RectangleF(System.Drawing.RectangleF source)
        {
            ID = int.MinValue;
            pt = new PointF(source.Location);
            sz = new SizeF(source.Size);
        }

        public RectangleF(int identifier, double left, double top, double rectangleWidth, double rectangleHeight)
            : this(left, top, rectangleWidth, rectangleHeight)
        {
            ID = identifier;
        }

        public RectangleF(int identifier, PointF pointF0, SizeF sizeF0)
            : this(pointF0, sizeF0)
        {
            ID = identifier;
        }

        public RectangleF(int identifier, System.Drawing.RectangleF source)
            : this(source)
        {
            ID = identifier;
        }

        public static RectangleF FromLTRB(double left, double top, double right, double bottom)
        {
            return new RectangleF(left, top, right - left, bottom - top);
        }

        public readonly bool Contains(int x, int y)
        {
            return Contains(new PointF(x, y));
        }

        public readonly bool Contains(PointF pointF0)
        {
            double num = Math.Round(pointF0.X, 4);
            double roundedY = Math.Round(pointF0.Y, 4);
            return num >= Math.Round(Left, 4) && roundedY >= Math.Round(Top, 4) && num <= Math.Round(Right, 4) && roundedY <= Math.Round(Bottom, 4);
        }

        public readonly bool Contains(RectangleF other)
        {
            return Contains(other.Location) && Contains(PointF.Add(other.Location, other.Size));
        }

        public readonly bool ContainsIn4Precision(RectangleF other)
        {
            return ContainsIn4Precision(other.Location) && ContainsIn4Precision(PointF.Add(other.Location, other.Size));
        }

        public readonly bool ContainsIn4Precision(PointF pointF0)
        {
            return ContainsIn4Precision(pointF0.X, pointF0.Y);
        }

        public readonly bool ContainsIn4Precision(double x, double y)
        {
            double num = Math.Round(x, 4);
            if (num < Math.Round(Left, 4))
            {
                return false;
            }
            double roundedY = Math.Round(y, 4);
            return roundedY >= Math.Round(Top, 4) && num <= Math.Round(Right, 4) && roundedY <= Math.Round(Bottom, 4);
        }

        public readonly bool FullyContains(RectangleF boundingBox, double tolerance = 0.001)
        {
            return !boundingBox.Left.LessOrEqualsInPrecision(Left, tolerance) && !boundingBox.Right.GreaterOrEqualsInPrecision(Right, tolerance) && !boundingBox.Top.LessOrEqualsInPrecision(Top, tolerance) && !boundingBox.Bottom.GreaterOrEqualsInPrecision(Bottom, tolerance);
        }

        public readonly bool IsOverlapppingAtAnySide(RectangleF boundingBox, double num = 0.01)
        {
            return boundingBox.Left.EqualsInPrecision(Left, num) || boundingBox.Left.EqualsInPrecision(Right, num) || boundingBox.Right.EqualsInPrecision(Left, num) || boundingBox.Right.EqualsInPrecision(Right, num) || boundingBox.Top.EqualsInPrecision(Top, num) || boundingBox.Top.EqualsInPrecision(Bottom, num) || boundingBox.Bottom.EqualsInPrecision(Top, num) || boundingBox.Bottom.EqualsInPrecision(Bottom, num);
        }

        public static bool operator ==(RectangleF rectangleF, RectangleF other)
        {
            return rectangleF.Equals(other);
        }

        public static bool operator !=(RectangleF rectangleF, RectangleF other)
        {
            return !rectangleF.Equals(other);
        }

        public override readonly int GetHashCode()
        {
            return pt.GetHashCode() + sz.GetHashCode();
        }

        public override readonly string ToString()
        {
            return $"{{X={X},Y={Y},Width={Width},Height={Height}}}";
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is not null && (obj is RectangleF ? Equals((RectangleF)obj) : base.Equals(obj));
        }

        public readonly bool Equals(RectangleF rectangleF)
        {
            return pt == rectangleF.pt && sz == rectangleF.sz;
        }

        public readonly bool IntersectsWith(RectangleF other)
        {
            return RectangleHelper.IntersectsWith(this, other);
        }

        public static RectangleF Intersect(RectangleF rectangleF, RectangleF other)
        {
            return rectangleF.IntersectsWith(other)
                ? FromLTRB(Math.Max(rectangleF.Left, other.Left), Math.Max(rectangleF.Top, other.Top), Math.Min(rectangleF.Right, other.Right), Math.Min(rectangleF.Bottom, other.Bottom))
                : Empty;
        }

        public void Inflate(double firstDigitOneTolerance, double secondDigitOneTolerance)
        {
            pt.X = Left - (firstDigitOneTolerance / 2.0);
            pt.Y = Top - (secondDigitOneTolerance / 2.0);
            Height += secondDigitOneTolerance;
            Width += firstDigitOneTolerance;
        }

        public void Offset(double xWhole, double yWhole)
        {
            pt.X += xWhole;
            pt.Y += yWhole;
        }

        public static explicit operator System.Drawing.RectangleF(RectangleF rectangleF)
        {
            return new System.Drawing.RectangleF((float)rectangleF.X, (float)rectangleF.Y, (float)rectangleF.Width, (float)rectangleF.Height);
        }

        public static RectangleF Union(RectangleF first, RectangleF second)
        {
            double num = Math.Min(first.X, second.X);
            double right = Math.Max(first.X + first.Width, second.X + second.Width);
            double top = Math.Min(first.Y, second.Y);
            double bottom = Math.Max(first.Y + first.Height, second.Y + second.Height);
            return new RectangleF(num, top, right - num, bottom - top);
        }

        public readonly double Area()
        {
            return Height * Width;
        }

        internal void Round()
        {
            X = Math.Round(X);
            Y = Math.Round(Y);
            Height = Math.Round(Height);
            Width = Math.Round(Width);
        }

        internal void Round(int decimals)
        {
            X = Math.Round(X, decimals);
            Y = Math.Round(Y, decimals);
            Height = Math.Round(Height, decimals);
            Width = Math.Round(Width, decimals);
        }
    }
}
