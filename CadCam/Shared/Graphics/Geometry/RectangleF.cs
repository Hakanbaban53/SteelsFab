using System;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.DrawingGeometry
{
    [Serializable]
    [ProtoContract]
    public struct RectangleF : IEquatable<RectangleF>
    {
        public static readonly RectangleF Empty = new(0.0, 0.0, 0.0, 0.0);

        public static readonly RectangleF Null = new(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity);

        [ProtoMember(1)]
        private int id;

        [ProtoMember(2)]
        private PointF pt;

        [ProtoMember(3)]
        private SizeF sz;

        public int ID
        {
            readonly get => id; set => id = value;
        }

        public double X
        {
            get => pt.X; set => pt.X = value;
        }

        public double Y
        {
            get => pt.Y; set => pt.Y = value;
        }

        public double Width
        {
            get => sz.Width; set => sz.Width = value;
        }

        public double Height
        {
            get => sz.Height; set => sz.Height = value;
        }

        public double Bottom => pt.Y + sz.Height;

        public double Left => pt.X;

        public double Top => pt.Y;

        public double Right => pt.X + sz.Width;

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

        public RectangleF(double double0, double double1, double double2, double double3)
        {
            id = int.MinValue;
            pt = new PointF(double0, double1);
            sz = new SizeF(double2, double3);
        }

        public RectangleF(PointF pointF0, SizeF sizeF0)
        {
            id = int.MinValue;
            pt = pointF0;
            sz = sizeF0;
        }

        public RectangleF(System.Drawing.RectangleF rectangleF0)
        {
            id = int.MinValue;
            pt = new PointF(rectangleF0.Location);
            sz = new SizeF(rectangleF0.Size);
        }

        public RectangleF(int int0, double double0, double double1, double double2, double double3)
            : this(double0, double1, double2, double3)
        {
            id = int0;
        }

        public RectangleF(int int0, PointF pointF0, SizeF sizeF0)
            : this(pointF0, sizeF0)
        {
            id = int0;
        }

        public RectangleF(int int0, System.Drawing.RectangleF rectangleF0)
            : this(rectangleF0)
        {
            id = int0;
        }

        public static RectangleF FromLTRB(double double0, double double1, double double2, double double3)
        {
            return new RectangleF(double0, double1, double2 - double0, double3 - double1);
        }

        public bool Contains(int int0, int int1)
        {
            return Contains(new PointF(int0, int1));
        }

        public bool Contains(PointF pointF0)
        {
            double num = Math.Round(pointF0.X, 4);
            double num2 = Math.Round(pointF0.Y, 4);
            if (num < Math.Round(Left, 4))
            {
                return false;
            }
            if (num2 < Math.Round(Top, 4))
            {
                return false;
            }
            return num > Math.Round(Right, 4) ? false : num2 <= Math.Round(Bottom, 4);
        }

        public bool Contains(RectangleF rectangleF0)
        {
            return Contains(rectangleF0.Location) && Contains(PointF.Add(rectangleF0.Location, rectangleF0.Size));
        }

        public bool ContainsIn4Precision(RectangleF rectangleF0)
        {
            return ContainsIn4Precision(rectangleF0.Location) && ContainsIn4Precision(PointF.Add(rectangleF0.Location, rectangleF0.Size));
        }

        public bool ContainsIn4Precision(PointF pointF0)
        {
            return ContainsIn4Precision(pointF0.X, pointF0.Y);
        }

        public bool ContainsIn4Precision(double double0, double double1)
        {
            double num = Math.Round(double0, 4);
            if (num < Math.Round(Left, 4))
            {
                return false;
            }
            double num2 = Math.Round(double1, 4);
            if (num2 < Math.Round(Top, 4))
            {
                return false;
            }
            return num > Math.Round(Right, 4) ? false : num2 <= Math.Round(Bottom, 4);
        }

        public bool FullyContains(RectangleF rectangleF0, double double0 = 0.001)
        {
            if (!rectangleF0.Left.LessOrEqualsInPrecision(Left, double0) && !rectangleF0.Right.GreaterOrEqualsInPrecision(Right, double0))
            {
                return !rectangleF0.Top.LessOrEqualsInPrecision(Top, double0) && !rectangleF0.Bottom.GreaterOrEqualsInPrecision(Bottom, double0);
            }
            return false;
        }

        public bool IsOverlapppingAtAnySide(RectangleF rectangleF0, double double0 = 0.01)
        {
            if (!rectangleF0.Left.EqualsInPrecision(Left, double0) && !rectangleF0.Left.EqualsInPrecision(Right, double0))
            {
                if (!rectangleF0.Right.EqualsInPrecision(Left, double0) && !rectangleF0.Right.EqualsInPrecision(Right, double0))
                {
                    if (!rectangleF0.Top.EqualsInPrecision(Top, double0) && !rectangleF0.Top.EqualsInPrecision(Bottom, double0))
                    {
                        return rectangleF0.Bottom.EqualsInPrecision(Top, double0) || rectangleF0.Bottom.EqualsInPrecision(Bottom, double0);
                    }
                    return true;
                }
                return true;
            }
            return true;
        }

        public static bool operator ==(RectangleF rectangleF_0, RectangleF rectangleF_1)
        {
            return rectangleF_0.Equals(rectangleF_1);
        }

        public static bool operator !=(RectangleF rectangleF_0, RectangleF rectangleF_1)
        {
            return !rectangleF_0.Equals(rectangleF_1);
        }

        public override int GetHashCode()
        {
            return pt.GetHashCode() + sz.GetHashCode();
        }

        public override string ToString()
        {
            return $"{{X={X},Y={Y},Width={Width},Height={Height}}}";
        }

        public override bool Equals(object obj)
        {
            return obj is RectangleF ? Equals((RectangleF)obj) : base.Equals(obj);
        }

        public readonly bool Equals(RectangleF rectangleF_0)
        {
            return pt == rectangleF_0.pt && sz == rectangleF_0.sz;
        }

        public readonly bool IntersectsWith(RectangleF rectangleF0)
        {
            return RectangleHelper.IntersectsWith(this, rectangleF0);
        }

        public static RectangleF Intersect(RectangleF rectangleF0, RectangleF rectangleF1)
        {
            return rectangleF0.IntersectsWith(rectangleF1)
                ? FromLTRB(Math.Max(rectangleF0.Left, rectangleF1.Left), Math.Max(rectangleF0.Top, rectangleF1.Top), Math.Min(rectangleF0.Right, rectangleF1.Right), Math.Min(rectangleF0.Bottom, rectangleF1.Bottom))
                : Empty;
        }

        public void Inflate(double double0, double double1)
        {
            pt.X = Left - double0 / 2.0;
            pt.Y = Top - double1 / 2.0;
            Height += double1;
            Width += double0;
        }

        public void Offset(double double0, double double1)
        {
            pt.X += double0;
            pt.Y += double1;
        }

        public static explicit operator System.Drawing.RectangleF(RectangleF rectangleF_0)
        {
            return new System.Drawing.RectangleF((float)rectangleF_0.X, (float)rectangleF_0.Y, (float)rectangleF_0.Width, (float)rectangleF_0.Height);
        }

        public static RectangleF Union(RectangleF rectangleF0, RectangleF rectangleF1)
        {
            double num = Math.Min(rectangleF0.X, rectangleF1.X);
            double num2 = Math.Max(rectangleF0.X + rectangleF0.Width, rectangleF1.X + rectangleF1.Width);
            double num3 = Math.Min(rectangleF0.Y, rectangleF1.Y);
            double num4 = Math.Max(rectangleF0.Y + rectangleF0.Height, rectangleF1.Y + rectangleF1.Height);
            return new RectangleF(num, num3, num2 - num, num4 - num3);
        }

        public double Area()
        {
            return Height * Width;
        }

        internal void method_0()
        {
            X = Math.Round(X);
            Y = Math.Round(Y);
            Height = Math.Round(Height);
            Width = Math.Round(Width);
        }

        internal void method_1(int int_0)
        {
            X = Math.Round(X, int_0);
            Y = Math.Round(Y, int_0);
            Height = Math.Round(Height, int_0);
            Width = Math.Round(Width, int_0);
        }

        public bool Equals(RectangleF other)
        {
            throw new NotImplementedException();
        }

        public static System.Drawing.RectangleF ToRectangleF(RectangleF left, RectangleF right)
        {
            throw new NotImplementedException();
        }
    }
}
