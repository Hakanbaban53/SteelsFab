using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;
using Avalonia;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal sealed class RadiusDimensionParameter : CompositeDimensionParameter
    {
        [ProtoMember(1, AsReference = true)]
        private IDrawObject? _TargetChildObject;

        [ProtoMember(2)]
        private UnitPoint _CenterPoint;

        [ProtoMember(3)]
        private UnitPoint _PointOnTargetObject;

        public UnitPoint PointOnTargetObject => _PointOnTargetObject;

        public UnitPoint CenterPoint => _CenterPoint;

        [ProtoMember(4)]
        public UnitPoint Step1point { get; set; }

        [ProtoMember(5)]
        public UnitPoint Step3point { get; set; }

        public RadiusDimensionParameter(UnitPoint mousePoint, IDrawObject targetObject)
        {
            DimensionOwnerDetails =
            [
                new(targetObject, GetTargetPoints(targetObject))
            ];
            SetDimensionOwnerType(targetObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public RadiusDimensionParameter(UnitPoint mousePoint, IDrawObject targetParentObject, IDrawObject? targetChildObject)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject, GetTargetPoints(targetParentObject, targetChildObject))
            ];
            _TargetChildObject = targetChildObject?.Clone();
            SetDimensionOwnerType(targetParentObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public RadiusDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, List<IDrawObject> dimensionObjects)
        {
            MousePoint = mousePoint;
            DimensionOwnerType = CommonEnums.DimensionOwnerType.NoOwner;
            DimensionOwnerDetails =
            [
                new(null, [targetPoint, otherTargetPoint])
            ];
            DimensionObjects = dimensionObjects;
            SetDimensionTextAndFillMode();
        }

        private RadiusDimensionParameter(CommonEnums.DimensionOwnerType dimensionOwnerType, UnitPoint mousePoint, IDrawObject? targetChildObject, List<DimensionOwnerDetail>? dimensionData)
        {
            _TargetChildObject = targetChildObject?.Clone();
            MousePoint = mousePoint;
            DimensionOwnerType = dimensionOwnerType;
            DimensionOwnerDetails = dimensionData;
            DimensionObjects = GetDimensionObjects();
        }

        protected override List<IDrawObject> GetDimensionObjects()
        {
            if (DimensionOwnerDetails.IsNullOrEmpty())
            {
                return [];
            }
            DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            return dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty()
                ? dimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.EShape.CAMShape or CommonEnums.EShape.JoinTool)
                    ? GetRadiusDimensionObjects(dimensionOwnerDetail.Points.First(), dimensionOwnerDetail.OwnerObject)
                    : GetRadiusDimensionObjects(dimensionOwnerDetail.Points.First(), _TargetChildObject)
                : [];
        }

        public override IShapeParameter CloneParameter()
        {
            RadiusDimensionParameter radiusDimensionParameter = new(DimensionOwnerType, MousePoint, _TargetChildObject, CloneDimensionOwnerDetails());
            CloneExtraPropertiesTo(radiusDimensionParameter);
            radiusDimensionParameter._PointOnTargetObject = PointOnTargetObject;
            radiusDimensionParameter.Step1point = Step1point;
            radiusDimensionParameter.Step3point = Step3point;
            return radiusDimensionParameter;
        }

        public override void UpdateDimensionParameter(UnitPoint mousePoint)
        {
            MousePoint = mousePoint;
            Step3point = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public override void MoveDimensionParameter(UnitPoint offset, bool moveForcefully)
        {
            if (DimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint unitPoint = dimensionOwnerDetail.Points.First();
            if (!unitPoint.IsEmpty)
            {
                unitPoint += offset;
                dimensionOwnerDetail.Points[0] = unitPoint;
                MousePoint += offset;
                Step1point += offset;
                Step3point += offset;
                if (dimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.EShape.CAMShape or CommonEnums.EShape.JoinTool))
                {
                    DimensionObjects = GetRadiusDimensionObjects(unitPoint, dimensionOwnerDetail.OwnerObject);
                    return;
                }
                _TargetChildObject?.Move(offset);
                DimensionObjects = GetRadiusDimensionObjects(unitPoint, _TargetChildObject);
            }
        }

        public override void MoveDimensionParameter(UnitPoint offset, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? otherDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(otherDimensionOwnerDetail))
            {
                return;
            }
            UnitPoint unitPoint = otherDimensionOwnerDetail.Points.First();
            if (!unitPoint.IsEmpty)
            {
                unitPoint += offset;
                otherDimensionOwnerDetail.Points[0] = unitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail))
                {
                    dimensionOwnerDetail.Points[0] = unitPoint;
                }
                MousePoint += offset;
                Step1point += offset;
                Step3point += offset;
                if (otherDimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.EShape.CAMShape or CommonEnums.EShape.JoinTool))
                {
                    DimensionObjects = GetRadiusDimensionObjects(unitPoint, otherDimensionOwnerDetail.OwnerObject);
                    return;
                }
                _TargetChildObject?.Move(offset);
                DimensionObjects = GetRadiusDimensionObjects(unitPoint, _TargetChildObject);
            }
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint)
        {
            if (DimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint firstUnitPoint = dimensionOwnerDetail.Points.First();
            if (!firstUnitPoint.IsEmpty)
            {
                firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, referencePoint, degree);
                dimensionOwnerDetail.Points[0] = firstUnitPoint;
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                if (dimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.EShape.CAMShape or CommonEnums.EShape.JoinTool))
                {
                    DimensionObjects = GetRadiusDimensionObjects(firstUnitPoint, dimensionOwnerDetail.OwnerObject);
                    return;
                }
                _TargetChildObject?.RotateShape(degree, referencePoint);
                DimensionObjects = GetRadiusDimensionObjects(firstUnitPoint, _TargetChildObject);
            }
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? otherDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(otherDimensionOwnerDetail))
            {
                return;
            }
            UnitPoint firstUnitPoint = otherDimensionOwnerDetail.Points.First();
            if (!firstUnitPoint.IsEmpty)
            {
                firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, referencePoint, degree);
                otherDimensionOwnerDetail.Points[0] = firstUnitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail))
                {
                    dimensionOwnerDetail.Points[0] = firstUnitPoint;
                }
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                if (otherDimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.EShape.CAMShape or CommonEnums.EShape.JoinTool))
                {
                    DimensionObjects = GetRadiusDimensionObjects(firstUnitPoint, otherDimensionOwnerDetail.OwnerObject);
                    return;
                }
                _TargetChildObject?.RotateShape(degree, referencePoint);
                DimensionObjects = GetRadiusDimensionObjects(firstUnitPoint, _TargetChildObject);
            }
        }

        private List<IDrawObject> GetRadiusDimensionObjects(UnitPoint centerPoint, IDrawObject? targetObject)
        {
            if (targetObject == null)
            {
                return [];
            }
            double num = ShapeHelper.GetShapeRadius(targetObject);
            List<IDrawObject> list = [];
            UnitPoint unitPoint = CircleHelper.PointOnCircle(centerPoint, num, ConversionHelper.DegressToRadians(LineHelper.LineAngle(centerPoint, MousePoint)));
            double lineAngle = LineHelper.LineAngle(MousePoint, unitPoint);
            double textRotation = 0.0;
            if (lineAngle is not 0.0 and not 180.0)
            {
                if (lineAngle is (> 0.0 and < 90.0) or (> 270.0 and < 360.0))
                {
                    textRotation = 180.0;
                }
                else if (lineAngle is 90.0 or 270.0 or (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                {
                    textRotation = 0.0;
                }
            }
            else
            {
                textRotation = 90.0;
            }
            double dimensionTailLineLength = GetDimensionTailLineLength();
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(MousePoint, ConversionHelper.DegressToRadians(textRotation), dimensionTailLineLength, isRounded: false);
            List<UnitPoint> unitPoints = [otherUnitPoint, MousePoint, unitPoint];
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(unitPoints));
            list.Add(polyLine);
            IDrawObject arrow = GetArrow(unitPoint, MousePoint);
            list.Add(arrow);
            if (targetObject.ObjectType != CommonEnums.EShape.Circle)
            {
                bool flag = true;
                double startAngle = 0.0;
                double endAngle = 0.0;
                CommonEnums.EArc3PDirection eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                switch (targetObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)targetObject.ShapeParam;
                            startAngle = curveParameter.StartAngle;
                            endAngle = curveParameter.EndAngle;
                            eArc3PDirection = curveParameter.Direction;
                            flag = ArcHelper.IsPointOnCurve(curveParameter, unitPoint);
                            break;
                        }
                    case CommonEnums.EShape.Arc3:
                        {
                            ArcParameter otherArcParameter = ((Arc3Parameter)targetObject.ShapeParam).GetArcParameter();
                            startAngle = otherArcParameter.StartAngle;
                            endAngle = otherArcParameter.EndAngle;
                            eArc3PDirection = otherArcParameter.Direction;
                            flag = ArcHelper.IsPointOnArc(otherArcParameter, unitPoint);
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                    case CommonEnums.EShape.Arc2:
                        {
                            ArcParameter arcParameter = (ArcParameter)targetObject.ShapeParam;
                            startAngle = arcParameter.StartAngle;
                            endAngle = arcParameter.EndAngle;
                            eArc3PDirection = arcParameter.Direction;
                            flag = ArcHelper.IsPointOnArc(arcParameter, unitPoint);
                            break;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                if (!flag)
                {
                    double angleDifference = Math.Abs(startAngle - endAngle) % 360.0;
                    if (angleDifference != 0.0)
                    {
                        CurveParameter otherCurveParameter = new(centerPoint, num, startAngle, endAngle)
                        {
                            Direction = (eArc3PDirection != CommonEnums.EArc3PDirection.kCCW) ? eArc3PDirection : CommonEnums.EArc3PDirection.kCW
                        };
                        CurveTool curve = CurveTool.GetCurve(otherCurveParameter);
                        list.Add(curve);
                    }
                }
            }
            string dimensionText = $"{'R'} {Math.Round(num, 4)}";
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint startPoint = otherUnitPoint;
            if (textRotation == 0.0)
            {
                startPoint = new UnitPoint(otherUnitPoint.X + (dimensionTextBoundingBox.Height / 2.0), otherUnitPoint.Y + (dimensionTextBoundingBox.Height / 2.0));
            }
            else if (textRotation == 90.0)
            {
                startPoint = new UnitPoint(otherUnitPoint.X - (dimensionTextBoundingBox.Width / 2.0), otherUnitPoint.Y + dimensionTextBoundingBox.Height + (dimensionTextBoundingBox.Height / 2.0));
            }
            else if (textRotation == 180.0)
            {
                startPoint = new UnitPoint(otherUnitPoint.X - (dimensionTextBoundingBox.Width + (dimensionTextBoundingBox.Height / 2.0)), otherUnitPoint.Y + (dimensionTextBoundingBox.Height / 2.0));
            }
            IDrawObject otherDimensionText = GetDimensionText(startPoint, dimensionText);
            if (otherDimensionText != null)
            {
                list.Add(otherDimensionText);
            }
            _CenterPoint = centerPoint;
            _PointOnTargetObject = unitPoint;
            DimensionText = dimensionText;
            return list;
        }

        public override void AddOffset(UnitPoint offset)
        {
            base.AddOffset(offset);
            Step1point += offset;
            Step3point += offset;
            _PointOnTargetObject += offset;
        }

        public void UpdatedParameterForImportedDimension(IDrawObject targetParentObject, IDrawObject? targetChildObject)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject, GetTargetPoints(targetParentObject, targetChildObject))
            ];
            _TargetChildObject = targetChildObject?.Clone();
            SetDimensionOwnerType(targetParentObject);
            MousePoint = Step3point;
            DimensionObjects = GetDimensionObjects();
        }

        internal void SetPointOntarget(UnitPoint pointOnTarget)
        {
            _PointOnTargetObject = pointOnTarget;
        }
    }
}
