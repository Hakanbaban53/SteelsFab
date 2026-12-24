using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public static class CommonCutHelper
    {
        public static bool HasCommonCut(CloseShapeTool? closeShapeTool0)
        {
            return closeShapeTool0 != null && HasCommonCut(closeShapeTool0.CloseShapeParam.DrawingObjects);
        }

        public static bool HasCommonCut(IReadOnlyList<IDrawObject>? list0)
        {
            return list0 != null && list0.Count != 0 && list0.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.eOperationMode.CommonCutConsider or CommonEnums.eOperationMode.CommoncutIgnore);
        }

        public static bool GetTrimmedShapes(bool bool0, double double0, IList<IDrawObject> list0)
        {
            do
            {
                ArgumentNullException.ThrowIfNull(list0);
                if (list0.Count != 0)
                {
                    IDrawObject drawObject = bool0 ? list0.First() : list0.Last();
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                double num3 = Math.Abs(Utils.CalculatePerimeter(curveTool));
                                double num4 = num3 - double0;
                                if (num4 < 0.0)
                                {
                                    double0 = Math.Abs(num4);
                                    _ = list0.Remove(curveTool);
                                    break;
                                }
                                double num5 = num4 * 360.0 / (Math.PI * 2.0 * curveTool.CurveParam.Radius);
                                double num6 = Math.Abs(curveTool.CurveParam.SweepAngle) - num5;
                                if (bool0)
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
                                double0 = 0.0;
                                break;
                            }
                        case { ObjectType: CommonEnums.eShape.Line }:
                            {
                                LineTool? lineTool = drawObject as LineTool;
                                double num = Utils.CalculatePerimeter(lineTool);
                                double num2 = num - double0;
                                if (num2 < 0.0)
                                {
                                    double0 = Math.Abs(num2);
                                    _ = list0.Remove(lineTool);
                                    break;
                                }
                                double double_1 = LineHelper.LineAngleR((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint, 0.0);
                                if (bool0)
                                {
                                    lineTool.LineParam.StartPoint = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, double_1, double0, bool0: false);
                                }
                                else
                                {
                                    lineTool.LineParam.EndPoint = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, double_1, num2, bool0: false);
                                }
                                double0 = 0.0;
                                break;
                            }
                        default:
                            break;
                    }
                    continue;
                }
                return false;
            }
            while (double0 != 0.0);
            return true;
        }

    }
}
