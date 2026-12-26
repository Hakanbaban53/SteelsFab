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
            double value6 = Math.Min(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double value7 = Math.Min(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            double absoluteDeltaX = Math.Abs(firstUnitPoint.XWhole - secondUnitPoint.XWhole);
            double absoluteDeltaY = Math.Abs(firstUnitPoint.YWhole - secondUnitPoint.YWhole);
            return GetRect(value6, value7, absoluteDeltaX, absoluteDeltaY);
        }

        public static RectangleF GetRect(double double0, double double1, double absoluteDeltaX, double absoluteDeltaY)
        {
            return new RectangleF(double0, double1, absoluteDeltaX, absoluteDeltaY);
        }

        public static Envelope GetEnvelope(double xWhole, double yWhole, double double2, double double3)
        {
            double num = CommonConstants.MMScan / 2.0;
            if ((double2 - xWhole).EqualsInPrecision4(0.0))
            {
                xWhole -= num;
                double2 += num;
            }
            if ((double3 - yWhole).EqualsInPrecision4(0.0))
            {
                yWhole -= num;
                double3 += num;
            }
            return new Envelope(xWhole, yWhole, double2, double3);
        }

        public static RectangleF GetRect(UnitPoint[] unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Length > 0)
            {
                double xWhole = unitPoints[0].XWhole;
                double xWhole2 = unitPoints[0].XWhole;
                double yWhole = unitPoints[0].YWhole;
                double yWhole2 = unitPoints[0].YWhole;
                for (int i = 1; i < unitPoints.Length; i++)
                {
                    if (xWhole2 < unitPoints[i].XWhole)
                    {
                        xWhole2 = unitPoints[i].XWhole;
                    }
                    if (xWhole > unitPoints[i].XWhole)
                    {
                        xWhole = unitPoints[i].XWhole;
                    }
                    if (yWhole > unitPoints[i].YWhole)
                    {
                        yWhole = unitPoints[i].YWhole;
                    }
                    if (yWhole2 < unitPoints[i].YWhole)
                    {
                        yWhole2 = unitPoints[i].YWhole;
                    }
                }
                return new RectangleF(xWhole, yWhole, xWhole2 - xWhole, yWhole2 - yWhole);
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
            bool flag2;
            bool flag3;
            bool flag4;
            if (startAngle < endAngle)
            {
                flag = startAngle <= 90.0 && endAngle >= 90.0;
                flag2 = startAngle <= 180.0 && endAngle >= 180.0;
                flag3 = startAngle <= 270.0 && endAngle >= 270.0;
                flag4 = startAngle == 0.0 || endAngle == 0.0;
            }
            else
            {
                flag = !(90.0 >= endAngle) || !(90.0 <= startAngle);
                flag2 = !(180.0 >= endAngle) || !(180.0 <= startAngle);
                flag3 = !(270.0 >= endAngle) || !(270.0 <= startAngle);
                flag4 = !(360.0 >= endAngle) || !(360.0 <= startAngle);
            }
            double num = flag4 ? (centerPoint.XWhole + radius) : Math.Max(startPoint.XWhole, endPoint.XWhole);
            double num2 = flag ? (centerPoint.YWhole + radius) : Math.Max(startPoint.YWhole, endPoint.YWhole);
            double num3 = flag2 ? (centerPoint.XWhole - radius) : Math.Min(startPoint.XWhole, endPoint.XWhole);
            double num4 = flag3 ? (centerPoint.YWhole - radius) : Math.Min(startPoint.YWhole, endPoint.YWhole);
            return new RectangleF(num3, num4, num - num3, num2 - num4);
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

            double num3;
            double num4;
            if (curveParam.StartPoint.YWhole < curveParam.EndPoint.YWhole)
            {
                num3 = curveParam.StartPoint.YWhole;
                num4 = curveParam.EndPoint.YWhole;
            }
            else
            {
                num3 = curveParam.EndPoint.YWhole;
                num4 = curveParam.StartPoint.YWhole;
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
                num4 = curveParam.CenterPoint.YWhole + curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(270.0, 0.1))
            {
                num3 = curveParam.CenterPoint.YWhole - curveParam.Radius;
            }
            return new RectangleF(num, num3, xWhole - num, num4 - num3);
        }

        public static RectangleF GetRect(UnitPoint unitPoint, double firstRadius, double secondRadius)
        {
            double value6 = unitPoint.XWhole - firstRadius;
            double value7 = unitPoint.YWhole - secondRadius;
            double absoluteDeltaX = firstRadius * 2.0;
            double absoluteDeltaY = secondRadius * 2.0;
            return GetRect(value6, value7, absoluteDeltaX, absoluteDeltaY);
        }

        public static RectangleF GetRect(IReadOnlyList<UnitPoint> unitPoints)
        {
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Count > 0)
            {
                double xWhole = unitPoints[0].XWhole;
                double xWhole2 = unitPoints[0].XWhole;
                double yWhole = unitPoints[0].YWhole;
                double yWhole2 = unitPoints[0].YWhole;
                for (int i = 1; i < unitPoints.Count; i++)
                {
                    if (xWhole2 < unitPoints[i].XWhole)
                    {
                        xWhole2 = unitPoints[i].XWhole;
                    }
                    if (xWhole > unitPoints[i].XWhole)
                    {
                        xWhole = unitPoints[i].XWhole;
                    }
                    if (yWhole > unitPoints[i].YWhole)
                    {
                        yWhole = unitPoints[i].YWhole;
                    }
                    if (yWhole2 < unitPoints[i].YWhole)
                    {
                        yWhole2 = unitPoints[i].YWhole;
                    }
                }
                return new RectangleF(xWhole, yWhole, xWhole2 - xWhole, yWhole2 - yWhole);
            }
            return new RectangleF(0.0, 0.0, 0.0, 0.0);
        }

        internal static Envelope GetEnvelopeBetween(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double xWhole = Math.Min(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double yWhole = Math.Min(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            double value8 = Math.Max(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double value9 = Math.Max(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            return GetEnvelope(xWhole, yWhole, value8, value9);
        }

        internal static Envelope GetEnvelopeAround(UnitPoint unitPoint, double value6, double value7)
        {
            double xWhole = unitPoint.XWhole - value6;
            double yWhole = unitPoint.YWhole - value7;
            double value10 = unitPoint.XWhole + value6;
            double value11 = unitPoint.YWhole + value7;
            return GetEnvelope(xWhole, yWhole, value10, value11);
        }

        internal static Envelope GetArcEnvelope(CommonEnums.EArc3PDirection eArc3PDirection, UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, UnitPoint centerPoint, double radius)
        {
            if (endAngle > 360.0)
            {
                endAngle -= 360.0;
            }
            bool flag;
            bool flag2;
            bool flag3;
            bool flag4;
            if (startAngle < endAngle)
            {
                flag = startAngle <= 90.0 && endAngle >= 90.0;
                flag2 = startAngle <= 180.0 && endAngle >= 180.0;
                flag3 = startAngle <= 270.0 && endAngle >= 270.0;
                flag4 = startAngle == 0.0 || endAngle == 0.0;
            }
            else
            {
                flag = !(90.0 >= endAngle) || !(90.0 <= startAngle);
                flag2 = !(180.0 >= endAngle) || !(180.0 <= startAngle);
                flag3 = !(270.0 >= endAngle) || !(270.0 <= startAngle);
                flag4 = !(360.0 >= endAngle) || !(360.0 <= startAngle);
            }
            if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
            {
                flag = !flag;
                flag2 = !flag2;
                flag3 = !flag3;
                flag4 = !flag4;
            }
            double value6 = flag4 ? (centerPoint.XWhole + radius) : Math.Max(startPoint.XWhole, endPoint.XWhole);
            double value7 = flag ? (centerPoint.YWhole + radius) : Math.Max(startPoint.YWhole, endPoint.YWhole);
            double xWhole = flag2 ? (centerPoint.XWhole - radius) : Math.Min(startPoint.XWhole, endPoint.XWhole);
            double yWhole = flag3 ? (centerPoint.YWhole - radius) : Math.Min(startPoint.YWhole, endPoint.YWhole);
            return GetEnvelope(xWhole, yWhole, value6, value7);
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
            double num4;
            if (curveParam.StartPoint.YWhole < curveParam.EndPoint.YWhole)
            {
                yWhole = curveParam.StartPoint.YWhole;
                num4 = curveParam.EndPoint.YWhole;
            }
            else
            {
                yWhole = curveParam.EndPoint.YWhole;
                num4 = curveParam.StartPoint.YWhole;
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
                num4 = curveParam.CenterPoint.YWhole + curveParam.Radius;
            }
            if (curveParam.IsAngleOnCurve(270.0, 0.1))
            {
                yWhole = curveParam.CenterPoint.YWhole - curveParam.Radius;
            }
            return GetEnvelope(num, yWhole, xWhole, num4);
        }

        internal static Envelope GetPointsEnvelope(IList<UnitPoint> unitPoints)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return new Envelope();
            }
            double xWhole = unitPoints[0].XWhole;
            double xWhole2 = unitPoints[0].XWhole;
            double yWhole = unitPoints[0].YWhole;
            double yWhole2 = unitPoints[0].YWhole;
            for (int i = 1; i < unitPoints.Count; i++)
            {
                UnitPoint unitPoint = unitPoints[i];
                if (xWhole2 < unitPoint.XWhole)
                {
                    xWhole2 = unitPoint.XWhole;
                }
                else if (xWhole > unitPoint.XWhole)
                {
                    xWhole = unitPoint.XWhole;
                }
                if (yWhole2 < unitPoint.YWhole)
                {
                    yWhole2 = unitPoint.YWhole;
                }
                else if (yWhole > unitPoint.YWhole)
                {
                    yWhole = unitPoint.YWhole;
                }
            }
            return GetEnvelope(xWhole, yWhole, xWhole2, yWhole2);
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
                Envelope envelope2 = drawObjects[i].GetEnvelope();
                if (x2 < envelope2.X2)
                {
                    x2 = envelope2.X2;
                }
                if (x > envelope2.X1)
                {
                    x = envelope2.X1;
                }
                if (y > envelope2.Y1)
                {
                    y = envelope2.Y1;
                }
                if (y2 < envelope2.Y2)
                {
                    y2 = envelope2.Y2;
                }
            }
            return GetEnvelope(x, y, x2, y2);
        }
    }
}
