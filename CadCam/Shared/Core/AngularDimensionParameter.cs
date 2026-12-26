using SteelsFab.CadCam.Shared.ImportExport;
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
    internal sealed class AngularDimensionParameter : CompositeDimensionParameter
    {
        private class LineData(bool isOppositeLine, int number, double angle)
        {
            public bool IsOppositeLine = isOppositeLine;

            public int Number = number;

            public double Angle = angle;
        }

        [ProtoMember(1)]
        [LegacyName("_OldIntersectionPoint")]
        private UnitPoint OldIntersectionPoint { get; set; }

        [ProtoMember(2)]
        [LegacyName("_OldDimensionCurveRadius")]
        private double OldDimensionCurveRadius { get; set; }

        [ProtoMember(3)]
        [LegacyName("_ArcCenterPoint")]
        private UnitPoint AngularArcCenterPoint { get; set; }

        [ProtoMember(4)]
        public UnitPoint Step1point { get; set; }

        [ProtoMember(5)]
        public UnitPoint Step2point { get; set; }

        [ProtoMember(6)]
        public UnitPoint Step3point { get; set; }

        public AngularDimensionParameter(UnitPoint mousePoint, IDrawObject targetParentObject, IDrawObject? targetChildObject, IDrawObject otherTargetParentObject, IDrawObject? otherTargetChildObject)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject, GetTargetPoints(targetParentObject, targetChildObject)),
                new(otherTargetParentObject, GetTargetPoints(otherTargetParentObject, otherTargetChildObject))
            ];
            SetDimensionOwnerType(targetParentObject);
            SetDimensionOwnerType(otherTargetParentObject);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public AngularDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint, UnitPoint otherTargetPoint, List<IDrawObject> dimensionObjects)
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

        private AngularDimensionParameter(CommonEnums.DimensionOwnerType dimensionOwnerType, UnitPoint mousePoint, List<DimensionOwnerDetail>? dimensionData)
        {
            MousePoint = mousePoint;
            DimensionOwnerType = dimensionOwnerType;
            DimensionOwnerDetails = dimensionData;
            DimensionObjects = GetDimensionObjects();
        }

        protected override List<IDrawObject> GetDimensionObjects()
        {
            if (DimensionOwnerType != CommonEnums.DimensionOwnerType.NoOwner && !DimensionOwnerDetails.IsNullOrEmpty())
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
                        UnitPoint endPoint = dimensionOwnerDetail.Points.Last();
                        if (endPoint.IsEmpty)
                        {
                            return [];
                        }
                        UnitPoint otherStartPoint = otherDimensionOwnerDetail.Points.First();
                        if (otherStartPoint.IsEmpty)
                        {
                            return [];
                        }
                        UnitPoint otherEndPoint = otherDimensionOwnerDetail.Points.Last();
                        return otherEndPoint.IsEmpty ? [] : GetAngularDimensionObjects(startPoint, endPoint, otherStartPoint, otherEndPoint);
                    }
                    return [];
                }
                return [];
            }
            return [];
        }

        private static string GetDimensionText(double startAngle, double endAngle)
        {
            endAngle = (endAngle < startAngle) ? (endAngle + 360.0) : endAngle;
            double num = Math.Round(Math.Abs(startAngle - endAngle), 0);
            return $"{num} {'°'}";
        }

        public override IShapeParameter CloneParameter()
        {
            AngularDimensionParameter angularDimensionParameter = new(DimensionOwnerType, MousePoint, CloneDimensionOwnerDetails());
            CloneExtraPropertiesTo(angularDimensionParameter);
            angularDimensionParameter.Step1point = Step1point;
            angularDimensionParameter.Step2point = Step2point;
            angularDimensionParameter.Step3point = Step3point;
            return angularDimensionParameter;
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
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
                if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    return;
                }
                DimensionOwnerDetail? otherDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
                if (otherDimensionOwnerDetail == null || otherDimensionOwnerDetail.Points.IsNullOrEmpty())
                {
                    return;
                }
                UnitPoint targetPoint = dimensionOwnerDetail.Points.First();
                if (targetPoint.IsEmpty)
                {
                    return;
                }
                UnitPoint otherTargetPoint = dimensionOwnerDetail.Points.Last();
                if (otherTargetPoint.IsEmpty)
                {
                    return;
                }
                UnitPoint secondTargetPoint = otherDimensionOwnerDetail.Points.First();
                if (secondTargetPoint.IsEmpty)
                {
                    return;
                }
                UnitPoint thirdTargetPoint = otherDimensionOwnerDetail.Points.Last();
                if (!thirdTargetPoint.IsEmpty)
                {
                    targetPoint += offset;
                    dimensionOwnerDetail.Points[0] = targetPoint;
                    otherTargetPoint += offset;
                    dimensionOwnerDetail.Points[^1] = otherTargetPoint;
                    secondTargetPoint += offset;
                    otherDimensionOwnerDetail.Points[0] = secondTargetPoint;
                    thirdTargetPoint += offset;
                    otherDimensionOwnerDetail.Points[^1] = thirdTargetPoint;
                    Step1point += offset;
                    Step2point += offset;
                    Step3point += offset;
                    MousePoint += offset;
                    OrderPointsAccordingToYValues(ref targetPoint, ref otherTargetPoint);
                    OrderPointsAccordingToYValues(ref secondTargetPoint, ref thirdTargetPoint);
                    UnitPoint intersectionPoint = GetIntersectionPoint(targetPoint, otherTargetPoint, secondTargetPoint, thirdTargetPoint);
                    if (!intersectionPoint.IsEmpty)
                    {
                        OldIntersectionPoint = intersectionPoint;
                        SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref targetPoint, ref otherTargetPoint);
                        SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref secondTargetPoint, ref thirdTargetPoint);
                        DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, intersectionPoint, targetPoint, otherTargetPoint, secondTargetPoint, thirdTargetPoint);
                    }
                }
                return;
            }
            DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            if (secondDimensionOwnerDetail == null || secondDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? thirdDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            if (thirdDimensionOwnerDetail == null || thirdDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint fourthTargetPoint = secondDimensionOwnerDetail.Points.First();
            if (fourthTargetPoint.IsEmpty)
            {
                return;
            }
            UnitPoint fifthTargetPoint = secondDimensionOwnerDetail.Points.Last();
            if (fifthTargetPoint.IsEmpty)
            {
                return;
            }
            UnitPoint sixthTargetPoint = thirdDimensionOwnerDetail.Points.First();
            if (sixthTargetPoint.IsEmpty)
            {
                return;
            }
            UnitPoint seventhTargetPoint = thirdDimensionOwnerDetail.Points.Last();
            if (seventhTargetPoint.IsEmpty)
            {
                return;
            }
            bool flag = secondDimensionOwnerDetail.OwnerObject != null && secondDimensionOwnerDetail.OwnerObject.IsSelected;
            bool isEndOwned = thirdDimensionOwnerDetail.OwnerObject != null && thirdDimensionOwnerDetail.OwnerObject.IsSelected;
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
                fourthTargetPoint += offset;
                secondDimensionOwnerDetail.Points[0] = fourthTargetPoint;
                fifthTargetPoint += offset;
                secondDimensionOwnerDetail.Points[^1] = fifthTargetPoint;
            }
            if (isEndOwned)
            {
                sixthTargetPoint += offset;
                thirdDimensionOwnerDetail.Points[0] = sixthTargetPoint;
                seventhTargetPoint += offset;
                thirdDimensionOwnerDetail.Points[^1] = seventhTargetPoint;
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            OrderPointsAccordingToYValues(ref fourthTargetPoint, ref fifthTargetPoint);
            OrderPointsAccordingToYValues(ref sixthTargetPoint, ref seventhTargetPoint);
            UnitPoint otherIntersectionPoint = GetIntersectionPoint(fourthTargetPoint, fifthTargetPoint, sixthTargetPoint, seventhTargetPoint);
            if (!otherIntersectionPoint.IsEmpty)
            {
                OldIntersectionPoint = otherIntersectionPoint;
                SwapPointsAccordingToIntersectionPoint(otherIntersectionPoint, ref fourthTargetPoint, ref fifthTargetPoint);
                SwapPointsAccordingToIntersectionPoint(otherIntersectionPoint, ref sixthTargetPoint, ref seventhTargetPoint);
                DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, otherIntersectionPoint, fourthTargetPoint, fifthTargetPoint, sixthTargetPoint, seventhTargetPoint);
            }
        }

        public override void MoveDimensionParameter(UnitPoint offset, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint empty = UnitPoint.Empty;
            UnitPoint otherEmpty = UnitPoint.Empty;
            UnitPoint secondEmpty = UnitPoint.Empty;
            UnitPoint thirdEmpty = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
                DimensionOwnerDetail? otherDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
                if (IsNullOrEmpty(otherDimensionOwnerDetail))
                {
                    otherDimensionOwnerDetail = dimensionOwnerDetail;
                    if (IsNullOrEmpty(otherDimensionOwnerDetail))
                    {
                        return;
                    }
                    empty = otherDimensionOwnerDetail.Points.First();
                    if (empty.IsEmpty)
                    {
                        return;
                    }
                    otherEmpty = otherDimensionOwnerDetail.Points.Last();
                    if (otherEmpty.IsEmpty)
                    {
                        return;
                    }
                }
                else
                {
                    empty = otherDimensionOwnerDetail.Points.First();
                    if (empty.IsEmpty)
                    {
                        return;
                    }
                    otherEmpty = otherDimensionOwnerDetail.Points.Last();
                    if (otherEmpty.IsEmpty)
                    {
                        return;
                    }
                    empty += offset;
                    otherDimensionOwnerDetail.Points[0] = empty;
                    otherEmpty += offset;
                    otherDimensionOwnerDetail.Points[^1] = otherEmpty;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = empty;
                        dimensionOwnerDetail.Points[^1] = otherEmpty;
                    }
                }
                DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
                DimensionOwnerDetail? thirdDimensionOwnerDetail = participatedOwnerDetails.LastOrDefault();
                if (IsNullOrEmpty(thirdDimensionOwnerDetail))
                {
                    thirdDimensionOwnerDetail = secondDimensionOwnerDetail;
                    if (IsNullOrEmpty(thirdDimensionOwnerDetail))
                    {
                        return;
                    }
                    secondEmpty = thirdDimensionOwnerDetail.Points.First();
                    if (secondEmpty.IsEmpty)
                    {
                        return;
                    }
                    thirdEmpty = thirdDimensionOwnerDetail.Points.Last();
                    if (thirdEmpty.IsEmpty)
                    {
                        return;
                    }
                }
                else
                {
                    secondEmpty = thirdDimensionOwnerDetail.Points.First();
                    if (secondEmpty.IsEmpty)
                    {
                        return;
                    }
                    thirdEmpty = thirdDimensionOwnerDetail.Points.Last();
                    if (thirdEmpty.IsEmpty)
                    {
                        return;
                    }
                    secondEmpty += offset;
                    thirdDimensionOwnerDetail.Points[0] = secondEmpty;
                    thirdEmpty += offset;
                    thirdDimensionOwnerDetail.Points[^1] = thirdEmpty;
                    if (!IsNullOrEmpty(secondDimensionOwnerDetail))
                    {
                        secondDimensionOwnerDetail.Points[0] = secondEmpty;
                        secondDimensionOwnerDetail.Points[thirdDimensionOwnerDetail.Points.Count - 1] = thirdEmpty;
                    }
                }
                MousePoint += offset;
                Step1point += offset;
                Step2point += offset;
                Step3point += offset;
                OrderPointsAccordingToYValues(ref empty, ref otherEmpty);
                OrderPointsAccordingToYValues(ref secondEmpty, ref thirdEmpty);
                UnitPoint intersectionPoint = GetIntersectionPoint(empty, otherEmpty, secondEmpty, thirdEmpty);
                if (!intersectionPoint.IsEmpty)
                {
                    OldIntersectionPoint = intersectionPoint;
                    SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref empty, ref otherEmpty);
                    SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref secondEmpty, ref thirdEmpty);
                    DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, intersectionPoint, empty, otherEmpty, secondEmpty, thirdEmpty);
                }
                return;
            }
            bool flag = false;
            bool isEndShared = false;
            DimensionOwnerDetail? fourthDimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? fifthDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(fifthDimensionOwnerDetail))
            {
                fifthDimensionOwnerDetail = fourthDimensionOwnerDetail;
                if (IsNullOrEmpty(fifthDimensionOwnerDetail))
                {
                    return;
                }
                empty = fifthDimensionOwnerDetail.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                otherEmpty = fifthDimensionOwnerDetail.Points.Last();
                if (otherEmpty.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                empty = fifthDimensionOwnerDetail.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                otherEmpty = fifthDimensionOwnerDetail.Points.Last();
                if (otherEmpty.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail? sixthDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? seventhDimensionOwnerDetail = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(seventhDimensionOwnerDetail))
            {
                seventhDimensionOwnerDetail = sixthDimensionOwnerDetail;
                if (IsNullOrEmpty(seventhDimensionOwnerDetail))
                {
                    return;
                }
                secondEmpty = seventhDimensionOwnerDetail.Points.First();
                if (secondEmpty.IsEmpty)
                {
                    return;
                }
                thirdEmpty = seventhDimensionOwnerDetail.Points.Last();
                if (thirdEmpty.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                secondEmpty = seventhDimensionOwnerDetail.Points.First();
                if (secondEmpty.IsEmpty)
                {
                    return;
                }
                thirdEmpty = seventhDimensionOwnerDetail.Points.Last();
                if (thirdEmpty.IsEmpty)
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
                empty += offset;
                fifthDimensionOwnerDetail.Points[0] = empty;
                otherEmpty += offset;
                fifthDimensionOwnerDetail.Points[^1] = otherEmpty;
                if (!IsNullOrEmpty(fourthDimensionOwnerDetail))
                {
                    fourthDimensionOwnerDetail.Points[0] = empty;
                    fourthDimensionOwnerDetail.Points[^1] = otherEmpty;
                }
            }
            if (isEndShared)
            {
                secondEmpty += offset;
                seventhDimensionOwnerDetail.Points[0] = secondEmpty;
                thirdEmpty += offset;
                seventhDimensionOwnerDetail.Points[^1] = thirdEmpty;
                if (!IsNullOrEmpty(sixthDimensionOwnerDetail))
                {
                    sixthDimensionOwnerDetail.Points[0] = secondEmpty;
                    sixthDimensionOwnerDetail.Points[^1] = thirdEmpty;
                }
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            OrderPointsAccordingToYValues(ref empty, ref otherEmpty);
            OrderPointsAccordingToYValues(ref secondEmpty, ref thirdEmpty);
            UnitPoint otherIntersectionPoint = GetIntersectionPoint(empty, otherEmpty, secondEmpty, thirdEmpty);
            if (!otherIntersectionPoint.IsEmpty)
            {
                OldIntersectionPoint = otherIntersectionPoint;
                SwapPointsAccordingToIntersectionPoint(otherIntersectionPoint, ref empty, ref otherEmpty);
                SwapPointsAccordingToIntersectionPoint(otherIntersectionPoint, ref secondEmpty, ref thirdEmpty);
                DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, otherIntersectionPoint, empty, otherEmpty, secondEmpty, thirdEmpty);
            }
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || DimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? otherDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            if (otherDimensionOwnerDetail == null || otherDimensionOwnerDetail.Points.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint unitPoint = dimensionOwnerDetail.Points.First();
            if (unitPoint.IsEmpty)
            {
                return;
            }
            UnitPoint otherUnitPoint = dimensionOwnerDetail.Points.Last();
            if (otherUnitPoint.IsEmpty)
            {
                return;
            }
            UnitPoint thirdUnitPoint = otherDimensionOwnerDetail.Points.First();
            if (thirdUnitPoint.IsEmpty)
            {
                return;
            }
            UnitPoint fourthUnitPoint = otherDimensionOwnerDetail.Points.Last();
            if (fourthUnitPoint.IsEmpty)
            {
                return;
            }
            bool flag = dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject.IsSelected;
            bool isEndOwned = otherDimensionOwnerDetail.OwnerObject != null && otherDimensionOwnerDetail.OwnerObject.IsSelected;
            if (flag || isEndOwned)
            {
                if (flag)
                {
                    unitPoint = PointHelper.GetRotatedPoint(unitPoint, referencePoint, degree);
                    dimensionOwnerDetail.Points[0] = unitPoint;
                    otherUnitPoint = PointHelper.GetRotatedPoint(otherUnitPoint, referencePoint, degree);
                    dimensionOwnerDetail.Points[^1] = otherUnitPoint;
                }
                if (isEndOwned)
                {
                    thirdUnitPoint = PointHelper.GetRotatedPoint(thirdUnitPoint, referencePoint, degree);
                    otherDimensionOwnerDetail.Points[0] = thirdUnitPoint;
                    fourthUnitPoint = PointHelper.GetRotatedPoint(fourthUnitPoint, referencePoint, degree);
                    otherDimensionOwnerDetail.Points[^1] = fourthUnitPoint;
                }
                MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
                Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
                Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
                Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
                DimensionObjects = GetAngularDimensionObjects(unitPoint, otherUnitPoint, thirdUnitPoint, fourthUnitPoint);
            }
        }

        public override void RotateDimensionParameter(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || DimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }

            bool flag = false;
            bool isEndShared = false;
            DimensionOwnerDetail? dimensionOwnerDetail = DimensionOwnerDetails.FirstOrDefault();
            DimensionOwnerDetail? otherDimensionOwnerDetail = participatedOwnerDetails.FirstOrDefault();
            UnitPoint empty;
            UnitPoint otherEmpty;
            if (IsNullOrEmpty(otherDimensionOwnerDetail))
            {
                otherDimensionOwnerDetail = dimensionOwnerDetail;
                if (IsNullOrEmpty(otherDimensionOwnerDetail))
                {
                    return;
                }
                empty = otherDimensionOwnerDetail.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                otherEmpty = otherDimensionOwnerDetail.Points.Last();
                if (otherEmpty.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                empty = otherDimensionOwnerDetail.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                otherEmpty = otherDimensionOwnerDetail.Points.Last();
                if (otherEmpty.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail? secondDimensionOwnerDetail = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? thirdDimensionOwnerDetail = participatedOwnerDetails.LastOrDefault();
            UnitPoint secondEmpty;
            UnitPoint thirdEmpty;
            if (IsNullOrEmpty(thirdDimensionOwnerDetail))
            {
                thirdDimensionOwnerDetail = secondDimensionOwnerDetail;
                if (IsNullOrEmpty(thirdDimensionOwnerDetail))
                {
                    return;
                }
                secondEmpty = thirdDimensionOwnerDetail.Points.First();
                if (secondEmpty.IsEmpty)
                {
                    return;
                }
                thirdEmpty = thirdDimensionOwnerDetail.Points.Last();
                if (thirdEmpty.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                secondEmpty = thirdDimensionOwnerDetail.Points.First();
                if (secondEmpty.IsEmpty)
                {
                    return;
                }
                thirdEmpty = thirdDimensionOwnerDetail.Points.Last();
                if (thirdEmpty.IsEmpty)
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
                empty = PointHelper.GetRotatedPoint(empty, referencePoint, degree);
                otherDimensionOwnerDetail.Points[0] = empty;
                otherEmpty = PointHelper.GetRotatedPoint(otherEmpty, referencePoint, degree);
                otherDimensionOwnerDetail.Points[^1] = otherEmpty;
                if (!IsNullOrEmpty(dimensionOwnerDetail))
                {
                    dimensionOwnerDetail.Points[0] = empty;
                    dimensionOwnerDetail.Points[^1] = otherEmpty;
                }
            }
            if (isEndShared)
            {
                secondEmpty = PointHelper.GetRotatedPoint(secondEmpty, referencePoint, degree);
                thirdDimensionOwnerDetail.Points[0] = secondEmpty;
                thirdEmpty = PointHelper.GetRotatedPoint(thirdEmpty, referencePoint, degree);
                thirdDimensionOwnerDetail.Points[^1] = thirdEmpty;
                if (!IsNullOrEmpty(secondDimensionOwnerDetail))
                {
                    secondDimensionOwnerDetail.Points[0] = secondEmpty;
                    secondDimensionOwnerDetail.Points[^1] = thirdEmpty;
                }
            }
            MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
            Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
            Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
            Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
            DimensionObjects = GetAngularDimensionObjects(empty, otherEmpty, secondEmpty, thirdEmpty);
        }

        public UnitPoint GetArcCenterPoint()
        {
            return AngularArcCenterPoint;
        }

        public UnitPoint GetIntersectionPoint()
        {
            return OldIntersectionPoint;
        }

        private List<IDrawObject> GetAngularDimensionObjects(UnitPoint startPoint, UnitPoint endPoint, UnitPoint otherStartPoint, UnitPoint otherEndPoint)
        {
            OrderPointsAccordingToYValues(ref startPoint, ref endPoint);
            OrderPointsAccordingToYValues(ref otherStartPoint, ref otherEndPoint);
            UnitPoint intersectionPoint = GetIntersectionPoint(startPoint, endPoint, otherStartPoint, otherEndPoint);
            if (intersectionPoint.IsEmpty)
            {
                return [];
            }
            OldIntersectionPoint = intersectionPoint;
            SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref startPoint, ref endPoint);
            SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref otherStartPoint, ref otherEndPoint);
            double num = PointHelper.Distance(intersectionPoint, MousePoint);
            if (num < 5.0)
            {
                num = 5.0;
            }
            OldDimensionCurveRadius = num;
            return GetAngularDimensionObjects(num, intersectionPoint, startPoint, endPoint, otherStartPoint, otherEndPoint);
        }

        private List<IDrawObject> GetAngularDimensionObjects(double dimensionCurveRadius, UnitPoint intersectionPoint, UnitPoint startPoint, UnitPoint endPoint, UnitPoint otherStartPoint, UnitPoint otherEndPoint)
        {
            List<IDrawObject> list = [];
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(endPoint, intersectionPoint, 180.0);
            UnitPoint otherRotatedPoint = PointHelper.GetRotatedPoint(otherEndPoint, intersectionPoint, 180.0);
            Tuple<LineData, LineData> tuple = FindPairOfLines(intersectionPoint, MousePoint, endPoint, otherEndPoint, rotatedPoint, otherRotatedPoint);
            if (tuple == null)
            {
                return [];
            }
            CurveParameter curveParameter = new(intersectionPoint, dimensionCurveRadius, tuple.Item1.Angle, tuple.Item2.Angle)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW
            };
            CurveParameter otherCurveParameter = curveParameter;
            AngularArcCenterPoint = otherCurveParameter.ArcCenter;
            bool flag = IsDimensionLineRequired(tuple.Item1.Number, otherCurveParameter.StartPoint, startPoint, endPoint, otherStartPoint, otherEndPoint);
            bool isDimensionLineRequired = IsDimensionLineRequired(tuple.Item2.Number, otherCurveParameter.EndPoint, startPoint, endPoint, otherStartPoint, otherEndPoint);
            if (flag)
            {
                list.Add(GetDimensionLine(tuple.Item1.IsOppositeLine, tuple.Item1.Number, dimensionCurveRadius, otherCurveParameter.StartPoint, intersectionPoint, startPoint, endPoint, otherStartPoint, otherEndPoint));
            }
            if (isDimensionLineRequired)
            {
                list.Add(GetDimensionLine(tuple.Item2.IsOppositeLine, tuple.Item2.Number, dimensionCurveRadius, otherCurveParameter.EndPoint, intersectionPoint, startPoint, endPoint, otherStartPoint, otherEndPoint));
            }
            string dimensionText = GetDimensionText(tuple.Item1.Angle, tuple.Item2.Angle);
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint secondStartPoint = new(otherCurveParameter.ArcCenter.X - (dimensionTextBoundingBox.Width / 2.0), otherCurveParameter.ArcCenter.Y + (dimensionTextBoundingBox.Height / 2.0));
            if (ArcHelper.GetCurveLenght(otherCurveParameter) < dimensionTextBoundingBox.Width + (2.0 * GetMinBirdgeLineLength()))
            {
                double arcSweepAngle = ArcHelper.GetArcSweepAngle(dimensionCurveRadius, GetMinBirdgeLineLength());
                double startAngle = otherCurveParameter.StartAngle - arcSweepAngle;
                CurveParameter thirdCurveParameter = new(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, startAngle, otherCurveParameter.StartAngle)
                {
                    Direction = otherCurveParameter.Direction
                };
                CurveTool curve = CurveTool.GetCurve(thirdCurveParameter);
                double endAngle = otherCurveParameter.EndAngle + arcSweepAngle;
                CurveParameter fourthCurveParameter = new(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, otherCurveParameter.EndAngle, endAngle)
                {
                    Direction = otherCurveParameter.Direction
                };
                CurveTool otherCurve = CurveTool.GetCurve(fourthCurveParameter);
                list.Add(curve);
                list.Add(otherCurve);
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
                IDrawObject arrow = GetArrow(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint);
                LineTool otherLineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(otherCurve, atStart: true);
                IDrawObject otherArrow = GetArrow(otherLineSegmentFragmentFromCurve.LineParam.StartPoint, otherLineSegmentFragmentFromCurve.LineParam.EndPoint);
                list.Add(arrow);
                list.Add(otherArrow);
                double num = 0.0;
                if (curve.CurveParam.StartAngle is not 0.0 and not 180.0)
                {
                    if (curve.CurveParam.StartAngle is not 90.0 and not 270.0 and (<= 0.0 or >= 90.0) and (<= 270.0 or >= 360.0))
                    {
                        if (curve.CurveParam.StartAngle is (> 90.0 and < 180.0) or (> 180.0 and < 270.0))
                        {
                            num = 180.0;
                        }
                    }
                    else
                    {
                        num = 0.0;
                    }
                }
                else
                {
                    num = 90.0;
                }
                UnitPoint p = HitUtil.LineEndpoint(curve.CurveParam.StartPoint, ConversionHelper.DegressToRadians(num), GetDimensionTailLineLength(), isRounded: false);
                LineTool line = LineTool.GetLine(new LineParameter(curve.CurveParam.StartPoint, p));
                list.Add(line);
                if (num == 0.0)
                {
                    secondStartPoint = new UnitPoint(line.LineParam.EndPoint.X + (dimensionTextBoundingBox.Height / 2.0), line.LineParam.EndPoint.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (num == 180.0)
                {
                    secondStartPoint = new UnitPoint(line.LineParam.EndPoint.X - (dimensionTextBoundingBox.Width + (dimensionTextBoundingBox.Height / 2.0)), line.LineParam.EndPoint.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (num == 90.0)
                {
                    secondStartPoint = new UnitPoint(line.LineParam.EndPoint.X - (dimensionTextBoundingBox.Width / 2.0), line.LineParam.EndPoint.Y + dimensionTextBoundingBox.Height + (dimensionTextBoundingBox.Height / 2.0));
                }
            }
            else
            {
                double otherArcSweepAngle = ArcHelper.GetArcSweepAngle(dimensionCurveRadius, dimensionTextBoundingBox.Width + (4.0 * CommonConstants.MMScan));
                double lineAngle = LineHelper.LineAngle(intersectionPoint, otherCurveParameter.ArcCenter);
                double otherEndAngle = lineAngle - (otherArcSweepAngle / 2.0);
                CurveParameter secondCurveParameter = new(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, otherCurveParameter.StartAngle, otherEndAngle)
                {
                    Direction = otherCurveParameter.Direction
                };
                CurveTool secondCurve = CurveTool.GetCurve(secondCurveParameter);
                double otherStartAngle = lineAngle + (otherArcSweepAngle / 2.0);
                CurveParameter fifthCurveParameter = new(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, otherStartAngle, otherCurveParameter.EndAngle)
                {
                    Direction = otherCurveParameter.Direction
                };
                CurveTool thirdCurve = CurveTool.GetCurve(fifthCurveParameter);
                list.Add(secondCurve);
                list.Add(thirdCurve);
                LineTool secondLineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(secondCurve, atStart: true);
                IDrawObject secondArrow = GetArrow(secondLineSegmentFragmentFromCurve.LineParam.StartPoint, secondLineSegmentFragmentFromCurve.LineParam.EndPoint);
                LineTool thirdLineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(thirdCurve, atStart: false);
                IDrawObject thirdArrow = GetArrow(thirdLineSegmentFragmentFromCurve.LineParam.EndPoint, thirdLineSegmentFragmentFromCurve.LineParam.StartPoint);
                list.Add(secondArrow);
                list.Add(thirdArrow);
            }
            IDrawObject otherDimensionText = GetDimensionText(secondStartPoint, dimensionText);
            if (otherDimensionText != null)
            {
                list.Add(otherDimensionText);
            }
            DimensionText = dimensionText;
            return list;
        }

        private static UnitPoint GetIntersectionPoint(UnitPoint startPoint, UnitPoint endPoint, UnitPoint otherStartPoint, UnitPoint otherEndPoint)
        {
            return startPoint.EqualsInPrecision4(otherStartPoint)
                ? startPoint
                : startPoint.EqualsInPrecision4(otherEndPoint)
                ? startPoint
                : endPoint.EqualsInPrecision4(otherStartPoint)
                ? endPoint
                : endPoint.EqualsInPrecision4(otherEndPoint)
                ? endPoint
                : LineHelper.LinesIntersectPoint(startPoint, endPoint, otherStartPoint, otherEndPoint, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
        }

        private static void SwapPointsAccordingToIntersectionPoint(UnitPoint intersectionPoint, ref UnitPoint startPoint, ref UnitPoint endPoint)
        {
            if (PointHelper.Distance(intersectionPoint, endPoint) < PointHelper.Distance(intersectionPoint, startPoint))
            {
                PointHelper.SwapPoints(ref startPoint, ref endPoint);
            }
        }

        private static bool IsDimensionLineRequired(int lineNumber, UnitPoint targetPoint, UnitPoint startPoint, UnitPoint endPoint, UnitPoint otherStartPoint, UnitPoint otherEndPoint)
        {
            return lineNumber == 1
                ? !LineHelper.IsPointInLine(startPoint, endPoint, targetPoint, 0.0)
                : !LineHelper.IsPointInLine(otherStartPoint, otherEndPoint, targetPoint, 0.0);
        }

        private static LineTool GetDimensionLine(bool isOppositeLine, int lineNumber, double dimensionCurveRadius, UnitPoint targetPoint, UnitPoint intersectionPoint, UnitPoint startPoint, UnitPoint endPoint, UnitPoint otherStartPoint, UnitPoint otherEndPoint)
        {
            return isOppositeLine
                ? lineNumber == 1
                    ? LineHelper.IsPointInLine(startPoint, endPoint, intersectionPoint, 0.0)
                        ? LineTool.GetLine(new LineParameter(startPoint, targetPoint))
                        : LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                    : LineHelper.IsPointInLine(otherStartPoint, otherEndPoint, intersectionPoint, 0.0)
                    ? LineTool.GetLine(new LineParameter(otherStartPoint, targetPoint))
                    : LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                : lineNumber == 1
                ? dimensionCurveRadius < PointHelper.Distance(intersectionPoint, startPoint)
                    ? LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                    : LineTool.GetLine(new LineParameter(endPoint, targetPoint))
                : dimensionCurveRadius < PointHelper.Distance(intersectionPoint, otherStartPoint)
                ? LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                : LineTool.GetLine(new LineParameter(otherEndPoint, targetPoint));
        }

        private static Tuple<LineData, LineData> FindPairOfLines(UnitPoint intersectionPoint, UnitPoint mousePoint, UnitPoint endPoint, UnitPoint otherEndPoint, UnitPoint oppositeEndPoint, UnitPoint otherOppositeEndPoint)
        {
            double num = LineHelper.LineAngle(intersectionPoint, mousePoint);
            List<LineData> list =
            [
                new LineData(isOppositeLine: false, 1, LineHelper.LineAngle(intersectionPoint, endPoint)),
                new LineData(isOppositeLine: false, 2, LineHelper.LineAngle(intersectionPoint, otherEndPoint)),
                new LineData(isOppositeLine: true, 1, LineHelper.LineAngle(intersectionPoint, oppositeEndPoint)),
                new LineData(isOppositeLine: true, 2, LineHelper.LineAngle(intersectionPoint, otherOppositeEndPoint)),
            ];
            List<LineData> source = list;
            source = [.. source.OrderBy(x => x.Angle)];
            int lineIndex = 0;
            LineData lineData;
            LineData secondLineData;
            while (true)
            {
                if (lineIndex < source.Count)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(lineIndex, source.Count);
                    lineData = source[lineIndex];
                    secondLineData = source[nextIndex];
                    if (num > lineData.Angle && !(num >= secondLineData.Angle))
                    {
                        break;
                    }
                    lineIndex++;
                    continue;
                }
                LineData item = source[0];
                LineData otherLineData = source[^1];
                return Tuple.Create(otherLineData, item);
            }
            return Tuple.Create(lineData, secondLineData);
        }

        public override void AddOffset(UnitPoint offset)
        {
            base.AddOffset(offset);
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
        }

        public void UpdateParametersForImportedDimension(IDrawObject targetParentObject, IDrawObject? targetChildObject, IDrawObject otherTargetParentObject, IDrawObject? otherTargetChildObject)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject, GetTargetPoints(targetParentObject, targetChildObject)),
                new(otherTargetParentObject, GetTargetPoints(otherTargetParentObject, otherTargetChildObject))
            ];
            SetDimensionOwnerType(targetParentObject);
            SetDimensionOwnerType(otherTargetParentObject);
            MousePoint = Step3point;
            DimensionObjects = GetDimensionObjects();
        }
    }
}
