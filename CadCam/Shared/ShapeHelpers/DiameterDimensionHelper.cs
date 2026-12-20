using System;
using System.Collections.Generic;
using Avalonia;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class DiameterDimensionHelper
    {
        public static List<IDrawObject> GetDimensionObjects(IDrawObject idrawObject_0, UnitPoint unitPoint_0, CommonEnums.DimensionType dimensionType_0)
        {
            double dimensionArrowLength = CommonDimensionHelper.GetDimensionArrowLength();
            double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
            double dimensionTextGuideLineLength = CommonDimensionHelper.GetDimensionTextGuideLineLength();
            List<IDrawObject> list = new();
            CurveTool curveTool = null;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    curveTool = idrawObject_0 as CurveTool;
                    break;
                case CommonEnums.eShape.Circle:
                    {
                        CircleTool circleTool = idrawObject_0 as CircleTool;
                        curveTool = CurveTool.GetCurve(new CurveParameter(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, 0.0, 360.0));
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        ArcTool arcTool = idrawObject_0 as ArcTool;
                        CurveParameter curveParameter = new(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle, arcTool.ArcParam.EndAngle);
                        curveParameter.Direction = arcTool.ArcParam.Direction;
                        curveTool = CurveTool.GetCurve(curveParameter);
                        break;
                    }
            }

            CircleTool circle = CircleTool.GetCircle(new CircleParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius));
            bool flag = CircleHelper.IsPointInsideCircle(circle.CircleParam, unitPoint_0);
            LineTool line = LineTool.GetLine(new LineParameter(curveTool.CurveParam.CenterPoint, unitPoint_0));
            LineTool lineTool;
            if (flag)
            {
                double double_ = curveTool.CurveParam.Radius - line.LineParam.Length;
                double angle = line.LineParam.Angle;
                UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(angle), double_, bool_0: false);
                lineTool = LineTool.GetLine(new LineParameter(unitPoint_0, p));
            }
            else
            {
                UnitPoint p2 = HitUtil.LineEndpointFloating(curveTool.CurveParam.CenterPoint, ConversionHelper.DegressToRadians(line.LineParam.Angle), curveTool.CurveParam.Radius, bool_0: false);
                lineTool = LineTool.GetLine(new LineParameter(unitPoint_0, p2));
            }
            LineTool arrowLine = CommonDimensionHelper.GetArrowLine(lineTool.LineParam.EndPoint, lineTool.LineParam.Angle, 0.0 - CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            LineTool arrowLine2 = CommonDimensionHelper.GetArrowLine(lineTool.LineParam.EndPoint, lineTool.LineParam.Angle, CommonDimensionHelper.ArrowAngle, 0.0 - dimensionArrowLength);
            bool flag2 = ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool.LineParam.EndPoint);
            if (lineTool.LineParam.Length == 0.0)
            {
                flag2 = true;
            }
            if (!flag2)
            {
                double num = Math.Abs(curveTool.CurveParam.StartAngle - curveTool.CurveParam.EndAngle) % 360.0;
                if (num != 0.0)
                {
                    CommonEnums.eArc3PDirection direction = (curveTool.CurveParam.Direction != CommonEnums.eArc3PDirection.kCCW) ? curveTool.CurveParam.Direction : CommonEnums.eArc3PDirection.kCW;
                    CurveParameter curveParameter2 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle);
                    curveParameter2.Direction = direction;
                    CurveTool curveTool2 = CurveTool.GetCurve(curveParameter2);
                    list.Add(curveTool2);
                }
            }
            string text = string.Empty;
            if (dimensionType_0 == CommonEnums.DimensionType.Diameter)
            {
                text = $"{'Ø'} {Math.Round(curveTool.CurveParam.Radius * 2.0, 4).ToString()}";
            }
            Size textBoundingBox = CommonDimensionHelper.GetTextSize(text, dimensionTextSize);
            UnitPoint unitPoint = lineTool.LineParam.StartPoint;
            TextParameter textParameter = CommonDimensionHelper.GetTextParameter(unitPoint, text, dimensionTextSize);
            double num2 = 0.0;
            if (lineTool.LineParam.Angle != 0.0 && lineTool.LineParam.Angle != 180.0)
            {
                if ((lineTool.LineParam.Angle > 0.0 && lineTool.LineParam.Angle < 90.0) || (lineTool.LineParam.Angle > 270.0 && lineTool.LineParam.Angle < 360.0))
                {
                    num2 = 180.0;
                }
                else if (lineTool.LineParam.Angle == 90.0 || lineTool.LineParam.Angle == 270.0 || (lineTool.LineParam.Angle > 90.0 && lineTool.LineParam.Angle < 180.0) || (lineTool.LineParam.Angle > 180.0 && lineTool.LineParam.Angle < 270.0))
                {
                    num2 = 0.0;
                }
            }
            else
            {
                num2 = 90.0;
            }
            UnitPoint p3 = HitUtil.LineEndpoint(lineTool.LineParam.StartPoint, ConversionHelper.DegressToRadians(num2), dimensionTextGuideLineLength, bool_0: false);
            LineParameter lineParameter_ = new(lineTool.LineParam.StartPoint, p3);
            LineTool line2 = LineTool.GetLine(lineParameter_);
            if (num2 == 0.0)
            {
                unitPoint = new UnitPoint(line2.LineParam.EndPoint.X + textBoundingBox.Height / 2.0, line2.LineParam.EndPoint.Y + textBoundingBox.Height / 2.0);
            }
            else if (num2 == 90.0)
            {
                unitPoint = new UnitPoint(line2.LineParam.EndPoint.X - textBoundingBox.Width / 2.0, line2.LineParam.EndPoint.Y + textBoundingBox.Height + textBoundingBox.Height / 2.0);
            }
            else if (num2 == 180.0)
            {
                unitPoint = new UnitPoint(line2.LineParam.EndPoint.X - (textBoundingBox.Width + textBoundingBox.Height / 2.0), line2.LineParam.EndPoint.Y + textBoundingBox.Height / 2.0);
            }
            textParameter.FirstPoint = unitPoint;
            list.Add(lineTool);
            list.Add(line2);
            list.Add(arrowLine);
            list.Add(arrowLine2);
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter));
            return list;
        }
    }
}
