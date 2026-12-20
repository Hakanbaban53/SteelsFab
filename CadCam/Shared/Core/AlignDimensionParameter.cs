using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;
using Avalonia;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public sealed class AlignDimensionParameter : CompositeDimensionParameter
    {
        [ProtoMember(1)]
        public UnitPoint Step1point { get; set; }

        [ProtoMember(2)]
        public UnitPoint Step2point { get; set; }

        [ProtoMember(3)]
        public UnitPoint Step3point { get; set; }

        public AlignDimensionParameter(UnitPoint mousePoint, IDrawObject targetParentObject, IDrawObject targetChildObject)
        {
            DimensionOwnerDetails = new List<DimensionOwnerDetail>
            {
                new(targetParentObject, GetTargetPoints(targetParentObject, targetChildObject))
            };
            SetDimensionOwnerType(targetParentObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, IDrawObject targetObject1, IDrawObject targetObject2)
        {
            DimensionOwnerDetails = new List<DimensionOwnerDetail>
            {
                new(targetObject1, new List<UnitPoint> { targetPoint1 }),
                new(targetObject2, new List<UnitPoint> { targetPoint2 })
            };
            SetDimensionOwnerType(targetObject1);
            SetDimensionOwnerType(targetObject2);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, List<IDrawObject> dimensionObjects)
        {
            MousePoint = mousePoint;
            DimensionOwnerType = CommonEnums.DimensionOwnerType.NoOwner;
            DimensionOwnerDetails = new List<DimensionOwnerDetail>
            {
                new(null, new List<UnitPoint> { targetPoint1, targetPoint2 })
            };
            DimensionObjects = dimensionObjects;
            SetDimensionTextAndFillMode();
        }

        private AlignDimensionParameter(CommonEnums.DimensionOwnerType dimensionOwnerType, UnitPoint mousePoint, List<DimensionOwnerDetail> dimensionData)
        {
            MousePoint = mousePoint;
            DimensionOwnerType = dimensionOwnerType;
            DimensionOwnerDetails = dimensionData;
            DimensionObjects = GetDimensionObjects();
        }

        protected override List<IDrawObject> GetDimensionObjects()
        {
            if (DimensionOwnerDetails.IsNullOrEmpty())
            {
                return null;
            }
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner)
            {
                DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    DimensionOwnerDetail dimensionOwnerDetail2 = DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail2 != null && !dimensionOwnerDetail2.Points.IsNullOrEmpty())
                    {
                        UnitPoint startPoint = dimensionOwnerDetail.Points.First();
                        if (startPoint.IsEmpty)
                        {
                            return null;
                        }
                        UnitPoint endPoint = dimensionOwnerDetail2.Points.First();
                        if (endPoint.IsEmpty)
                        {
                            return null;
                        }
                        return GetAlignDimensionObjects(startPoint, endPoint);
                    }
                    return null;
                }
                return null;
            }
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                UnitPoint startPoint2 = UnitPoint.Empty;
                UnitPoint endPoint2 = UnitPoint.Empty;
                if (DimensionOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail dimensionOwnerDetail3 = DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail3 == null || dimensionOwnerDetail3.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    startPoint2 = dimensionOwnerDetail3.Points.First();
                    if (startPoint2.IsEmpty)
                    {
                        return null;
                    }
                    endPoint2 = dimensionOwnerDetail3.Points.Last();
                    if (endPoint2.IsEmpty)
                    {
                        return null;
                    }
                }
                else if (DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail dimensionOwnerDetail4 = DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail4 == null || dimensionOwnerDetail4.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    DimensionOwnerDetail dimensionOwnerDetail5 = DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail5 == null || dimensionOwnerDetail5.Points.IsNullOrEmpty())
                    {
                        return null;
                    }
                    startPoint2 = dimensionOwnerDetail4.Points.First();
                    if (startPoint2.IsEmpty)
                    {
                        return null;
                    }
                    endPoint2 = dimensionOwnerDetail5.Points.First();
                    if (endPoint2.IsEmpty)
                    {
                        return null;
                    }
                }
                return GetAlignDimensionObjects(startPoint2, endPoint2);
            }
            DimensionOwnerDetail dimensionOwnerDetail6 = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail6 != null && !dimensionOwnerDetail6.Points.IsNullOrEmpty())
            {
                DimensionOwnerDetail dimensionOwnerDetail7 = DimensionOwnerDetails.LastOrDefault();
                if (dimensionOwnerDetail7 != null && !dimensionOwnerDetail7.Points.IsNullOrEmpty())
                {
                    UnitPoint startPoint3 = dimensionOwnerDetail6.Points.First();
                    if (startPoint3.IsEmpty)
                    {
                        return null;
                    }
                    UnitPoint endPoint3 = dimensionOwnerDetail7.Points.First();
                    if (endPoint3.IsEmpty)
                    {
                        return null;
                    }
                    return GetAlignDimensionObjects(startPoint3, endPoint3);
                }
                return null;
            }
            return null;
        }

        protected override string GetDimensionText(params UnitPoint[] targetPoints)
        {
            return Math.Round(Math.Abs(PointHelper.Distance(targetPoints.First(), targetPoints.Last())), 4).ToString();
        }

        public override IShapeParameter CloneParameter()
        {
            AlignDimensionParameter alignDimensionParameter = new(DimensionOwnerType, MousePoint, CloneDimensionOwnerDetails());
            CloneExtraPropertiesTo(alignDimensionParameter);
            alignDimensionParameter.Step1point = Step1point;
            alignDimensionParameter.Step2point = Step2point;
            alignDimensionParameter.Step3point = Step3point;
            return alignDimensionParameter;
        }

        public override void UpdateDimensionParameter(UnitPoint mousePoint)
        {
            MousePoint = mousePoint;
            Step3point = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public override void MoveDimensionParameter(UnitPoint offset, bool moveForcefully)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || DimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }

            UnitPoint empty;
            UnitPoint empty2;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner && DimensionOwnerDetails.Count == 1)
            {
                DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    return;
                }
                empty = dimensionOwnerDetail.Points.First();
                if (!empty.IsEmpty)
                {
                    empty2 = dimensionOwnerDetail.Points.Last();
                    if (!empty2.IsEmpty)
                    {
                        empty += offset;
                        dimensionOwnerDetail.Points[0] = empty;
                        empty2 += offset;
                        dimensionOwnerDetail.Points[dimensionOwnerDetail.Points.Count - 1] = empty2;
                        MousePoint += offset;
                        Step1point += offset;
                        Step2point += offset;
                        Step3point += offset;
                        DimensionObjects = GetAlignDimensionObjects(empty, empty2);
                    }
                }
                return;
            }
            DimensionOwnerDetail dimensionOwnerDetail2 = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail2 == null || dimensionOwnerDetail2.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail dimensionOwnerDetail3 = DimensionOwnerDetails.LastOrDefault();
            if (dimensionOwnerDetail3 == null || dimensionOwnerDetail3.Points.IsNullOrEmpty())
            {
                return;
            }
            empty = dimensionOwnerDetail2.Points.First();
            if (empty.IsEmpty)
            {
                return;
            }
            empty2 = dimensionOwnerDetail3.Points.First();
            if (empty2.IsEmpty)
            {
                return;
            }
            bool flag = dimensionOwnerDetail2.OwnerObject != null && dimensionOwnerDetail2.OwnerObject.IsSelected;
            bool flag2 = dimensionOwnerDetail3.OwnerObject != null && dimensionOwnerDetail3.OwnerObject.IsSelected;
            if (!flag && !flag2)
            {
                if (!moveForcefully)
                {
                    return;
                }
                flag = true;
                flag2 = true;
            }
            if (flag)
            {
                empty += offset;
                dimensionOwnerDetail2.Points[0] = empty;
            }
            if (flag2)
            {
                empty2 += offset;
                dimensionOwnerDetail3.Points[0] = empty2;
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            DimensionObjects = GetAlignDimensionObjects(empty, empty2);
        }

        public override void MoveDimensionParameter(UnitPoint offset, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                if (participatedOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail2))
                    {
                        return;
                    }
                    unitPoint = dimensionOwnerDetail2.Points.First();
                    if (unitPoint.IsEmpty)
                    {
                        return;
                    }
                    unitPoint2 = dimensionOwnerDetail2.Points.Last();
                    if (unitPoint2.IsEmpty)
                    {
                        return;
                    }
                    unitPoint += offset;
                    dimensionOwnerDetail2.Points[0] = unitPoint;
                    unitPoint2 += offset;
                    dimensionOwnerDetail2.Points[dimensionOwnerDetail2.Points.Count - 1] = unitPoint2;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = unitPoint;
                        dimensionOwnerDetail.Points[dimensionOwnerDetail.Points.Count - 1] = unitPoint2;
                    }
                }
                else if (participatedOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail dimensionOwnerDetail3 = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail dimensionOwnerDetail4 = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail4))
                    {
                        dimensionOwnerDetail4 = dimensionOwnerDetail3;
                        if (IsNullOrEmpty(dimensionOwnerDetail4))
                        {
                            return;
                        }
                        unitPoint = dimensionOwnerDetail4.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        unitPoint = dimensionOwnerDetail4.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                        unitPoint += offset;
                        dimensionOwnerDetail4.Points[0] = unitPoint;
                        if (!IsNullOrEmpty(dimensionOwnerDetail3))
                        {
                            dimensionOwnerDetail3.Points[0] = unitPoint;
                        }
                    }
                    DimensionOwnerDetail dimensionOwnerDetail5 = DimensionOwnerDetails.LastOrDefault();
                    DimensionOwnerDetail dimensionOwnerDetail6 = participatedOwnerDetails.LastOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail6))
                    {
                        dimensionOwnerDetail6 = dimensionOwnerDetail5;
                        if (IsNullOrEmpty(dimensionOwnerDetail6))
                        {
                            return;
                        }
                        unitPoint2 = dimensionOwnerDetail6.Points.First();
                        if (unitPoint2.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        unitPoint2 = dimensionOwnerDetail6.Points.First();
                        if (unitPoint2.IsEmpty)
                        {
                            return;
                        }
                        unitPoint2 += offset;
                        dimensionOwnerDetail6.Points[0] = unitPoint2;
                        if (!IsNullOrEmpty(dimensionOwnerDetail5))
                        {
                            dimensionOwnerDetail5.Points[0] = unitPoint2;
                        }
                    }
                }
                MousePoint += offset;
                Step1point += offset;
                Step2point += offset;
                Step3point += offset;
                DimensionObjects = GetAlignDimensionObjects(unitPoint, unitPoint2);
                return;
            }
            bool flag = false;
            bool flag2 = false;
            DimensionOwnerDetail dimensionOwnerDetail7 = DimensionOwnerDetails.FirstOrDefault();
            DimensionOwnerDetail dimensionOwnerDetail8 = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail8))
            {
                dimensionOwnerDetail8 = dimensionOwnerDetail7;
                if (IsNullOrEmpty(dimensionOwnerDetail8))
                {
                    return;
                }
                unitPoint = dimensionOwnerDetail8.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                unitPoint = dimensionOwnerDetail8.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail dimensionOwnerDetail9 = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail dimensionOwnerDetail10 = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail10))
            {
                dimensionOwnerDetail10 = dimensionOwnerDetail9;
                if (IsNullOrEmpty(dimensionOwnerDetail10))
                {
                    return;
                }
                unitPoint2 = dimensionOwnerDetail10.Points.First();
                if (unitPoint2.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                unitPoint2 = dimensionOwnerDetail10.Points.First();
                if (unitPoint2.IsEmpty)
                {
                    return;
                }
                flag2 = true;
            }
            if (!flag && !flag2)
            {
                return;
            }
            if (flag)
            {
                unitPoint += offset;
                dimensionOwnerDetail8.Points[0] = unitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail7))
                {
                    dimensionOwnerDetail7.Points[0] = unitPoint;
                }
            }
            if (flag2)
            {
                unitPoint2 += offset;
                dimensionOwnerDetail10.Points[0] = unitPoint2;
                if (!IsNullOrEmpty(dimensionOwnerDetail9))
                {
                    dimensionOwnerDetail9.Points[0] = unitPoint2;
                }
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            DimensionObjects = GetAlignDimensionObjects(unitPoint, unitPoint2);
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || DimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }

            UnitPoint empty;
            UnitPoint empty2;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner && DimensionOwnerDetails.Count == 1)
            {
                DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    return;
                }
                empty = dimensionOwnerDetail.Points.First();
                if (!empty.IsEmpty)
                {
                    empty2 = dimensionOwnerDetail.Points.Last();
                    if (!empty2.IsEmpty)
                    {
                        empty = PointHelper.GetRotatedPoint(empty, referencePoint, degree);
                        dimensionOwnerDetail.Points[0] = empty;
                        empty2 = PointHelper.GetRotatedPoint(empty2, referencePoint, degree);
                        dimensionOwnerDetail.Points[dimensionOwnerDetail.Points.Count - 1] = empty2;
                        MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                        Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                        Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                        Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                        DimensionObjects = GetAlignDimensionObjects(empty, empty2);
                    }
                }
                return;
            }
            DimensionOwnerDetail dimensionOwnerDetail2 = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail2 == null || dimensionOwnerDetail2.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail dimensionOwnerDetail3 = DimensionOwnerDetails.LastOrDefault();
            if (dimensionOwnerDetail3 == null || dimensionOwnerDetail3.Points.IsNullOrEmpty())
            {
                return;
            }
            empty = dimensionOwnerDetail2.Points.First();
            if (empty.IsEmpty)
            {
                return;
            }
            empty2 = dimensionOwnerDetail3.Points.First();
            if (empty2.IsEmpty)
            {
                return;
            }
            bool flag = dimensionOwnerDetail2.OwnerObject != null && dimensionOwnerDetail2.OwnerObject.IsSelected;
            bool flag2 = dimensionOwnerDetail3.OwnerObject != null && dimensionOwnerDetail3.OwnerObject.IsSelected;
            if (flag || flag2)
            {
                if (flag)
                {
                    empty = PointHelper.GetRotatedPoint(empty, referencePoint, degree);
                    dimensionOwnerDetail2.Points[0] = empty;
                }
                if (flag2)
                {
                    empty2 = PointHelper.GetRotatedPoint(empty2, referencePoint, degree);
                    dimensionOwnerDetail3.Points[0] = empty2;
                }
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                DimensionObjects = GetAlignDimensionObjects(empty, empty2);
            }
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                if (DimensionOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail2))
                    {
                        return;
                    }
                    unitPoint = dimensionOwnerDetail2.Points.First();
                    if (unitPoint.IsEmpty)
                    {
                        return;
                    }
                    unitPoint2 = dimensionOwnerDetail2.Points.Last();
                    if (unitPoint2.IsEmpty)
                    {
                        return;
                    }
                    unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                    dimensionOwnerDetail2.Points[0] = unitPoint;
                    unitPoint2 = PointHelper.GetRotatedPoint(unitPoint2, referencePoint, degree);
                    dimensionOwnerDetail2.Points[dimensionOwnerDetail2.Points.Count - 1] = unitPoint2;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = unitPoint;
                        dimensionOwnerDetail.Points[dimensionOwnerDetail2.Points.Count - 1] = unitPoint2;
                    }
                }
                else if (DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail dimensionOwnerDetail3 = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail dimensionOwnerDetail4 = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail4))
                    {
                        dimensionOwnerDetail4 = dimensionOwnerDetail3;
                        if (IsNullOrEmpty(dimensionOwnerDetail4))
                        {
                            return;
                        }
                        unitPoint = dimensionOwnerDetail4.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        unitPoint = dimensionOwnerDetail4.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                        dimensionOwnerDetail4.Points[0] = unitPoint;
                        if (!IsNullOrEmpty(dimensionOwnerDetail3))
                        {
                            dimensionOwnerDetail3.Points[0] = unitPoint;
                        }
                    }
                    DimensionOwnerDetail dimensionOwnerDetail5 = DimensionOwnerDetails.LastOrDefault();
                    DimensionOwnerDetail dimensionOwnerDetail6 = participatedOwnerDetails.LastOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail6))
                    {
                        dimensionOwnerDetail6 = dimensionOwnerDetail5;
                        if (IsNullOrEmpty(dimensionOwnerDetail6))
                        {
                            return;
                        }
                        unitPoint2 = dimensionOwnerDetail6.Points.First();
                        if (unitPoint2.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        unitPoint2 = dimensionOwnerDetail6.Points.First();
                        if (unitPoint2.IsEmpty)
                        {
                            return;
                        }
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint2, referencePoint, degree);
                        dimensionOwnerDetail6.Points[0] = unitPoint2;
                        if (!IsNullOrEmpty(dimensionOwnerDetail5))
                        {
                            dimensionOwnerDetail5.Points[0] = unitPoint2;
                        }
                    }
                }
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                DimensionObjects = GetAlignDimensionObjects(unitPoint, unitPoint2);
                return;
            }
            bool flag = false;
            bool flag2 = false;
            DimensionOwnerDetail dimensionOwnerDetail7 = DimensionOwnerDetails.FirstOrDefault();
            DimensionOwnerDetail dimensionOwnerDetail8 = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail8))
            {
                dimensionOwnerDetail8 = dimensionOwnerDetail7;
                if (IsNullOrEmpty(dimensionOwnerDetail8))
                {
                    return;
                }
                unitPoint = dimensionOwnerDetail8.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                unitPoint = dimensionOwnerDetail8.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail dimensionOwnerDetail9 = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail dimensionOwnerDetail10 = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail10))
            {
                dimensionOwnerDetail10 = dimensionOwnerDetail9;
                if (IsNullOrEmpty(dimensionOwnerDetail10))
                {
                    return;
                }
                unitPoint2 = dimensionOwnerDetail10.Points.First();
                if (unitPoint2.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                unitPoint2 = dimensionOwnerDetail10.Points.First();
                if (unitPoint2.IsEmpty)
                {
                    return;
                }
                flag2 = true;
            }
            if (!flag && !flag2)
            {
                return;
            }
            if (flag)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                dimensionOwnerDetail8.Points[0] = unitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail7))
                {
                    dimensionOwnerDetail7.Points[0] = unitPoint;
                }
            }
            if (flag2)
            {
                unitPoint2 = PointHelper.GetRotatedPoint(unitPoint2, referencePoint, degree);
                dimensionOwnerDetail10.Points[0] = unitPoint2;
                if (!IsNullOrEmpty(dimensionOwnerDetail9))
                {
                    dimensionOwnerDetail9.Points[0] = unitPoint2;
                }
            }
            MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
            Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
            Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
            Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
            DimensionObjects = GetAlignDimensionObjects(unitPoint, unitPoint2);
        }

        private List<IDrawObject> GetAlignDimensionObjects(UnitPoint startPoint, UnitPoint endPoint)
        {
            List<IDrawObject> list = new();
            OrderPointsAccordingToYValues(ref startPoint, ref endPoint);
            double num = LineHelper.LineAngle(startPoint, endPoint);
            double num2 = LineHelper.LineAngle(startPoint, MousePoint);
            int num3 = num.GreaterThanInP4(num2) ? (-90) : 90;
            double double_ = Math.Cos(ConversionHelper.DegressToRadians(90.0 - Math.Abs(num - num2))) * PointHelper.Distance(startPoint, MousePoint);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(startPoint, ConversionHelper.DegressToRadians(num + num3), double_, bool_0: false);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(endPoint, ConversionHelper.DegressToRadians(num + num3), double_, bool_0: false);
            double num4 = LineHelper.LineAngle(unitPoint, unitPoint2);
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(unitPoint, unitPoint2);
            string dimensionText = GetDimensionText(startPoint, endPoint);
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint startPoint2 = new(unitPoint_.X - dimensionTextBoundingBox.Width / 2.0, unitPoint_.Y + dimensionTextBoundingBox.Height / 2.0);
            double double_2 = dimensionTextBoundingBox.Width / 2.0 + 1.0 * CommonConstants.MMScan;
            UnitPoint unitPoint3 = HitUtil.LineEndpoint(unitPoint_, ConversionHelper.DegressToRadians(num4 + 180.0), double_2, bool_0: false);
            UnitPoint unitPoint4 = HitUtil.LineEndpoint(unitPoint_, ConversionHelper.DegressToRadians(num4), double_2, bool_0: false);
            double minBirdgeLineLength = GetMinBirdgeLineLength();
            if ((PointHelper.Distance(unitPoint, unitPoint2) < dimensionTextBoundingBox.Width + 2.0 * minBirdgeLineLength) ? true : false)
            {
                unitPoint3 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(num4 + 180.0), minBirdgeLineLength, bool_0: false);
                unitPoint4 = HitUtil.LineEndpoint(unitPoint2, ConversionHelper.DegressToRadians(num4), minBirdgeLineLength, bool_0: false);
                double num5 = 0.0;
                double num6 = LineHelper.LineAngle(unitPoint, unitPoint3);
                if (num6 != 0.0 && num6 != 180.0)
                {
                    if (num6 != 90.0 && num6 != 270.0 && (!(num6 > 0.0) || !(num6 < 90.0)) && (!(num6 > 270.0) || num6 >= 360.0))
                    {
                        if ((num6 > 90.0 && num6 < 180.0) || (num6 > 180.0 && num6 < 270.0))
                        {
                            num5 = 180.0;
                        }
                    }
                    else
                    {
                        num5 = 0.0;
                    }
                }
                else
                {
                    num5 = 90.0;
                }
                double dimensionTailLineLength = GetDimensionTailLineLength();
                UnitPoint p = HitUtil.LineEndpoint(unitPoint3, ConversionHelper.DegressToRadians(num5), dimensionTailLineLength, bool_0: false);
                list.Add(LineTool.GetLine(new LineParameter(unitPoint3, p)));
                if (num5 == 0.0)
                {
                    startPoint2 = new UnitPoint(p.X + dimensionTextBoundingBox.Height / 2.0, p.Y + dimensionTextBoundingBox.Height / 2.0);
                }
                else if (num5 == 180.0)
                {
                    startPoint2 = new UnitPoint(p.X - (dimensionTextBoundingBox.Width + dimensionTextBoundingBox.Height / 2.0), p.Y + dimensionTextBoundingBox.Height / 2.0);
                }
                else if (num5 == 90.0)
                {
                    startPoint2 = new UnitPoint(p.X - dimensionTextBoundingBox.Width / 2.0, p.Y + dimensionTextBoundingBox.Height + dimensionTextBoundingBox.Height / 2.0);
                }
            }
            List<UnitPoint> list2 = new();
            list2.Add(startPoint);
            list2.Add(unitPoint);
            list2.Add(unitPoint3);
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(list2));
            List<UnitPoint> list3 = new();
            list3.Add(endPoint);
            list3.Add(unitPoint2);
            list3.Add(unitPoint4);
            PolyLineTool polyLine2 = PolyLineTool.GetPolyLine(new PolyLineParameter(list3));
            list.Add(polyLine);
            list.Add(polyLine2);
            IDrawObject arrow = GetArrow(unitPoint, unitPoint3);
            IDrawObject arrow2 = GetArrow(unitPoint2, unitPoint4);
            list.Add(arrow);
            list.Add(arrow2);
            IDrawObject dimensionText2 = GetDimensionText(startPoint2, dimensionText);
            if (dimensionText2 != null)
            {
                list.Add(dimensionText2);
            }
            DimensionText = dimensionText;
            return list;
        }

        public override void AddOffset(UnitPoint offset)
        {
            base.AddOffset(offset);
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
        }

        public void UpdatedParameterForImportedDimension(IDrawObject targetObject1, IDrawObject targetObject2)
        {
            DimensionOwnerDetails = new List<DimensionOwnerDetail>
            {
                new(targetObject1, new List<UnitPoint> { Step1point }),
                new(targetObject2, new List<UnitPoint> { Step2point })
            };
            SetDimensionOwnerType(targetObject1);
            SetDimensionOwnerType(targetObject2);
            MousePoint = Step3point;
            DimensionObjects = GetDimensionObjects();
        }
    }
}
