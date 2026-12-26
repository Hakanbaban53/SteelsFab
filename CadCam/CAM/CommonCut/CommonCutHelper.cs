using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.CommonCut
{
    internal static class CommonCutHelper
    {
        public static bool HasCommonCut(CloseShapeTool? closeShape)
        {
            return closeShape != null && HasCommonCut(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static bool HasCommonCut(IReadOnlyList<IDrawObject>? drawObjects)
        {
            return drawObjects != null && drawObjects.Count != 0 && drawObjects.Any(drawObject => drawObject.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore);
        }

        public static bool GetTrimmedShapes(bool bool0, double length, IList<IDrawObject> drawObjects)
        {
            do
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                if (drawObjects.Count != 0)
                {
                    IDrawObject drawObject = bool0 ? drawObjects.First() : drawObjects.Last();
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                            {
                                CurveTool curveTool = curve;
                                double absolutePerimeter = Math.Abs(Utils.CalculatePerimeter(curveTool));
                                double num4 = absolutePerimeter - length;
                                if (num4 < 0.0)
                                {
                                    length = Math.Abs(num4);
                                    _ = drawObjects.Remove(curveTool);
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
                                length = 0.0;
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                LineTool lineTool = (LineTool)drawObject;
                                double num = Utils.CalculatePerimeter(lineTool);
                                double num2 = num - length;
                                if (num2 < 0.0)
                                {
                                    length = Math.Abs(num2);
                                    _ = drawObjects.Remove(lineTool);
                                    break;
                                }
                                double angle = LineHelper.LineAngleR(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, 0.0);
                                if (bool0)
                                {
                                    lineTool.LineParam.StartPoint = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, angle, length, roundToWhole: false);
                                }
                                else
                                {
                                    lineTool.LineParam.EndPoint = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, angle, num2, roundToWhole: false);
                                }
                                length = 0.0;
                                break;
                            }
                        default:
                            break;
                    }
                    continue;
                }
                return false;
            }
            while (length != 0.0);
            return true;
        }

    }
}
