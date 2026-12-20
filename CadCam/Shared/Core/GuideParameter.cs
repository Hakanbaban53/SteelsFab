using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class GuideParameter : IShapeParameter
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
        public LineTool SelectedLine { get; set; }

        [ProtoMember(7, AsReference = true)]
        public IDrawObject SelectedObject { get; set; }

        [ProtoMember(8, AsReference = true)]
        public CloseShapeTool SelectedCloseShape { get; set; }

        [ProtoMember(9, AsReference = true)]
        public List<IDrawObject> GuideObjects { get; set; }

        [ProtoMember(10)]
        public CommonEnums.GuideType GuideType { get; set; }

        [ProtoMember(11)]
        public CommonCutLeadGuideArrowDirections ArrowDirection { get; set; }

        public override UnitPoint[] Points
        {
            get
            {
                if (GuideObjects.IsNullOrEmpty())
                {
                    return [];
                }

                return GuideObjects
                    .Where(guideObject => guideObject != null)
                    .SelectMany(guideObject => guideObject.ShapeParam?.Points ?? [])
                    .ToArray();
            }
            set
            {
            }
        }

        public override bool HasEmptyPoint => false;

        public GuideParameter(LineTool lineTool_0, CloseShapeTool closeShapeTool_0, CommonEnums.GuideType guideType_0)
        {
            GuideType = guideType_0;
            SelectedLine = lineTool_0;
            SelectedCloseShape = closeShapeTool_0;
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
            GuideType = guideParameter.GuideType;
            SelectedLine = guideParameter.SelectedLine;
            SelectedObject = guideParameter.SelectedObject;
            SelectedCloseShape = guideParameter.SelectedCloseShape;
            ArrowDirection = guideParameter.ArrowDirection;
            GuideObjects = new List<IDrawObject>();
            switch (guideParameter.GuideType)
            {
                case CommonEnums.GuideType.CommonCutGuide:
                    GuideObjects = method_0(guideParameter.SelectedCloseShape, guideParameter.SelectedLine);
                    break;
                case CommonEnums.GuideType.CommonCutLeadGuide:
                    GuideObjects = GetCommonCutLeadGuide(guideParameter.SelectedObject);
                    break;
                case CommonEnums.GuideType.CommonCutLeadDirectionGuide:
                    GuideObjects = GetCommonCutLeadDirectionGuide(guideParameter.SelectedObject);
                    break;
            }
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
                GuideObjects = GuideObjects?.ConvertAll(guideObject => guideObject.Clone())
            };
            CloneExtraPropertiesTo(clone);
            return clone;
        }

        private List<IDrawObject> method_0(CloseShapeTool closeShapeTool_0, LineTool lineTool_0)
        {
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            double angle = lineTool_0.LineParam.Angle;
            UnitPoint unitPoint_ = ArrowReferencePoint = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(angle), GuideArrowTailWidth / 2.0, bool_0: false);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(angle + 90.0), GuideArrowTailLength / 2.0, bool_0: false);
            UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(angle - 90.0), GuideArrowTailLength / 2.0, bool_0: false);
            if (!closeShapeTool_0.IsPointInside(unitPoint2))
            {
                UnitPoint unitPoint4 = unitPoint3;
                unitPoint3 = unitPoint2;
                unitPoint2 = unitPoint4;
            }
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint2, unitPoint3));
            UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(angle + 180.0), GuideArrowTailWidth / 2.0, bool_0: false);
            UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(unitPoint_3, ConversionHelper.DegressToRadians(angle + 90.0), GuideArrowTailLength / 2.0, bool_0: false);
            UnitPoint unitPoint6 = HitUtil.LineEndpointFloating(unitPoint_3, ConversionHelper.DegressToRadians(angle - 90.0), GuideArrowTailLength / 2.0, bool_0: false);
            if (!closeShapeTool_0.IsPointInside(unitPoint5))
            {
                UnitPoint unitPoint7 = unitPoint6;
                unitPoint6 = unitPoint5;
                unitPoint5 = unitPoint7;
            }
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint5, unitPoint6));
            if (!line.LineParam.Angle.EqualsInPrecision4(line2.LineParam.Angle))
            {
                UnitPoint unitPoint8 = unitPoint6;
                unitPoint6 = unitPoint5;
                unitPoint5 = unitPoint8;
                line2.LineParam.StartPoint = unitPoint5;
                line2.LineParam.EndPoint = unitPoint6;
            }
            LineTool line3 = LineTool.GetLine(new LineParameter(line.LineParam.StartPoint, line2.LineParam.StartPoint));
            UnitPoint unitPoint_4 = LineHelper.LineMidpoint(line3.LineParam.StartPoint, line3.LineParam.EndPoint);
            LineHelper.LineAngle(unitPoint3, unitPoint2);
            UnitPoint unitPoint9 = HitUtil.LineEndpointFloating(unitPoint3, ConversionHelper.DegressToRadians(angle), GuideArrowHeadWidth / 2.0, bool_0: false);
            LineTool line4 = LineTool.GetLine(new LineParameter(unitPoint3, unitPoint9));
            LineHelper.LineAngle(unitPoint6, unitPoint5);
            UnitPoint unitPoint10 = HitUtil.LineEndpointFloating(unitPoint6, ConversionHelper.DegressToRadians(angle + 180.0), GuideArrowHeadWidth / 2.0, bool_0: false);
            LineTool line5 = LineTool.GetLine(new LineParameter(unitPoint6, unitPoint10));
            UnitPoint centerPoint = LineHelper.LineMidpoint(line.LineParam.EndPoint, line2.LineParam.EndPoint);
            double radius = line3.LineParam.Length / 2.0 + line4.LineParam.Length;
            CurveTool curve = CurveTool.GetCurve(new CurveParameter(centerPoint, radius, line4.LineParam.EndPoint, line5.LineParam.EndPoint, CommonEnums.eArc3PDirection.kCW));
            CurveTool curve2 = CurveTool.GetCurve(new CurveParameter(centerPoint, radius, line4.LineParam.EndPoint, line5.LineParam.EndPoint, CommonEnums.eArc3PDirection.kCCW));
            UnitPoint p = (PointHelper.Distance(unitPoint_4, curve.CurveParam.ArcCenter) > PointHelper.Distance(unitPoint_4, curve2.CurveParam.ArcCenter)) ? curve.CurveParam.ArcCenter : curve2.CurveParam.ArcCenter;
            LineTool line6 = LineTool.GetLine(new LineParameter(unitPoint9, p));
            LineTool line7 = LineTool.GetLine(new LineParameter(unitPoint10, p));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            list.Add(line5);
            list.Add(line4);
            list.Add(line7);
            list.Add(line6);
            CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
            if (cAMShapeTool != null)
            {
                cAMShapeTool.DrawingFillColor = "Black";
            }
            ArrowAngle = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
            list2.Add(cAMShapeTool);
            return list2;
        }

        private List<IDrawObject> GetCommonCutLeadGuide(IDrawObject selectedObject)
        {
            List<IDrawObject> result = null;
            switch (selectedObject.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        ArcTool arcTool_ = ArcHelper.ConvertCurveToArc(selectedObject.Clone() as CurveTool);
                        result = method_2(arcTool_);
                        break;
                    }
                case CommonEnums.eShape.Line:
                    result = method_1(selectedObject as LineTool);
                    break;
                case CommonEnums.eShape.Arc:
                    result = method_2(selectedObject as ArcTool);
                    break;
            }
            return result;
        }

        private List<IDrawObject> method_1(LineTool lineTool_0)
        {
            List<IDrawObject> list = new();
            int num = 1;
            int num2 = 80;
            int num3 = 20;
            double num4 = 2.0 * CommonConstants.MMScan;
            double num5 = 10.0 * CommonConstants.MMScan;
            double num6 = (lineTool_0.LineParam.Length / 2.0 < 10.0 * CommonConstants.MMScan) ? (num * (lineTool_0.LineParam.Length / 2.0) / 100.0) : num4;
            num6 = (num6 > num4) ? num4 : num6;
            double num7 = lineTool_0.LineParam.Length / 2.0 - num6;
            double num8 = num2 * num7 / 100.0;
            double num9 = num3 * num8 / 100.0;
            num9 = (num9 > num5) ? num5 : num9;
            double double_ = num6;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            UnitPoint midPoint = GetMidPoint(lineTool_0);
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                    unitPoint_ = midPoint;
                    unitPoint_2 = lineTool_0.LineParam.StartPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                    unitPoint_ = midPoint;
                    unitPoint_2 = lineTool_0.LineParam.EndPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                    unitPoint_ = lineTool_0.LineParam.StartPoint;
                    unitPoint_2 = midPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    unitPoint_ = lineTool_0.LineParam.EndPoint;
                    unitPoint_2 = midPoint;
                    break;
            }
            CAMShapeTool cAMShapeTool = method_5(num8, num9, unitPoint_, unitPoint_2, double_);
            if (cAMShapeTool != null)
            {
                list.Add(cAMShapeTool);
            }
            else
            {
                list = null;
            }
            return list;
        }

        private List<IDrawObject> method_2(ArcTool arcTool_0)
        {
            List<IDrawObject> list = new();
            int num = 1;
            int num2 = 80;
            int num3 = 5;
            double num4 = 2.0 * CommonConstants.MMScan;
            double arcLenght = ArcHelper.GetArcLenght(arcTool_0.ArcParam);
            double num5 = (arcLenght / 2.0 < 10.0 * CommonConstants.MMScan) ? (num * (arcLenght / 2.0) / 100.0) : num4;
            num5 = (num5 > num4) ? num4 : num5;
            double num6 = arcLenght / 2.0 - num5;
            double double_ = num2 * num6 / 100.0;
            double double_2 = num3 * num6 / 100.0;
            double double_3 = num5;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            UnitPoint midPoint = GetMidPoint(arcTool_0);
            CurveTool curveTool_ = null;
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                    unitPoint_ = midPoint;
                    unitPoint_2 = arcTool_0.ArcParam.StartPoint;
                    curveTool_ = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, midPoint, arcTool_0.ArcParam.StartPoint, CommonEnums.eArc3PDirection.kCW));
                    break;
                case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                    unitPoint_ = midPoint;
                    unitPoint_2 = arcTool_0.ArcParam.EndPoint;
                    curveTool_ = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, midPoint, arcTool_0.ArcParam.EndPoint, CommonEnums.eArc3PDirection.kCCW));
                    break;
                case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                    unitPoint_ = arcTool_0.ArcParam.StartPoint;
                    unitPoint_2 = midPoint;
                    curveTool_ = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, arcTool_0.ArcParam.StartPoint, midPoint, CommonEnums.eArc3PDirection.kCCW));
                    break;
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    unitPoint_ = arcTool_0.ArcParam.EndPoint;
                    unitPoint_2 = midPoint;
                    curveTool_ = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, arcTool_0.ArcParam.EndPoint, midPoint, CommonEnums.eArc3PDirection.kCW));
                    break;
            }
            CAMShapeTool cAMShapeTool = method_6(curveTool_, double_, double_2, unitPoint_2, double_3);
            if (cAMShapeTool != null)
            {
                list.Add(cAMShapeTool);
            }
            else
            {
                list = null;
            }
            return list;
        }

        private List<IDrawObject> GetCommonCutLeadDirectionGuide(IDrawObject selectedObject)
        {
            List<IDrawObject> result = null;
            switch (selectedObject.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        ArcTool arcTool_ = ArcHelper.ConvertCurveToArc(selectedObject.Clone() as CurveTool);
                        result = method_4(arcTool_);
                        break;
                    }
                case CommonEnums.eShape.Line:
                    result = method_3(selectedObject as LineTool);
                    break;
                case CommonEnums.eShape.Arc:
                    result = method_4(selectedObject as ArcTool);
                    break;
            }
            return result;
        }

        private List<IDrawObject> method_3(LineTool lineTool_0)
        {
            List<IDrawObject> list = new();
            double num = 10.0 * CommonConstants.MMScan;
            double num2 = 10.0 * CommonConstants.MMScan;
            int num3 = 5;
            int num4 = 5;
            double num5 = (lineTool_0.LineParam.Length < num) ? (num3 * lineTool_0.LineParam.Length / 100.0) : num;
            num5 = (num5 > num) ? num : num5;
            double num6 = (lineTool_0.LineParam.Length < num2) ? (num4 * lineTool_0.LineParam.Length / 100.0) : num2;
            num6 = (num6 > num) ? num : num6;
            UnitPoint midPoint = GetMidPoint(lineTool_0);
            UnitPoint unitPoint_ = midPoint;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                    unitPoint_2 = lineTool_0.LineParam.EndPoint;
                    break;
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    unitPoint_2 = lineTool_0.LineParam.StartPoint;
                    break;
            }
            CAMShapeTool cAMShapeTool = method_7(num5, num6, unitPoint_, unitPoint_2);
            if (cAMShapeTool != null)
            {
                list.Add(cAMShapeTool);
            }
            else
            {
                list = null;
            }
            return list;
        }

        private List<IDrawObject> method_4(ArcTool arcTool_0)
        {
            List<IDrawObject> list = new();
            double num = 10.0 * CommonConstants.MMScan;
            double num2 = 10.0 * CommonConstants.MMScan;
            int num3 = 5;
            int num4 = 5;
            double arcLenght = ArcHelper.GetArcLenght(arcTool_0.ArcParam);
            double num5 = (arcLenght < num) ? (num3 * arcLenght / 100.0) : num;
            num5 = (num5 > num) ? num : num5;
            double num6 = (arcLenght < num2) ? (num4 * arcLenght / 100.0) : num2;
            num6 = (num6 > num) ? num : num6;
            GetMidPoint(arcTool_0);
            UnitPoint midPoint2 = GetMidPoint(arcTool_0);
            CurveTool curveTool = null;
            double num7 = 0.0;
            double num8 = 0.0;
            double num9;
            switch (ArrowDirection)
            {
                case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                    {
                        curveTool = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, midPoint2, arcTool_0.ArcParam.StartPoint, CommonEnums.eArc3PDirection.kCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        num8 = (curveTool.CurveParam.StartAngle - arcSweepAngle + 360.0) % 360.0;
                        num7 = (curveTool.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, num8, 0.0))
                        {
                            num9 = num8;
                            num7 = num9;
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
                        curveTool = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, midPoint2, arcTool_0.ArcParam.EndPoint, CommonEnums.eArc3PDirection.kCCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        num8 = (curveTool.CurveParam.StartAngle - arcSweepAngle + 360.0) % 360.0;
                        num7 = (curveTool.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, num8, 0.0))
                        {
                            num9 = num8;
                            num7 = num9;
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
                        curveTool = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, arcTool_0.ArcParam.StartPoint, midPoint2, CommonEnums.eArc3PDirection.kCCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        num7 = (curveTool.CurveParam.EndAngle - arcSweepAngle + 360.0) % 360.0;
                        num8 = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, num7, 0.0))
                        {
                            num9 = num7;
                            num8 = num9;
                            num7 = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                            if (!ArcHelper.IsAngleOnCurve(curveTool, num7, 0.0))
                            {
                                return null;
                            }
                        }
                        break;
                    }
                case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                    {
                        curveTool = CurveTool.GetCurve(new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, arcTool_0.ArcParam.EndPoint, midPoint2, CommonEnums.eArc3PDirection.kCW));
                        double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, num5 / 2.0);
                        num7 = (curveTool.CurveParam.EndAngle - arcSweepAngle + 360.0) % 360.0;
                        num8 = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                        if (!ArcHelper.IsAngleOnCurve(curveTool, num7, 0.0))
                        {
                            num9 = num7;
                            num8 = num9;
                            num7 = (curveTool.CurveParam.EndAngle + arcSweepAngle + 360.0) % 360.0;
                            if (!ArcHelper.IsAngleOnCurve(curveTool, num7, 0.0))
                            {
                                return null;
                            }
                        }
                        break;
                    }
            }
            UnitPoint unitPoint = CircleHelper.PointOnCircleAtAngle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num7);
            if (unitPoint == UnitPoint.Empty)
            {
                return null;
            }

            UnitPoint empty = CircleHelper.PointOnCircleAtAngle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num8);
            if (empty == UnitPoint.Empty)
            {
                return null;
            }
            CAMShapeTool cAMShapeTool = method_8(num6, unitPoint, empty, arcTool_0.ArcParam.CenterPoint);
            if (cAMShapeTool != null)
            {
                list.Add(cAMShapeTool);
            }
            else
            {
                list = null;
            }
            return list;
        }

        private UnitPoint GetMidPoint(IDrawObject selectedObject)
        {
            UnitPoint result = UnitPoint.Empty;
            switch (selectedObject.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    result = (selectedObject as CurveTool).CurveParam.ArcCenter;
                    break;
                case CommonEnums.eShape.Line:
                    {
                        LineTool lineTool = selectedObject as LineTool;
                        result = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    result = (selectedObject as ArcTool).ArcParam.ArcCenter;
                    break;
            }
            return result;
        }

        private CAMShapeTool method_5(double double_0, double double_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_2, string string_0 = "")
        {
            List<IDrawObject> list = new();
            double num = LineHelper.LineAngle(unitPoint_0, unitPoint_1);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num), double_2, bool_0: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(num + 90.0), double_1 / 2.0, bool_0: false);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(num - 90.0), double_1 / 2.0, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, unitPoint2));
            UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num), double_0, bool_0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint, unitPoint3));
            UnitPoint unitPoint4 = HitUtil.LineEndpointFloating(unitPoint2, ConversionHelper.DegressToRadians(num), double_0, bool_0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint2, unitPoint4));
            UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(unitPoint3, ConversionHelper.DegressToRadians(num + 90.0), double_1 / 2.0, bool_0: false);
            LineTool line4 = LineTool.GetLine(new LineParameter(unitPoint3, unitPoint5));
            UnitPoint unitPoint6 = HitUtil.LineEndpointFloating(unitPoint4, ConversionHelper.DegressToRadians(num - 90.0), double_1 / 2.0, bool_0: false);
            LineTool line5 = LineTool.GetLine(new LineParameter(unitPoint4, unitPoint6));
            LineTool line6 = LineTool.GetLine(new LineParameter(unitPoint5, unitPoint_1));
            LineTool line7 = LineTool.GetLine(new LineParameter(unitPoint6, unitPoint_1));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            list.Add(line4);
            list.Add(line5);
            list.Add(line6);
            list.Add(line7);
            CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
            if (cAMShapeTool != null)
            {
                cAMShapeTool.DrawingFillColor = string.IsNullOrEmpty(string_0) ? "Black" : string_0;
            }
            ArrowAngle = LineHelper.LineAngle(line2.LineParam.StartPoint, line2.LineParam.EndPoint);
            return cAMShapeTool;
        }

        private CAMShapeTool method_6(CurveTool curveTool_0, double double_0, double double_1, UnitPoint unitPoint_1, double double_2, string string_0 = "")
        {
            List<IDrawObject> list = new();
            double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool_0.CurveParam.Radius, double_2);
            double num = (curveTool_0.CurveParam.StartAngle - arcSweepAngle + 360.0) % 360.0;
            if (!ArcHelper.IsAngleOnCurve(curveTool_0, num, 0.0))
            {
                num = (curveTool_0.CurveParam.StartAngle + arcSweepAngle + 360.0) % 360.0;
                if (!ArcHelper.IsAngleOnCurve(curveTool_0, num, 0.0))
                {
                    return null;
                }
            }
            UnitPoint unitPoint_2 = CircleHelper.PointOnCircleAtAngle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, num);
            double num2 = LineHelper.LineAngle(unitPoint_2, curveTool_0.CurveParam.CenterPoint);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(num2), double_1 / 2.0, bool_0: false);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(num2 + 180.0), double_1 / 2.0, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, unitPoint2));
            arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool_0.CurveParam.Radius - double_1 / 2.0, double_0);
            double num3 = (num - arcSweepAngle + 360.0) % 360.0;
            if (!ArcHelper.IsAngleOnCurve(curveTool_0, num3, 0.0))
            {
                num3 = (num + arcSweepAngle + 360.0) % 360.0;
                if (!ArcHelper.IsAngleOnCurve(curveTool_0, num3, 0.0))
                {
                    return null;
                }
            }
            UnitPoint unitPoint3 = CircleHelper.PointOnCircleAtAngle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius - double_1 / 2.0, num3);
            CurveTool curve = CurveTool.GetCurve(new CurveParameter(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius - double_1 / 2.0, unitPoint, unitPoint3, curveTool_0.CurveParam.Direction));
            UnitPoint unitPoint4 = CircleHelper.PointOnCircleAtAngle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius + double_1 / 2.0, num3);
            CurveTool curve2 = CurveTool.GetCurve(new CurveParameter(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius + double_1 / 2.0, unitPoint2, unitPoint4, curveTool_0.CurveParam.Direction));
            double num4 = LineHelper.LineAngle(unitPoint3, curveTool_0.CurveParam.CenterPoint);
            UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(unitPoint3, ConversionHelper.DegressToRadians(num4), double_1 / 2.0, bool_0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint3, unitPoint5));
            UnitPoint unitPoint6 = HitUtil.LineEndpointFloating(unitPoint4, ConversionHelper.DegressToRadians(num4 + 180.0), double_1 / 2.0, bool_0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint4, unitPoint6));
            LineTool line4 = LineTool.GetLine(new LineParameter(unitPoint5, unitPoint_1));
            LineTool line5 = LineTool.GetLine(new LineParameter(unitPoint6, unitPoint_1));
            list.Add(line);
            list.Add(curve);
            list.Add(curve2);
            list.Add(line2);
            list.Add(line3);
            list.Add(line4);
            list.Add(line5);
            CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
            if (cAMShapeTool != null)
            {
                cAMShapeTool.DrawingFillColor = string.IsNullOrEmpty(string_0) ? "Black" : string_0;
            }
            ArrowAngle = 0.0;
            return cAMShapeTool;
        }

        private CAMShapeTool method_7(double double_0, double double_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, string string_0 = "")
        {
            List<IDrawObject> list = new();
            double num = LineHelper.LineAngle(unitPoint_0, unitPoint_1);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num + 180.0), double_0 / 2.0, bool_0: false);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num), double_0 / 2.0, bool_0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(num + 90.0), double_1 / 2.0, bool_0: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(num - 90.0), double_1 / 2.0, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(p2, unitPoint));
            LineTool line2 = LineTool.GetLine(new LineParameter(p2, p));
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, p));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
            if (cAMShapeTool != null)
            {
                cAMShapeTool.DrawingFillColor = string.IsNullOrEmpty(string_0) ? "Black" : string_0;
            }
            ArrowAngle = num;
            return cAMShapeTool;
        }

        private CAMShapeTool method_8(double double_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, string string_0 = "")
        {
            List<IDrawObject> list = new();
            double num = LineHelper.LineAngle(unitPoint_0, unitPoint_2);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num), double_1 / 2.0, bool_0: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num + 180.0), double_1 / 2.0, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, unitPoint));
            LineTool line2 = LineTool.GetLine(new LineParameter(p, unitPoint_1));
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, unitPoint_1));
            list.Add(line);
            list.Add(line2);
            list.Add(line3);
            CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
            if (cAMShapeTool != null)
            {
                cAMShapeTool.DrawingFillColor = string.IsNullOrEmpty(string_0) ? "Black" : string_0;
            }
            ArrowAngle = 0.0;
            return cAMShapeTool;
        }
    }
}
