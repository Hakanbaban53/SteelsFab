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

        public RectangleLight(double left, double top, double rectangleWidth, double rectangleHeight)
        {
            Left = left;
            Top = top;
            Right = left + rectangleWidth;
            Bottom = top + rectangleHeight;
        }

        public RectangleLight(int _, double xWhole, double top, double right, double bottom)
        {
            Left = xWhole;
            Top = top;
            Right = right;
            Bottom = bottom;
        }

        public static RectangleLight New(double left, double top, double rectangleWidth, double rectangleHeight)
        {
            return new RectangleLight(left, top, rectangleWidth, rectangleHeight);
        }

        public static RectangleLight New(RectangleF source)
        {
            return new RectangleLight(source.X, source.Y, source.Width, source.Height);
        }

        public static RectangleLight FromLTRB(double xWhole, double top, double right, double bottom)
        {
            return new RectangleLight(1, xWhole, top, right, bottom);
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

        public bool Contains(ref double x, ref double y)
        {
            return x >= Left && y >= Top && x <= Right && y <= Bottom;
        }

        public bool Contains(ref RectangleLight rectangleLight0)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            return Contains(ref rectangleLight0.Left, ref rectangleLight0.Top) && Contains(ref rectangleLight0.Right, ref rectangleLight0.Bottom);
        }

        public bool ContainsIn4Precision(ref double x, ref double y)
        {
            double num = Math.Round(x, 4);
            if (num < Math.Round(Left, 4))
            {
                return false;
            }
            double roundedY = Math.Round(y, 4);
            return roundedY >= Math.Round(Top, 4) && num <= Math.Round(Right, 4) && roundedY <= Math.Round(Bottom, 4);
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

        public void Offset(ref double offsetX, ref double top)
        {
            Left += offsetX;
            Top += top;
            Right += offsetX;
            Bottom += top;
        }

        public static RectangleLight Union(RectangleLight rectangleLight0, RectangleLight rectangleLight1)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            ArgumentNullException.ThrowIfNull(rectangleLight1);
            double xWhole = Math.Min(rectangleLight0.Left, rectangleLight1.Left);
            double right = Math.Max(rectangleLight0.Right, rectangleLight1.Right);
            double top = Math.Min(rectangleLight0.Top, rectangleLight1.Top);
            double bottom = Math.Max(rectangleLight0.Bottom, rectangleLight1.Bottom);
            return FromLTRB(xWhole, top, right, bottom);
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
