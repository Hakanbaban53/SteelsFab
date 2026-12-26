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

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, IDrawObject? targetObject1, IDrawObject? targetObject2)
        {
            DimensionOwnerDetails =
            [
                new(targetObject1, [targetPoint1]),
                new(targetObject2, [targetPoint2])
            ];
            SetDimensionOwnerType(targetObject1);
            SetDimensionOwnerType(targetObject2);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public AlignDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, List<IDrawObject> dimensionObjects)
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
                    DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail2 != null && !dimensionOwnerDetail2.Points.IsNullOrEmpty())
                    {
                        UnitPoint startPoint = dimensionOwnerDetail.Points.First();
                        if (startPoint.IsEmpty)
                        {
                            return [];
                        }
                        UnitPoint endPoint = dimensionOwnerDetail2.Points.First();
                        return endPoint.IsEmpty ? [] : GetAlignDimensionObjects(startPoint, endPoint);
                    }
                    return [];
                }
                return [];
            }
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                UnitPoint startPoint2 = UnitPoint.Empty;
                UnitPoint endPoint2 = UnitPoint.Empty;
                if (DimensionOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail3 == null || dimensionOwnerDetail3.Points.IsNullOrEmpty())
                    {
                        return [];
                    }
                    startPoint2 = dimensionOwnerDetail3.Points.First();
                    if (startPoint2.IsEmpty)
                    {
                        return [];
                    }
                    endPoint2 = dimensionOwnerDetail3.Points.Last();
                    if (endPoint2.IsEmpty)
                    {
                        return [];
                    }
                }
                else if (DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail4 = DimensionOwnerDetails.FirstOrDefault();
                    if (dimensionOwnerDetail4 == null || dimensionOwnerDetail4.Points.IsNullOrEmpty())
                    {
                        return [];
                    }
                    DimensionOwnerDetail? dimensionOwnerDetail5 = DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail5 == null || dimensionOwnerDetail5.Points.IsNullOrEmpty())
                    {
                        return [];
                    }
                    startPoint2 = dimensionOwnerDetail4.Points.First();
                    if (startPoint2.IsEmpty)
                    {
                        return [];
                    }
                    endPoint2 = dimensionOwnerDetail5.Points.First();
                    if (endPoint2.IsEmpty)
                    {
                        return [];
                    }
                }
                return GetAlignDimensionObjects(startPoint2, endPoint2);
            }
            DimensionOwnerDetail? dimensionOwnerDetail6 = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail6 != null && !dimensionOwnerDetail6.Points.IsNullOrEmpty())
            {
                DimensionOwnerDetail? dimensionOwnerDetail7 = DimensionOwnerDetails.LastOrDefault();
                if (dimensionOwnerDetail7 != null && !dimensionOwnerDetail7.Points.IsNullOrEmpty())
                {
                    UnitPoint startPoint3 = dimensionOwnerDetail6.Points.First();
                    if (startPoint3.IsEmpty)
                    {
                        return [];
                    }
                    UnitPoint endPoint3 = dimensionOwnerDetail7.Points.First();
                    return endPoint3.IsEmpty ? [] : GetAlignDimensionObjects(startPoint3, endPoint3);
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
            UnitPoint empty2;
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
                    empty2 = dimensionOwnerDetail.Points.Last();
                    if (!empty2.IsEmpty)
                    {
                        empty += offset;
                        dimensionOwnerDetail.Points[0] = empty;
                        empty2 += offset;
                        dimensionOwnerDetail.Points[^1] = empty2;
                        MousePoint += offset;
                        Step1point += offset;
                        Step2point += offset;
                        Step3point += offset;
                        DimensionObjects = GetAlignDimensionObjects(empty, empty2);
                    }
                }
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail2 == null || dimensionOwnerDetail2.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionOwnerDetails.LastOrDefault();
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
            bool isEndOwned = dimensionOwnerDetail3.OwnerObject != null && dimensionOwnerDetail3.OwnerObject.IsSelected;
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
                dimensionOwnerDetail2.Points[0] = empty;
            }
            if (isEndOwned)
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
            UnitPoint endPoint = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                if (participatedOwnerDetails.Count == 1)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
                    DimensionOwnerDetail? dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail2))
                    {
                        return;
                    }
                    unitPoint = dimensionOwnerDetail2.Points.First();
                    if (unitPoint.IsEmpty)
                    {
                        return;
                    }
                    endPoint = dimensionOwnerDetail2.Points.Last();
                    if (endPoint.IsEmpty)
                    {
                        return;
                    }
                    unitPoint += offset;
                    dimensionOwnerDetail2.Points[0] = unitPoint;
                    endPoint += offset;
                    dimensionOwnerDetail2.Points[^1] = endPoint;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = unitPoint;
                        dimensionOwnerDetail.Points[^1] = endPoint;
                    }
                }
                else if (participatedOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail3 = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
                    DimensionOwnerDetail? dimensionOwnerDetail4 = participatedOwnerDetails.FirstOrDefault();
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
                    DimensionOwnerDetail? dimensionOwnerDetail5 = DimensionOwnerDetails.LastOrDefault();
                    DimensionOwnerDetail? dimensionOwnerDetail6 = participatedOwnerDetails.LastOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail6))
                    {
                        dimensionOwnerDetail6 = dimensionOwnerDetail5;
                        if (IsNullOrEmpty(dimensionOwnerDetail6))
                        {
                            return;
                        }
                        endPoint = dimensionOwnerDetail6.Points.First();
                        if (endPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        endPoint = dimensionOwnerDetail6.Points.First();
                        if (endPoint.IsEmpty)
                        {
                            return;
                        }
                        endPoint += offset;
                        dimensionOwnerDetail6.Points[0] = endPoint;
                        if (!IsNullOrEmpty(dimensionOwnerDetail5))
                        {
                            dimensionOwnerDetail5.Points[0] = endPoint;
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
            DimensionOwnerDetail? dimensionOwnerDetail7 = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail8 = participatedOwnerDetails.FirstOrDefault();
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
            DimensionOwnerDetail? dimensionOwnerDetail9 = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail10 = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail10))
            {
                dimensionOwnerDetail10 = dimensionOwnerDetail9;
                if (IsNullOrEmpty(dimensionOwnerDetail10))
                {
                    return;
                }
                endPoint = dimensionOwnerDetail10.Points.First();
                if (endPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                endPoint = dimensionOwnerDetail10.Points.First();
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
                dimensionOwnerDetail8.Points[0] = unitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail7))
                {
                    dimensionOwnerDetail7.Points[0] = unitPoint;
                }
            }
            if (isEndShared)
            {
                endPoint += offset;
                dimensionOwnerDetail10.Points[0] = endPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail9))
                {
                    dimensionOwnerDetail9.Points[0] = endPoint;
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
            UnitPoint empty2;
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
                    empty2 = dimensionOwnerDetail.Points.Last();
                    if (!empty2.IsEmpty)
                    {
                        empty = PointHelper.GetRotatedPoint(empty, referencePoint, degree);
                        dimensionOwnerDetail.Points[0] = empty;
                        empty2 = PointHelper.GetRotatedPoint(empty2, referencePoint, degree);
                        dimensionOwnerDetail.Points[^1] = empty2;
                        MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                        Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                        Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                        Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                        DimensionObjects = GetAlignDimensionObjects(empty, empty2);
                    }
                }
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail2 == null || dimensionOwnerDetail2.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionOwnerDetails.LastOrDefault();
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
            bool isEndOwned = dimensionOwnerDetail3.OwnerObject != null && dimensionOwnerDetail3.OwnerObject.IsSelected;
            if (flag || isEndOwned)
            {
                if (flag)
                {
                    empty = PointHelper.GetRotatedPoint(empty, referencePoint, degree);
                    dimensionOwnerDetail2.Points[0] = empty;
                }
                if (isEndOwned)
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
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                if ((DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).Count == 1)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail? dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail2))
                    {
                        return;
                    }
                    unitPoint = dimensionOwnerDetail2.Points.First();
                    if (unitPoint.IsEmpty)
                    {
                        return;
                    }
                    otherUnitPoint = dimensionOwnerDetail2.Points.Last();
                    if (otherUnitPoint.IsEmpty)
                    {
                        return;
                    }
                    unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                    dimensionOwnerDetail2.Points[0] = unitPoint;
                    otherUnitPoint = PointHelper.GetRotatedPoint(otherUnitPoint, referencePoint, degree);
                    dimensionOwnerDetail2.Points[^1] = otherUnitPoint;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = unitPoint;
                        dimensionOwnerDetail.Points[dimensionOwnerDetail2.Points.Count - 1] = otherUnitPoint;
                    }
                }
                else if (DimensionOwnerDetails.Count == 2)
                {
                    DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionOwnerDetails.FirstOrDefault();
                    DimensionOwnerDetail? dimensionOwnerDetail4 = participatedOwnerDetails.FirstOrDefault();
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
                    DimensionOwnerDetail? dimensionOwnerDetail5 = DimensionOwnerDetails.LastOrDefault();
                    DimensionOwnerDetail? dimensionOwnerDetail6 = participatedOwnerDetails.LastOrDefault();
                    if (IsNullOrEmpty(dimensionOwnerDetail6))
                    {
                        dimensionOwnerDetail6 = dimensionOwnerDetail5;
                        if (IsNullOrEmpty(dimensionOwnerDetail6))
                        {
                            return;
                        }
                        otherUnitPoint = dimensionOwnerDetail6.Points.First();
                        if (otherUnitPoint.IsEmpty)
                        {
                            return;
                        }
                    }
                    else
                    {
                        otherUnitPoint = dimensionOwnerDetail6.Points.First();
                        if (otherUnitPoint.IsEmpty)
                        {
                            return;
                        }
                        otherUnitPoint = PointHelper.GetRotatedPoint(otherUnitPoint, referencePoint, degree);
                        dimensionOwnerDetail6.Points[0] = otherUnitPoint;
                        if (!IsNullOrEmpty(dimensionOwnerDetail5))
                        {
                            dimensionOwnerDetail5.Points[0] = otherUnitPoint;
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
            DimensionOwnerDetail? dimensionOwnerDetail7 = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail8 = participatedOwnerDetails.FirstOrDefault();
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
            DimensionOwnerDetail? dimensionOwnerDetail9 = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail10 = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail10))
            {
                dimensionOwnerDetail10 = dimensionOwnerDetail9;
                if (IsNullOrEmpty(dimensionOwnerDetail10))
                {
                    return;
                }
                otherUnitPoint = dimensionOwnerDetail10.Points.First();
                if (otherUnitPoint.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                otherUnitPoint = dimensionOwnerDetail10.Points.First();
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
                dimensionOwnerDetail8.Points[0] = unitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail7))
                {
                    dimensionOwnerDetail7.Points[0] = unitPoint;
                }
            }
            if (isEndShared)
            {
                otherUnitPoint = PointHelper.GetRotatedPoint(otherUnitPoint, referencePoint, degree);
                dimensionOwnerDetail10.Points[0] = otherUnitPoint;
                if (!IsNullOrEmpty(dimensionOwnerDetail9))
                {
                    dimensionOwnerDetail9.Points[0] = otherUnitPoint;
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
            UnitPoint startPoint2 = new(textCenter.X - (dimensionTextBoundingBox.Width / 2.0), textCenter.Y + (dimensionTextBoundingBox.Height / 2.0));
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
                    startPoint2 = new UnitPoint(p.X + (dimensionTextBoundingBox.Height / 2.0), p.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (textRotation == 180.0)
                {
                    startPoint2 = new UnitPoint(p.X - (dimensionTextBoundingBox.Width + (dimensionTextBoundingBox.Height / 2.0)), p.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (textRotation == 90.0)
                {
                    startPoint2 = new UnitPoint(p.X - (dimensionTextBoundingBox.Width / 2.0), p.Y + dimensionTextBoundingBox.Height + (dimensionTextBoundingBox.Height / 2.0));
                }
            }
            List<UnitPoint> points = [startPoint, unitPoint, thirdUnitPoint];
            PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(points));
            List<UnitPoint> unitPoints = [endPoint, otherUnitPoint, anotherPoint];
            PolyLineTool polyLine2 = PolyLineTool.GetPolyLine(new PolyLineParameter(unitPoints));
            list.Add(polyLine);
            list.Add(polyLine2);
            IDrawObject arrow = GetArrow(unitPoint, thirdUnitPoint);
            IDrawObject arrow2 = GetArrow(otherUnitPoint, anotherPoint);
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

        public void UpdatedParameterForImportedDimension(IDrawObject? targetObject1, IDrawObject? targetObject2)
        {
            DimensionOwnerDetails =
            [
                new(targetObject1, [Step1point]),
                new(targetObject2, [Step2point])
            ];
            SetDimensionOwnerType(targetObject1);
            SetDimensionOwnerType(targetObject2);
            MousePoint = Step3point;
            DimensionObjects = GetDimensionObjects();
        }
    }
}
