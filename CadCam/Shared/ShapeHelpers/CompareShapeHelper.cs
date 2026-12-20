using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareShapeHelper
    {
        internal static List<CloseShapeTool> smethod_0(List<CloseShapeTool> list_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null && !list_0.IsNullOrEmpty())
            {
                List<CompareLineData> list = null;
                List<CompareCircleData> list2 = null;
                List<CompareCurveData> list3 = null;
                List<CompareEllipseData> list4 = null;
                List<CompareLineData> list5 = null;
                List<CompareCircleData> list6 = null;
                List<CompareCurveData> list7 = null;
                List<CompareEllipseData> list8 = null;
                Precision4ComparerDescending precision4ComparerDescending = new();
                bool flag = false;
                bool flag2 = false;
                bool flag3 = false;
                bool flag4 = false;
                bool flag5 = false;
                bool flag6 = false;
                bool flag7 = false;
                bool flag8 = false;
                bool flag9 = false;
                bool flag10 = false;
                int num = int.MaxValue;
                list = new List<CompareLineData>();
                list3 = new List<CompareCurveData>();
                list2 = new List<CompareCircleData>();
                list4 = new List<CompareEllipseData>();
                if (!smethod_10(closeShapeTool_0, ref list, ref list3, ref list2, ref list4))
                {
                    return new List<CloseShapeTool>();
                }
                if (list != null)
                {
                    if (list.Count == 1)
                    {
                        flag = true;
                    }
                    else if (list.Count > 1)
                    {
                        list = list.OrderByDescending((CompareLineData compareLineData_0) => compareLineData_0.Length, precision4ComparerDescending).ThenByDescending((CompareLineData compareLineData_0) => compareLineData_0.Angle, precision4ComparerDescending).ToList();
                        num = list.Count;
                        flag5 = true;
                    }
                }
                if (list3 != null)
                {
                    if (list3.Count == 1)
                    {
                        flag2 = true;
                    }
                    else if (list3.Count > 1)
                    {
                        list3 = list3.OrderByDescending((CompareCurveData compareCurveData_0) => compareCurveData_0.Radius, precision4ComparerDescending).ThenByDescending((CompareCurveData compareCurveData_0) => compareCurveData_0.Length, precision4ComparerDescending).ThenByDescending((CompareCurveData compareCurveData_0) => compareCurveData_0.StartAngle, precision4ComparerDescending)
                            .ToList();
                        if (list3.Count < num)
                        {
                            num = list3.Count;
                            flag5 = false;
                            flag6 = true;
                        }
                    }
                }
                if (list2 != null)
                {
                    if (list2.Count == 1)
                    {
                        flag3 = true;
                    }
                    else if (list2.Count > 1)
                    {
                        list2 = list2.OrderByDescending((CompareCircleData compareCircleData_0) => compareCircleData_0.Radius, precision4ComparerDescending).ToList();
                        if (list2.Count < num)
                        {
                            num = list2.Count;
                            flag5 = false;
                            flag6 = false;
                            flag7 = true;
                        }
                    }
                }
                if (list4 != null)
                {
                    if (list4.Count == 1)
                    {
                        flag4 = true;
                    }
                    else if (list4.Count > 1)
                    {
                        list4 = list4.OrderByDescending((CompareEllipseData compareEllipseData_0) => compareEllipseData_0.XRadius, precision4ComparerDescending).ThenByDescending((CompareEllipseData compareEllipseData_0) => compareEllipseData_0.YRadius, precision4ComparerDescending).ToList();
                        if (list4.Count < num)
                        {
                            num = list4.Count;
                            flag5 = false;
                            flag6 = false;
                            flag7 = false;
                            flag8 = true;
                        }
                    }
                }
                flag9 = flag || flag2 || flag3 || flag4;
                flag10 = flag5 || flag6 || flag7 || flag8;
                List<CloseShapeTool> list9 = new();
                {
                    foreach (CloseShapeTool item in list_0)
                    {
                        if (closeShapeTool_0 == item)
                        {
                            list9.Add(item);
                        }
                        else
                        {
                            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != item.CloseShapeParam.DrawingObjects.Count)
                            {
                                continue;
                            }
                            list5 = new List<CompareLineData>();
                            list7 = new List<CompareCurveData>();
                            list6 = new List<CompareCircleData>();
                            list8 = new List<CompareEllipseData>();
                            if (!smethod_10(item, ref list5, ref list7, ref list6, ref list8) || !smethod_1(precision4ComparerDescending, list, list3, list2, list4, ref list5, ref list7, ref list6, ref list8))
                            {
                                continue;
                            }
                            if (flag9)
                            {
                                if (flag)
                                {
                                    smethod_3(item, list[0].Angle, list5[0].Angle);
                                }
                                else if (flag2)
                                {
                                    smethod_3(item, list3[0].StartAngle, list7[0].StartAngle);
                                }
                                else if (flag3)
                                {
                                    IDrawObject drawingObject = list2[0].DrawingObject;
                                    IDrawObject drawingObject2 = list6[0].DrawingObject;
                                    smethod_2(closeShapeTool_0, item, drawingObject, drawingObject2);
                                }
                                else if (flag4)
                                {
                                    IDrawObject drawingObject = list4[0].DrawingObject;
                                    IDrawObject drawingObject2 = list8[0].DrawingObject;
                                    smethod_2(closeShapeTool_0, item, drawingObject, drawingObject2);
                                }
                            }
                            else
                            {
                                if (!flag10)
                                {
                                    continue;
                                }
                                if (flag5)
                                {
                                    if (!smethod_6(closeShapeTool_0, item, list, list5))
                                    {
                                        continue;
                                    }
                                }
                                else if (flag6)
                                {
                                    if (!smethod_9(closeShapeTool_0, item, list3, list7))
                                    {
                                        continue;
                                    }
                                }
                                else if (flag7)
                                {
                                    if (!smethod_8(closeShapeTool_0, item, list2, list6))
                                    {
                                        continue;
                                    }
                                }
                                else if (flag8 && !smethod_7(closeShapeTool_0, item, list4, list8))
                                {
                                    continue;
                                }
                            }
                            list9.Add(item);
                        }
                    }
                    return list9;
                }
            }
            return new List<CloseShapeTool>();
        }

        private static bool smethod_1(Precision4ComparerDescending precision4ComparerDescending_0, List<CompareLineData> list_0, List<CompareCurveData> list_1, List<CompareCircleData> list_2, List<CompareEllipseData> list_3, ref List<CompareLineData> list_4, ref List<CompareCurveData> list_5, ref List<CompareCircleData> list_6, ref List<CompareEllipseData> list_7)
        {
            if (list_0 != null && list_4 != null && list_4.Count > 0)
            {
                if (list_0.Count != list_4.Count)
                {
                    return false;
                }
                list_4 = list_4.OrderByDescending((CompareLineData compareLineData_0) => compareLineData_0.Length, precision4ComparerDescending_0).ThenByDescending((CompareLineData compareLineData_0) => compareLineData_0.Angle, precision4ComparerDescending_0).ToList();
                for (int num = 0; num < list_0.Count; num++)
                {
                    if (!list_0[num].Length.EqualsInPrecision4(list_4[num].Length))
                    {
                        return false;
                    }
                }
            }
            if (list_1 != null && list_5 != null && list_5.Count > 0)
            {
                if (list_1.Count != list_5.Count)
                {
                    return false;
                }
                list_5 = list_5.OrderByDescending((CompareCurveData compareCurveData_0) => compareCurveData_0.Radius, precision4ComparerDescending_0).ThenByDescending((CompareCurveData compareCurveData_0) => compareCurveData_0.Length, precision4ComparerDescending_0).ThenByDescending((CompareCurveData compareCurveData_0) => compareCurveData_0.StartAngle, precision4ComparerDescending_0)
                    .ToList();
                for (int num2 = 0; num2 < list_1.Count; num2++)
                {
                    if (list_1[num2].Radius.EqualsInPrecision4(list_5[num2].Radius))
                    {
                        if (!list_1[num2].Length.EqualsInPrecision4(list_5[num2].Length))
                        {
                            return false;
                        }
                        continue;
                    }
                    return false;
                }
            }
            if (list_2 != null && list_6 != null && list_6.Count > 0)
            {
                if (list_2.Count != list_6.Count)
                {
                    return false;
                }
                list_6 = list_6.OrderByDescending((CompareCircleData compareCircleData_0) => compareCircleData_0.Radius, precision4ComparerDescending_0).ToList();
                for (int num3 = 0; num3 < list_2.Count; num3++)
                {
                    if (!list_2[num3].Radius.EqualsInPrecision4(list_6[num3].Radius))
                    {
                        return false;
                    }
                }
            }
            if (list_3 != null && list_7 != null && list_7.Count > 0)
            {
                if (list_3.Count != list_7.Count)
                {
                    return false;
                }
                list_7 = list_7.OrderByDescending((CompareEllipseData compareEllipseData_0) => compareEllipseData_0.XRadius, precision4ComparerDescending_0).ThenByDescending((CompareEllipseData compareEllipseData_0) => compareEllipseData_0.YRadius, precision4ComparerDescending_0).ToList();
                for (int num4 = 0; num4 < list_3.Count; num4++)
                {
                    if (list_3[num4].XRadius.EqualsInPrecision4(list_7[num4].XRadius))
                    {
                        if (!list_3[num4].YRadius.EqualsInPrecision4(list_7[num4].YRadius))
                        {
                            return false;
                        }
                        continue;
                    }
                    return false;
                }
            }
            return true;
        }

        private static void smethod_2(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            double num = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, idrawObject_0.ShapeParam.Points[0]);
            double num2 = LineHelper.LineAngle(closeShapeTool_1.CenterOfGravityPoint, idrawObject_1.ShapeParam.Points[0]);
            closeShapeTool_1.RotationAngle = num - num2;
        }

        private static void smethod_3(CloseShapeTool closeShapeTool_1, double double_0, double double_1)
        {
            closeShapeTool_1.RotationAngle = double_0 - double_1;
        }

        private static double smethod_4(double double_0, double double_1)
        {
            double num = (double_0 < double_1) ? (double_0 - (double_1 - 360.0)) : (double_0 - double_1);
            if (num < 0.0)
            {
                num = 360.0 + num;
            }
            return num % 360.0;
        }

        private static bool smethod_6(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CompareLineData> list_0, List<CompareLineData> list_1)
        {
            CompareLineData compareLineData = list_0[0];
            double angle = compareLineData.Angle;
            double double_ = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, compareLineData.Next.DrawingObject.ShapeParam.Points[0]);
            int num = 0;
            double num2;
            while (true)
            {
                if (num < list_0.Count)
                {
                    CompareLineData compareLineData2 = list_1[num];
                    double angle2 = compareLineData2.Angle;
                    num2 = smethod_4(angle, angle2);
                    if (compareLineData.Next != null && compareLineData2.Next != null)
                    {
                        angle2 = LineHelper.LineAngle(closeShapeTool_1.CenterOfGravityPoint, compareLineData2.Next.DrawingObject.ShapeParam.Points[0]);
                        double double_2 = smethod_4(double_, angle2);
                        if (double_2.EqualsInPrecision4Rounded(num2))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return false;
            }
            closeShapeTool_1.RotationAngle = num2;
            return true;
        }

        private static bool smethod_7(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CompareEllipseData> list_0, List<CompareEllipseData> list_1)
        {
            CompareEllipseData compareEllipseData = list_0[0];
            double double_ = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, compareEllipseData.DrawingObject.ShapeParam.Points[0]);
            double double_2 = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, compareEllipseData.Next.DrawingObject.ShapeParam.Points[0]);
            int num = 0;
            double num2;
            while (true)
            {
                if (num < list_0.Count)
                {
                    CompareEllipseData compareEllipseData2 = list_1[num];
                    double double_3 = LineHelper.LineAngle(closeShapeTool_1.CenterOfGravityPoint, compareEllipseData2.DrawingObject.ShapeParam.Points[0]);
                    num2 = smethod_4(double_, double_3);
                    if (compareEllipseData.Next != null && compareEllipseData2.Next != null)
                    {
                        double_3 = LineHelper.LineAngle(closeShapeTool_1.CenterOfGravityPoint, compareEllipseData2.Next.DrawingObject.ShapeParam.Points[0]);
                        double double_4 = smethod_4(double_2, double_3);
                        if (double_4.EqualsInPrecision4Rounded(num2))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return false;
            }
            closeShapeTool_1.RotationAngle = num2;
            return true;
        }

        private static bool smethod_8(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CompareCircleData> list_0, List<CompareCircleData> list_1)
        {
            CompareCircleData compareCircleData = list_0[0];
            double double_ = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, compareCircleData.DrawingObject.ShapeParam.Points[0]);
            double double_2 = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, compareCircleData.Next.DrawingObject.ShapeParam.Points[0]);
            int num = 0;
            double num2;
            while (true)
            {
                if (num < list_0.Count)
                {
                    CompareCircleData compareCircleData2 = list_1[num];
                    double double_3 = LineHelper.LineAngle(closeShapeTool_1.CenterOfGravityPoint, compareCircleData2.DrawingObject.ShapeParam.Points[0]);
                    num2 = smethod_4(double_, double_3);
                    if (compareCircleData.Next != null && compareCircleData2.Next != null)
                    {
                        double_3 = LineHelper.LineAngle(closeShapeTool_1.CenterOfGravityPoint, compareCircleData2.Next.DrawingObject.ShapeParam.Points[0]);
                        double double_4 = smethod_4(double_2, double_3);
                        if (double_4.EqualsInPrecision4Rounded(num2))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return false;
            }
            closeShapeTool_1.RotationAngle = num2;
            return true;
        }

        private static bool smethod_9(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CompareCurveData> list_0, List<CompareCurveData> list_1)
        {
            CompareCurveData compareCurveData = list_0[0];
            double startAngle = compareCurveData.StartAngle;
            double double_ = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, compareCurveData.Next.DrawingObject.ShapeParam.Points[0]);
            int num = 0;
            double num2;
            while (true)
            {
                if (num < list_0.Count)
                {
                    CompareCurveData compareCurveData2 = list_1[num];
                    double startAngle2 = compareCurveData2.StartAngle;
                    num2 = smethod_4(startAngle, startAngle2);
                    if (compareCurveData.Next != null && compareCurveData2.Next != null)
                    {
                        startAngle2 = LineHelper.LineAngle(closeShapeTool_1.CenterOfGravityPoint, compareCurveData2.Next.DrawingObject.ShapeParam.Points[0]);
                        double double_2 = smethod_4(double_, startAngle2);
                        if (double_2.EqualsInPrecision4Rounded(num2))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return false;
            }
            closeShapeTool_1.RotationAngle = num2;
            return true;
        }

        private static bool smethod_10(CloseShapeTool closeShapeTool_0, ref List<CompareLineData> list_0, ref List<CompareCurveData> list_1, ref List<CompareCircleData> list_2, ref List<CompareEllipseData> list_3)
        {
            CompareShapeDataBase compareShapeDataBase2 = null;
            CompareShapeDataBase compareShapeDataBase3 = null;
            int num = 0;
            while (true)
            {
                if (num < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count)
                {
                    IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[num];
                    if (!drawObject.ShapeParam.IsGenerated)
                    {
                        CompareShapeDataBase compareShapeDataBase;
                        if (drawObject.ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                            double double_ = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, lineParameter.Points[0]);
                            CompareLineData compareLineData = new(drawObject, num, lineParameter.Length, double_);
                            list_0.Add(compareLineData);
                            compareShapeDataBase = compareLineData;
                        }
                        else if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool = drawObject as ArcTool;
                            double double_2 = LineHelper.LineAngle(closeShapeTool_0.CenterOfGravityPoint, arcTool.ArcParam.Points[0]);
                            CompareCurveData compareCurveData = new(drawObject, num, arcTool.ArcParam.Radius, ArcHelper.GetCurveLenght(arcTool.ArcParam.Radius, Math.Abs(arcTool.ArcParam.SweepAngle) % 360.0), double_2);
                            list_1.Add(compareCurveData);
                            compareShapeDataBase = compareCurveData;
                        }
                        else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveTool curveTool = drawObject as CurveTool;
                            CompareCurveData compareCurveData2 = new(drawObject, num, curveTool.CurveParam.Radius, ArcHelper.GetCurveLenght(curveTool.CurveParam), curveTool.CurveParam.StartAngle);
                            list_1.Add(compareCurveData2);
                            compareShapeDataBase = compareCurveData2;
                        }
                        else if (drawObject.ObjectType == CommonEnums.eShape.Circle)
                        {
                            CompareCircleData compareCircleData = new(drawObject, num, ((CircleParameter)drawObject.ShapeParam).Radius);
                            list_2.Add(compareCircleData);
                            compareShapeDataBase = compareCircleData;
                        }
                        else
                        {
                            if (drawObject.ObjectType != CommonEnums.eShape.Ellipse)
                            {
                                break;
                            }
                            EllipseTool ellipseTool = drawObject as EllipseTool;
                            CompareEllipseData compareEllipseData = new(drawObject, num, ellipseTool.EllipseParam.XRadius, ellipseTool.EllipseParam.YRadius);
                            list_3.Add(compareEllipseData);
                            compareShapeDataBase = compareEllipseData;
                        }
                        if (compareShapeDataBase3 == null)
                        {
                            compareShapeDataBase3 = compareShapeDataBase;
                        }
                        if (compareShapeDataBase2 != null)
                        {
                            compareShapeDataBase2.Next = compareShapeDataBase;
                        }
                        compareShapeDataBase2 = compareShapeDataBase;
                    }
                    num++;
                    continue;
                }
                if (compareShapeDataBase2 != null)
                {
                    compareShapeDataBase2.Next = compareShapeDataBase3;
                }
                return true;
            }
            return false;
        }

    }
}
