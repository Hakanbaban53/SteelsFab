using DimensionParameter = SteelsFab.CadCam.Shared.Core.DimensionParameter;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class AngularDimensionHelper
    {
        private class AngleLineInfo
        {
            public required LineTool Line { get; set; }

            public LineTool? OtherLine { get; set; }

            public bool HasOppositeLine { get; set; }
        }

        public static List<IDrawObject> GetDimensionObjects(IDrawObject? firstObject, IDrawObject? secondObject, UnitPoint MousePoint, DimensionParameter dimensionParameter)
        {
            List<IDrawObject> result = [];
            if (firstObject != null && secondObject != null)
            {
                ArgumentNullException.ThrowIfNull(dimensionParameter);
                result = CreateDimension((LineTool)firstObject, (LineTool)secondObject, MousePoint, dimensionParameter);
            }
            return result;
        }

        private static List<IDrawObject> CreateDimension(LineTool firstLine, LineTool secondLine, UnitPoint mousePoint, DimensionParameter dimensionParameter)
        {
            double num = CommonDimensionHelper.GetDimensionArrowLength();
            double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
            double connectingLineMinLength = CommonDimensionHelper.GetConnectingLineMinLength();
            double dimensionTextGuideLineLength = CommonDimensionHelper.GetDimensionTextGuideLineLength();
            List<IDrawObject> list = [];
            UnitPoint otherUnitPoint = firstLine.LineParam.StartPoint;
            UnitPoint thirdUnitPoint = firstLine.LineParam.EndPoint;
            CommonDimensionHelper.DecideLineStartPointEndPoint(ref otherUnitPoint, ref thirdUnitPoint);
            LineTool line = LineTool.GetLine(new LineParameter(otherUnitPoint, thirdUnitPoint));
            UnitPoint fourthUnitPoint = secondLine.LineParam.StartPoint;
            UnitPoint endPoint = secondLine.LineParam.EndPoint;
            CommonDimensionHelper.DecideLineStartPointEndPoint(ref fourthUnitPoint, ref endPoint);
            LineTool line2 = LineTool.GetLine(new LineParameter(fourthUnitPoint, endPoint));
            if (Convert.ToInt32(line.LineParam.Angle) % 180 == Convert.ToInt32(line2.LineParam.Angle) % 180)
            {
                return list;
            }
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
            if (unitPoint.IsEmpty)
            {
                return list;
            }
            double startDistance = PointHelper.Distance(unitPoint, line.LineParam.StartPoint);
            double endDistance = PointHelper.Distance(unitPoint, line.LineParam.EndPoint);
            if (!(startDistance < endDistance) && 0 == 0)
            {
                line.RotateShape(180.0, line.GetCenterPoint());
            }
            double secondStartDistance = PointHelper.Distance(unitPoint, line2.LineParam.StartPoint);
            double secondEndDistance = PointHelper.Distance(unitPoint, line2.LineParam.EndPoint);
            if (!(secondStartDistance < secondEndDistance) && 0 == 0)
            {
                line2.RotateShape(180.0, line2.GetCenterPoint());
            }
            LineTool? otherLine = null;
            bool flag = LineHelper.IsPointInLine(line.LineParam, unitPoint, 0.0);
            LineTool lineTool = (LineTool)line.Clone();
            lineTool.RotateShape(180.0, flag ? line.LineParam.StartPoint : unitPoint);
            if (flag)
            {
                otherLine = LineTool.GetLine(new LineParameter(unitPoint, line.LineParam.StartPoint));
            }
            LineTool? thirdLine = null;
            bool isPointInLine = LineHelper.IsPointInLine(line2.LineParam, unitPoint, 0.0);
            LineTool fourthLine = (LineTool)line2.Clone();
            fourthLine.RotateShape(180.0, isPointInLine ? line2.LineParam.StartPoint : unitPoint);
            if (isPointInLine)
            {
                thirdLine = LineTool.GetLine(new LineParameter(unitPoint, line2.LineParam.StartPoint));
            }
            List<AngleLineInfo> angleLineInfos = [];
            AngleLineInfo @class = new()
            {
                Line = line,
                HasOppositeLine = false
            };
            AngleLineInfo item = @class;
            angleLineInfos.Add(item);
            AngleLineInfo class2 = new()
            {
                Line = lineTool,
                OtherLine = otherLine,
                HasOppositeLine = true
            };
            item = class2;
            angleLineInfos.Add(item);
            AngleLineInfo class3 = new()
            {
                Line = line2,
                HasOppositeLine = false
            };
            item = class3;
            angleLineInfos.Add(item);
            AngleLineInfo class4 = new()
            {
                Line = fourthLine,
                OtherLine = thirdLine,
                HasOppositeLine = true
            };
            item = class4;
            angleLineInfos.Add(item);
            angleLineInfos = [.. angleLineInfos.OrderBy(angleLineInfo => angleLineInfo.Line.LineParam.Angle)];
            double mouseAngle = LineHelper.LineAngle(unitPoint, mousePoint);
            int firstLineIndex = -1;
            int secondLineIndex = -1;
            for (int index = 0; index < angleLineInfos.Count; index++)
            {
                int followingIndex = (index + 1) % angleLineInfos.Count;
                double angle = angleLineInfos[index].Line.LineParam.Angle;
                double angle2 = angleLineInfos[followingIndex].Line.LineParam.Angle;
                if (mouseAngle > angle && mouseAngle < angle2)
                {
                    firstLineIndex = index;
                    secondLineIndex = followingIndex;
                }
            }
            if (firstLineIndex == -1 && secondLineIndex == -1)
            {
                firstLineIndex = angleLineInfos.Count - 1;
                secondLineIndex = 0;
            }
            double radius = PointHelper.Distance(unitPoint, mousePoint);
            double angle3 = angleLineInfos[firstLineIndex].Line.LineParam.Angle;
            double angle4 = angleLineInfos[secondLineIndex].Line.LineParam.Angle;
            angle4 = (angle4 < angle3) ? (angle4 + 360.0) : angle4;
            double angleDegrees = Math.Round(Math.Abs(angle3 - angle4), 0);
            CurveParameter curveParameter = new(unitPoint, radius, angleLineInfos[firstLineIndex].Line.LineParam.Angle, angleLineInfos[secondLineIndex].Line.LineParam.Angle)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW
            };
            CurveParameter curveParameter2 = curveParameter;
            CurveTool curve = CurveTool.GetCurve(curveParameter2);
            dimensionParameter.ArcCenterPoint = curve.CurveParam.ArcCenter;
            if (!angleLineInfos[firstLineIndex].HasOppositeLine)
            {
                if (!LineHelper.IsPointInLine(angleLineInfos[firstLineIndex].Line.LineParam, curve.CurveParam.StartPoint, 0.0) && !angleLineInfos[firstLineIndex].HasOppositeLine)
                {
                    double startRadius = PointHelper.Distance(unitPoint, angleLineInfos[firstLineIndex].Line.LineParam.StartPoint);
                    double endRadius = PointHelper.Distance(unitPoint, angleLineInfos[firstLineIndex].Line.LineParam.EndPoint);
                    if (radius < startRadius)
                    {
                        LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.StartPoint));
                        list.Add(line3);
                        AddReferencedLine(dimensionParameter, line3);
                    }
                    else if (radius > endRadius)
                    {
                        LineTool line4 = LineTool.GetLine(new LineParameter(angleLineInfos[firstLineIndex].Line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                        list.Add(line4);
                        AddReferencedLine(dimensionParameter, line4);
                    }
                }
            }
            else if (angleLineInfos[firstLineIndex].OtherLine is { } startExtension)
            {
                if (radius > startExtension.LineParam.Length)
                {
                    LineTool line5 = LineTool.GetLine(new LineParameter(angleLineInfos[firstLineIndex].Line.LineParam.StartPoint, curve.CurveParam.StartPoint));
                    list.Add(line5);
                    AddReferencedLine(dimensionParameter, line5);
                }
            }
            else
            {
                LineTool line6 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.StartPoint));
                list.Add(line6);
                AddReferencedLine(dimensionParameter, line6);
            }
            if (!angleLineInfos[secondLineIndex].HasOppositeLine)
            {
                if (!LineHelper.IsPointInLine(angleLineInfos[secondLineIndex].Line.LineParam, curve.CurveParam.EndPoint, 0.0) && !angleLineInfos[secondLineIndex].HasOppositeLine)
                {
                    double secondStartRadius = PointHelper.Distance(unitPoint, angleLineInfos[secondLineIndex].Line.LineParam.StartPoint);
                    double secondEndRadius = PointHelper.Distance(unitPoint, angleLineInfos[secondLineIndex].Line.LineParam.EndPoint);
                    if (radius < secondStartRadius)
                    {
                        LineTool line7 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.EndPoint));
                        list.Add(line7);
                        AddReferencedLine(dimensionParameter, line7);
                    }
                    else if (radius > secondEndRadius)
                    {
                        LineTool line8 = LineTool.GetLine(new LineParameter(angleLineInfos[secondLineIndex].Line.LineParam.EndPoint, curve.CurveParam.EndPoint));
                        list.Add(line8);
                        AddReferencedLine(dimensionParameter, line8);
                    }
                }
            }
            else if (angleLineInfos[secondLineIndex].OtherLine is { } endExtension)
            {
                if (radius > endExtension.LineParam.Length)
                {
                    LineTool line9 = LineTool.GetLine(new LineParameter(angleLineInfos[secondLineIndex].Line.LineParam.StartPoint, curve.CurveParam.EndPoint));
                    list.Add(line9);
                    AddReferencedLine(dimensionParameter, line9);
                }
            }
            else
            {
                LineTool line10 = LineTool.GetLine(new LineParameter(unitPoint, curve.CurveParam.EndPoint));
                list.Add(line10);
                AddReferencedLine(dimensionParameter, line10);
            }
            LineTool arrowLine = CommonDimensionHelper.GetArrowLine(curve.CurveParam.StartPoint, curve.CurveParam.StartAngle + 90.0, 0.0 - CommonDimensionHelper.ArrowAngle, num);
            LineTool arrowLine2 = CommonDimensionHelper.GetArrowLine(curve.CurveParam.StartPoint, curve.CurveParam.StartAngle + 90.0, CommonDimensionHelper.ArrowAngle, num);
            LineTool arrowLine3 = CommonDimensionHelper.GetArrowLine(curve.CurveParam.EndPoint, curve.CurveParam.EndAngle - 90.0, CommonDimensionHelper.ArrowAngle, num);
            LineTool arrowLine4 = CommonDimensionHelper.GetArrowLine(curve.CurveParam.EndPoint, curve.CurveParam.EndAngle - 90.0, 0.0 - CommonDimensionHelper.ArrowAngle, num);
            string text = $"{angleDegrees} {'°'}";
            Size textBoundingBox = CommonDimensionHelper.GetTextSize(text, dimensionTextSize);
            UnitPoint firstPoint = new(curve.CurveParam.ArcCenter.X - (textBoundingBox.Width / 2.0), curve.CurveParam.ArcCenter.Y + (textBoundingBox.Height / 2.0));
            TextParameter textParameter = CommonDimensionHelper.GetTextParameter(firstPoint, text, dimensionTextSize);
            double arcSweepAngle = ArcHelper.GetArcSweepAngle(radius, textBoundingBox.Width + (4.0 * CommonConstants.MMScan));
            double centerAngle = LineHelper.LineAngle(unitPoint, curve.CurveParam.ArcCenter);
            double endAngle = centerAngle - (arcSweepAngle / 2.0);
            CurveParameter otherCurveParameter = new(unitPoint, radius, curve.CurveParam.StartAngle, endAngle)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW
            };
            CurveTool curve2 = CurveTool.GetCurve(otherCurveParameter);
            double endAngle2 = centerAngle + (arcSweepAngle / 2.0);
            CurveParameter thirdCurveParameter = new(unitPoint, radius, curve.CurveParam.EndAngle, endAngle2)
            {
                Direction = CommonEnums.EArc3PDirection.kCW
            };
            CurveTool curve3 = CurveTool.GetCurve(thirdCurveParameter);
            double curveLenght = ArcHelper.GetCurveLenght(curve.CurveParam);
            if (curveLenght < textBoundingBox.Width + (2.0 * connectingLineMinLength))
            {
                double remainingLength = ArcHelper.GetCurveLenght(curve.CurveParam.Radius, 360.0) - curveLenght;
                double halfRemaining = (remainingLength / 2.0) - (2.0 * CommonConstants.MMScan);
                if (halfRemaining < connectingLineMinLength)
                {
                    connectingLineMinLength = halfRemaining;
                    num = halfRemaining / 4.0;
                    dimensionTextGuideLineLength = halfRemaining / 2.0;
                }
                double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(radius, connectingLineMinLength);
                double startAngle = curve2.CurveParam.StartAngle - arcSweepAngle2;
                CurveParameter fourthCurveParameter = new(unitPoint, radius, startAngle, curve2.CurveParam.StartAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW
                };
                curve2 = CurveTool.GetCurve(fourthCurveParameter);
                arrowLine.RotateShape(180.0, curve.CurveParam.StartPoint);
                arrowLine.LineParam.Length = num;
                arrowLine2.RotateShape(180.0, curve.CurveParam.StartPoint);
                arrowLine2.LineParam.Length = num;
                double startAngle2 = curve3.CurveParam.StartAngle + arcSweepAngle2;
                CurveParameter curveParameter5 = new(unitPoint, radius, startAngle2, curve3.CurveParam.StartAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW
                };
                curve3 = CurveTool.GetCurve(curveParameter5);
                arrowLine3.RotateShape(180.0, curve.CurveParam.EndPoint);
                arrowLine3.LineParam.Length = num;
                arrowLine4.RotateShape(180.0, curve.CurveParam.EndPoint);
                arrowLine4.LineParam.Length = num;
                double textRotation = 0.0;
                if (curve2.CurveParam.StartAngle is not 0.0 and not 180.0)
                {
                    if (curve2.CurveParam.StartAngle is not 90.0 and not 270.0 and (<= 0.0 or >= 90.0) and (<= 270.0 or >= 360.0))
                    {
                        if (curve2.CurveParam.StartAngle is (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                        {
                            textRotation = 180.0;
                        }
                    }
                    else
                    {
                        textRotation = 0.0;
                    }
                }
                else
                {
                    textRotation = 90.0;
                }
                UnitPoint p = HitUtil.LineEndpoint(curve2.CurveParam.StartPoint, ConversionHelper.DegressToRadians(textRotation), dimensionTextGuideLineLength, isRounded: false);
                LineParameter lineParameter = new(curve2.CurveParam.StartPoint, p);
                LineTool line11 = LineTool.GetLine(lineParameter);
                if (textRotation == 0.0)
                {
                    firstPoint = new UnitPoint(line11.LineParam.EndPoint.X + (textBoundingBox.Height / 2.0), line11.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (textRotation == 180.0)
                {
                    firstPoint = new UnitPoint(line11.LineParam.EndPoint.X - (textBoundingBox.Width + (textBoundingBox.Height / 2.0)), line11.LineParam.EndPoint.Y + (textBoundingBox.Height / 2.0));
                }
                else if (textRotation == 90.0)
                {
                    firstPoint = new UnitPoint(line11.LineParam.EndPoint.X - (textBoundingBox.Width / 2.0), line11.LineParam.EndPoint.Y + textBoundingBox.Height + (textBoundingBox.Height / 2.0));
                }
                textParameter.FirstPoint = firstPoint;
                list.Add(line11);
            }
            list.Add(curve2);
            list.Add(curve3);
            list.Add(arrowLine);
            list.Add(arrowLine2);
            list.Add(arrowLine3);
            list.Add(arrowLine4);
            list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Text, textParameter));
            return list;
        }

        private static void AddReferencedLine(DimensionParameter dimensionParameter, LineTool line)
        {
            if (dimensionParameter.ReferencedLine1 == null)
            {
                dimensionParameter.ReferencedLine1 = line;
            }
            else
            {
                dimensionParameter.ReferencedLine2 = line;
            }
        }

        public static LineTool? GetLineObjectFromIdrawObject(IDrawObject drawObject, UnitPoint unitPoint, double hitWidth)
        {
            LineTool? result = null;
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                result = drawObject as LineTool;
            }
            else
            {
                List<IDrawObject> list = [drawObject];
                List<IDrawObject> drawObjects = ExplodeHelper.ExplodeObjects(list);
                if (drawObjects != null && drawObjects.Count > 0)
                {
                    result = FindLineAt(drawObjects, unitPoint, hitWidth);
                }
            }
            return result;
        }

        private static LineTool? FindLineAt(List<IDrawObject> drawObjects, UnitPoint unitPoint, double halfLineWidth)
        {
            LineTool? result = null;
            List<IDrawObject> list = [.. drawObjects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Line)];
            if (list != null && list.Count > 0)
            {
                foreach (IDrawObject item in list)
                {
                    LineTool lineTool = (LineTool)item;
                    if (LineHelper.IsPointInLine(lineTool.LineParam, unitPoint, halfLineWidth))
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
