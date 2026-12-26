using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    [ProtoContract(SkipConstructor = true)]
    internal class RectangleLight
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

        public bool IsEmpty => double.IsNaN(Left) && double.IsNaN(Top) && double.IsNaN(Right) && double.IsNaN(Bottom);

        public bool IsZero => Left == 0.0 && Top == 0.0 && Right == 0.0 && Bottom == 0.0;

        public bool IsNull => double.IsPositiveInfinity(Left) && double.IsPositiveInfinity(Top) && double.IsPositiveInfinity(Right) && double.IsPositiveInfinity(Bottom);

        public RectangleLight(double double0, double top, double double2, double double3)
        {
            Left = double0;
            Top = top;
            Right = double0 + double2;
            Bottom = top + double3;
        }

        public RectangleLight(int _, double double0, double top, double double2, double bottom)
        {
            Left = double0;
            Top = top;
            Right = double2;
            Bottom = bottom;
        }

        public static RectangleLight New(double double0, double double1, double double2, double double3)
        {
            return new RectangleLight(double0, double1, double2, double3);
        }

        public static RectangleLight New(RectangleF rectangleF0)
        {
            return new RectangleLight(rectangleF0.X, rectangleF0.Y, rectangleF0.Width, rectangleF0.Height);
        }

        public static RectangleLight FromLTRB(double xWhole, double double1, double double2, double bottom)
        {
            return new RectangleLight(1, xWhole, double1, double2, bottom);
        }

        public bool Contains(double otherUnitPointX, double otherUnitPointY)
        {
            return otherUnitPointX >= Left && otherUnitPointY >= Top && otherUnitPointX <= Right && otherUnitPointY <= Bottom;
        }

        public bool Contains(RectangleLight rectangleLight0)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            return Contains(rectangleLight0.Left, rectangleLight0.Top) && Contains(rectangleLight0.Right, rectangleLight0.Bottom);
        }

        public bool Contains(ref double double0, ref double double1)
        {
            return double0 >= Left && double1 >= Top && double0 <= Right && double1 <= Bottom;
        }

        public bool Contains(ref RectangleLight rectangleLight0)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            return Contains(ref rectangleLight0.Left, ref rectangleLight0.Top) && Contains(ref rectangleLight0.Right, ref rectangleLight0.Bottom);
        }

        public bool ContainsIn4Precision(ref double double0, ref double double1)
        {
            double num = Math.Round(double0, 4);
            if (num < Math.Round(Left, 4))
            {
                return false;
            }
            double num2 = Math.Round(double1, 4);
            return num2 >= Math.Round(Top, 4) && num <= Math.Round(Right, 4) && num2 <= Math.Round(Bottom, 4);
        }

        public bool ContainsIn4Precision(ref RectangleLight rectangleLight0)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            return ContainsIn4Precision(ref rectangleLight0.Left, ref rectangleLight0.Top) && ContainsIn4Precision(ref rectangleLight0.Right, ref rectangleLight0.Bottom);
        }

        public bool IntersectsWith(RectangleLight rectangleLight0)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            return rectangleLight0.Left < Right && Left < rectangleLight0.Right && rectangleLight0.Top < Bottom && Top < rectangleLight0.Bottom;
        }

        public static RectangleLight Intersect(RectangleLight rectangleLight0, RectangleLight rectangleLight1)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            return rectangleLight0.IntersectsWith(rectangleLight1)
                ? FromLTRB(Math.Max(rectangleLight0.Left, rectangleLight1.Left), Math.Max(rectangleLight0.Top, rectangleLight1.Top), Math.Min(rectangleLight0.Right, rectangleLight1.Right), Math.Min(rectangleLight0.Bottom, rectangleLight1.Bottom))
                : Empty;
        }

        public void Offset(double unitPointX, double yWhole)
        {
            Left += unitPointX;
            Top += yWhole;
            Right += unitPointX;
            Bottom += yWhole;
        }

        public void Offset(ref double double0, ref double top)
        {
            Left += double0;
            Top += top;
            Right += double0;
            Bottom += top;
        }

        public static RectangleLight Union(RectangleLight rectangleLight0, RectangleLight rectangleLight1)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            ArgumentNullException.ThrowIfNull(rectangleLight1);
            double value6 = Math.Min(rectangleLight0.Left, rectangleLight1.Left);
            double value7 = Math.Max(rectangleLight0.Right, rectangleLight1.Right);
            double value8 = Math.Min(rectangleLight0.Top, rectangleLight1.Top);
            double value9 = Math.Max(rectangleLight0.Bottom, rectangleLight1.Bottom);
            return FromLTRB(value6, value8, value7, value9);
        }

        public static RectangleLight UnionAll(IReadOnlyList<RectangleLight> rectangleLights)
        {
            ArgumentNullException.ThrowIfNull(rectangleLights);
            if (rectangleLights.Count == 0)
            {
                return Zero;
            }
            RectangleLight rectangleLight = rectangleLights[0];
            double left = rectangleLight.Left;
            double top = rectangleLight.Top;
            double right = rectangleLight.Right;
            double bottom = rectangleLight.Bottom;
            foreach (RectangleLight item in rectangleLights)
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
