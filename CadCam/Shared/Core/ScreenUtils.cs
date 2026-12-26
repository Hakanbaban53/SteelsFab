using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ScreenUtils
    {
        public static RectangleF GetRect(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double left = Math.Min(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double top = Math.Min(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            double absoluteDeltaX = Math.Abs(firstUnitPoint.XWhole - secondUnitPoint.XWhole);
            double absoluteDeltaY = Math.Abs(firstUnitPoint.YWhole - secondUnitPoint.YWhole);
            return GetRect(left, top, absoluteDeltaX, absoluteDeltaY);
        }

        public static RectangleF GetRect(double left, double top, double absoluteDeltaX, double absoluteDeltaY)
        {
            return new RectangleF(left, top, absoluteDeltaX, absoluteDeltaY);
        }

        public static Envelope GetEnvelope(double xWhole, double yWhole, double maximumX, double maximumY)
        {
            double num = CommonConstants.MMScan / 2.0;
            if ((maximumX - xWhole).EqualsInPrecision4(0.0))
            {
                xWhole -= num;
                maximumX += num;
            }
            if ((maximumY - yWhole).EqualsInPrecision4(0.0))
            {
                yWhole -= num;
                maximumY += num;
            }
            return new Envelope(xWhole, yWhole, maximumX, maximumY);
        }

        public static RectangleF GetRect(UnitPoint[] unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Length > 0)
            {
                double xWhole = unitPoints[0].XWhole;
                double otherXWhole = unitPoints[0].XWhole;
                double yWhole = unitPoints[0].YWhole;
                double otherYWhole = unitPoints[0].YWhole;
                for (int i = 1; i < unitPoints.Length; i++)
                {
                    if (otherXWhole < unitPoints[i].XWhole)
                    {
                        otherXWhole = unitPoints[i].XWhole;
                    }
                    if (xWhole > unitPoints[i].XWhole)
                    {
                        xWhole = unitPoints[i].XWhole;
                    }
                    if (yWhole > unitPoints[i].YWhole)
                    {
                        yWhole = unitPoints[i].YWhole;
                    }
                    if (otherYWhole < unitPoints[i].YWhole)
                    {
                        otherYWhole = unitPoints[i].YWhole;
                    }
                }
                return new RectangleF(xWhole, yWhole, otherXWhole - xWhole, otherYWhole - yWhole);
            }
            return new RectangleF(0.0, 0.0, 0.0, 0.0);
        }

        public static RectangleF GetRect(UnitPoint unitPoint, double radius)
        {
            return GetRect(unitPoint, radius, radius);
        }

        public static RectangleF GetRect(UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, UnitPoint centerPoint, double radius)
        {
            if (endAngle > 360.0)
            {
                endAngle -= 360.0;
            }
            bool flag;
            bool includesLeft;
            bool includesTop;
            bool includesRight;
            if (startAngle < endAngle)
            {
                flag = startAngle <= 90.0 && endAngle >= 90.0;
                includesLeft = startAngle <= 180.0 && endAngle >= 180.0;
                includesTop = startAngle <= 270.0 && endAngle >= 270.0;
                includesRight = startAngle == 0.0 || endAngle == 0.0;
            }
            else
            {
                flag = !(90.0 >= endAngle) || !(90.0 <= startAngle);
                includesLeft = !(180.0 >= endAngle) || !(180.0 <= startAngle);
                includesTop = !(270.0 >= endAngle) || !(270.0 <= startAngle);
                includesRight = !(360.0 >= endAngle) || !(360.0 <= startAngle);
            }
            double num = includesRight ? (centerPoint.XWhole + radius) : Math.Max(startPoint.XWhole, endPoint.XWhole);
            double maximumY = flag ? (centerPoint.YWhole + radius) : Math.Max(startPoint.YWhole, endPoint.YWhole);
            double minimumX = includesLeft ? (centerPoint.XWhole - radius) : Math.Min(startPoint.XWhole, endPoint.XWhole);
            double minimumY = includesTop ? (centerPoint.YWhole - radius) : Math.Min(startPoint.YWhole, endPoint.YWhole);
            return new RectangleF(minimumX, minimumY, num - minimumX, maximumY - minimumY);
        }

        public static RectangleF GetRect(UnitPoint startPoint, UnitPoint endPoint, UnitPoint centerPoint, double radius, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            CurveParameter curveParam = new(centerPoint, radius, startPoint, endPoint, eArc3PDirection0);
            return GetRect(curveParam);
        }

        public static RectangleF GetRect(CurveParameter curveParam)
        {
            double num;
            double xWhole;
            ArgumentNullException.ThrowIfNull(curveParam);
            if (curveParam.StartPoint.XWhole < curveParam.EndPoint.XWhole)
            {
                num = curveParam.StartPoint.XWhole;
                xWhole = curveParam.EndPoint.XWhole;
            }
            else
            {
                num = curveParam.EndPoint.XWhole;
                xWhole = curveParam.StartPoint.XWhole;
            }

            double firstY;
            double secondY;
            if (curveParam.StartPoint.YWhole < curveParam.EndPoint.YWhole)
            {
                firstY = curveParam.StartPoint.YWhole;
                secondY = curveParam.EndPoint.YWhole;
            }
            else
            {
                firstY = curveParam.EndPoint.YWhole;
                secondY = curveParam.StartPoint.YWhole;
            }
            if (curveParam.IsAngleOnCurve(0.0, 0.1))
            {
                xWhole = curveParam.CenterPoint.XWhole + curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(180.0, 0.1))
            {
                num = curveParam.CenterPoint.XWhole - curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(90.0, 0.1))
            {
                secondY = curveParam.CenterPoint.YWhole + curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(270.0, 0.1))
            {
                firstY = curveParam.CenterPoint.YWhole - curveParam.Radius;
            }
            return new RectangleF(num, firstY, xWhole - num, secondY - firstY);
        }

        public static RectangleF GetRect(UnitPoint unitPoint, double firstRadius, double secondRadius)
        {
            double left = unitPoint.XWhole - firstRadius;
            double top = unitPoint.YWhole - secondRadius;
            double absoluteDeltaX = firstRadius * 2.0;
            double absoluteDeltaY = secondRadius * 2.0;
            return GetRect(left, top, absoluteDeltaX, absoluteDeltaY);
        }

        public static RectangleF GetRect(IReadOnlyList<UnitPoint> unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Count > 0)
            {
                double xWhole = unitPoints[0].XWhole;
                double otherXWhole = unitPoints[0].XWhole;
                double yWhole = unitPoints[0].YWhole;
                double otherYWhole = unitPoints[0].YWhole;
                for (int i = 1; i < unitPoints.Count; i++)
                {
                    if (otherXWhole < unitPoints[i].XWhole)
                    {
                        otherXWhole = unitPoints[i].XWhole;
                    }
                    if (xWhole > unitPoints[i].XWhole)
                    {
                        xWhole = unitPoints[i].XWhole;
                    }
                    if (yWhole > unitPoints[i].YWhole)
                    {
                        yWhole = unitPoints[i].YWhole;
                    }
                    if (otherYWhole < unitPoints[i].YWhole)
                    {
                        otherYWhole = unitPoints[i].YWhole;
                    }
                }
                return new RectangleF(xWhole, yWhole, otherXWhole - xWhole, otherYWhole - yWhole);
            }
            return new RectangleF(0.0, 0.0, 0.0, 0.0);
        }

        internal static Envelope GetEnvelopeBetween(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double xWhole = Math.Min(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double yWhole = Math.Min(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            double maximumX = Math.Max(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double maximumY = Math.Max(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            return GetEnvelope(xWhole, yWhole, maximumX, maximumY);
        }

        internal static Envelope GetEnvelopeAround(UnitPoint unitPoint, double halfWidth, double halfHeight)
        {
            double xWhole = unitPoint.XWhole - halfWidth;
            double yWhole = unitPoint.YWhole - halfHeight;
            double maximumX = unitPoint.XWhole + halfWidth;
            double maximumY = unitPoint.YWhole + halfHeight;
            return GetEnvelope(xWhole, yWhole, maximumX, maximumY);
        }

        internal static Envelope GetArcEnvelope(CommonEnums.EArc3PDirection eArc3PDirection, UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, UnitPoint centerPoint, double radius)
        {
            if (endAngle > 360.0)
            {
                endAngle -= 360.0;
            }
            bool flag;
            bool includesLeft;
            bool includesTop;
            bool includesRight;
            if (startAngle < endAngle)
            {
                flag = startAngle <= 90.0 && endAngle >= 90.0;
                includesLeft = startAngle <= 180.0 && endAngle >= 180.0;
                includesTop = startAngle <= 270.0 && endAngle >= 270.0;
                includesRight = startAngle == 0.0 || endAngle == 0.0;
            }
            else
            {
                flag = !(90.0 >= endAngle) || !(90.0 <= startAngle);
                includesLeft = !(180.0 >= endAngle) || !(180.0 <= startAngle);
                includesTop = !(270.0 >= endAngle) || !(270.0 <= startAngle);
                includesRight = !(360.0 >= endAngle) || !(360.0 <= startAngle);
            }
            if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
            {
                flag = !flag;
                includesLeft = !includesLeft;
                includesTop = !includesTop;
                includesRight = !includesRight;
            }
            double maximumX = includesRight ? (centerPoint.XWhole + radius) : Math.Max(startPoint.XWhole, endPoint.XWhole);
            double maximumY = flag ? (centerPoint.YWhole + radius) : Math.Max(startPoint.YWhole, endPoint.YWhole);
            double xWhole = includesLeft ? (centerPoint.XWhole - radius) : Math.Min(startPoint.XWhole, endPoint.XWhole);
            double yWhole = includesTop ? (centerPoint.YWhole - radius) : Math.Min(startPoint.YWhole, endPoint.YWhole);
            return GetEnvelope(xWhole, yWhole, maximumX, maximumY);
        }

        internal static Envelope GetEnvelope(CurveParameter curveParam)
        {
            double num;
            double xWhole;
            if (curveParam.StartPoint.XWhole < curveParam.EndPoint.XWhole)
            {
                num = curveParam.StartPoint.XWhole;
                xWhole = curveParam.EndPoint.XWhole;
            }
            else
            {
                num = curveParam.EndPoint.XWhole;
                xWhole = curveParam.StartPoint.XWhole;
            }

            double yWhole;
            double secondY;
            if (curveParam.StartPoint.YWhole < curveParam.EndPoint.YWhole)
            {
                yWhole = curveParam.StartPoint.YWhole;
                secondY = curveParam.EndPoint.YWhole;
            }
            else
            {
                yWhole = curveParam.EndPoint.YWhole;
                secondY = curveParam.StartPoint.YWhole;
            }
            if (curveParam.IsAngleOnCurve(0.0, 0.1))
            {
                xWhole = curveParam.CenterPoint.XWhole + curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(180.0, 0.1))
            {
                num = curveParam.CenterPoint.XWhole - curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(90.0, 0.1))
            {
                secondY = curveParam.CenterPoint.YWhole + curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(270.0, 0.1))
            {
                yWhole = curveParam.CenterPoint.YWhole - curveParam.Radius;
            }
            return GetEnvelope(num, yWhole, xWhole, secondY);
        }

        internal static Envelope GetPointsEnvelope(IList<UnitPoint> unitPoints)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return new Envelope();
            }
            double xWhole = unitPoints[0].XWhole;
            double otherXWhole = unitPoints[0].XWhole;
            double yWhole = unitPoints[0].YWhole;
            double otherYWhole = unitPoints[0].YWhole;
            for (int i = 1; i < unitPoints.Count; i++)
            {
                UnitPoint unitPoint = unitPoints[i];
                if (otherXWhole < unitPoint.XWhole)
                {
                    otherXWhole = unitPoint.XWhole;
                }
                else if (xWhole > unitPoint.XWhole)
                {
                    xWhole = unitPoint.XWhole;
                }
                if (otherYWhole < unitPoint.YWhole)
                {
                    otherYWhole = unitPoint.YWhole;
                }
                else if (yWhole > unitPoint.YWhole)
                {
                    yWhole = unitPoint.YWhole;
                }
            }
            return GetEnvelope(xWhole, yWhole, otherXWhole, otherYWhole);
        }

        internal static Envelope GetObjectsEnvelope(List<IDrawObject>? drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return new Envelope();
            }
            Envelope envelope = drawObjects[0].GetEnvelope();
            double x = envelope.X1;
            double y = envelope.Y1;
            double x2 = envelope.X2;
            double y2 = envelope.Y2;
            for (int i = 1; i < drawObjects.Count; i++)
            {
                Envelope otherEnvelope = drawObjects[i].GetEnvelope();
                if (x2 < otherEnvelope.X2)
                {
                    x2 = otherEnvelope.X2;
                }
                if (x > otherEnvelope.X1)
                {
                    x = otherEnvelope.X1;
                }
                if (y > otherEnvelope.Y1)
                {
                    y = otherEnvelope.Y1;
                }
                if (y2 < otherEnvelope.Y2)
                {
                    y2 = otherEnvelope.Y2;
                }
            }
            return GetEnvelope(x, y, x2, y2);
        }
    }
}
