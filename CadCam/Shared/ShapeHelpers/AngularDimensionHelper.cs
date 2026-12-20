using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using SteelsCAM.CadCam.Command.CommandHelper;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class AngularDimensionHelper
    {
        private class Class1253
        {
            [CompilerGenerated]
            private LineTool lineTool_0;

            [CompilerGenerated]
            private LineTool lineTool_1;

            [CompilerGenerated]
            private bool bool_0;

            public LineTool Line
            {
                [CompilerGenerated]
                get
                {
                    return lineTool_0;
                }
                [CompilerGenerated]
                set
                {
                    lineTool_0 = value;
                }
            }

            public LineTool LineTool_0
            {
                [CompilerGenerated]
                get
                {
                    return lineTool_1;
                }
                [CompilerGenerated]
                set
                {
                    lineTool_1 = value;
                }
            }

            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }
        }

        public static List<IDrawObject> GetDimensionObjects(IDrawObject Object1, IDrawObject Object2, UnitPoint MousePoint, DimensionParameter dimensionParameter)
        {
            List<IDrawObject> result = new();
            if (Object1 != null && Object2 != null)
            {
                result = smethod_0(Object1 as LineTool, Object2 as LineTool, MousePoint, dimensionParameter);
            }
            return result;
        }

        private static List<IDrawObject> smethod_0(LineTool lineTool_0, LineTool lineTool_1, UnitPoint unitPoint_0, DimensionParameter dimensionParameter_0)
        {
            double num = CommonDimensionHelper.GetDimensionArrowLength();
            double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
            double num2 = CommonDimensionHelper.GetConnectingLineMinLength();
            double double_ = CommonDimensionHelper.GetDimensionTextGuideLineLength();
            List<IDrawObject> list = new();
            UnitPoint unitPoint_1 = lineTool_0.LineParam.StartPoint;
            UnitPoint unitPoint_2 = lineTool_0.LineParam.EndPoint;
            CommonDimensionHelper.DecideLineStartPointEndPoint(ref unitPoint_1, ref unitPoint_2);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint_1, unitPoint_2));
            UnitPoint unitPoint_3 = lineTool_1.LineParam.StartPoint;
            UnitPoint unitPoint_4 = lineTool_1.LineParam.EndPoint;
            CommonDimensionHelper.DecideLineStartPointEndPoint(ref unitPoint_3, ref unitPoint_4);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint_3, unitPoint_4));
            if (Convert.ToInt32(line.LineParam.Angle) % 180 == Convert.ToInt32(line2.LineParam.Angle) % 180)
            {
                return list;
            }
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, bool_0: true, bool_1: true);
            if (unitPoint.IsEmpty)
            {
                return list;
            }
            double num3 = PointHelper.Distance(unitPoint, line.LineParam.StartPoint);
            double num4 = PointHelper.Distance(unitPoint, line.LineParam.EndPoint);
            if (!(num3 < num4) && 0 == 0)
            {
                line.RotateShape(180.0, line.GetCenterPoint());
            }
            double num5 = PointHelper.Distance(unitPoint, line2.LineParam.StartPoint);
            double num6 = PointHelper.Distance(unitPoint, line2.LineParam.EndPoint);
            if (!(num5 < num6) && 0 == 0)
            {
                line2.RotateShape(180.0, line2.GetCenterPoint());
            }
            LineTool lineTool_2 = null;
            bool flag = LineHelper.IsPointInLine(line.LineParam, unitPoint, 0.0);
            LineTool lineTool = line.Clone() as LineTool;
            lineTool.RotateShape(180.0, flag ? line.LineParam.StartPoint : unitPoint);
            if (flag)
            {
                lineTool_2 = LineTool.GetLine(new LineParameter(unitPoint, line.LineParam.StartPoint));
            }
            LineTool lineTool_3 = null;
            bool flag2 = LineHelper.IsPointInLine(line2.LineParam, unitPoint, 0.0);
            LineTool lineTool2 = line2.Clone() as LineTool;
            lineTool2.RotateShape(180.0, flag2 ? line2.LineParam.StartPoint : unitPoint);
            if (flag2)
            {
                lineTool_3 = LineTool.GetLine(new LineParameter(unitPoint, line2.LineParam.StartPoint));
            }
            List<Class1253> list2 = new();
            Class1253 @class = new();
            @class.Line = line;
            @class.Boolean_0 = false;
            Class1253 item = @class;
            list2.Add(item);
            Class1253 class2 = new();
            class2.Line = lineTool;
            class2.LineTool_0 = lineTool_2;
            class2.Boolean_0 = true;
            item = class2;
            list2.Add(item);
            Class1253 class3 = new();
            class3.Line = line2;
            class3.Boolean_0 = false;
            item = class3;
            list2.Add(item);
            Class1253 class4 = new();
            class4.Line = lineTool2;
            class4.LineTool_0 = lineTool_3;
            class4.Boolean_0 = true;
            item = class4;
            list2.Add(item);
            list2 = list2.OrderBy((Class1253 class1253_0) => class1253_0.Line.LineParam.Angle).ToList();
            double num7 = LineHelper.LineAngle(unitPoint, unitPoint_0);
            int num8 = -1;
            int num9 = -1;
            for (int num10 = 0; num10 < list2.Count; num10++)
            {
                int num11 = (num10 + 1) % list2.Count;
                double angle = list2[num10].Line.LineParam.Angle;
                double angle2 = list2[num11].Line.LineParam.Angle;
                if (num7 > angle && num7 < angle2)
                {
                    num8 = num10;
                    num9 = num11;
                }
            }
            if (num8 == -1 && num9 == -1)
            {
                num8 = list2.Count - 1;
                num9 = 0;
            }
            double num12 = PointHelper.Distance(unitPoint, unitPoint_0);
            double angle3 = list2[num8].Line.LineParam.Angle;
            double angle4 = list2[num9].Line.LineParam.Angle;
            angle4 = (angle4 < angle3) ? (angle4 + 360.0) : angle4;
            double num13 = Math.Round(Math.Abs(angle3 - angle4), 0);
            CurveParameter curveParameter = new(unitPoint, num12, list2[num8].Line.LineParam.Angle, list2[num9].Line.LineParam.Angle);
            curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
            CurveParameter curveParameter_ = curveParameter;
            CurveTool curve = CurveTool.GetCurve(curveParameter_);
            dimensionParameter_0.ArcCenterPoint = curve.CurveParam.ArcCenter;
            if (!list2[num8].Boolean_0)
            {
                if (!LineHelper.IsPointInLine(list2[num8].Line.LineParam, curve.CurveParam.StartPoint, 0.0) && !list2[num8].Boolean_0)
                {
                    double num14 = PointHelper.Distance(unitPoint, list2[num8].Line.LineParam.StartPoint);
                    double num15 = PointHelper.Distance(unitPoint, list2[num8].Line.LineParam.EndPoint);
                    if (num12 < num14)
                    {
                        LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.StartPoint));
                        list.Add(line3);
                        smethod_1(dimensionParameter_0, line3);
                    }
                    else if (num12 > num15)
                    {
                        LineTool line4 = LineTool.GetLine(new LineParameter(list2[num8].Line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                        list.Add(line4);
                        smethod_1(dimensionParameter_0, line4);
                    }
                }
            }
            else if (list2[num8].LineTool_0 != null)
            {
                if (num12 > list2[num8].LineTool_0.LineParam.Length)
                {
                    LineTool line5 = LineTool.GetLine(new LineParameter(list2[num8].Line.LineParam.StartPoint, curve.CurveParam.StartPoint));
                    list.Add(line5);
                    smethod_1(dimensionParameter_0, line5);
                }
            }
            else
            {
                LineTool line6 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.StartPoint));
                list.Add(line6);
                smethod_1(dimensionParameter_0, line6);
            }
            if (!list2[num9].Boolean_0)
            {
                if (!LineHelper.IsPointInLine(list2[num9].Line.LineParam, curve.CurveParam.EndPoint, 0.0) && !list2[num9].Boolean_0)
                {
                    double num16 = PointHelper.Distance(unitPoint, list2[num9].Line.LineParam.StartPoint);
                    double num17 = PointHelper.Distance(unitPoint, list2[num9].Line.LineParam.EndPoint);
                    if (num12 < num16)
                    {
                        LineTool line7 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.EndPoint));
                        list.Add(line7);
                        smethod_1(dimensionParameter_0, line7);
                    }
                    else if (num12 > num17)
                    {
                        LineTool line8 = LineTool.GetLine(new LineParameter(list2[num9].Line.LineParam.EndPoint, curve.CurveParam.EndPoint));
                        list.Add(line8);
                        smethod_1(dimensionParameter_0, line8);
                    }
                }
            }
            else if (list2[num9].LineTool_0 != null)
            {
                if (num12 > list2[num9].LineTool_0.LineParam.Length)
                {
                    LineTool line9 = LineTool.GetLine(new LineParameter(list2[num9].Line.LineParam.StartPoint, curve.CurveParam.EndPoint));
                    list.Add(line9);
                    smethod_1(dimensionParameter_0, line9);
                }
            }
            else
            {
                LineTool line10 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.EndPoint));
                list.Add(line10);
                smethod_1(dimensionParameter_0, line10);
            }
            LineTool arrowLine = CommonDimensionHelper.GetArrowLine(curve.CurveParam.StartPoint, curve.CurveParam.StartAngle + 90.0, 0.0 - CommonDimensionHelper.ArrowAngle, num);
            LineTool arrowLine2 = CommonDimensionHelper.GetArrowLine(curve.CurveParam.StartPoint, curve.CurveParam.StartAngle + 90.0, CommonDimensionHelper.ArrowAngle, num);
            LineTool arrowLine3 = CommonDimensionHelper.GetArrowLine(curve.CurveParam.EndPoint, curve.CurveParam.EndAngle - 90.0, CommonDimensionHelper.ArrowAngle, num);
            LineTool arrowLine4 = CommonDimensionHelper.GetArrowLine(curve.CurveParam.EndPoint, curve.CurveParam.EndAngle - 90.0, 0.0 - CommonDimensionHelper.ArrowAngle, num);
            string text = $"{num13.ToString()} {'°'}";
            Size textBoundingBox = CommonDimensionHelper.GetTextSize(text, dimensionTextSize);
            UnitPoint unitPoint2 = new(curve.CurveParam.ArcCenter.X - textBoundingBox.Width / 2.0, curve.CurveParam.ArcCenter.Y + textBoundingBox.Height / 2.0);
            TextParameter textParameter = CommonDimensionHelper.GetTextParameter(unitPoint2, text, dimensionTextSize);
            double arcSweepAngle = ArcHelper.GetArcSweepAngle(num12, textBoundingBox.Width + 4.0 * CommonConstants.MMScan);
            double num18 = LineHelper.LineAngle(unitPoint, curve.CurveParam.ArcCenter);
            double endAngle = num18 - arcSweepAngle / 2.0;
            CurveParameter curveParameter2 = new(unitPoint, num12, curve.CurveParam.StartAngle, endAngle);
            curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
            CurveTool curve2 = CurveTool.GetCurve(curveParameter2);
            double endAngle2 = num18 + arcSweepAngle / 2.0;
            CurveParameter curveParameter3 = new(unitPoint, num12, curve.CurveParam.EndAngle, endAngle2);
            curveParameter3.Direction = CommonEnums.eArc3PDirection.kCW;
            CurveTool curve3 = CurveTool.GetCurve(curveParameter3);
            double curveLenght = ArcHelper.GetCurveLenght(curve.CurveParam);
            if ((curveLenght < textBoundingBox.Width + 2.0 * num2) ? true : false)
            {
                double num19 = ArcHelper.GetCurveLenght(curve.CurveParam.Radius, 360.0) - curveLenght;
                double num20 = num19 / 2.0 - 2.0 * CommonConstants.MMScan;
                if (num20 < num2)
                {
                    num2 = num20;
                    num = num20 / 4.0;
                    double_ = num20 / 2.0;
                }
                double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(num12, num2);
                double startAngle = curve2.CurveParam.StartAngle - arcSweepAngle2;
                CurveParameter curveParameter4 = new(unitPoint, num12, startAngle, curve2.CurveParam.StartAngle);
                curveParameter4.Direction = CommonEnums.eArc3PDirection.kCCW;
                curve2 = CurveTool.GetCurve(curveParameter4);
                arrowLine.RotateShape(180.0, curve.CurveParam.StartPoint);
                arrowLine.LineParam.Length = num;
                arrowLine2.RotateShape(180.0, curve.CurveParam.StartPoint);
                arrowLine2.LineParam.Length = num;
                double startAngle2 = curve3.CurveParam.StartAngle + arcSweepAngle2;
                CurveParameter curveParameter5 = new(unitPoint, num12, startAngle2, curve3.CurveParam.StartAngle);
                curveParameter5.Direction = CommonEnums.eArc3PDirection.kCW;
                curve3 = CurveTool.GetCurve(curveParameter5);
                arrowLine3.RotateShape(180.0, curve.CurveParam.EndPoint);
                arrowLine3.LineParam.Length = num;
                arrowLine4.RotateShape(180.0, curve.CurveParam.EndPoint);
                arrowLine4.LineParam.Length = num;
                double num21 = 0.0;
                if (curve2.CurveParam.StartAngle != 0.0 && curve2.CurveParam.StartAngle != 180.0)
                {
                    if (curve2.CurveParam.StartAngle != 90.0 && curve2.CurveParam.StartAngle != 270.0 && (!(curve2.CurveParam.StartAngle > 0.0) || !(curve2.CurveParam.StartAngle < 90.0)) && (!(curve2.CurveParam.StartAngle > 270.0) || curve2.CurveParam.StartAngle >= 360.0))
                    {
                        if ((curve2.CurveParam.StartAngle > 90.0 && curve2.CurveParam.StartAngle < 180.0) || (curve2.CurveParam.StartAngle > 180.0 && curve2.CurveParam.StartAngle < 270.0))
                        {
                            num21 = 180.0;
                        }
                    }
                    else
                    {
                        num21 = 0.0;
                    }
                }
                else
                {
                    num21 = 90.0;
                }
                UnitPoint p = HitUtil.LineEndpoint(curve2.CurveParam.StartPoint, ConversionHelper.DegressToRadians(num21), double_, bool_0: false);
                LineParameter lineParameter_ = new(curve2.CurveParam.StartPoint, p);
                LineTool line11 = LineTool.GetLine(lineParameter_);
                if (num21 == 0.0)
                {
                    unitPoint2 = new UnitPoint(line11.LineParam.EndPoint.X + textBoundingBox.Height / 2.0, line11.LineParam.EndPoint.Y + textBoundingBox.Height / 2.0);
                }
                else if (num21 == 180.0)
                {
                    unitPoint2 = new UnitPoint(line11.LineParam.EndPoint.X - (textBoundingBox.Width + textBoundingBox.Height / 2.0), line11.LineParam.EndPoint.Y + textBoundingBox.Height / 2.0);
                }
                else if (num21 == 90.0)
                {
                    unitPoint2 = new UnitPoint(line11.LineParam.EndPoint.X - textBoundingBox.Width / 2.0, line11.LineParam.EndPoint.Y + textBoundingBox.Height + textBoundingBox.Height / 2.0);
                }
                textParameter.FirstPoint = unitPoint2;
                list.Add(line11);
            }
            list.Add(curve2);
            list.Add(curve3);
            list.Add(arrowLine);
            list.Add(arrowLine2);
            list.Add(arrowLine3);
            list.Add(arrowLine4);
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter));
            return list;
        }

        private static void smethod_1(DimensionParameter dimensionParameter_0, LineTool lineTool_0)
        {
            if (dimensionParameter_0.ReferencedLine1 == null)
            {
                dimensionParameter_0.ReferencedLine1 = lineTool_0;
            }
            else
            {
                dimensionParameter_0.ReferencedLine2 = lineTool_0;
            }
        }

        public static LineTool GetLineObjectFromIdrawObject(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_0)
        {
            LineTool result = null;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                result = idrawObject_0 as LineTool;
            }
            else
            {
                List<IDrawObject> list = new();
                list.Add(idrawObject_0);
                List<IDrawObject> list2 = ExplodeHelper.ExplodeObjects(list);
                if (list2 != null && list2.Count > 0)
                {
                    result = smethod_2(list2, unitPoint_0, double_0);
                }
            }
            return result;
        }

        private static LineTool smethod_2(List<IDrawObject> list_0, UnitPoint unitPoint_0, double double_0)
        {
            LineTool result = null;
            List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).ToList();
            if (list != null && list.Count > 0)
            {
                foreach (IDrawObject item in list)
                {
                    LineTool lineTool = item as LineTool;
                    if (LineHelper.IsPointInLine(lineTool.LineParam, unitPoint_0, double_0))
                    {
                        result = lineTool;
                        break;
                    }
                }
            }
            return result;
        }

    }
}
