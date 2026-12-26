using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ProtoBuf;
using Avalonia;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal sealed class AlignDimensionParameter : CompositeDimensionParameter
    {
        [ProtoMember(1)]
        public UnitPoint Step1point { get; set; }

        [ProtoMember(2)]
        public UnitPoint Step2point { get; set; }

        [ProtoMember(3)]
        public UnitPoint Step3point { get; set; }

        public AlignDimensionParameter(UnitPoint mousePoint, IDrawObject targetParentObject, IDrawObject? targetChildObject)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject, GetTargetPoints(targetParentObject, targetChildObject))
            ];
            SetDimensionOwnerType(targetParentObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, IDrawObject? targetObject, IDrawObject? otherTargetObject)
        {
            DimensionOwnerDetails =
            [
                new(targetObject, [targetPoint]),
                new(otherTargetObject, [otherTargetPoint])
            ];
            SetDimensionOwnerType(targetObject);
            SetDimensionOwnerType(otherTargetObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, List<IDrawObject> dimensionObjects)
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

        private AlignDimensionParameter(CommonEnums.DimensionOwnerType dimensionOwnerType, UnitPoint mousePoint, List<DimensionOwnerDetail>? dimensionData)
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
                return [];
            }
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    DimensionOwnerDetail? otherDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
                    if (otherDimensionOwnerDetail != null && !otherDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        UnitPoint startPoint = dimensionOwnerDetail.Points.First();
                        if (startPoint.IsEmpty)
                        {
                            return [];
                        }
                        UnitPoint endPoint = otherDimensionOwnerDetail.Points.First();
                        return endPoint.IsEmpty ? [] : GetAlignDimensionObjects(startPoint, endPoint);
                    }
                    return [];
                }
                return [];
            }
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                UnitPoint otherStartPoint = UnitPoint.Empty;
                UnitPoint otherEndPoint = UnitPoint.Empty;
                if (DimensionOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                    if (secondDimensionOwnerDetail == null || secondDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return [];
                    }
                    otherStartPoint = secondDimensionOwnerDetail.Points.First();
                    if (otherStartPoint.IsEmpty)
                    {
                        return [];
                    }
                    otherEndPoint = secondDimensionOwnerDetail.Points.Last();
                    if (otherEndPoint.IsEmpty)
                    {
                        return [];
                    }
                }
                else if (DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? thirdDimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                    if (thirdDimensionOwnerDetail == null || thirdDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return [];
                    }
                    DimensionOwnerDetail? fourthDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
                    if (fourthDimensionOwnerDetail == null || fourthDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        return [];
                    }
                    otherStartPoint = thirdDimensionOwnerDetail.Points.First();
                    if (otherStartPoint.IsEmpty)
                    {
                        return [];
                    }
                    otherEndPoint = fourthDimensionOwnerDetail.Points.First();
                    if (otherEndPoint.IsEmpty)
                    {
                        return [];
                    }
                }
                return GetAlignDimensionObjects(otherStartPoint, otherEndPoint);
            }
            DimensionOwnerDetail? fifthDimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            if (fifthDimensionOwnerDetail != null && !fifthDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                DimensionOwnerDetail? sixthDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
                if (sixthDimensionOwnerDetail != null && !sixthDimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    UnitPoint secondStartPoint = fifthDimensionOwnerDetail.Points.First();
                    if (secondStartPoint.IsEmpty)
                    {
                        return [];
                    }
                    UnitPoint secondEndPoint = sixthDimensionOwnerDetail.Points.First();
                    return secondEndPoint.IsEmpty ? [] : GetAlignDimensionObjects(secondStartPoint, secondEndPoint);
                }
                return [];
            }
            return [];
        }

        protected override string GetDimensionText(params UnitPoint[] targetPoints)
        {
            return Math.Round(Math.Abs(PointHelper.Distance(targetPoints.First(), targetPoints.Last())), 4).ToString(CultureInfo.CurrentCulture);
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
            UnitPoint otherEmpty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner && DimensionOwnerDetails.Count == 1)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    return;
                }
                empty = dimensionOwnerDetail.Points.First();
                if (!empty.IsEmpty)
                {
                    otherEmpty = dimensionOwnerDetail.Points.Last();
                    if (!otherEmpty.IsEmpty)
                    {
                        empty += offset;
                        dimensionOwnerDetail.Points[0] = empty;
                        otherEmpty += offset;
                        dimensionOwnerDetail.Points[^1] = otherEmpty;
                        MousePoint += offset;
                        Step1point += offset;
                        Step2point += offset;
                        Step3point += offset;
                        DimensionObjects = GetAlignDimensionObjects(empty, otherEmpty);
                    }
                }
                return;
            }
            DimensionOwnerDetail? otherDimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            if (otherDimensionOwnerDetail == null || otherDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            if (secondDimensionOwnerDetail == null || secondDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            empty = otherDimensionOwnerDetail.Points.First();
            if (empty.IsEmpty)
            {
                return;
            }
            otherEmpty = secondDimensionOwnerDetail.Points.First();
            if (otherEmpty.IsEmpty)
            {
                return;
            }
            bool flag = otherDimensionOwnerDetail.OwnerObject != null && otherDimensionOwnerDetail.OwnerObject.IsSelected;
            bool isEndOwned = secondDimensionOwnerDetail.OwnerObject != null && secondDimensionOwnerDetail.OwnerObject.IsSelected;
            if (!flag && !isEndOwned)
            {
                if (!moveForcefully)
                {
                    return;
                }
                flag = true;
                isEndOwned = true;
            }
            if (flag)
            {
                empty += offset;
                otherDimensionOwnerDetail.Points[0] = empty;
            }
            if (isEndOwned)
            {
                otherEmpty += offset;
                secondDimensionOwnerDetail.Points[0] = otherEmpty;
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            DimensionObjects = GetAlignDimensionObjects(empty, otherEmpty);
        }

        public override void MoveDimensionParameter(UnitPoint offset, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint endPoint = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                if (participatedOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
                    DimensionOwnerDetail? otherDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(otherDimensionOwnerDetail))
                    {
                        return;
                    }
                    unitPoint = otherDimensionOwnerDetail.Points.First();
                    if (unitPoint.IsEmpty)
                    {
                        return;
                    }
                    endPoint = otherDimensionOwnerDetail.Points.Last();
                    if (endPoint.IsEmpty)
                    {
                        return;
                    }
                    unitPoint += offset;
                    otherDimensionOwnerDetail.Points[0] = unitPoint;
                    endPoint += offset;
                    otherDimensionOwnerDetail.Points[^1] = endPoint;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = unitPoint;
                        dimensionOwnerDetail.Points[^1] = endPoint;
                    }
                }
                else if (participatedOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? secondDimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
                    DimensionOwnerDetail? thirdDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(thirdDimensionOwnerDetail))
                    {
                        thirdDimensionOwnerDetail = secondDimensionOwnerDetail;
                        if (IsNullOrEmpty(thirdDimensionOwnerDetail))
                        {
                            return;
                        }
                        unitPoint = thirdDimensionOwnerDetail.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        unitPoint = thirdDimensionOwnerDetail.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                        unitPoint += offset;
                        thirdDimensionOwnerDetail.Points[0] = unitPoint;
                        if (!IsNullOrEmpty(secondDimensionOwnerDetail))
                        {
                            secondDimensionOwnerDetail.Points[0] = unitPoint;
                        }
                    }
                    DimensionOwnerDetail? fourthDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
                    DimensionOwnerDetail? fifthDimensionOwnerDetail = participatedOwnerDetails.LastOrDefault();
                    if (IsNullOrEmpty(fifthDimensionOwnerDetail))
                    {
                        fifthDimensionOwnerDetail = fourthDimensionOwnerDetail;
                        if (IsNullOrEmpty(fifthDimensionOwnerDetail))
                        {
                            return;
                        }
                        endPoint = fifthDimensionOwnerDetail.Points.First();
                        if (endPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        endPoint = fifthDimensionOwnerDetail.Points.First();
                        if (endPoint.IsEmpty)
                        {
                            return;
                        }
                        endPoint += offset;
                        fifthDimensionOwnerDetail.Points[0] = endPoint;
                        if (!IsNullOrEmpty(fourthDimensionOwnerDetail))
                        {
                            fourthDimensionOwnerDetail.Points[0] = endPoint;
                        }
                    }
                }
                MousePoint += offset;
                Step1point += offset;
                Step2point += offset;
                Step3point += offset;
                DimensionObjects = GetAlignDimensionObjects(unitPoint, endPoint);
                return;
            }
            bool flag = false;
            bool isEndShared = false;
            DimensionOwnerDetail? sixthDimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? seventhDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(seventhDimensionOwnerDetail))
            {
                seventhDimensionOwnerDetail = sixthDimensionOwnerDetail;
                if (IsNullOrEmpty(seventhDimensionOwnerDetail))
                {
                    return;
                }
                unitPoint = seventhDimensionOwnerDetail.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                unitPoint = seventhDimensionOwnerDetail.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail? eighthDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? ninthDimensionOwnerDetail = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(ninthDimensionOwnerDetail))
            {
                ninthDimensionOwnerDetail = eighthDimensionOwnerDetail;
                if (IsNullOrEmpty(ninthDimensionOwnerDetail))
                {
                    return;
                }
                endPoint = ninthDimensionOwnerDetail.Points.First();
                if (endPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                endPoint = ninthDimensionOwnerDetail.Points.First();
                if (endPoint.IsEmpty)
                {
                    return;
                }
                isEndShared = true;
            }
            if (!flag && !isEndShared)
            {
                return;
            }
            if (flag)
            {
                unitPoint += offset;
                seventhDimensionOwnerDetail.Points[0] = unitPoint;
                if (!IsNullOrEmpty(sixthDimensionOwnerDetail))
                {
                    sixthDimensionOwnerDetail.Points[0] = unitPoint;
                }
            }
            if (isEndShared)
            {
                endPoint += offset;
                ninthDimensionOwnerDetail.Points[0] = endPoint;
                if (!IsNullOrEmpty(eighthDimensionOwnerDetail))
                {
                    eighthDimensionOwnerDetail.Points[0] = endPoint;
                }
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            DimensionObjects = GetAlignDimensionObjects(unitPoint, endPoint);
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || DimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }

            UnitPoint empty;
            UnitPoint otherEmpty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner && DimensionOwnerDetails.Count == 1)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    return;
                }
                empty = dimensionOwnerDetail.Points.First();
                if (!empty.IsEmpty)
                {
                    otherEmpty = dimensionOwnerDetail.Points.Last();
                    if (!otherEmpty.IsEmpty)
                    {
                        empty = PointHelper.GetRotatedPoint(empty, referencePoint, degree);
                        dimensionOwnerDetail.Points[0] = empty;
                        otherEmpty = PointHelper.GetRotatedPoint(otherEmpty, referencePoint, degree);
                        dimensionOwnerDetail.Points[^1] = otherEmpty;
                        MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                        Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                        Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                        Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                        DimensionObjects = GetAlignDimensionObjects(empty, otherEmpty);
                    }
                }
                return;
            }
            DimensionOwnerDetail? otherDimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            if (otherDimensionOwnerDetail == null || otherDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            if (secondDimensionOwnerDetail == null || secondDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            empty = otherDimensionOwnerDetail.Points.First();
            if (empty.IsEmpty)
            {
                return;
            }
            otherEmpty = secondDimensionOwnerDetail.Points.First();
            if (otherEmpty.IsEmpty)
            {
                return;
            }
            bool flag = otherDimensionOwnerDetail.OwnerObject != null && otherDimensionOwnerDetail.OwnerObject.IsSelected;
            bool isEndOwned = secondDimensionOwnerDetail.OwnerObject != null && secondDimensionOwnerDetail.OwnerObject.IsSelected;
            if (flag || isEndOwned)
            {
                if (flag)
                {
                    empty = PointHelper.GetRotatedPoint(empty, referencePoint, degree);
                    otherDimensionOwnerDetail.Points[0] = empty;
                }
                if (isEndOwned)
                {
                    otherEmpty = PointHelper.GetRotatedPoint(otherEmpty, referencePoint, degree);
                    secondDimensionOwnerDetail.Points[0] = otherEmpty;
                }
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                DimensionObjects = GetAlignDimensionObjects(empty, otherEmpty);
            }
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                if ((DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).Count == 1)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail? otherDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(otherDimensionOwnerDetail))
                    {
                        return;
                    }
                    unitPoint = otherDimensionOwnerDetail.Points.First();
                    if (unitPoint.IsEmpty)
                    {
                        return;
                    }
                    otherUnitPoint = otherDimensionOwnerDetail.Points.Last();
                    if (otherUnitPoint.IsEmpty)
                    {
                        return;
                    }
                    unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                    otherDimensionOwnerDetail.Points[0] = unitPoint;
                    otherUnitPoint = PointHelper.GetRotatedPoint(otherUnitPoint, referencePoint, degree);
                    otherDimensionOwnerDetail.Points[^1] = otherUnitPoint;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = unitPoint;
                        dimensionOwnerDetail.Points[otherDimensionOwnerDetail.Points.Count - 1] = otherUnitPoint;
                    }
                }
                else if (DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail? thirdDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(thirdDimensionOwnerDetail))
                    {
                        thirdDimensionOwnerDetail = secondDimensionOwnerDetail;
                        if (IsNullOrEmpty(thirdDimensionOwnerDetail))
                        {
                            return;
                        }
                        unitPoint = thirdDimensionOwnerDetail.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        unitPoint = thirdDimensionOwnerDetail.Points.First();
                        if (unitPoint.IsEmpty)
                        {
                            return;
                        }
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                        thirdDimensionOwnerDetail.Points[0] = unitPoint;
                        if (!IsNullOrEmpty(secondDimensionOwnerDetail))
                        {
                            secondDimensionOwnerDetail.Points[0] = unitPoint;
                        }
                    }
                    DimensionOwnerDetail? fourthDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
                    DimensionOwnerDetail? fifthDimensionOwnerDetail = participatedOwnerDetails.LastOrDefault();
                    if (IsNullOrEmpty(fifthDimensionOwnerDetail))
                    {
                        fifthDimensionOwnerDetail = fourthDimensionOwnerDetail;
                        if (IsNullOrEmpty(fifthDimensionOwnerDetail))
                        {
                            return;
                        }
                        otherUnitPoint = fifthDimensionOwnerDetail.Points.First();
                        if (otherUnitPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        otherUnitPoint = fifthDimensionOwnerDetail.Points.First();
                        if (otherUnitPoint.IsEmpty)
                        {
                            return;
                        }
                        otherUnitPoint = PointHelper.GetRotatedPoint(otherUnitPoint, referencePoint, degree);
                        fifthDimensionOwnerDetail.Points[0] = otherUnitPoint;
                        if (!IsNullOrEmpty(fourthDimensionOwnerDetail))
                        {
                            fourthDimensionOwnerDetail.Points[0] = otherUnitPoint;
                        }
                    }
                }
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                DimensionObjects = GetAlignDimensionObjects(unitPoint, otherUnitPoint);
                return;
            }
            bool flag = false;
            bool isEndShared = false;
            DimensionOwnerDetail? sixthDimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? seventhDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(seventhDimensionOwnerDetail))
            {
                seventhDimensionOwnerDetail = sixthDimensionOwnerDetail;
                if (IsNullOrEmpty(seventhDimensionOwnerDetail))
                {
                    return;
                }
                unitPoint = seventhDimensionOwnerDetail.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                unitPoint = seventhDimensionOwnerDetail.Points.First();
                if (unitPoint.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail? eighthDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? ninthDimensionOwnerDetail = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(ninthDimensionOwnerDetail))
            {
                ninthDimensionOwnerDetail = eighthDimensionOwnerDetail;
                if (IsNullOrEmpty(ninthDimensionOwnerDetail))
                {
                    return;
                }
                otherUnitPoint = ninthDimensionOwnerDetail.Points.First();
                if (otherUnitPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                otherUnitPoint = ninthDimensionOwnerDetail.Points.First();
                if (otherUnitPoint.IsEmpty)
                {
                    return;
                }
                isEndShared = true;
            }
            if (!flag && !isEndShared)
            {
                return;
            }
            if (flag)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                seventhDimensionOwnerDetail.Points[0] = unitPoint;
                if (!IsNullOrEmpty(sixthDimensionOwnerDetail))
                {
                    sixthDimensionOwnerDetail.Points[0] = unitPoint;
                }
            }
            if (isEndShared)
            {
                otherUnitPoint = PointHelper.GetRotatedPoint(otherUnitPoint, referencePoint, degree);
                ninthDimensionOwnerDetail.Points[0] = otherUnitPoint;
                if (!IsNullOrEmpty(eighthDimensionOwnerDetail))
                {
                    eighthDimensionOwnerDetail.Points[0] = otherUnitPoint;
                }
            }
            MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
            Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
            Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
            Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
            DimensionObjects = GetAlignDimensionObjects(unitPoint, otherUnitPoint);
        }

        private List<IDrawObject> GetAlignDimensionObjects(UnitPoint startPoint, UnitPoint endPoint)
        {
            List<IDrawObject> list = [];
            OrderPointsAccordingToYValues(ref startPoint, ref endPoint);
            double num = LineHelper.LineAngle(startPoint, endPoint);
            double mouseAngle = LineHelper.LineAngle(startPoint, MousePoint);
            int offsetSign = num.GreaterThanInP4(mouseAngle) ? (-90) : 90;
            double length = Math.Cos(ConversionHelper.DegressToRadians(90.0 - Math.Abs(num - mouseAngle))) * PointHelper.Distance(startPoint, MousePoint);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(startPoint, ConversionHelper.DegressToRadians(num + offsetSign), length, roundToWhole: false);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(endPoint, ConversionHelper.DegressToRadians(num + offsetSign), length, roundToWhole: false);
            double dimensionAngle = LineHelper.LineAngle(unitPoint, otherUnitPoint);
            UnitPoint textCenter = LineHelper.LineMidpoint(unitPoint, otherUnitPoint);
            string dimensionText = GetDimensionText(startPoint, endPoint);
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint otherStartPoint = new(textCenter.X - (dimensionTextBoundingBox.Width / 2.0), textCenter.Y + (dimensionTextBoundingBox.Height / 2.0));
            double offsetBy = (dimensionTextBoundingBox.Width / 2.0) + (1.0 * CommonConstants.MMScan);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpoint(textCenter, ConversionHelper.DegressToRadians(dimensionAngle + 180.0), offsetBy, isRounded: false);
            UnitPoint anotherPoint = HitUtil.LineEndpoint(textCenter, ConversionHelper.DegressToRadians(dimensionAngle), offsetBy, isRounded: false);
            double minBirdgeLineLength = GetMinBirdgeLineLength();
            if (PointHelper.Distance(unitPoint, otherUnitPoint) < dimensionTextBoundingBox.Width + (2.0 * minBirdgeLineLength))
            {
                thirdUnitPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(dimensionAngle + 180.0), minBirdgeLineLength, isRounded: false);
                anotherPoint = HitUtil.LineEndpoint(otherUnitPoint, ConversionHelper.DegressToRadians(dimensionAngle), minBirdgeLineLength, isRounded: false);
                double textRotation = 0.0;
                double extensionAngle = LineHelper.LineAngle(unitPoint, thirdUnitPoint);
                if (extensionAngle is not 0.0 and not 180.0)
                {
                    if (extensionAngle is not 90.0 and not 270.0 and (<= 0.0 or >= 90.0) and (<= 270.0 or >= 360.0))
                    {
                        if (extensionAngle is (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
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
                double dimensionTailLineLength = GetDimensionTailLineLength();
                UnitPoint p = HitUtil.LineEndpoint(thirdUnitPoint, ConversionHelper.DegressToRadians(textRotation), dimensionTailLineLength, isRounded: false);
                list.Add(LineTool.GetLine(new LineParameter(thirdUnitPoint, p)));
                if (textRotation == 0.0)
                {
                    otherStartPoint = new UnitPoint(p.X + (dimensionTextBoundingBox.Height / 2.0), p.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (textRotation == 180.0)
                {
                    otherStartPoint = new UnitPoint(p.X - (dimensionTextBoundingBox.Width + (dimensionTextBoundingBox.Height / 2.0)), p.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (textRotation == 90.0)
                {
                    otherStartPoint = new UnitPoint(p.X - (dimensionTextBoundingBox.Width / 2.0), p.Y + dimensionTextBoundingBox.Height + (dimensionTextBoundingBox.Height / 2.0));
                }
            }
            List<UnitPoint> points = [startPoint, unitPoint, thirdUnitPoint];
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(points));
            List<UnitPoint> unitPoints = [endPoint, otherUnitPoint, anotherPoint];
            PolyLineTool otherPolyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(unitPoints));
            list.Add(polyLine);
            list.Add(otherPolyLine);
            IDrawObject arrow = GetArrow(unitPoint, thirdUnitPoint);
            IDrawObject otherArrow = GetArrow(otherUnitPoint, anotherPoint);
            list.Add(arrow);
            list.Add(otherArrow);
            IDrawObject otherDimensionText = GetDimensionText(otherStartPoint, dimensionText);
            if (otherDimensionText != null)
            {
                list.Add(otherDimensionText);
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

        public void UpdatedParameterForImportedDimension(IDrawObject? targetObject, IDrawObject? otherTargetObject)
        {
            DimensionOwnerDetails =
            [
                new(targetObject, [Step1point]),
                new(otherTargetObject, [Step2point])
            ];
            SetDimensionOwnerType(targetObject);
            SetDimensionOwnerType(otherTargetObject);
            MousePoint = Step3point;
            DimensionObjects = GetDimensionObjects();
        }
    }
}
