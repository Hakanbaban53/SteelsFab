using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>What horizontal, vertical and aligned dimensions share; they differ in the direction they measure.</summary>
    internal abstract class AxisDimensionParameter : CompositeDimensionParameter
    {
        // Declared here, stored by the sealed classes: saved drawings name the members there.
        public abstract UnitPoint Step1point { get; set; }

        public abstract UnitPoint Step2point { get; set; }

        public abstract UnitPoint Step3point { get; set; }

        protected abstract List<IDrawObject> GetAxisDimensionObjects(UnitPoint startPoint, UnitPoint endPoint);

        protected abstract AxisDimensionParameter CreateCopy();

        protected void AttachToObject(UnitPoint mousePoint, IDrawObject targetParentObject, IDrawObject? targetChildObject)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject, GetTargetPoints(targetParentObject, targetChildObject))
            ];
            SetDimensionOwnerType(targetParentObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        protected void AttachToPoints(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, IDrawObject? targetObject, IDrawObject? otherTargetObject)
        {
            DimensionOwnerDetails = targetObject != null && targetObject == otherTargetObject
                ? [new(targetObject, [targetPoint, otherTargetPoint])]
                : [new(targetObject, [targetPoint]), new(otherTargetObject, [otherTargetPoint])];
            SetDimensionOwnerType(targetObject);
            SetDimensionOwnerType(otherTargetObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        protected void UsePoints(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, List<IDrawObject> dimensionObjects)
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

        protected void Restore(CommonEnums.DimensionOwnerType dimensionOwnerType, UnitPoint mousePoint, List<DimensionOwnerDetail>? dimensionData)
        {
            MousePoint = mousePoint;
            DimensionOwnerType = dimensionOwnerType;
            DimensionOwnerDetails = dimensionData;
            DimensionObjects = GetDimensionObjects();
        }

        public void UpdatedParameterForImportedDimension(IDrawObject? targetObject, IDrawObject? otherTargetObject)
        {
            AttachToPoints(Step3point, Step1point, Step2point, targetObject, otherTargetObject);
        }

        public override IShapeParameter CloneParameter()
        {
            AxisDimensionParameter copy = CreateCopy();
            CloneExtraPropertiesTo(copy);
            copy.Step1point = Step1point;
            copy.Step2point = Step2point;
            copy.Step3point = Step3point;
            return copy;
        }

        protected override List<IDrawObject> GetDimensionObjects()
        {
            if (DimensionOwnerDetails.IsNullOrEmpty())
            {
                return [];
            }
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner)
            {
                DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails.First();
                if (dimensionOwnerDetail != null && !dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    DimensionOwnerDetail otherDimensionOwnerDetail = DimensionOwnerDetails.Last();
                    if (otherDimensionOwnerDetail != null && !otherDimensionOwnerDetail.Points.IsNullOrEmpty())
                    {
                        UnitPoint startPoint = dimensionOwnerDetail.Points.First();
                        if (startPoint.IsEmpty)
                        {
                            return [];
                        }
                        UnitPoint endPoint = otherDimensionOwnerDetail.Points.First();
                        return endPoint.IsEmpty ? [] : GetAxisDimensionObjects(startPoint, endPoint);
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
                return GetAxisDimensionObjects(otherStartPoint, otherEndPoint);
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
                    return secondEndPoint.IsEmpty ? [] : GetAxisDimensionObjects(secondStartPoint, secondEndPoint);
                }
                return [];
            }
            return [];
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
                        DimensionObjects = GetAxisDimensionObjects(empty, otherEmpty);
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
            DimensionObjects = GetAxisDimensionObjects(empty, otherEmpty);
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
                DimensionObjects = GetAxisDimensionObjects(unitPoint, endPoint);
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
            DimensionObjects = GetAxisDimensionObjects(unitPoint, endPoint);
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
                        DimensionObjects = GetAxisDimensionObjects(empty, otherEmpty);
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
                DimensionObjects = GetAxisDimensionObjects(empty, otherEmpty);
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
                DimensionObjects = GetAxisDimensionObjects(unitPoint, otherUnitPoint);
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
            DimensionObjects = GetAxisDimensionObjects(unitPoint, otherUnitPoint);
        }

        public override void AddOffset(UnitPoint offset)
        {
            base.AddOffset(offset);
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
        }
    }
}
