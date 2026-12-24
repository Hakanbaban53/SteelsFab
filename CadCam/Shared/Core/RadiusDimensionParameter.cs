using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;
using Avalonia;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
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

        public RadiusDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, List<IDrawObject> dimensionObjects)
        {
            MousePoint = mousePoint;
            DimensionOwnerType = CommonEnums.DimensionOwnerType.NoOwner;
            DimensionOwnerDetails =
            [
                new(null, [targetPoint1, targetPoint2])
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
                ? dimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.eShape.CAMShape or CommonEnums.eShape.JoinTool)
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
                if (dimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.eShape.CAMShape or CommonEnums.eShape.JoinTool))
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
            DimensionOwnerDetail? dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail2))
            {
                return;
            }
            UnitPoint unitPoint = dimensionOwnerDetail2.Points.First();
            if (!unitPoint.IsEmpty)
            {
                unitPoint += offset;
                dimensionOwnerDetail2.Points[0] = unitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail))
                {
                    dimensionOwnerDetail.Points[0] = unitPoint;
                }
                MousePoint += offset;
                Step1point += offset;
                Step3point += offset;
                if (dimensionOwnerDetail2.OwnerObject?.ObjectType is not (CommonEnums.eShape.CAMShape or CommonEnums.eShape.JoinTool))
                {
                    DimensionObjects = GetRadiusDimensionObjects(unitPoint, dimensionOwnerDetail2.OwnerObject);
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
            UnitPoint unitPoint_ = dimensionOwnerDetail.Points.First();
            if (!unitPoint_.IsEmpty)
            {
                unitPoint_ = PointHelper.GetRotatedPoint(unitPoint_, referencePoint, degree);
                dimensionOwnerDetail.Points[0] = unitPoint_;
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                if (dimensionOwnerDetail.OwnerObject?.ObjectType is not (CommonEnums.eShape.CAMShape or CommonEnums.eShape.JoinTool))
                {
                    DimensionObjects = GetRadiusDimensionObjects(unitPoint_, dimensionOwnerDetail.OwnerObject);
                    return;
                }
                _TargetChildObject?.RotateShape(degree, referencePoint);
                DimensionObjects = GetRadiusDimensionObjects(unitPoint_, _TargetChildObject);
            }
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail2))
            {
                return;
            }
            UnitPoint unitPoint_ = dimensionOwnerDetail2.Points.First();
            if (!unitPoint_.IsEmpty)
            {
                unitPoint_ = PointHelper.GetRotatedPoint(unitPoint_, referencePoint, degree);
                dimensionOwnerDetail2.Points[0] = unitPoint_;
                if (!IsNullOrEmpty(dimensionOwnerDetail))
                {
                    dimensionOwnerDetail.Points[0] = unitPoint_;
                }
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                if (dimensionOwnerDetail2.OwnerObject?.ObjectType is not (CommonEnums.eShape.CAMShape or CommonEnums.eShape.JoinTool))
                {
                    DimensionObjects = GetRadiusDimensionObjects(unitPoint_, dimensionOwnerDetail2.OwnerObject);
                    return;
                }
                _TargetChildObject?.RotateShape(degree, referencePoint);
                DimensionObjects = GetRadiusDimensionObjects(unitPoint_, _TargetChildObject);
            }
        }

        private List<IDrawObject> GetRadiusDimensionObjects(UnitPoint centerPoint, IDrawObject? targetObject)
        {
            if (targetObject == null)
            {
                return [];
            }
            double num = ShapeHelper.Smethod87(targetObject);
            List<IDrawObject> list = [];
            UnitPoint unitPoint = CircleHelper.PointOnCircle(centerPoint, num, ConversionHelper.DegressToRadians(LineHelper.LineAngle(centerPoint, MousePoint)));
            double num2 = LineHelper.LineAngle(MousePoint, unitPoint);
            double num3 = 0.0;
            if (num2 is not 0.0 and not 180.0)
            {
                if (num2 is (> 0.0 and < 90.0) or (> 270.0 and < 360.0))
                {
                    num3 = 180.0;
                }
                else if (num2 is 90.0 or 270.0 or (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                {
                    num3 = 0.0;
                }
            }
            else
            {
                num3 = 90.0;
            }
            double dimensionTailLineLength = GetDimensionTailLineLength();
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(MousePoint, ConversionHelper.DegressToRadians(num3), dimensionTailLineLength, bool0: false);
            List<UnitPoint> list2 = [unitPoint2, MousePoint, unitPoint];
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(list2));
            list.Add(polyLine);
            IDrawObject arrow = GetArrow(unitPoint, MousePoint);
            list.Add(arrow);
            if (targetObject.ObjectType != CommonEnums.eShape.Circle)
            {
                bool flag = true;
                double num4 = 0.0;
                double num5 = 0.0;
                CommonEnums.eArc3PDirection eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
                switch (targetObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)targetObject.ShapeParam;
                            num4 = curveParameter.StartAngle;
                            num5 = curveParameter.EndAngle;
                            eArc3PDirection = curveParameter.Direction;
                            flag = ArcHelper.IsPointOnCurve(curveParameter, unitPoint);
                            break;
                        }
                    case CommonEnums.eShape.Arc3:
                        {
                            ArcParameter arcParameter2 = ((Arc3Parameter)targetObject.ShapeParam).GetArcParameter();
                            num4 = arcParameter2.StartAngle;
                            num5 = arcParameter2.EndAngle;
                            eArc3PDirection = arcParameter2.Direction;
                            flag = ArcHelper.IsPointOnArc(arcParameter2, unitPoint);
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Arc2:
                        {
                            ArcParameter arcParameter = (ArcParameter)targetObject.ShapeParam;
                            num4 = arcParameter.StartAngle;
                            num5 = arcParameter.EndAngle;
                            eArc3PDirection = arcParameter.Direction;
                            flag = ArcHelper.IsPointOnArc(arcParameter, unitPoint);
                            break;
                        }
                    case CommonEnums.eShape.Line or CommonEnums.eShape.Circle or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.BezierCurve or
                        CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                        CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or
                        CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (!flag)
                {
                    double num6 = Math.Abs(num4 - num5) % 360.0;
                    if (num6 != 0.0)
                    {
                        CurveParameter curveParameter2 = new(centerPoint, num, num4, num5)
                        {
                            Direction = (eArc3PDirection != CommonEnums.eArc3PDirection.kCCW) ? eArc3PDirection : CommonEnums.eArc3PDirection.kCW
                        };
                        CurveTool curve = CurveTool.GetCurve(curveParameter2);
                        list.Add(curve);
                    }
                }
            }
            string dimensionText = $"{'R'} {Math.Round(num, 4)}";
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint startPoint = unitPoint2;
            if (num3 == 0.0)
            {
                startPoint = new UnitPoint(unitPoint2.X + (dimensionTextBoundingBox.Height / 2.0), unitPoint2.Y + (dimensionTextBoundingBox.Height / 2.0));
            }
            else if (num3 == 90.0)
            {
                startPoint = new UnitPoint(unitPoint2.X - (dimensionTextBoundingBox.Width / 2.0), unitPoint2.Y + dimensionTextBoundingBox.Height + (dimensionTextBoundingBox.Height / 2.0));
            }
            else if (num3 == 180.0)
            {
                startPoint = new UnitPoint(unitPoint2.X - (dimensionTextBoundingBox.Width + (dimensionTextBoundingBox.Height / 2.0)), unitPoint2.Y + (dimensionTextBoundingBox.Height / 2.0));
            }
            IDrawObject dimensionText2 = GetDimensionText(startPoint, dimensionText);
            if (dimensionText2 != null)
            {
                list.Add(dimensionText2);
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
