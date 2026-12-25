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

        public static RectangleF GetRect(UnitPoint unitPoint, double double0)
        {
            return GetRect(unitPoint, double0, double0);
        }

        public static RectangleF GetRect(UnitPoint unitPoint0, UnitPoint unitPoint1, double double0, double double1, UnitPoint unitPoint2, double double2)
        {
            if (double1 > 360.0)
            {
                double1 -= 360.0;
            }
            bool flag;
            bool flag2;
            bool flag3;
            bool flag4;
            if (double0 < double1)
            {
                flag = double0 <= 90.0 && double1 >= 90.0;
                flag2 = double0 <= 180.0 && double1 >= 180.0;
                flag3 = double0 <= 270.0 && double1 >= 270.0;
                flag4 = double0 == 0.0 || double1 == 0.0;
            }
            else
            {
                flag = !(90.0 >= double1) || !(90.0 <= double0);
                flag2 = !(180.0 >= double1) || !(180.0 <= double0);
                flag3 = !(270.0 >= double1) || !(270.0 <= double0);
                flag4 = !(360.0 >= double1) || !(360.0 <= double0);
            }
            double num = flag4 ? (unitPoint2.XWhole + double2) : Math.Max(unitPoint0.XWhole, unitPoint1.XWhole);
            double num2 = flag ? (unitPoint2.YWhole + double2) : Math.Max(unitPoint0.YWhole, unitPoint1.YWhole);
            double num3 = flag2 ? (unitPoint2.XWhole - double2) : Math.Min(unitPoint0.XWhole, unitPoint1.XWhole);
            double num4 = flag3 ? (unitPoint2.YWhole - double2) : Math.Min(unitPoint0.YWhole, unitPoint1.YWhole);
            return new RectangleF(num3, num4, num - num3, num2 - num4);
        }

        public static RectangleF GetRect(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2, double double2, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            CurveParameter curveParam = new(unitPoint2, double2, unitPoint0, unitPoint1, eArc3PDirection0);
            return GetRect(curveParam);
        }

        public static RectangleF GetRect(CurveParameter curveParam)
        {
            double num;
            double num2;
            ArgumentNullException.ThrowIfNull(curveParam);
            if (curveParam.StartPoint.XWhole < curveParam.EndPoint.XWhole)
            {
                num = curveParam.StartPoint.XWhole;
                num2 = curveParam.EndPoint.XWhole;
            }
            else
            {
                num = curveParam.EndPoint.XWhole;
                num2 = curveParam.StartPoint.XWhole;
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
                num2 = curveParam.CenterPoint.XWhole + curveParam.Radius;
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
            return new RectangleF(num, num3, num2 - num, num4 - num3);
        }

        public static RectangleF GetRect(UnitPoint unitPoint, double double0, double double1)
        {
            double double_2 = unitPoint.XWhole - double0;
            double double_3 = unitPoint.YWhole - double1;
            double double_4 = double0 * 2.0;
            double double_5 = double1 * 2.0;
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

        internal static Envelope Smethod2(CommonEnums.EArc3PDirection eArc3PDirection_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, double double_1, UnitPoint unitPoint_2, double double_2)
        {
            if (double_1 > 360.0)
            {
                double_1 -= 360.0;
            }
            bool flag;
            bool flag2;
            bool flag3;
            bool flag4;
            if (double_0 < double_1)
            {
                flag = double_0 <= 90.0 && double_1 >= 90.0;
                flag2 = double_0 <= 180.0 && double_1 >= 180.0;
                flag3 = double_0 <= 270.0 && double_1 >= 270.0;
                flag4 = double_0 == 0.0 || double_1 == 0.0;
            }
            else
            {
                flag = !(90.0 >= double_1) || !(90.0 <= double_0);
                flag2 = !(180.0 >= double_1) || !(180.0 <= double_0);
                flag3 = !(270.0 >= double_1) || !(270.0 <= double_0);
                flag4 = !(360.0 >= double_1) || !(360.0 <= double_0);
            }
            if (eArc3PDirection_0 == CommonEnums.EArc3PDirection.kCW)
            {
                flag = !flag;
                flag2 = !flag2;
                flag3 = !flag3;
                flag4 = !flag4;
            }
            double double_3 = flag4 ? (unitPoint_2.XWhole + double_2) : Math.Max(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double double_4 = flag ? (unitPoint_2.YWhole + double_2) : Math.Max(unitPoint_0.YWhole, unitPoint_1.YWhole);
            double double_5 = flag2 ? (unitPoint_2.XWhole - double_2) : Math.Min(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double double_6 = flag3 ? (unitPoint_2.YWhole - double_2) : Math.Min(unitPoint_0.YWhole, unitPoint_1.YWhole);
            return GetEnvelope(double_5, double_6, double_3, double_4);
        }

        internal static Envelope GetEnvelope(CurveParameter curveParam)
        {
            double num;
            double num2;
            if (curveParam.StartPoint.XWhole < curveParam.EndPoint.XWhole)
            {
                num = curveParam.StartPoint.XWhole;
                num2 = curveParam.EndPoint.XWhole;
            }
            else
            {
                num = curveParam.EndPoint.XWhole;
                num2 = curveParam.StartPoint.XWhole;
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
                num2 = curveParam.CenterPoint.XWhole + curveParam.Radius;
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
            return GetEnvelope(num, num3, num2, num4);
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
