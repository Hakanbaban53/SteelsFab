using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.DrawingGeometry
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class RectangleLight
    {
        public static readonly RectangleLight Empty = new(double.NaN, double.NaN, double.NaN, double.NaN);

        public static readonly RectangleLight Null = new(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity);

        public static readonly RectangleLight Zero = new(0.0, 0.0, 0.0, 0.0);

        [ProtoMember(1)]
        public double Left;

        [ProtoMember(2)]
        public double Top;

        [ProtoMember(3)]
        public double Right;

        [ProtoMember(4)]
        public double Bottom;

        public double Width => Right - Left;

        public double Height => Bottom - Top;

        public bool IsEmpty
        {
            get
            {
                if (double.IsNaN(Left) && double.IsNaN(Top) && double.IsNaN(Right))
                {
                    return double.IsNaN(Bottom);
                }
                return false;
            }
        }

        public bool IsZero
        {
            get
            {
                if (Left == 0.0 && Top == 0.0 && Right == 0.0)
                {
                    return Bottom == 0.0;
                }
                return false;
            }
        }

        public bool IsNull
        {
            get
            {
                if (double.IsPositiveInfinity(Left) && double.IsPositiveInfinity(Top) && double.IsPositiveInfinity(Right))
                {
                    return double.IsPositiveInfinity(Bottom);
                }
                return false;
            }
        }

        public RectangleLight(double double_0, double double_1, double double_2, double double_3)
        {
            Left = double_0;
            Top = double_1;
            Right = double_0 + double_2;
            Bottom = double_1 + double_3;
        }

        public RectangleLight(int int_0, double double_0, double double_1, double double_2, double double_3)
        {
            Left = double_0;
            Top = double_1;
            Right = double_2;
            Bottom = double_3;
        }

        public static RectangleLight New(double double_0, double double_1, double double_2, double double_3)
        {
            return new RectangleLight(double_0, double_1, double_2, double_3);
        }

        public static RectangleLight New(RectangleF rectangleF_0)
        {
            return new RectangleLight(rectangleF_0.X, rectangleF_0.Y, rectangleF_0.Width, rectangleF_0.Height);
        }

        public static RectangleLight FromLTRB(double double_0, double double_1, double double_2, double double_3)
        {
            return new RectangleLight(1, double_0, double_1, double_2, double_3);
        }

        public bool Contains(double double_0, double double_1)
        {
            if (double_0 < Left)
            {
                return false;
            }
            if (double_1 < Top)
            {
                return false;
            }
            if (double_0 > Right)
            {
                return false;
            }
            return double_1 <= Bottom;
        }

        public bool Contains(RectangleLight rectangleLight_0)
        {
            if (Contains(rectangleLight_0.Left, rectangleLight_0.Top))
            {
                return Contains(rectangleLight_0.Right, rectangleLight_0.Bottom);
            }
            return false;
        }

        public bool Contains(ref double double_0, ref double double_1)
        {
            if (double_0 < Left)
            {
                return false;
            }
            if (double_1 < Top)
            {
                return false;
            }
            if (double_0 > Right)
            {
                return false;
            }
            return double_1 <= Bottom;
        }

        public bool Contains(ref RectangleLight rectangleLight_0)
        {
            if (Contains(ref rectangleLight_0.Left, ref rectangleLight_0.Top))
            {
                return Contains(ref rectangleLight_0.Right, ref rectangleLight_0.Bottom);
            }
            return false;
        }

        public bool ContainsIn4Precision(ref double double_0, ref double double_1)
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

        public bool ContainsIn4Precision(ref RectangleLight rectangleLight_0)
        {
            if (ContainsIn4Precision(ref rectangleLight_0.Left, ref rectangleLight_0.Top))
            {
                return ContainsIn4Precision(ref rectangleLight_0.Right, ref rectangleLight_0.Bottom);
            }
            return false;
        }

        public bool IntersectsWith(RectangleLight rectangleLight_0)
        {
            if (rectangleLight_0.Left < Right && Left < rectangleLight_0.Right && rectangleLight_0.Top < Bottom)
            {
                return Top < rectangleLight_0.Bottom;
            }
            return false;
        }

        public static RectangleLight Intersect(RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
        {
            if (rectangleLight_0.IntersectsWith(rectangleLight_1))
            {
                return FromLTRB(Math.Max(rectangleLight_0.Left, rectangleLight_1.Left), Math.Max(rectangleLight_0.Top, rectangleLight_1.Top), Math.Min(rectangleLight_0.Right, rectangleLight_1.Right), Math.Min(rectangleLight_0.Bottom, rectangleLight_1.Bottom));
            }
            return Empty;
        }

        public void Offset(double double_0, double double_1)
        {
            Left += double_0;
            Top += double_1;
            Right += double_0;
            Bottom += double_1;
        }

        public void Offset(ref double double_0, ref double double_1)
        {
            Left += double_0;
            Top += double_1;
            Right += double_0;
            Bottom += double_1;
        }

        public static RectangleLight Union(RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
        {
            double double_ = Math.Min(rectangleLight_0.Left, rectangleLight_1.Left);
            double double_2 = Math.Max(rectangleLight_0.Right, rectangleLight_1.Right);
            double double_3 = Math.Min(rectangleLight_0.Top, rectangleLight_1.Top);
            double double_4 = Math.Max(rectangleLight_0.Bottom, rectangleLight_1.Bottom);
            return FromLTRB(double_, double_3, double_2, double_4);
        }

        public static RectangleLight UnionAll(List<RectangleLight> list_0)
        {
            if (list_0.Count == 0)
            {
                return Zero;
            }
            RectangleLight rectangleLight = list_0[0];
            double left = rectangleLight.Left;
            double top = rectangleLight.Top;
            double right = rectangleLight.Right;
            double bottom = rectangleLight.Bottom;
            foreach (RectangleLight item in list_0)
            {
                if (item.Left < left)
                {
                    left = item.Left;
                }
                if (item.Top < top)
                {
                    top = item.Top;
                }
                if (item.Right > right)
                {
                    right = item.Right;
                }
                if (item.Bottom > bottom)
                {
                    bottom = item.Bottom;
                }
            }
            return FromLTRB(left, top, right, bottom);
        }

        public double Area()
        {
            return Height * Width;
        }

        public override string ToString()
        {
            return $"{{Left={Left}, Top={Top}, Right={Right}, Bottom={Bottom}, Width={Width}, Height={Height}}}";
        }
    }
}
