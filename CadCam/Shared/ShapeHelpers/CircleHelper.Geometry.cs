using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class CircleHelper
    {
        public static UnitPoint PointOnCircle(UnitPoint unitPoint, double radius, double angle)
        {
            return PointOnCircle(unitPoint.XWhole, unitPoint.YWhole, radius, angle);
        }

        public static UnitPoint PointOnCircle(double xWhole, double yWhole, double radius, double angle)
        {
            double pointY = yWhole + (Math.Sin(angle) * radius);
            double pointX = xWhole + (Math.Cos(angle) * radius);
            return new UnitPoint(pointX, pointY);
        }

        public static UnitPoint PointOnCircle(UnitPoint unitPoint, double radius, double angle, bool isDegrees)
        {
            if (isDegrees)
            {
                angle = ConversionHelper.DegressToRadians(angle);
            }
            return PointOnCircle(unitPoint, radius, angle);
        }

        public static int CircleCirlceIntersection(double firstX, double firstY, double firstRadius, double secondCenterX, double secondCenterY, double secondRadius, ref double hitX, ref double hitY, ref double secondX, ref double secondY)
        {
            double num = secondCenterX - firstX;
            double deltaY = secondCenterY - firstY;
            double centerDistance = Math.Sqrt(Math.Pow(deltaY, 2.0) + Math.Pow(num, 2.0));
            if (centerDistance > firstRadius + secondRadius)
            {
                return 0;
            }
            if (centerDistance < Math.Abs(firstRadius - secondRadius))
            {
                return 0;
            }
            double alongDistance = ((firstRadius * firstRadius) - (secondRadius * secondRadius) + (centerDistance * centerDistance)) / (2.0 * centerDistance);
            double middleX = firstX + (num * alongDistance / centerDistance);
            double middleY = firstY + (deltaY * alongDistance / centerDistance);
            double halfChord = Math.Sqrt(Math.Pow(firstRadius, 2.0) - Math.Pow(alongDistance, 2.0));
            double offsetX = (0.0 - deltaY) * (halfChord / centerDistance);
            double offsetY = num * (halfChord / centerDistance);
            hitX = middleX + offsetX;
            secondX = middleX - offsetX;
            hitY = middleY + offsetY;
            secondY = middleY - offsetY;
            return 1;
        }
    }
}
