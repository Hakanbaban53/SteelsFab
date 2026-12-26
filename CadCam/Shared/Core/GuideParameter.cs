using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class GuideParameter : IShapeParameter
    {
        [ProtoMember(1)]
        private double GuideArrowHeadWidth = 20.0 * CommonConstants.MMScan;

        [ProtoMember(2)]
        private double GuideArrowTailWidth = 20.0 * CommonConstants.MMScan;

        [ProtoMember(3)]
        private double GuideArrowTailLength = 40.0 * CommonConstants.MMScan;

        [ProtoMember(4)]
        public UnitPoint ArrowReferencePoint { get; set; }

        [ProtoMember(5)]
        public double ArrowAngle { get; set; }

        [ProtoMember(6, AsReference = true)]
        public LineTool? SelectedLine { get; set; }

        [ProtoMember(7, AsReference = true)]
        public IDrawObject? SelectedObject { get; set; }

        [ProtoMember(8, AsReference = true)]
        public CloseShapeTool? SelectedCloseShape { get; set; }

        [ProtoMember(9, AsReference = true)]
        public List<IDrawObject>? GuideObjects { get; private set; }

        [ProtoMember(10)]
        public CommonEnums.GuideType GuideType { get; set; }

        [ProtoMember(11)]
        public CommonCutLeadGuideArrowDirections ArrowDirection { get; set; }

        public override UnitPoint[] Points
        {
            get => GuideObjects.IsNullOrEmpty()
                    ? []
                    : [.. GuideObjects
                    .Where(guideObject => guideObject != null)
                    .SelectMany(guideObject => guideObject.ShapeParam?.Points ?? [])];
            set
            {
            }
        }

        public override bool HasEmptyPoint => false;

        public GuideParameter(LineTool lineTool0, CloseShapeTool closeShapeTool0, CommonEnums.GuideType guideType0)
        {
            GuideType = guideType0;
            SelectedLine = lineTool0;
            SelectedCloseShape = closeShapeTool0;
        }

        public GuideParameter(IDrawObject selectedObject, CommonEnums.GuideType guideType, CommonCutLeadGuideArrowDirections arrowDirection)
        {
            GuideType = guideType;
            SelectedObject = selectedObject;
            ArrowDirection = arrowDirection;
        }

        public GuideParameter()
        {
        }

        public GuideParameter(GuideParameter guideParameter)
        {
            ArgumentNullException.ThrowIfNull(guideParameter);
            GuideType = guideParameter.GuideType;
            SelectedLine = guideParameter.SelectedLine;
            SelectedObject = guideParameter.SelectedObject;
            SelectedCloseShape = guideParameter.SelectedCloseShape;
            ArrowDirection = guideParameter.ArrowDirection;
            GuideObjects = GuideType switch
            {
                CommonEnums.GuideType.CommonCutGuide when SelectedCloseShape is { } contour && SelectedLine is { } line
                    => CreateCommonCutGuide(contour, line),
                CommonEnums.GuideType.CommonCutLeadGuide => CreateLeadGuide(SelectedObject, directionMarker: false),
                CommonEnums.GuideType.CommonCutLeadDirectionGuide => CreateLeadGuide(SelectedObject, directionMarker: true),
                _ => []
            };
        }

        public override void ChangeParameterOrder()
        {
            if (GuideObjects.IsNullOrEmpty())
            {
                return;
            }

            foreach (IDrawObject guideObject in GuideObjects)
            {
                guideObject?.ShapeParam?.ChangeParameterOrder();
            }
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            if (offset.IsEmpty || GuideObjects.IsNullOrEmpty())
            {
                return;
            }

            ArrowReferencePoint += offset;
            foreach (IDrawObject guideObject in GuideObjects)
            {
                guideObject?.ShapeParam?.AddOffset(offset);
            }

            SetDirty(isDirty: true);
        }

        public override IShapeParameter CloneParameter()
        {
            GuideParameter clone = new()
            {
                GuideArrowHeadWidth = GuideArrowHeadWidth,
                GuideArrowTailWidth = GuideArrowTailWidth,
                GuideArrowTailLength = GuideArrowTailLength,
                ArrowReferencePoint = ArrowReferencePoint,
                ArrowAngle = ArrowAngle,
                GuideType = GuideType,
                ArrowDirection = ArrowDirection,
                SelectedLine = SelectedLine?.Clone() as LineTool,
                SelectedObject = SelectedObject?.Clone(),
                SelectedCloseShape = SelectedCloseShape?.Clone() as CloseShapeTool,
                GuideObjects = GuideObjects?.Where(guideObject => guideObject != null).Select(guideObject => guideObject.Clone()).ToList()
            };
            CloneExtraPropertiesTo(clone);
            return clone;
        }

        private List<IDrawObject>? CreateCommonCutGuide(CloseShapeTool closeShape, LineTool lineTool)
        {
            List<IDrawObject> list = [];
            double angle = lineTool.LineParam.Angle;
            UnitPoint start3 = ArrowReferencePoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            UnitPoint start = HitUtil.LineEndpointFloating(start3, ConversionHelper.DegressToRadians(angle), GuideArrowTailWidth / 2.0, roundToWhole: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(angle + 90.0), GuideArrowTailLength / 2.0, roundToWhole: false);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(angle - 90.0), GuideArrowTailLength / 2.0, roundToWhole: false);
            if (!closeShape.IsPointInside(unitPoint))
            {
                (unitPoint, otherUnitPoint) = (otherUnitPoint, unitPoint);
            }
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, otherUnitPoint));
            UnitPoint otherStart = HitUtil.LineEndpointFloating(start3, ConversionHelper.DegressToRadians(angle + 180.0), GuideArrowTailWidth / 2.0, roundToWhole: false);
            UnitPoint startPoint = HitUtil.LineEndpointFloating(otherStart, ConversionHelper.DegressToRadians(angle + 90.0), GuideArrowTailLength / 2.0, roundToWhole: false);
            UnitPoint endPoint = HitUtil.LineEndpointFloating(otherStart, ConversionHelper.DegressToRadians(angle - 90.0), GuideArrowTailLength / 2.0, roundToWhole: false);
            if (!closeShape.IsPointInside(startPoint))
            {
                (startPoint, endPoint) = (endPoint, startPoint);
            }
            LineTool line2 = LineTool.GetLine(new LineParameter(startPoint, endPoint));
            if (!line.LineParam.Angle.EqualsInPrecision4(line2.LineParam.Angle))
            {
                (startPoint, endPoint) = (endPoint, startPoint);
                line2.LineParam.StartPoint = startPoint;
                line2.LineParam.EndPoint = endPoint;
            }
            LineTool line3 = LineTool.GetLine(new LineParameter(line.LineParam.StartPoint, line2.LineParam.StartPoint));
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(line3.LineParam.StartPoint, line3.LineParam.EndPoint);
            _ = LineHelper.LineAngle(otherUnitPoint, unitPoint);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(otherUnitPoint, ConversionHelper.DegressToRadians(angle), GuideArrowHeadWidth / 2.0, roundToWhole: false);
            LineTool line4 = LineTool.GetLine(new LineParameter(otherUnitPoint, thirdUnitPoint));
            _ = LineHelper.LineAngle(endPoint, startPoint);
            UnitPoint fourthUnitPoint = HitUtil.LineEndpointFloating(endPoint, ConversionHelper.DegressToRadians(angle + 180.0), GuideArrowHeadWidth / 2.0, roundToWhole: false);
            LineTool line5 = LineTool.GetLine(new LineParameter(endPoint, fourthUnitPoint));
            UnitPoint centerPoint = LineHelper.LineMidpoint(line.LineParam.EndPoint, line2.LineParam.EndPoint);
            double radius = (line3.LineParam.Length / 2.0) + line4.LineParam.Length;
            CurveTool curve = CurveTool.GetCurve(new CurveParameter(centerPoint, radius, line4.LineParam.EndPoint, line5.LineParam.EndPoint, CommonEnums.EArc3PDirection.kCW));
            CurveTool curve2 = CurveTool.GetCurve(new CurveParameter(centerPoint, radius, line4.LineParam.EndPoint, line5.LineParam.EndPoint, CommonEnums.EArc3PDirection.kCCW));
            UnitPoint p = (PointHelper.Distance(firstUnitPoint, curve.CurveParam.ArcCenter) > PointHelper.Distance(firstUnitPoint, curve2.CurveParam.ArcCenter)) ? curve.CurveParam.ArcCenter : curve2.CurveParam.ArcCenter;
            LineTool line6 = LineTool.GetLine(new LineParameter(thirdUnitPoint, p));
            LineTool line7 = LineTool.GetLine(new LineParameter(fourthUnitPoint, p));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            list.Add(line5);
            list.Add(line4);
            list.Add(line7);
            list.Add(line6);
            ArrowAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            return CreateFilledGuideShape(list) is { } guide ? [guide] : null;
        }

        private List<IDrawObject>? CreateLeadGuide(IDrawObject? selectedObject, bool directionMarker)
        {
            CAMShapeTool? guide = selectedObject switch
            {
                LineTool { ObjectType: CommonEnums.EShape.Line } line
                    => directionMarker ? CreateLineDirectionMarker(line) : CreateLineArrow(line),
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve
                    => CreateArcLeadGuide(ArcHelper.ConvertCurveToArc((CurveTool)curve.Clone()), directionMarker),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => CreateArcLeadGuide(arc, directionMarker),
                _ => null
            };
            return guide != null ? [guide] : null;
        }

        private CAMShapeTool? CreateArcLeadGuide(ArcTool arc, bool directionMarker)
        {
            return directionMarker ? CreateArcDirectionMarker(arc) : CreateArcArrow(arc);
        }

        private CAMShapeTool? CreateLineArrow(LineTool line)
        {
            int num = 1;
            int num2 = 80;
            int num3 = 20;
            double num4 = 2.0 * CommonConstants.MMScan;
            double num5 = 10.0 * CommonConstants.MMScan;
            double num6 = (line.LineParam.Length / 2.0 < 10.0 * CommonConstants.MMScan) ? (num * (line.LineParam.Length / 2.0) / 100.0) : num4;
            num6 = (num6 > num4) ? num4 : num6;
            double num7 = (line.LineParam.Length / 2.0) - num6;
            double firstLength = num2 * num7 / 100.0;
            double num9 = num3 * firstLength / 100.0;
            num9 = (num9 > num5) ? num5 : num9;
            double secondLength = num6;
            UnitPoint firstUnitPoint = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint midPoint = GetMidPoint(line);
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                    firstUnitPoint = midPoint;
                    unitPoint = line.LineParam.StartPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                    firstUnitPoint = midPoint;
                    unitPoint = line.LineParam.EndPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                    firstUnitPoint = line.LineParam.StartPoint;
                    unitPoint = midPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    firstUnitPoint = line.LineParam.EndPoint;
                    unitPoint = midPoint;
                    break;
                default:
                    break;
            }
            return CreateLineGuide(firstLength, num9, firstUnitPoint, unitPoint, secondLength);
        }

        private CAMShapeTool? CreateArcArrow(ArcTool arc)
        {
            int num = 1;
            int num2 = 80;
            int num3 = 5;
            double num4 = 2.0 * CommonConstants.MMScan;
            double arcLenght = ArcHelper.GetArcLenght(arc.ArcParam);
            double num5 = (arcLenght / 2.0 < 10.0 * CommonConstants.MMScan) ? (num * (arcLenght / 2.0) / 100.0) : num4;
            num5 = (num5 > num4) ? num4 : num5;
            double num6 = (arcLenght / 2.0) - num5;
            double value6 = num2 * num6 / 100.0;
            double value7 = num3 * num6 / 100.0;
            double value8 = num5;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint midPoint = GetMidPoint(arc);
            CurveTool? curveTool = null;
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                    unitPoint = arc.ArcParam.StartPoint;
                    curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, midPoint, arc.ArcParam.StartPoint, CommonEnums.EArc3PDirection.kCW));
                    break;
                case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                    unitPoint = arc.ArcParam.EndPoint;
                    curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, midPoint, arc.ArcParam.EndPoint, CommonEnums.EArc3PDirection.kCCW));
                    break;
                case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                    unitPoint = midPoint;
                    curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, arc.ArcParam.StartPoint, midPoint, CommonEnums.EArc3PDirection.kCCW));
                    break;
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    unitPoint = midPoint;
                    curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, arc.ArcParam.EndPoint, midPoint, CommonEnums.EArc3PDirection.kCW));
                    break;
                default:
                    break;
            }
            return curveTool == null ? null : CreateArcGuide(curveTool, value6, value7, unitPoint, value8);
        }

        private CAMShapeTool? CreateLineDirectionMarker(LineTool line)
        {
            double num = 10.0 * CommonConstants.MMScan;
            double num2 = 10.0 * CommonConstants.MMScan;
            int num3 = 5;
            int num4 = 5;
            double num5 = (line.LineParam.Length < num) ? (num3 * line.LineParam.Length / 100.0) : num;
            num5 = (num5 > num) ? num : num5;
            double num6 = (line.LineParam.Length < num2) ? (num4 * line.LineParam.Length / 100.0) : num2;
            num6 = (num6 > num) ? num : num6;
            UnitPoint midPoint = GetMidPoint(line);
            UnitPoint start = midPoint;
            UnitPoint unitPoint = UnitPoint.Empty;
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                    unitPoint = line.LineParam.EndPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    unitPoint = line.LineParam.StartPoint;
                    break;
                default:
                    break;
            }
            return CreateTwoLineGuide(num5, num6, start, unitPoint);
        }

        private CAMShapeTool? CreateArcDirectionMarker(ArcTool arc)
        {
            double num = 10.0 * CommonConstants.MMScan;
            double num2 = 10.0 * CommonConstants.MMScan;
            int num3 = 5;
            int num4 = 5;
            double arcLenght = ArcHelper.GetArcLenght(arc.ArcParam);
            double num5 = (arcLenght < num) ? (num3 * arcLenght / 100.0) : num;
            num5 = (num5 > num) ? num : num5;
            double num6 = (arcLenght < num2) ? (num4 * arcLenght / 100.0) : num2;
            num6 = (num6 > num) ? num : num6;
            UnitPoint midPoint2 = GetMidPoint(arc);
            CurveTool? curveTool = null;
            double angle = 0.0;
            double num8 = 0.0;
            double num9;
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                    {
                        curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, midPoint2, arc.ArcParam.StartPoint, CommonEnums.EArc3PDirection.kCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        num8 = (curveTool.CurveParam.StartAngle - arcSweepAngle + 360.0) % 360.0;
                        angle = (curveTool.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, num8, 0.0))
                        {
                            num9 = num8;
                            angle = num9;
                            num8 = (curveTool.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                            if (!ArcHelper.IsAngleOnCurve(curveTool, num8, 0.0))
                            {
                                return null;
                            }
                        }
                        break;
                    }
                case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                    {
                        curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, midPoint2, arc.ArcParam.EndPoint, CommonEnums.EArc3PDirection.kCCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        num8 = (curveTool.CurveParam.StartAngle - arcSweepAngle + 360.0) % 360.0;
                        angle = (curveTool.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, num8, 0.0))
                        {
                            num9 = num8;
                            angle = num9;
                            num8 = (curveTool.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                            if (!ArcHelper.IsAngleOnCurve(curveTool, num8, 0.0))
                            {
                                return null;
                            }
                        }
                        break;
                    }
                case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                    {
                        curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, arc.ArcParam.StartPoint, midPoint2, CommonEnums.EArc3PDirection.kCCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        angle = (curveTool.CurveParam.EndAngle - arcSweepAngle + 360.0) % 360.0;
                        num8 = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, angle, 0.0))
                        {
                            num9 = angle;
                            num8 = num9;
                            angle = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                            if (!ArcHelper.IsAngleOnCurve(curveTool, angle, 0.0))
                            {
                                return null;
                            }
                        }
                        break;
                    }
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    {
                        curveTool = CurveTool.GetCurve(new CurveParameter(arc.ArcParam.CenterPoint, arc.ArcParam.Radius, arc.ArcParam.EndPoint, midPoint2, CommonEnums.EArc3PDirection.kCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        angle = (curveTool.CurveParam.EndAngle - arcSweepAngle + 360.0) % 360.0;
                        num8 = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, angle, 0.0))
                        {
                            num9 = angle;
                            num8 = num9;
                            angle = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                            if (!ArcHelper.IsAngleOnCurve(curveTool, angle, 0.0))
                            {
                                return null;
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
            if (curveTool == null)
            {
                return null;
            }

            UnitPoint unitPoint = CircleHelper.PointOnCircleAtAngle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, angle);
            if (unitPoint == UnitPoint.Empty)
            {
                return null;
            }

            UnitPoint empty = CircleHelper.PointOnCircleAtAngle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num8);
            return empty == UnitPoint.Empty ? null : CreateCircleGuide(num6, unitPoint, empty, arc.ArcParam.CenterPoint);
        }

        private static UnitPoint GetMidPoint(IDrawObject selectedObject)
        {
            return selectedObject switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => curve.CurveParam.ArcCenter,
                LineTool { ObjectType: CommonEnums.EShape.Line } line => LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => arc.ArcParam.ArcCenter,
                _ => UnitPoint.Empty
            };
        }

        private static CAMShapeTool? CreateFilledGuideShape(List<IDrawObject> outline)
        {
            CAMShapeTool? guide = CAMShapeTool.CreateCAMShape(outline);
            if (guide != null)
            {
                guide.DrawingFillColor = "Black";
            }
            return guide;
        }

        private CAMShapeTool? CreateLineGuide(double firstLength, double value6, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double secondLength)
        {
            List<IDrawObject> list = [];
            double num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
            UnitPoint start = HitUtil.LineEndpointFloating(firstUnitPoint, ConversionHelper.DegressToRadians(num), secondLength, roundToWhole: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(num + 90.0), value6 / 2.0, roundToWhole: false);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(num - 90.0), value6 / 2.0, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, otherUnitPoint));
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num), firstLength, roundToWhole: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint, thirdUnitPoint));
            UnitPoint fourthUnitPoint = HitUtil.LineEndpointFloating(otherUnitPoint, ConversionHelper.DegressToRadians(num), firstLength, roundToWhole: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(otherUnitPoint, fourthUnitPoint));
            UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(thirdUnitPoint, ConversionHelper.DegressToRadians(num + 90.0), value6 / 2.0, roundToWhole: false);
            LineTool line4 = LineTool.GetLine(new LineParameter(thirdUnitPoint, unitPoint5));
            UnitPoint unitPoint6 = HitUtil.LineEndpointFloating(fourthUnitPoint, ConversionHelper.DegressToRadians(num - 90.0), value6 / 2.0, roundToWhole: false);
            LineTool line5 = LineTool.GetLine(new LineParameter(fourthUnitPoint, unitPoint6));
            LineTool line6 = LineTool.GetLine(new LineParameter(unitPoint5, secondUnitPoint));
            LineTool line7 = LineTool.GetLine(new LineParameter(unitPoint6, secondUnitPoint));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            list.Add(line4);
            list.Add(line5);
            list.Add(line6);
            list.Add(line7);
            ArrowAngle = LineHelper.LineAngle(line2.LineParam.StartPoint, line2.LineParam.EndPoint);
            return CreateFilledGuideShape(list);
        }

        private CAMShapeTool? CreateArcGuide(CurveTool curveTool, double value6, double value7, UnitPoint point4, double value8)
        {
            List<IDrawObject> list = [];
            double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, value8);
            double num = (curveTool.CurveParam.StartAngle - arcSweepAngle + 360.0) % 360.0;
            if (!ArcHelper.IsAngleOnCurve(curveTool, num, 0.0))
            {
                num = (curveTool.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                if (!ArcHelper.IsAngleOnCurve(curveTool, num, 0.0))
                {
                    return null;
                }
            }
            UnitPoint start = CircleHelper.PointOnCircleAtAngle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num);
            double num2 = LineHelper.LineAngle(start, curveTool.CurveParam.CenterPoint);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(num2), value7 / 2.0, roundToWhole: false);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(num2 + 180.0), value7 / 2.0, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, otherUnitPoint));
            arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius - (value7 / 2.0), value6);
            double angle = (num - arcSweepAngle + 360.0) % 360.0;
            if (!ArcHelper.IsAngleOnCurve(curveTool, angle, 0.0))
            {
                angle = (num + arcSweepAngle + 360.0) % 360.0;
                if (!ArcHelper.IsAngleOnCurve(curveTool, angle, 0.0))
                {
                    return null;
                }
            }
            UnitPoint thirdUnitPoint = CircleHelper.PointOnCircleAtAngle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius - (value7 / 2.0), angle);
            CurveTool curve = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius - (value7 / 2.0), unitPoint, thirdUnitPoint, curveTool.CurveParam.Direction));
            UnitPoint fourthUnitPoint = CircleHelper.PointOnCircleAtAngle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius + (value7 / 2.0), angle);
            CurveTool curve2 = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius + (value7 / 2.0), otherUnitPoint, fourthUnitPoint, curveTool.CurveParam.Direction));
            double num4 = LineHelper.LineAngle(thirdUnitPoint, curveTool.CurveParam.CenterPoint);
            UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(thirdUnitPoint, ConversionHelper.DegressToRadians(num4), value7 / 2.0, roundToWhole: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(thirdUnitPoint, unitPoint5));
            UnitPoint unitPoint6 = HitUtil.LineEndpointFloating(fourthUnitPoint, ConversionHelper.DegressToRadians(num4 + 180.0), value7 / 2.0, roundToWhole: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(fourthUnitPoint, unitPoint6));
            LineTool line4 = LineTool.GetLine(new LineParameter(unitPoint5, point4));
            LineTool line5 = LineTool.GetLine(new LineParameter(unitPoint6, point4));
            list.Add(line);
            list.Add(curve);
            list.Add(curve2);
            list.Add(line2);
            list.Add(line3);
            list.Add(line4);
            list.Add(line5);
            ArrowAngle = 0.0;
            return CreateFilledGuideShape(list);
        }

        private CAMShapeTool? CreateTwoLineGuide(double value6, double value7, UnitPoint start, UnitPoint secondUnitPoint)
        {
            List<IDrawObject> list = [];
            double num = LineHelper.LineAngle(start, secondUnitPoint);
            UnitPoint otherStart = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(num + 180.0), value6 / 2.0, roundToWhole: false);
            UnitPoint p = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(num), value6 / 2.0, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(otherStart, ConversionHelper.DegressToRadians(num + 90.0), value7 / 2.0, roundToWhole: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(otherStart, ConversionHelper.DegressToRadians(num - 90.0), value7 / 2.0, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(p2, unitPoint));
            LineTool line2 = LineTool.GetLine(new LineParameter(p2, p));
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, p));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            ArrowAngle = num;
            return CreateFilledGuideShape(list);
        }

        private CAMShapeTool? CreateCircleGuide(double value6, UnitPoint firstUnitPoint, UnitPoint empty, UnitPoint centerPoint)
        {
            List<IDrawObject> list = [];
            double num = LineHelper.LineAngle(firstUnitPoint, centerPoint);
            UnitPoint p = HitUtil.LineEndpointFloating(firstUnitPoint, ConversionHelper.DegressToRadians(num), value6 / 2.0, roundToWhole: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(firstUnitPoint, ConversionHelper.DegressToRadians(num + 180.0), value6 / 2.0, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, unitPoint));
            LineTool line2 = LineTool.GetLine(new LineParameter(p, empty));
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, empty));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            ArrowAngle = 0.0;
            return CreateFilledGuideShape(list);
        }
    }
}
