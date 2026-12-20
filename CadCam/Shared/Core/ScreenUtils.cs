using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class ScreenUtils
    {
        public static RectangleF GetRectInflated(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0)
        {
            double double_1 = Math.Min(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double double_2 = Math.Min(unitPoint_0.YWhole, unitPoint_1.YWhole);
            double double_3 = Math.Abs(unitPoint_0.XWhole - unitPoint_1.XWhole);
            double double_4 = Math.Abs(unitPoint_0.YWhole - unitPoint_1.YWhole);
            RectangleF rect = GetRect(double_1, double_2, double_3, double_4);
            rect.Inflate(double_0, double_0);
            return rect;
        }

        public static RectangleF GetRect(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double double_ = Math.Min(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double double_2 = Math.Min(unitPoint_0.YWhole, unitPoint_1.YWhole);
            double double_3 = Math.Abs(unitPoint_0.XWhole - unitPoint_1.XWhole);
            double double_4 = Math.Abs(unitPoint_0.YWhole - unitPoint_1.YWhole);
            return GetRect(double_, double_2, double_3, double_4);
        }

        public static RectangleF GetRect(double double_0, double double_1, double double_2, double double_3)
        {
            return new RectangleF(double_0, double_1, double_2, double_3);
        }

        public static Envelope GetEnvelope(double double_0, double double_1, double double_2, double double_3)
        {
            double num = CommonConstants.MMScan / 2.0;
            if ((double_2 - double_0).EqualsInPrecision4(0.0))
            {
                double_0 -= num;
                double_2 += num;
            }
            if ((double_3 - double_1).EqualsInPrecision4(0.0))
            {
                double_1 -= num;
                double_3 += num;
            }
            return new Envelope(double_0, double_1, double_2, double_3);
        }

        public static RectangleF GetRect(UnitPoint[] unitPoint_0)
        {
            if (unitPoint_0.Length > 0)
            {
                double xWhole = unitPoint_0[0].XWhole;
                double xWhole2 = unitPoint_0[0].XWhole;
                double yWhole = unitPoint_0[0].YWhole;
                double yWhole2 = unitPoint_0[0].YWhole;
                for (int i = 1; i < unitPoint_0.Length; i++)
                {
                    if (xWhole2 < unitPoint_0[i].XWhole)
                    {
                        xWhole2 = unitPoint_0[i].XWhole;
                    }
                    if (xWhole > unitPoint_0[i].XWhole)
                    {
                        xWhole = unitPoint_0[i].XWhole;
                    }
                    if (yWhole > unitPoint_0[i].YWhole)
                    {
                        yWhole = unitPoint_0[i].YWhole;
                    }
                    if (yWhole2 < unitPoint_0[i].YWhole)
                    {
                        yWhole2 = unitPoint_0[i].YWhole;
                    }
                }
                return new RectangleF(xWhole, yWhole, xWhole2 - xWhole, yWhole2 - yWhole);
            }
            return new RectangleF(0.0, 0.0, 0.0, 0.0);
        }

        public static RectangleF GetRect(UnitPoint unitPoint_0, double double_0)
        {
            return GetRect(unitPoint_0, double_0, double_0);
        }

        public static RectangleF GetRect(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, double double_1, UnitPoint unitPoint_2, double double_2)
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
            double num = flag4 ? (unitPoint_2.XWhole + double_2) : Math.Max(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double num2 = flag ? (unitPoint_2.YWhole + double_2) : Math.Max(unitPoint_0.YWhole, unitPoint_1.YWhole);
            double num3 = flag2 ? (unitPoint_2.XWhole - double_2) : Math.Min(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double num4 = flag3 ? (unitPoint_2.YWhole - double_2) : Math.Min(unitPoint_0.YWhole, unitPoint_1.YWhole);
            return new RectangleF(num3, num4, num - num3, num2 - num4);
        }

        public static RectangleF GetRect(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_2, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            CurveParameter curveParam = new(unitPoint_2, double_2, unitPoint_0, unitPoint_1, eArc3PDirection_0);
            return GetRect(curveParam);
        }

        public static RectangleF GetRect(CurveParameter curveParam)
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
            return new RectangleF(num, num3, num2 - num, num4 - num3);
        }

        public static RectangleF GetRect(UnitPoint unitPoint_0, double double_0, double double_1)
        {
            double double_2 = unitPoint_0.XWhole - double_0;
            double double_3 = unitPoint_0.YWhole - double_1;
            double double_4 = double_0 * 2.0;
            double double_5 = double_1 * 2.0;
            return GetRect(double_2, double_3, double_4, double_5);
        }

        public static RectangleF GetRect(List<UnitPoint> list_0)
        {
            if (list_0.Count > 0)
            {
                double xWhole = list_0[0].XWhole;
                double xWhole2 = list_0[0].XWhole;
                double yWhole = list_0[0].YWhole;
                double yWhole2 = list_0[0].YWhole;
                for (int i = 1; i < list_0.Count; i++)
                {
                    if (xWhole2 < list_0[i].XWhole)
                    {
                        xWhole2 = list_0[i].XWhole;
                    }
                    if (xWhole > list_0[i].XWhole)
                    {
                        xWhole = list_0[i].XWhole;
                    }
                    if (yWhole > list_0[i].YWhole)
                    {
                        yWhole = list_0[i].YWhole;
                    }
                    if (yWhole2 < list_0[i].YWhole)
                    {
                        yWhole2 = list_0[i].YWhole;
                    }
                }
                return new RectangleF(xWhole, yWhole, xWhole2 - xWhole, yWhole2 - yWhole);
            }
            return new RectangleF(0.0, 0.0, 0.0, 0.0);
        }

        internal static Envelope smethod_0(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double double_ = Math.Min(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double double_2 = Math.Min(unitPoint_0.YWhole, unitPoint_1.YWhole);
            double double_3 = Math.Max(unitPoint_0.XWhole, unitPoint_1.XWhole);
            double double_4 = Math.Max(unitPoint_0.YWhole, unitPoint_1.YWhole);
            return GetEnvelope(double_, double_2, double_3, double_4);
        }

        internal static Envelope smethod_1(UnitPoint unitPoint_0, double double_0, double double_1)
        {
            double double_2 = unitPoint_0.XWhole - double_0;
            double double_3 = unitPoint_0.YWhole - double_1;
            double double_4 = unitPoint_0.XWhole + double_0;
            double double_5 = unitPoint_0.YWhole + double_1;
            return GetEnvelope(double_2, double_3, double_4, double_5);
        }

        internal static Envelope smethod_2(CommonEnums.eArc3PDirection eArc3PDirection_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, double double_1, UnitPoint unitPoint_2, double double_2)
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
            if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCW)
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

        internal static Envelope smethod_4(IList<UnitPoint> ilist_0)
        {
            if (ilist_0.IsNullOrEmpty())
            {
                return new Envelope();
            }
            double xWhole = ilist_0[0].XWhole;
            double xWhole2 = ilist_0[0].XWhole;
            double yWhole = ilist_0[0].YWhole;
            double yWhole2 = ilist_0[0].YWhole;
            for (int i = 1; i < ilist_0.Count; i++)
            {
                UnitPoint unitPoint = ilist_0[i];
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

        internal static Envelope smethod_5(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return new Envelope();
            }
            Envelope envelope = list_0[0].GetEnvelope();
            double x = envelope.X1;
            double y = envelope.Y1;
            double x2 = envelope.X2;
            double y2 = envelope.Y2;
            for (int i = 1; i < list_0.Count; i++)
            {
                Envelope envelope2 = list_0[i].GetEnvelope();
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
