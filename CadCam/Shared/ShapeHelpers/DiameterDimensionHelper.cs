using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using Avalonia;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class DiameterDimensionHelper
    {
        public static List<IDrawObject> GetDimensionObjects(IDrawObject? drawObject, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
        {
            double dimensionArrowLength = CommonDimensionHelper.GetDimensionArrowLength();
            double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
            double dimensionTextGuideLineLength = CommonDimensionHelper.GetDimensionTextGuideLineLength();
            List<IDrawObject> list = [];
            CurveTool? curveTool = null;
            ArgumentNullException.ThrowIfNull(drawObject);
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    curveTool = curve;
                    break;
                case CircleTool otherCircle when otherCircle.ObjectType == CommonEnums.EShape.Circle:
                    {
                        CircleTool circleTool = otherCircle;
                        curveTool = CurveTool.GetCurve(new CurveParameter(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, 0.0, 360.0));
                        break;
                    }
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    {
                        ArcTool arcTool = arc;
                        CurveParameter curveParameter = new(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle, arcTool.ArcParam.EndAngle)
                        {
                            Direction = arcTool.ArcParam.Direction
                        };
                        curveTool = CurveTool.GetCurve(curveParameter);
                        break;
                    }
                default:
                    break;
            }

            CircleTool circle = CircleTool.GetCircle(new CircleParameter((curveTool ?? throw new UnreachableException("curveTool has no value.")).CurveParam.CenterPoint, curveTool.CurveParam.Radius));
            bool flag = CircleHelper.IsPointInsideCircle(circle.CircleParam, dimensionLocationPoint);
            LineTool line = LineTool.GetLine(new LineParameter(curveTool.CurveParam.CenterPoint, dimensionLocationPoint));
            LineTool lineTool;
            if (flag)
            {
                double length = curveTool.CurveParam.Radius - line.LineParam.Length;
                double angle = line.LineParam.Angle;
                UnitPoint p = HitUtil.LineEndpointFloating(dimensionLocationPoint, ConversionHelper.DegressToRadians(angle), length, roundToWhole: false);
                lineTool = LineTool.GetLine(new LineParameter(dimensionLocationPoint, p));
            }
            else
            {
                UnitPoint p2 = HitUtil.LineEndpointFloating(curveTool.CurveParam.CenterPoint, ConversionHelper.DegressToRadians(line.LineParam.Angle), curveTool.CurveParam.Radius, roundToWhole: false);
                lineTool = LineTool.GetLine(new LineParameter(dimensionLocationPoint, p2));
            }
            LineTool arrowLine = CommonDimensionHelper.GetArrowLine(lineTool.LineParam.EndPoint, lineTool.LineParam.Angle, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool otherArrowLine = CommonDimensionHelper.GetArrowLine(lineTool.LineParam.EndPoint, lineTool.LineParam.Angle, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            bool isPointOnCurve = ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool.LineParam.EndPoint);
            if (lineTool.LineParam.Length == 0.0)
            {
                isPointOnCurve = true;
            }
            if (!isPointOnCurve)
            {
                double num = Math.Abs(curveTool.CurveParam.StartAngle - curveTool.CurveParam.EndAngle) % 360.0;
                if (num != 0.0)
                {
                    CommonEnums.EArc3PDirection direction = (curveTool.CurveParam.Direction != CommonEnums.EArc3PDirection.kCCW) ? curveTool.CurveParam.Direction : CommonEnums.EArc3PDirection.kCW;
                    CurveParameter otherCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle)
                    {
                        Direction = direction
                    };
                    CurveTool otherCurve = CurveTool.GetCurve(otherCurveParameter);
                    list.Add(otherCurve);
                }
            }
            string text = string.Empty;
            if (dimensionType == CommonEnums.DimensionType.Diameter)
            {
                text = $"{'Ø'} {Math.Round(curveTool.CurveParam.Radius * 2.0, 4)}";
            }
            Size textBoundingBox = CommonDimensionHelper.GetTextSize(text, dimensionTextSize);
            UnitPoint unitPoint = lineTool.LineParam.StartPoint;
            TextParameter textParameter = CommonDimensionHelper.GetTextParameter(unitPoint, text, dimensionTextSize);
            double textRotation = 0.0;
            if (lineTool.LineParam.Angle is not 0.0 and not 180.0)
            {
                if (lineTool.LineParam.Angle is (> 0.0 and < 90.0) or (> 270.0 and < 360.0))
                {
                    textRotation = 180.0;
                }
                else if (lineTool.LineParam.Angle is 90.0 or 270.0 or (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                {
                    textRotation = 0.0;
                }
            }
            else
            {
                textRotation = 90.0;
            }
            UnitPoint p3 = HitUtil.LineEndpoint(lineTool.LineParam.StartPoint, ConversionHelper.DegressToRadians(textRotation), dimensionTextGuideLineLength, isRounded: false);
            LineParameter lineParameter = new(lineTool.LineParam.StartPoint, p3);
            LineTool otherLine = LineTool.GetLine(lineParameter);
            if (textRotation == 0.0)
            {
                unitPoint = new UnitPoint(otherLine.LineParam.EndPoint.X + (textBoundingBox.Height / 2.0), otherLine.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
            }
            else if (textRotation == 90.0)
            {
                unitPoint = new UnitPoint(otherLine.LineParam.EndPoint.X - (textBoundingBox.Width / 2.0), otherLine.LineParam.EndPoint.Y + textBoundingBox.Height + (textBoundingBox.Height / 2.0));
            }
            else if (textRotation == 180.0)
            {
                unitPoint = new UnitPoint(otherLine.LineParam.EndPoint.X - (textBoundingBox.Width + (textBoundingBox.Height / 2.0)), otherLine.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
            }
            textParameter.FirstPoint = unitPoint;
            list.Add(lineTool);
            list.Add(otherLine);
            list.Add(arrowLine);
            list.Add(otherArrowLine);
            list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Text, textParameter));
            return list;
        }
    }
}
