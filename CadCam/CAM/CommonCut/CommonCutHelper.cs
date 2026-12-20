using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class CommonCutHelper
    {
        public static bool HasCommonCut(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            return HasCommonCut(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        public static bool HasCommonCut(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                return list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore);
            }
            return false;
        }

        public static bool GetTrimmedShapes(bool bool_0, double double_0, List<IDrawObject> list_0)
        {
            do
            {
                if (list_0.Count != 0)
                {
                    IDrawObject drawObject = bool_0 ? list_0.First() : list_0.Last();
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool = drawObject as CurveTool;
                                double num3 = Math.Abs(Utils.CalculatePerimeter(curveTool));
                                double num4 = num3 - double_0;
                                if (num4 < 0.0)
                                {
                                    double_0 = Math.Abs(num4);
                                    list_0.Remove(curveTool);
                                    break;
                                }
                                double num5 = num4 * 360.0 / (Math.PI * 2.0 * curveTool.CurveParam.Radius);
                                double num6 = Math.Abs(curveTool.CurveParam.SweepAngle) - num5;
                                if (bool_0)
                                {
                                    double startAngle = curveTool.CurveParam.StartAngle;
                                    startAngle = (!(curveTool.CurveParam.SweepAngle < 0.0)) ? (startAngle + num6) : (startAngle - num6);
                                    if (startAngle < 0.0)
                                    {
                                        startAngle += 360.0;
                                    }
                                    curveTool.CurveParam.UpdateStartAngle(startAngle);
                                }
                                else
                                {
                                    double endAngle = curveTool.CurveParam.EndAngle;
                                    endAngle = (!(curveTool.CurveParam.SweepAngle < 0.0)) ? (endAngle - num6) : (endAngle + num6);
                                    if (endAngle < 0.0)
                                    {
                                        endAngle += 360.0;
                                    }
                                    curveTool.CurveParam.UpdateEndAngle(endAngle);
                                }
                                double_0 = 0.0;
                                break;
                            }
                        case CommonEnums.eShape.Line:
                            {
                                LineTool lineTool = drawObject as LineTool;
                                double num = Utils.CalculatePerimeter(lineTool);
                                double num2 = num - double_0;
                                if (num2 < 0.0)
                                {
                                    double_0 = Math.Abs(num2);
                                    list_0.Remove(lineTool);
                                    break;
                                }
                                double double_1 = LineHelper.LineAngleR(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, 0.0);
                                if (bool_0)
                                {
                                    lineTool.LineParam.StartPoint = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, double_1, double_0, bool_0: false);
                                }
                                else
                                {
                                    lineTool.LineParam.EndPoint = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, double_1, num2, bool_0: false);
                                }
                                double_0 = 0.0;
                                break;
                            }
                    }
                    continue;
                }
                return false;
            }
            while (double_0 != 0.0);
            return true;
        }

    }
}
