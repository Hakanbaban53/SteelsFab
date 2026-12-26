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


        public static UnitPoint GetRotatedPoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double degree)
        {
            double num = ConversionHelper.DegressToRadians(degree);
            double deltaX = firstUnitPoint.XWhole - secondUnitPoint.XWhole;
            double deltaY = firstUnitPoint.YWhole - secondUnitPoint.YWhole;
            double rotatedX = (Math.Cos(num) * deltaX) - (Math.Sin(num) * deltaY) + secondUnitPoint.XWhole;
            double rotatedY = (Math.Sin(num) * deltaX) + (Math.Cos(num) * deltaY) + secondUnitPoint.YWhole;
            return new UnitPoint(rotatedX, rotatedY);
        }

        public static UnitPoint GetScallingOffset(UnitPoint firstUnitPoint, SizeF sizeF0, UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = firstUnitPoint;
            unitPoint -= secondUnitPoint;
            unitPoint *= sizeF0;
            return unitPoint + secondUnitPoint;
        }

        public static UnitPoint GetScaledPoint(UnitPoint unitPoint, double factorX, double factorY)
        {
            return new UnitPoint(unitPoint.XWhole * factorX, unitPoint.YWhole * factorY);
        }

        public static UnitPoint GetScaledPoint(UnitPoint origin, UnitPoint point, double scaleX, double scaleY)
        {
            return origin + GetScaledPoint(point - origin, scaleX, scaleY);
        }

        public static UnitPoint GetNearestPoint(UnitPoint unitPoint, IReadOnlyList<UnitPoint> unitPoints)
        {
            UnitPoint result = default;
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Count > 0)
            {
                result = unitPoints[0];
                double num = Distance(unitPoint, unitPoints[0]);
                for (int i = 1; i < unitPoints.Count; i++)
                {
                    double distance = Distance(unitPoint, unitPoints[i]);
                    if (distance < num)
                    {
                        result = unitPoints[i];
                        num = distance;
                    }
                }
            }
            return result;
        }

        public static UnitPoint GetSkewPoint(UnitPoint unitPoint, double skewAngle)
        {
            double num = Math.Tan(ConversionHelper.DegressToRadians(skewAngle));
            return new UnitPoint(unitPoint.XWhole + (num * unitPoint.YWhole), unitPoint.YWhole);
        }

        public static CommonEnums.PointDirection GetDirection(UnitPoint endPoint, UnitPoint unitPoint, UnitPoint startPoint)
        {
            double num = ((unitPoint.Y - endPoint.Y) * (startPoint.X - unitPoint.X)) - ((startPoint.Y - unitPoint.Y) * (unitPoint.X - endPoint.X));
            return num == 0.0
                ? CommonEnums.PointDirection.Collinear
                : num > 0.0 ? CommonEnums.PointDirection.CW : num < 0.0 ? CommonEnums.PointDirection.CCW : CommonEnums.PointDirection.Collinear;
        }

        public static void SwapPoints(ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint)
        {
            (firstUnitPoint, secondUnitPoint) = (secondUnitPoint, firstUnitPoint);
        }

        public static UnitPoint GetRoundToThreePrecisionUnitPoint(UnitPoint unitPoint)
        {
            return !unitPoint.IsNullOrEmpty() && !unitPoint.IsNaN
                ? new UnitPoint(unitPoint.X.RoundToThreePrecision(), unitPoint.Y.RoundToThreePrecision())
                : new UnitPoint(0.0, 0.0);
        }
    }
}
