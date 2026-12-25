using System.Linq;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class PointHelper
    {
        public static UnitPoint Minimum(IReadOnlyList<UnitPoint> points)
        {
            return new UnitPoint(points.Min(point => point.XWhole), points.Min(point => point.YWhole));
        }

        public static UnitPoint Maximum(IReadOnlyList<UnitPoint> points)
        {
            return new UnitPoint(points.Max(point => point.XWhole), points.Max(point => point.YWhole));
        }


        public static UnitPoint GetRotatedPoint(UnitPoint unitPoint0, UnitPoint unitPoint1, double double0)
        {
            double num = ConversionHelper.DegressToRadians(double0);
            double num2 = unitPoint0.XWhole - unitPoint1.XWhole;
            double num3 = unitPoint0.YWhole - unitPoint1.YWhole;
            double double_1 = (Math.Cos(num) * num2) - (Math.Sin(num) * num3) + unitPoint1.XWhole;
            double double_2 = (Math.Sin(num) * num2) + (Math.Cos(num) * num3) + unitPoint1.YWhole;
            return new UnitPoint(double_1, double_2);
        }

        public static UnitPoint GetScallingOffset(UnitPoint unitPoint0, SizeF sizeF0, UnitPoint unitPoint1)
        {
            UnitPoint unitPoint = unitPoint0;
            unitPoint -= unitPoint1;
            unitPoint *= sizeF0;
            return unitPoint + unitPoint1;
        }

        public static UnitPoint GetScaledPoint(UnitPoint unitPoint0, double double0, double double1)
        {
            return new UnitPoint(unitPoint0.XWhole * double0, unitPoint0.YWhole * double1);
        }

        public static UnitPoint GetScaledPoint(UnitPoint origin, UnitPoint point, double scaleX, double scaleY)
        {
            return origin + GetScaledPoint(point - origin, scaleX, scaleY);
        }

        public static UnitPoint GetNearestPoint(UnitPoint unitPoint0, IReadOnlyList<UnitPoint> list0)
        {
            UnitPoint result = default;
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count > 0)
            {
                result = list0[0];
                double num = Distance(unitPoint0, list0[0]);
                for (int i = 1; i < list0.Count; i++)
                {
                    double num2 = Distance(unitPoint0, list0[i]);
                    if (num2 < num)
                    {
                        result = list0[i];
                        num = num2;
                    }
                }
            }
            return result;
        }

        public static UnitPoint GetSkewPoint(UnitPoint unitPoint0, double double0)
        {
            double num = Math.Tan(ConversionHelper.DegressToRadians(double0));
            return new UnitPoint(unitPoint0.XWhole + (num * unitPoint0.YWhole), unitPoint0.YWhole);
        }

        public static CommonEnums.PointDirection GetDirection(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2)
        {
            double num = ((unitPoint1.Y - unitPoint0.Y) * (unitPoint2.X - unitPoint1.X)) - ((unitPoint2.Y - unitPoint1.Y) * (unitPoint1.X - unitPoint0.X));
            return num == 0.0
                ? CommonEnums.PointDirection.Collinear
                : num > 0.0 ? CommonEnums.PointDirection.CW : num < 0.0 ? CommonEnums.PointDirection.CCW : CommonEnums.PointDirection.Collinear;
        }

        public static void SwapPoints(ref UnitPoint unitPoint0, ref UnitPoint unitPoint1)
        {
            (unitPoint0, unitPoint1) = (unitPoint1, unitPoint0);
        }

        public static UnitPoint GetRoundToThreePrecisionUnitPoint(UnitPoint unitPoint0)
        {
            return !unitPoint0.IsNullOrEmpty() && !unitPoint0.IsNaN
                ? new UnitPoint(unitPoint0.X.RoundToThreePrecision(), unitPoint0.Y.RoundToThreePrecision())
                : new UnitPoint(0.0, 0.0);
        }
    }
}
