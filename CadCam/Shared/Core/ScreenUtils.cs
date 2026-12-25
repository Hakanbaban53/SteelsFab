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
            double double_ = Math.Min(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double double_2 = Math.Min(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            double double_3 = Math.Abs(firstUnitPoint.XWhole - secondUnitPoint.XWhole);
            double double_4 = Math.Abs(firstUnitPoint.YWhole - secondUnitPoint.YWhole);
            return GetRect(double_, double_2, double_3, double_4);
        }

        public static RectangleF GetRect(double double0, double double1, double double2, double double3)
        {
            return new RectangleF(double0, double1, double2, double3);
        }

        public static Envelope GetEnvelope(double double0, double double1, double double2, double double3)
        {
            double num = CommonConstants.MMScan / 2.0;
            if ((double2 - double0).EqualsInPrecision4(0.0))
            {
                double0 -= num;
                double2 += num;
            }
            if ((double3 - double1).EqualsInPrecision4(0.0))
            {
                double1 -= num;
                double3 += num;
            }
            return new Envelope(double0, double1, double2, double3);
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
            double double_2 = unitPoint.XWhole - firstRadius;
            double double_3 = unitPoint.YWhole - secondRadius;
            double double_4 = firstRadius * 2.0;
            double double_5 = secondRadius * 2.0;
            return GetRect(double_2, double_3, double_4, double_5);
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

        internal static Envelope Smethod_0(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double double_ = Math.Min(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double double_2 = Math.Min(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            double double_3 = Math.Max(firstUnitPoint.XWhole, secondUnitPoint.XWhole);
            double double_4 = Math.Max(firstUnitPoint.YWhole, secondUnitPoint.YWhole);
            return GetEnvelope(double_, double_2, double_3, double_4);
        }

        internal static Envelope Smethod1(UnitPoint unitPoint, double double_0, double double_1)
        {
            double double_2 = unitPoint.XWhole - double_0;
            double double_3 = unitPoint.YWhole - double_1;
            double double_4 = unitPoint.XWhole + double_0;
            double double_5 = unitPoint.YWhole + double_1;
            return GetEnvelope(double_2, double_3, double_4, double_5);
        }

        internal static Envelope Smethod2(CommonEnums.EArc3PDirection eArc3PDirection_0, UnitPoint startPoint, UnitPoint endPoint, double startAngle, double endAngle, UnitPoint centerPoint, double radius)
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
            if (eArc3PDirection_0 == CommonEnums.EArc3PDirection.kCW)
            {
                flag = !flag;
                flag2 = !flag2;
                flag3 = !flag3;
                flag4 = !flag4;
            }
            double double_3 = flag4 ? (centerPoint.XWhole + radius) : Math.Max(startPoint.XWhole, endPoint.XWhole);
            double double_4 = flag ? (centerPoint.YWhole + radius) : Math.Max(startPoint.YWhole, endPoint.YWhole);
            double double_5 = flag2 ? (centerPoint.XWhole - radius) : Math.Min(startPoint.XWhole, endPoint.XWhole);
            double double_6 = flag3 ? (centerPoint.YWhole - radius) : Math.Min(startPoint.YWhole, endPoint.YWhole);
            return GetEnvelope(double_5, double_6, double_3, double_4);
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
            return GetEnvelope(num, num3, xWhole, num4);
        }

        internal static Envelope Smethod_4(IList<UnitPoint> unitPoints)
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

        internal static Envelope Smethod5(List<IDrawObject>? drawObjects)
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
