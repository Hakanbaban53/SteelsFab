using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public partial class LineHelper
    {

        public static bool IsPointOutOfBound(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_0)
        {
            if (!(unitPoint_2.X < Math.Min(unitPoint_0.X, unitPoint_1.X) - double_0) && unitPoint_2.X <= Math.Max(unitPoint_0.X, unitPoint_1.X) + double_0)
            {
                if (!(unitPoint_2.Y < Math.Min(unitPoint_0.Y, unitPoint_1.Y) - double_0) && unitPoint_2.Y <= Math.Max(unitPoint_0.Y, unitPoint_1.Y) + double_0)
                {
                    return false;
                }
                return true;
            }
            return true;
        }

        public static bool IsPointInLineNew(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_0)
        {
            if (IsPointOutOfBound(unitPoint_0, unitPoint_1, unitPoint_2, double_0))
            {
                return false;
            }
            if (!unitPoint_2.EqualsInPrecision4(unitPoint_0) && !unitPoint_2.EqualsInPrecision4(unitPoint_1))
            {
                double d = (unitPoint_1.Y - unitPoint_0.Y) / (unitPoint_1.X - unitPoint_0.X);
                double num = Math.Abs(Math.Atan(d));
                double d2 = (unitPoint_2.Y - unitPoint_0.Y) / (unitPoint_2.X - unitPoint_0.X);
                double num2 = Math.Abs(Math.Atan(d2));
                double a = Math.Abs(num2 - num);
                double num3 = PointHelper.Distance(unitPoint_0, unitPoint_2);
                double double_1 = Math.Abs(num3 * Math.Sin(a));
                return double_1.LessOrEqualsInPrecision4(double_0);
            }
            return true;
        }

        public static bool IsPointInLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_0)
        {
            return IsPointInLineNew(unitPoint_0, unitPoint_1, unitPoint_2, double_0);
        }

        public static bool IsPointInLine(LineParameter line, UnitPoint testPoint, double halfLineWidth)
        {
            return IsPointInLine(line.StartPoint, line.EndPoint, testPoint, halfLineWidth);
        }

        public static bool IsFloatingPointInLine(LineParameter line, UnitPoint testPoint, double halfLineWidth)
        {
            return IsFloatingPointInLine(line.StartPoint, line.EndPoint, testPoint, halfLineWidth);
        }

        public static bool IsFloatingPointInLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_0)
        {
            UnitPoint unitPoint_3 = unitPoint_0;
            UnitPoint unitPoint_4 = unitPoint_1;
            UnitPoint unitPoint_5 = unitPoint_2;
            if ((unitPoint_2.XWhole == unitPoint_3.XWhole && unitPoint_2.YWhole == unitPoint_3.YWhole) || (unitPoint_2.XWhole == unitPoint_4.XWhole && unitPoint_2.YWhole == unitPoint_4.YWhole))
            {
                return true;
            }
            double num = Math.Min(unitPoint_3.XWhole, unitPoint_4.XWhole) - double_0;
            double num2 = Math.Max(unitPoint_3.XWhole, unitPoint_4.XWhole) + double_0;
            if (!(unitPoint_2.XWhole < num) && unitPoint_2.XWhole <= num2)
            {
                double num3 = Math.Min(unitPoint_3.YWhole, unitPoint_4.YWhole) - double_0;
                double num4 = Math.Max(unitPoint_3.YWhole, unitPoint_4.YWhole) + double_0;
                if (!(unitPoint_2.YWhole < num3) && unitPoint_2.YWhole <= num4)
                {
                    if (CircleHelper.CircleHitPointFloating(unitPoint_3, double_0, unitPoint_5))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(unitPoint_4, double_0, unitPoint_5))
                    {
                        return true;
                    }
                    if (unitPoint_3.YWhole == unitPoint_4.YWhole)
                    {
                        double num5 = Math.Min(unitPoint_3.XWhole, unitPoint_4.XWhole) - double_0;
                        double num6 = Math.Max(unitPoint_3.XWhole, unitPoint_4.XWhole) + double_0;
                        if (unitPoint_5.XWhole >= num5)
                        {
                            return unitPoint_5.XWhole <= num6;
                        }
                        return false;
                    }
                    if (unitPoint_3.XWhole == unitPoint_4.XWhole)
                    {
                        double num7 = Math.Min(unitPoint_3.YWhole, unitPoint_4.YWhole) - double_0;
                        double num8 = Math.Max(unitPoint_3.YWhole, unitPoint_4.YWhole) + double_0;
                        if (unitPoint_5.YWhole >= num7)
                        {
                            return unitPoint_5.YWhole <= num8;
                        }
                        return false;
                    }
                    double x = Math.Abs(unitPoint_4.XWhole - unitPoint_5.XWhole);
                    double x2 = Math.Abs(unitPoint_4.YWhole - unitPoint_5.YWhole);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(unitPoint_3.XWhole - unitPoint_4.XWhole);
                    x2 = Math.Abs(unitPoint_3.YWhole - unitPoint_4.YWhole);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(unitPoint_3.XWhole - unitPoint_5.XWhole);
                    x2 = Math.Abs(unitPoint_3.YWhole - unitPoint_5.YWhole);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double a = Math.Acos((float)((num9 - num10 - num12) / (-2.0 * num11 * num13)));
                    double num14 = Math.Sin(a) * num13;
                    return num14 <= double_0;
                }
                return false;
            }
            return false;
        }

        public static bool IsFloatingPointInLine(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref UnitPoint unitPoint_0, ref double double_4)
        {
            if ((unitPoint_0.XWhole == double_0 && unitPoint_0.YWhole == double_1) || (unitPoint_0.XWhole == double_2 && unitPoint_0.YWhole == double_3))
            {
                return true;
            }
            double num = Math.Min(double_0, double_2) - double_4;
            double num2 = Math.Max(double_0, double_2) + double_4;
            if (!(unitPoint_0.XWhole < num) && unitPoint_0.XWhole <= num2)
            {
                double num3 = Math.Min(double_1, double_3) - double_4;
                double num4 = Math.Max(double_1, double_3) + double_4;
                if (!(unitPoint_0.YWhole < num3) && unitPoint_0.YWhole <= num4)
                {
                    if (CircleHelper.CircleHitPointFloating(ref double_0, ref double_1, double_4, ref unitPoint_0))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(ref double_2, ref double_3, double_4, ref unitPoint_0))
                    {
                        return true;
                    }
                    if (double_1 == double_3)
                    {
                        double num5 = Math.Min(double_0, double_2) - double_4;
                        double num6 = Math.Max(double_0, double_2) + double_4;
                        if (unitPoint_0.XWhole >= num5)
                        {
                            return unitPoint_0.XWhole <= num6;
                        }
                        return false;
                    }
                    if (double_0 == double_2)
                    {
                        double num7 = Math.Min(double_1, double_3) - double_4;
                        double num8 = Math.Max(double_1, double_3) + double_4;
                        if (unitPoint_0.YWhole >= num7)
                        {
                            return unitPoint_0.YWhole <= num8;
                        }
                        return false;
                    }
                    double x = Math.Abs(double_2 - unitPoint_0.XWhole);
                    double x2 = Math.Abs(double_3 - unitPoint_0.YWhole);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(double_0 - double_2);
                    x2 = Math.Abs(double_1 - double_3);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(double_0 - unitPoint_0.XWhole);
                    x2 = Math.Abs(double_1 - unitPoint_0.YWhole);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double a = Math.Acos((float)((num9 - num10 - num12) / (-2.0 * num11 * num13)));
                    double num14 = Math.Sin(a) * num13;
                    return num14 <= double_4;
                }
                return false;
            }
            return false;
        }

        public static bool IsFloatingPointInLine(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6)
        {
            if ((double_4 == double_0 && double_5 == double_1) || (double_4 == double_2 && double_5 == double_3))
            {
                return true;
            }
            double num = Math.Min(double_0, double_2) - double_6;
            double num2 = Math.Max(double_0, double_2) + double_6;
            if (!(double_4 < num) && double_4 <= num2)
            {
                double num3 = Math.Min(double_1, double_3) - double_6;
                double num4 = Math.Max(double_1, double_3) + double_6;
                if (!(double_5 < num3) && double_5 <= num4)
                {
                    if (CircleHelper.CircleHitPointFloating(ref double_0, ref double_1, double_6, ref double_4, ref double_5))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(ref double_2, ref double_3, double_6, ref double_4, ref double_5))
                    {
                        return true;
                    }
                    if (double_1 == double_3)
                    {
                        double num5 = Math.Min(double_0, double_2) - double_6;
                        double num6 = Math.Max(double_0, double_2) + double_6;
                        if (double_4 >= num5)
                        {
                            return double_4 <= num6;
                        }
                        return false;
                    }
                    if (double_0 == double_2)
                    {
                        double num7 = Math.Min(double_1, double_3) - double_6;
                        double num8 = Math.Max(double_1, double_3) + double_6;
                        if (double_5 >= num7)
                        {
                            return double_5 <= num8;
                        }
                        return false;
                    }
                    double x = Math.Abs(double_2 - double_4);
                    double x2 = Math.Abs(double_3 - double_5);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(double_0 - double_2);
                    x2 = Math.Abs(double_1 - double_3);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(double_0 - double_4);
                    x2 = Math.Abs(double_1 - double_5);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double a = Math.Acos((float)((num9 - num10 - num12) / (-2.0 * num11 * num13)));
                    double num14 = Math.Sin(a) * num13;
                    return num14 <= double_6;
                }
                return false;
            }
            return false;
        }

        public static HitUtil.ResolveIntersectionStatus GetParallelLinesIntersectionType(LineParameter line1, LineParameter line2, double tolerance, ref UnitPoint iP1)
        {
            if ((!line1.StartPoint.IsEqual(line2.StartPoint) && !line1.StartPoint.IsConnected(line2.StartPoint, tolerance)) || (!line1.EndPoint.IsEqual(line2.EndPoint) && !line1.EndPoint.IsConnected(line2.EndPoint, tolerance)))
            {
                bool flag = IsPointInLine(line2, line1.StartPoint, 0.0);
                bool flag2 = IsPointInLine(line2, line1.EndPoint, 0.0);
                bool flag3 = IsPointInLine(line1, line2.StartPoint, 0.0);
                bool flag4 = IsPointInLine(line1, line2.EndPoint, 0.0);
                if (flag && flag2)
                {
                    return HitUtil.ResolveIntersectionStatus.Shape1InsideShape2;
                }
                if (flag3 && flag4)
                {
                    return HitUtil.ResolveIntersectionStatus.Shape2InsideShape1;
                }
                if (!line1.StartPoint.IsEqual(line2.EndPoint) && !line1.StartPoint.IsConnected(line2.EndPoint, tolerance) && !line2.StartPoint.IsEqual(line1.EndPoint) && !line2.StartPoint.IsConnected(line1.EndPoint, tolerance))
                {
                    if (!flag && !flag2 && !flag3 && !flag4)
                    {
                        return HitUtil.ResolveIntersectionStatus.NonIntersecting;
                    }
                    if (flag2)
                    {
                        iP1 = line1.EndPoint;
                    }
                    else if (flag3)
                    {
                        iP1 = line2.StartPoint;
                    }
                    else if (flag4)
                    {
                        iP1 = line2.EndPoint;
                    }
                    else
                    {
                        iP1 = line1.StartPoint;
                    }
                    return HitUtil.ResolveIntersectionStatus.Overlaps;
                }
                return HitUtil.ResolveIntersectionStatus.NonIntersecting;
            }
            return HitUtil.ResolveIntersectionStatus.Parallel;
        }

        public static UnitPoint LinesIntersectPoint(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            return LinesIntersectPoint(unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3, bool_0: false, bool_1: false);
        }

        public static UnitPoint LinesIntersectPoint(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, bool bool_0, bool bool_1)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            if (!smethod_0(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, unitPoint_2.XWhole, unitPoint_2.YWhole, unitPoint_3.XWhole, unitPoint_3.YWhole, ref double_, ref double_2, bool_0: true, bool_0, bool_1))
            {
                return UnitPoint.Empty;
            }
            return new UnitPoint(double_, double_2);
        }

        public static UnitPoint LinesIntersectPoint(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
        {
            double double_8 = 0.0;
            double double_9 = 0.0;
            if (!smethod_0(double_0, double_1, double_2, double_3, double_4, double_5, double_6, double_7, ref double_8, ref double_9, bool_0: true, bool_1: false, bool_2: false))
            {
                return UnitPoint.Empty;
            }
            return new UnitPoint(double_8, double_9);
        }

        public static bool LinesIntersectPoint(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6, ref double double_7, ref double double_8, ref double double_9)
        {
            return smethod_1(ref double_0, ref double_1, ref double_2, ref double_3, ref double_4, ref double_5, ref double_6, ref double_7, ref double_8, ref double_9, bool_0: true, bool_1: false, bool_2: false);
        }

        public static UnitPoint LineMidpointWhole(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return LineMidpoint(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole);
        }

        public static void LineMidpointWhole(ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1, ref double double_0, ref double double_1)
        {
            double_0 = (unitPoint_0.XWhole + unitPoint_1.XWhole) / 2.0;
            double_1 = (unitPoint_0.YWhole + unitPoint_1.YWhole) / 2.0;
        }

        public static double LineAngleR(ref double double_0, ref double double_1, ref double double_2, ref double double_3, double double_4)
        {
            if (double_0 == double_2)
            {
                if (!(double_1 > double_3))
                {
                    if (!(double_1 < double_3))
                    {
                        return 0.0;
                    }
                    return Math.PI / 2.0;
                }
                return 4.71238898038469;
            }
            double num = double_2 - double_0;
            double num2 = double_3 - double_1;
            double num3 = Math.Atan(num2 / num);
            if (num < 0.0)
            {
                num3 += Math.PI;
            }
            if (num > 0.0 && num2 < 0.0)
            {
                num3 += Math.PI * 2.0;
            }
            if (double_4 != 0.0)
            {
                double num4 = Math.Round(num3 / double_4);
                num3 = double_4 * num4;
            }
            return num3;
        }

        public static bool LinesIntersect(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, ref double double_0, ref double double_1, bool bool_0, bool bool_1, bool bool_2)
        {
            UnitPoint unitPoint_4 = default;
            HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = LinesIntersect(unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3, ref unitPoint_4, bool_0, bool_1, bool_2);
            double_0 = unitPoint_4.X;
            double_1 = unitPoint_4.Y;
            return resolveIntersectionStatus == HitUtil.ResolveIntersectionStatus.IsIntersecting;
        }

        public static bool LinesIntersect(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, ref UnitPoint unitPoint_4, bool bool_0, bool bool_1)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            bool flag = LinesIntersect(unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3, ref double_, ref double_2, bool_0: true, bool_0, bool_1);
            unitPoint_4 = flag ? new UnitPoint(double_, double_2) : UnitPoint.Empty;
            return flag;
        }

        private static bool smethod_1(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6, ref double double_7, ref double double_8, ref double double_9, bool bool_0, bool bool_1, bool bool_2)
        {
            double num = (double_7 - double_5) * (double_2 - double_0) - (double_6 - double_4) * (double_3 - double_1);
            if (num == 0.0)
            {
                return false;
            }
            double num2 = (double_6 - double_4) * (double_1 - double_5) - (double_7 - double_5) * (double_0 - double_4);
            double num3 = (double_2 - double_0) * (double_1 - double_5) - (double_3 - double_1) * (double_0 - double_4);
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!bool_1 && (num4 < 0.0 || num4 > 1.0))
            {
                return false;
            }
            if (!bool_2 && (num5 < 0.0 || num5 > 1.0))
            {
                return false;
            }
            if (!bool_1 && !bool_2)
            {
                if (num4 >= 0.0 && num4 <= 1.0 && num5 >= 0.0 && num5 <= 1.0)
                {
                    if (bool_0)
                    {
                        double_8 = double_0 + num4 * (double_2 - double_0);
                        double_9 = double_1 + num4 * (double_3 - double_1);
                    }
                    return true;
                }
                return false;
            }
            double_8 = double_0 + num4 * (double_2 - double_0);
            double_9 = double_1 + num4 * (double_3 - double_1);
            return true;
        }

        public static UnitPoint NearestPointOnLine(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0)
        {
            if (double_0 == double_2)
            {
                if (!bool_0 && double_1 < double_5 && double_3 < double_5)
                {
                    return new UnitPoint(double_0, Math.Max(double_1, double_3));
                }
                if (!bool_0 && double_1 > double_5 && double_3 > double_5)
                {
                    return new UnitPoint(double_0, Math.Min(double_1, double_3));
                }
                return new UnitPoint(double_0, double_5);
            }
            if (double_1 == double_3)
            {
                if (!bool_0 && double_0 < double_4 && double_2 < double_4)
                {
                    return new UnitPoint(Math.Max(double_0, double_2), double_1);
                }
                if (!bool_0 && double_0 > double_4 && double_2 > double_4)
                {
                    return new UnitPoint(Math.Min(double_0, double_2), double_1);
                }
                return new UnitPoint(double_4, double_1);
            }
            return smethod_3(double_0, double_1, double_2, double_3, double_4, double_5, 0.0);
        }

        public static UnitPoint NearestPointOnLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, bool bool_0)
        {
            return NearestPointOnLine(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, unitPoint_2.XWhole, unitPoint_2.YWhole, bool_0);
        }

        private static UnitPoint smethod_3(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
        {
            if (double_0 == double_4)
            {
                double num = double_0;
                double num2 = double_1;
                double_0 = double_2;
                double_1 = double_3;
                double_2 = num;
                double_3 = num2;
            }
            double num3 = LineAngleR(double_0, double_1, double_4, double_5, 0.0);
            double num4 = LineAngleR(double_0, double_1, double_2, double_3, double_6);
            double d = num3 - num4;
            double num5 = (double_0 - double_4) / Math.Cos(num3);
            double num6 = Math.Cos(d) * num5;
            double num7 = Math.Cos(num4) * num6;
            double num8 = Math.Sin(num4) * num6;
            num7 = double_0 - num7;
            num8 = double_1 - num8;
            return new UnitPoint(num7, num8);
        }

        private static UnitPoint smethod_4(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
        {
            float num = (float)double_0;
            float num2 = (float)double_1;
            float num3 = (float)double_2;
            float num4 = (float)double_3;
            float num5 = (float)double_4;
            float num6 = (float)double_5;
            if (num == num5)
            {
                float num7 = num;
                float num8 = num2;
                num = num3;
                num2 = num4;
                num3 = num7;
                num4 = num8;
            }
            float num9 = (float)LineAngleR(num, num2, num5, num6, 0.0);
            float num10 = (float)LineAngleR(num, num2, num3, num4, double_6);
            float num11 = num9 - num10;
            float num12 = (num - num5) / (float)Math.Cos(num9);
            float num13 = (float)Math.Cos(num11) * num12;
            float num14 = (float)Math.Cos(num10) * num13;
            float num15 = (float)Math.Sin(num10) * num13;
            num14 = num - num14;
            num15 = num2 - num15;
            return new UnitPoint(num14, num15);
        }

        public static UnitPoint NearestPointOnLineShortExtended(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0)
        {
            double_0 = (float)double_0;
            double_1 = (float)double_1;
            double_2 = (float)double_2;
            double_3 = (float)double_3;
            double_4 = (float)double_4;
            double_5 = (float)double_5;
            if (double_0 == double_2)
            {
                if (!bool_0 && double_1 < double_5 && double_3 < double_5)
                {
                    return new UnitPoint(double_0, Math.Max(double_1, double_3));
                }
                if (!bool_0 && double_1 > double_5 && double_3 > double_5)
                {
                    return new UnitPoint(double_0, Math.Min(double_1, double_3));
                }
                return new UnitPoint(double_0, double_5);
            }
            if (double_1 == double_3)
            {
                if (!bool_0 && double_0 < double_4 && double_2 < double_4)
                {
                    return new UnitPoint(Math.Max(double_0, double_2), double_1);
                }
                if (!bool_0 && double_0 > double_4 && double_2 > double_4)
                {
                    return new UnitPoint(Math.Min(double_0, double_2), double_1);
                }
                return new UnitPoint(double_4, double_1);
            }
            return smethod_4(double_0, double_1, double_2, double_3, double_4, double_5, 0.0);
        }

        public static UnitPoint NearestPointOnLineShortExtended(ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, bool bool_0)
        {
            float num = (float)unitPoint_0.XWhole;
            float num2 = (float)unitPoint_0.YWhole;
            float num3 = (float)unitPoint_1.XWhole;
            float num4 = (float)unitPoint_1.YWhole;
            float num5 = (float)unitPoint_2.XWhole;
            float num6 = (float)unitPoint_2.YWhole;
            if (num == num3)
            {
                if (!bool_0 && num2 < num6 && num4 < num6)
                {
                    return new UnitPoint(num, Math.Max(num2, num4));
                }
                if (!bool_0 && num2 > num6 && num4 > num6)
                {
                    return new UnitPoint(num, Math.Min(num2, num4));
                }
                return new UnitPoint(num, num6);
            }
            if (num2 == num4)
            {
                if (!bool_0 && num < num5 && num3 < num5)
                {
                    return new UnitPoint(Math.Max(num, num3), num2);
                }
                if (!bool_0 && num > num5 && num3 > num5)
                {
                    return new UnitPoint(Math.Min(num, num3), num2);
                }
                return new UnitPoint(num5, num2);
            }
            UnitPoint unitPoint = smethod_4(num, num2, num3, num4, num5, num6, 0.0);
            if (!IsFloatingPointInLine(unitPoint_0, unitPoint_1, unitPoint, CommonConstants.PointTolerance))
            {
                double num7 = PointHelper.Distance(unitPoint, unitPoint_0);
                double num8 = PointHelper.Distance(unitPoint, unitPoint_1);
                if (!(num7 < num8))
                {
                    return unitPoint_1;
                }
                return unitPoint_0;
            }
            return unitPoint;
        }

        public static UnitPoint NearestPointOnLineShortExtendedWithoutCastingToFloat(ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, bool bool_0)
        {
            double xWhole = unitPoint_0.XWhole;
            double yWhole = unitPoint_0.YWhole;
            double xWhole2 = unitPoint_1.XWhole;
            double yWhole2 = unitPoint_1.YWhole;
            double xWhole3 = unitPoint_2.XWhole;
            double yWhole3 = unitPoint_2.YWhole;
            if (xWhole == xWhole2)
            {
                if (!bool_0 && yWhole < yWhole3 && yWhole2 < yWhole3)
                {
                    return new UnitPoint(xWhole, Math.Max(yWhole, yWhole2));
                }
                if (!bool_0 && yWhole > yWhole3 && yWhole2 > yWhole3)
                {
                    return new UnitPoint(xWhole, Math.Min(yWhole, yWhole2));
                }
                return new UnitPoint(xWhole, yWhole3);
            }
            if (yWhole == yWhole2)
            {
                if (!bool_0 && xWhole < xWhole3 && xWhole2 < xWhole3)
                {
                    return new UnitPoint(Math.Max(xWhole, xWhole2), yWhole);
                }
                if (!bool_0 && xWhole > xWhole3 && xWhole2 > xWhole3)
                {
                    return new UnitPoint(Math.Min(xWhole, xWhole2), yWhole);
                }
                return new UnitPoint(xWhole3, yWhole);
            }
            UnitPoint unitPoint = smethod_5(xWhole, yWhole, xWhole2, yWhole2, xWhole3, yWhole3, 0.0);
            if (!IsFloatingPointInLineWithoutCastingToFloat(unitPoint_0, unitPoint_1, unitPoint, CommonConstants.PointTolerance))
            {
                double num = PointHelper.Distance(unitPoint, unitPoint_0);
                double num2 = PointHelper.Distance(unitPoint, unitPoint_1);
                if (!(num < num2))
                {
                    return unitPoint_1;
                }
                return unitPoint_0;
            }
            return unitPoint;
        }

        private static UnitPoint smethod_5(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
        {
            double num = double_0;
            double num2 = double_1;
            double num3 = double_2;
            double num4 = double_3;
            if (num == double_4)
            {
                double num5 = num;
                double num6 = num2;
                num = num3;
                num2 = num4;
                num3 = num5;
                num4 = num6;
            }
            double num7 = LineAngleR(num, num2, double_4, double_5, 0.0);
            double num8 = LineAngleR(num, num2, num3, num4, double_6);
            double d = num7 - num8;
            double num9 = (num - double_4) / Math.Cos(num7);
            double num10 = Math.Cos(d) * num9;
            double num11 = Math.Cos(num8) * num10;
            double num12 = Math.Sin(num8) * num10;
            num11 = num - num11;
            num12 = num2 - num12;
            return new UnitPoint(num11, num12);
        }

        public static bool IsFloatingPointInLineWithoutCastingToFloat(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_0)
        {
            UnitPoint unitPoint_3 = unitPoint_0;
            UnitPoint unitPoint_4 = unitPoint_1;
            UnitPoint unitPoint_5 = unitPoint_2;
            if ((unitPoint_2.XWhole == unitPoint_3.XWhole && unitPoint_2.YWhole == unitPoint_3.YWhole) || (unitPoint_2.XWhole == unitPoint_4.XWhole && unitPoint_2.YWhole == unitPoint_4.YWhole))
            {
                return true;
            }
            double num = Math.Min(unitPoint_3.XWhole, unitPoint_4.XWhole) - double_0;
            double num2 = Math.Max(unitPoint_3.XWhole, unitPoint_4.XWhole) + double_0;
            if (!(unitPoint_2.XWhole < num) && unitPoint_2.XWhole <= num2)
            {
                double num3 = Math.Min(unitPoint_3.YWhole, unitPoint_4.YWhole) - double_0;
                double num4 = Math.Max(unitPoint_3.YWhole, unitPoint_4.YWhole) + double_0;
                if (!(unitPoint_2.YWhole < num3) && unitPoint_2.YWhole <= num4)
                {
                    if (CircleHelper.CircleHitPointFloating(unitPoint_3, double_0, unitPoint_5))
                    {
                        return true;
                    }
                    if (CircleHelper.CircleHitPointFloating(unitPoint_4, double_0, unitPoint_5))
                    {
                        return true;
                    }
                    if (unitPoint_3.YWhole == unitPoint_4.YWhole)
                    {
                        double num5 = Math.Min(unitPoint_3.XWhole, unitPoint_4.XWhole) - double_0;
                        double num6 = Math.Max(unitPoint_3.XWhole, unitPoint_4.XWhole) + double_0;
                        if (unitPoint_5.XWhole >= num5)
                        {
                            return unitPoint_5.XWhole <= num6;
                        }
                        return false;
                    }
                    if (unitPoint_3.XWhole == unitPoint_4.XWhole)
                    {
                        double num7 = Math.Min(unitPoint_3.YWhole, unitPoint_4.YWhole) - double_0;
                        double num8 = Math.Max(unitPoint_3.YWhole, unitPoint_4.YWhole) + double_0;
                        if (unitPoint_5.YWhole >= num7)
                        {
                            return unitPoint_5.YWhole <= num8;
                        }
                        return false;
                    }
                    double x = Math.Abs(unitPoint_4.XWhole - unitPoint_5.XWhole);
                    double x2 = Math.Abs(unitPoint_4.YWhole - unitPoint_5.YWhole);
                    double num9 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    x = Math.Abs(unitPoint_3.XWhole - unitPoint_4.XWhole);
                    x2 = Math.Abs(unitPoint_3.YWhole - unitPoint_4.YWhole);
                    double num10 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num11 = Math.Sqrt(num10);
                    x = Math.Abs(unitPoint_3.XWhole - unitPoint_5.XWhole);
                    x2 = Math.Abs(unitPoint_3.YWhole - unitPoint_5.YWhole);
                    double num12 = Math.Pow(x, 2.0) + Math.Pow(x2, 2.0);
                    double num13 = Math.Sqrt(num12);
                    double num14 = (float)((num9 - num10 - num12) / (-2.0 * num11 * num13));
                    if (num14 > 1.0)
                    {
                        num14 = 1.0;
                    }
                    else if (num14 < -1.0)
                    {
                        num14 = -1.0;
                    }
                    double a = Math.Acos(num14);
                    double num15 = Math.Sin(a) * num13;
                    return num15 <= double_0;
                }
                return false;
            }
            return false;
        }

        public static UnitPoint NearestPointOnLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return NearestPointOnLine(unitPoint_0, unitPoint_1, unitPoint_2, bool_0: false);
        }

        public static double LineSlope(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return (unitPoint_1.Y - unitPoint_0.Y) / (unitPoint_1.X - unitPoint_0.X);
        }

        public static double AngleBetweenTwoLines(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            double double_ = Math.Atan2(Math.Abs((unitPoint_1.X - unitPoint_0.X) * (unitPoint_3.Y - unitPoint_2.Y) - (unitPoint_3.X - unitPoint_2.X) * (unitPoint_1.Y - unitPoint_0.Y)), (unitPoint_1.X - unitPoint_0.X) * (unitPoint_3.X - unitPoint_2.X) + (unitPoint_1.Y - unitPoint_0.Y) * (unitPoint_3.Y - unitPoint_2.Y));
            return ConversionHelper.RadiansToDegrees(double_);
        }

        public static UnitPoint FindApparentIntersectPoint(LineTool lineTool_0, LineTool lineTool_1, bool bool_0, bool bool_1)
        {
            return FindApparentIntersectPoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, bool_0, bool_1);
        }

        public static double FindDistanceBetweenSegments(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            if (FindSegmentsIntersection(unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3))
            {
                return 0.0;
            }
            double num = double.MaxValue;
            double num2 = FindDistanceToSegment(unitPoint_0, unitPoint_2, unitPoint_3);
            if (num2 < num)
            {
                num = num2;
            }
            num2 = FindDistanceToSegment(unitPoint_1, unitPoint_2, unitPoint_3);
            if (num2 < num)
            {
                num = num2;
            }
            num2 = FindDistanceToSegment(unitPoint_2, unitPoint_0, unitPoint_1);
            if (num2 < num)
            {
                num = num2;
            }
            num2 = FindDistanceToSegment(unitPoint_3, unitPoint_0, unitPoint_1);
            if (num2 < num)
            {
                num = num2;
            }
            return num;
        }

        public static bool FindSegmentsIntersection(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
        {
            double num = unitPoint_1.X - unitPoint_0.X;
            double num2 = unitPoint_1.Y - unitPoint_0.Y;
            double num3 = unitPoint_3.X - unitPoint_2.X;
            double num4 = unitPoint_3.Y - unitPoint_2.Y;
            double num5 = num2 * num3 - num * num4;
            double num6;
            try
            {
                num6 = ((unitPoint_0.X - unitPoint_2.X) * num4 + (unitPoint_2.Y - unitPoint_0.Y) * num3) / num5;
            }
            catch
            {
                return false;
            }
            double num7 = ((unitPoint_2.X - unitPoint_0.X) * num2 + (unitPoint_0.Y - unitPoint_2.Y) * num) / (0.0 - num5);
            if (num6 >= 0.0 && num6 <= 1.0 && num7 >= 0.0)
            {
                return num7 <= 1.0;
            }
            return false;
        }

        public static List<LineTool> GetLines(IEnumerable<IDrawObject> ienumerable_0)
        {
            return ienumerable_0.OfType<LineTool>().ToList();
        }

        public static CommonEnums.LineOverLapType IsLinesOverlapping(LineParameter line1, LineParameter line2)
        {
            if (!CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(LineTool.GetLine(line1), LineTool.GetLine(line2)))
            {
                return CommonEnums.LineOverLapType.NoOverlap;
            }
            double num = 0.001;
            UnitPoint startPoint = line1.StartPoint;
            UnitPoint endPoint = line1.EndPoint;
            UnitPoint startPoint2 = line2.StartPoint;
            UnitPoint endPoint2 = line2.EndPoint;
            bool flag = IsFloatingPointInLine(line1, startPoint2, num);
            bool flag2 = IsFloatingPointInLine(line1, endPoint2, num);
            bool flag3 = IsFloatingPointInLine(line2, startPoint, num);
            bool flag4 = IsFloatingPointInLine(line2, endPoint, num);
            if (flag && flag2 && flag3 && flag4)
            {
                return CommonEnums.LineOverLapType.FullOverlap;
            }
            if (flag && flag2 && (!flag3 || !flag4))
            {
                return CommonEnums.LineOverLapType.Line2FullyInsideLine1;
            }
            if ((!flag || !flag2) && flag3 && flag4)
            {
                return CommonEnums.LineOverLapType.Line1FullyInsideLine2;
            }
            if ((!flag && !flag2) || (!flag3 && !flag4))
            {
                return CommonEnums.LineOverLapType.NoOverlap;
            }
            if (!line1.StartPoint.IsConnected(line2.StartPoint, num) && !line1.StartPoint.IsConnected(line2.EndPoint, num) && !line1.EndPoint.IsConnected(line2.StartPoint, num) && !line1.EndPoint.IsConnected(line2.EndPoint, num))
            {
                return CommonEnums.LineOverLapType.PartialOverlap;
            }
            return CommonEnums.LineOverLapType.NoOverlap;
        }

        public static UnitPoint[] GetPolylinePoints(LineTool lineTool_0, int int_0)
        {
            List<UnitPoint> list = new();
            if (lineTool_0.LineParam.Length == 0.0)
            {
                return new UnitPoint[2]
                {
                    lineTool_0.LineParam.StartPoint,
                    lineTool_0.LineParam.EndPoint
                };
            }
            double double_ = lineTool_0.LineParam.Length / int_0;
            double num = LineAngleR(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, 0.0);
            list.Add(lineTool_0.LineParam.StartPoint);
            UnitPoint unitPoint = lineTool_0.LineParam.StartPoint;
            int num2 = int_0 - 2;
            for (int i = 0; i < num2; i++)
            {
                UnitPoint unitPoint2 = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint.XWhole, unitPoint.YWhole, num, double_);
                if (smethod_6(unitPoint2, lineTool_0.LineParam.EndPoint, num))
                {
                    list.Add(unitPoint2);
                    unitPoint = unitPoint2;
                }
            }
            list.Add(lineTool_0.LineParam.EndPoint);
            if (int_0 > list.Count)
            {
                int num3 = int_0 - list.Count;
                for (int j = 0; j < num3; j++)
                {
                    list.Add(lineTool_0.LineParam.EndPoint);
                }
            }
            return list.ToArray();
        }

        private static bool smethod_6(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0)
        {
            return LineAngleR(unitPoint_0, unitPoint_1, 0.0).EqualsInPrecision4(double_0);
        }

        public static double GetAngleBetweenLines(LineTool lineTool_0, LineTool lineTool_1)
        {
            return GetAngleBetweenLines(lineTool_0, lineTool_1, smethod_7(lineTool_0, lineTool_1));
        }

        public static double GetAngleBetweenLines(LineTool lineTool_0, LineTool lineTool_1, UnitPoint unitPoint_0)
        {
            if (!unitPoint_0.IsEmpty && lineTool_0 != null && lineTool_1 != null)
            {
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                LineTool lineTool2 = lineTool_1.Clone() as LineTool;
                if (smethod_8(unitPoint_0, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint))
                {
                    lineTool.RotateShape(180.0, lineTool.GetCenterPoint());
                }
                if (smethod_8(unitPoint_0, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint))
                {
                    lineTool2.RotateShape(180.0, lineTool2.GetCenterPoint());
                }
                return AngleBetweenTwoLines(lineTool.LineParam.EndPoint, lineTool.LineParam.StartPoint,
                    lineTool2.LineParam.EndPoint, lineTool2.LineParam.StartPoint);
            }
            return -1.0;
        }

        public static double GetAngleBetweenLines(bool bool_0, bool bool_1, LineTool lineTool_0, LineTool lineTool_1)
        {
            return GetAngleBetweenLines(bool_0, bool_1, smethod_7(lineTool_0, lineTool_1), lineTool_0, lineTool_1);
        }

        public static double GetAngleBetweenLines(bool bool_0, bool bool_1, UnitPoint unitPoint_0, LineTool lineTool_0, LineTool lineTool_1)
        {
            if (!unitPoint_0.IsEmpty && lineTool_0 != null && lineTool_1 != null)
            {
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                LineTool lineTool2 = lineTool_1.Clone() as LineTool;
                if (smethod_8(unitPoint_0, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint))
                {
                    lineTool.RotateShape(180.0, lineTool.GetCenterPoint());
                }
                if (smethod_8(unitPoint_0, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint))
                {
                    lineTool2.RotateShape(180.0, lineTool2.GetCenterPoint());
                }
                double radius = 5.0;
                CommonEnums.eArc3PDirection eArc3PDirection = bool_0 ? ((!bool_1) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW) : (bool_1 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                CurveParameter curveParameter = new(unitPoint_0, radius, lineTool.LineParam.Angle, lineTool2.LineParam.Angle);
                curveParameter.Direction = eArc3PDirection;
                CurveParameter curveParameter2 = curveParameter;
                return Math.Abs(curveParameter2.SweepAngle);
            }
            return -1.0;
        }

        public static bool IsAngleInBetween(double double_0, double double_1, double double_2)
        {
            double_2 = (double_2 - double_1 < 0.0) ? (double_2 - double_1 + 360.0) : (double_2 - double_1);
            double_0 = (double_0 - double_1 < 0.0) ? (double_0 - double_1 + 360.0) : (double_0 - double_1);
            return double_0 < double_2;
        }

        public static bool IsAngleInBetweenBasedOnDistance(double double_0, double double_1, double double_2)
        {
            return smethod_9(double_1, double_2) >= smethod_9(double_1, double_0);
        }

        private static UnitPoint smethod_7(LineTool lineTool_0, LineTool lineTool_1)
        {
            if (lineTool_0 != null && lineTool_1 != null)
            {
                return LinesIntersectPoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, bool_0: true, bool_1: true);
            }
            return UnitPoint.Empty;
        }

        private static bool smethod_8(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            double num = PointHelper.Distance(unitPoint_0, unitPoint_1);
            double num2 = PointHelper.Distance(unitPoint_0, unitPoint_2);
            if (!(num < num2))
            {
                return true;
            }
            return false;
        }

        private static double smethod_9(double double_0, double double_1)
        {
            double num = double_1 - double_0;
            if (double_0 > double_1)
            {
                num += Math.PI * 2.0;
            }
            return num;
        }
    }
}
