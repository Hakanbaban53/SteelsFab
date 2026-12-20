using System;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.DrawingGeometry
{
    [Serializable]
    [ProtoContract]
    public struct RectangleF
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
            get
            {
                return id;
            }
            set
            {
                id = value;
            }
        }

        public double X
        {
            get
            {
                return pt.X;
            }
            set
            {
                pt.X = value;
            }
        }

        public double Y
        {
            get
            {
                return pt.Y;
            }
            set
            {
                pt.Y = value;
            }
        }

        public double Width
        {
            get
            {
                return sz.Width;
            }
            set
            {
                sz.Width = value;
            }
        }

        public double Height
        {
            get
            {
                return sz.Height;
            }
            set
            {
                sz.Height = value;
            }
        }

        public double Bottom => pt.Y + sz.Height;

        public double Left => pt.X;

        public double Top => pt.Y;

        public double Right => pt.X + sz.Width;

        public PointF Location
        {
            get
            {
                return pt;
            }
            set
            {
                pt = value;
            }
        }

        public SizeF Size
        {
            get
            {
                return sz;
            }
            set
            {
                sz = value;
            }
        }

        public bool IsEmpty
        {
            get
            {
                if (pt.IsEmpty)
                {
                    return sz.IsEmpty;
                }
                return false;
            }
        }

        public bool IsNaN => sz.IsNaN;

        public bool IsZero
        {
            get
            {
                if (pt.IsZero)
                {
                    return sz.IsZero;
                }
                return false;
            }
        }

        public bool IsNull
        {
            get
            {
                if (pt.IsNull)
                {
                    return sz.IsNull;
                }
                return false;
            }
        }

        public RectangleF(double double_0, double double_1, double double_2, double double_3)
        {
            id = int.MinValue;
            pt = new PointF(double_0, double_1);
            sz = new SizeF(double_2, double_3);
        }

        public RectangleF(PointF pointF_0, SizeF sizeF_0)
        {
            id = int.MinValue;
            pt = pointF_0;
            sz = sizeF_0;
        }

        public RectangleF(System.Drawing.RectangleF rectangleF_0)
        {
            id = int.MinValue;
            pt = new PointF(rectangleF_0.Location);
            sz = new SizeF(rectangleF_0.Size);
        }

        public RectangleF(int int_0, double double_0, double double_1, double double_2, double double_3)
            : this(double_0, double_1, double_2, double_3)
        {
            id = int_0;
        }

        public RectangleF(int int_0, PointF pointF_0, SizeF sizeF_0)
            : this(pointF_0, sizeF_0)
        {
            id = int_0;
        }

        public RectangleF(int int_0, System.Drawing.RectangleF rectangleF_0)
            : this(rectangleF_0)
        {
            id = int_0;
        }

        public static RectangleF FromLTRB(double double_0, double double_1, double double_2, double double_3)
        {
            return new RectangleF(double_0, double_1, double_2 - double_0, double_3 - double_1);
        }

        public bool Contains(int int_0, int int_1)
        {
            return Contains(new PointF(int_0, int_1));
        }

        public bool Contains(PointF pointF_0)
        {
            double num = Math.Round(pointF_0.X, 4);
            double num2 = Math.Round(pointF_0.Y, 4);
            if (num < Math.Round(Left, 4))
            {
                return false;
            }
            if (num2 < Math.Round(Top, 4))
            {
                return false;
            }
            if (num > Math.Round(Right, 4))
            {
                return false;
            }
            return num2 <= Math.Round(Bottom, 4);
        }

        public bool Contains(RectangleF rectangleF_0)
        {
            if (Contains(rectangleF_0.Location))
            {
                return Contains(PointF.Add(rectangleF_0.Location, rectangleF_0.Size));
            }
            return false;
        }

        public bool ContainsIn4Precision(RectangleF rectangleF_0)
        {
            if (ContainsIn4Precision(rectangleF_0.Location))
            {
                return ContainsIn4Precision(PointF.Add(rectangleF_0.Location, rectangleF_0.Size));
            }
            return false;
        }

        public bool ContainsIn4Precision(PointF pointF_0)
        {
            return ContainsIn4Precision(pointF_0.X, pointF_0.Y);
        }

        public bool ContainsIn4Precision(double double_0, double double_1)
        {
            double num = Math.Round(double_0, 4);
            if (num < Math.Round(Left, 4))
            {
                return false;
            }
            double num2 = Math.Round(double_1, 4);
            if (num2 < Math.Round(Top, 4))
            {
                return false;
            }
            if (num > Math.Round(Right, 4))
            {
                return false;
            }
            return num2 <= Math.Round(Bottom, 4);
        }

        public bool FullyContains(RectangleF rectangleF_0, double double_0 = 0.001)
        {
            if (!rectangleF_0.Left.LessOrEqualsInPrecision(Left, double_0) && !rectangleF_0.Right.GreaterOrEqualsInPrecision(Right, double_0))
            {
                if (!rectangleF_0.Top.LessOrEqualsInPrecision(Top, double_0) && !rectangleF_0.Bottom.GreaterOrEqualsInPrecision(Bottom, double_0))
                {
                    return true;
                }
                return false;
            }
            return false;
        }

        public bool IsOverlapppingAtAnySide(RectangleF rectangleF_0, double double_0 = 0.01)
        {
            if (!rectangleF_0.Left.EqualsInPrecision(Left, double_0) && !rectangleF_0.Left.EqualsInPrecision(Right, double_0))
            {
                if (!rectangleF_0.Right.EqualsInPrecision(Left, double_0) && !rectangleF_0.Right.EqualsInPrecision(Right, double_0))
                {
                    if (!rectangleF_0.Top.EqualsInPrecision(Top, double_0) && !rectangleF_0.Top.EqualsInPrecision(Bottom, double_0))
                    {
                        if (!rectangleF_0.Bottom.EqualsInPrecision(Top, double_0) && !rectangleF_0.Bottom.EqualsInPrecision(Bottom, double_0))
                        {
                            return false;
                        }
                        return true;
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
            if (obj is RectangleF)
            {
                return Equals((RectangleF)obj);
            }
            return base.Equals(obj);
        }

        public bool Equals(RectangleF rectangleF_0)
        {
            if (pt == rectangleF_0.pt && sz == rectangleF_0.sz)
            {
                return true;
            }
            return false;
        }

        public bool IntersectsWith(RectangleF rectangleF_0)
        {
            return RectangleHelper.IntersectsWith(this, rectangleF_0);
        }

        public static RectangleF Intersect(RectangleF rectangleF_0, RectangleF rectangleF_1)
        {
            if (rectangleF_0.IntersectsWith(rectangleF_1))
            {
                return FromLTRB(Math.Max(rectangleF_0.Left, rectangleF_1.Left), Math.Max(rectangleF_0.Top, rectangleF_1.Top), Math.Min(rectangleF_0.Right, rectangleF_1.Right), Math.Min(rectangleF_0.Bottom, rectangleF_1.Bottom));
            }
            return Empty;
        }

        public void Inflate(double double_0, double double_1)
        {
            pt.X = Left - double_0 / 2.0;
            pt.Y = Top - double_1 / 2.0;
            Height += double_1;
            Width += double_0;
        }

        public void Offset(double double_0, double double_1)
        {
            pt.X += double_0;
            pt.Y += double_1;
        }

        public static explicit operator System.Drawing.RectangleF(RectangleF rectangleF_0)
        {
            return new System.Drawing.RectangleF((float)rectangleF_0.X, (float)rectangleF_0.Y, (float)rectangleF_0.Width, (float)rectangleF_0.Height);
        }

        public static RectangleF Union(RectangleF rectangleF_0, RectangleF rectangleF_1)
        {
            double num = Math.Min(rectangleF_0.X, rectangleF_1.X);
            double num2 = Math.Max(rectangleF_0.X + rectangleF_0.Width, rectangleF_1.X + rectangleF_1.Width);
            double num3 = Math.Min(rectangleF_0.Y, rectangleF_1.Y);
            double num4 = Math.Max(rectangleF_0.Y + rectangleF_0.Height, rectangleF_1.Y + rectangleF_1.Height);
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
    }
}
