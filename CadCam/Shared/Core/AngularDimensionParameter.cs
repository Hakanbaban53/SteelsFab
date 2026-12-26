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

        public AngularDimensionParameter(UnitPoint mousePoint, IDrawObject targetParentObject1, IDrawObject? targetChildObject1, IDrawObject targetParentObject2, IDrawObject? targetChildObject2)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject1, GetTargetPoints(targetParentObject1, targetChildObject1)),
                new(targetParentObject2, GetTargetPoints(targetParentObject2, targetChildObject2))
            ];
            SetDimensionOwnerType(targetParentObject1);
            SetDimensionOwnerType(targetParentObject2);
            MousePoint = mousePoint;
            DimensionObjects = GetDimensionObjects();
        }

        public AngularDimensionParameter(UnitPoint mousePoint, UnitPoint targetPoint1, UnitPoint targetPoint2, List<IDrawObject> dimensionObjects)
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
                    DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionOwnerDetails.LastOrDefault();
                    if (dimensionOwnerDetail2 != null && !dimensionOwnerDetail2.Points.IsNullOrEmpty())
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
                        UnitPoint startPoint2 = dimensionOwnerDetail2.Points.First();
                        if (startPoint2.IsEmpty)
                        {
                            return [];
                        }
                        UnitPoint endPoint2 = dimensionOwnerDetail2.Points.Last();
                        return endPoint2.IsEmpty ? [] : GetAngularDimensionObjects(startPoint, endPoint, startPoint2, endPoint2);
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
                DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionOwnerDetails.LastOrDefault();
                if (dimensionOwnerDetail2 == null || dimensionOwnerDetail2.Points.IsNullOrEmpty())
                {
                    return;
                }
                UnitPoint targetPoint = dimensionOwnerDetail.Points.First();
                if (targetPoint.IsEmpty)
                {
                    return;
                }
                UnitPoint targetPoint2 = dimensionOwnerDetail.Points.Last();
                if (targetPoint2.IsEmpty)
                {
                    return;
                }
                UnitPoint targetPoint3 = dimensionOwnerDetail2.Points.First();
                if (targetPoint3.IsEmpty)
                {
                    return;
                }
                UnitPoint targetPoint4 = dimensionOwnerDetail2.Points.Last();
                if (!targetPoint4.IsEmpty)
                {
                    targetPoint += offset;
                    dimensionOwnerDetail.Points[0] = targetPoint;
                    targetPoint2 += offset;
                    dimensionOwnerDetail.Points[^1] = targetPoint2;
                    targetPoint3 += offset;
                    dimensionOwnerDetail2.Points[0] = targetPoint3;
                    targetPoint4 += offset;
                    dimensionOwnerDetail2.Points[^1] = targetPoint4;
                    Step1point += offset;
                    Step2point += offset;
                    Step3point += offset;
                    MousePoint += offset;
                    OrderPointsAccordingToYValues(ref targetPoint, ref targetPoint2);
                    OrderPointsAccordingToYValues(ref targetPoint3, ref targetPoint4);
                    UnitPoint intersectionPoint = GetIntersectionPoint(targetPoint, targetPoint2, targetPoint3, targetPoint4);
                    if (!intersectionPoint.IsEmpty)
                    {
                        OldIntersectionPoint = intersectionPoint;
                        SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref targetPoint, ref targetPoint2);
                        SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref targetPoint3, ref targetPoint4);
                        DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, intersectionPoint, targetPoint, targetPoint2, targetPoint3, targetPoint4);
                    }
                }
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionOwnerDetails.FirstOrDefault();
            if (dimensionOwnerDetail3 == null || dimensionOwnerDetail3.Points.IsNullOrEmpty())
            {
                return;
            }
            DimensionOwnerDetail? dimensionOwnerDetail4 = DimensionOwnerDetails.LastOrDefault();
            if (dimensionOwnerDetail4 == null || dimensionOwnerDetail4.Points.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint targetPoint5 = dimensionOwnerDetail3.Points.First();
            if (targetPoint5.IsEmpty)
            {
                return;
            }
            UnitPoint targetPoint6 = dimensionOwnerDetail3.Points.Last();
            if (targetPoint6.IsEmpty)
            {
                return;
            }
            UnitPoint targetPoint7 = dimensionOwnerDetail4.Points.First();
            if (targetPoint7.IsEmpty)
            {
                return;
            }
            UnitPoint targetPoint8 = dimensionOwnerDetail4.Points.Last();
            if (targetPoint8.IsEmpty)
            {
                return;
            }
            bool flag = dimensionOwnerDetail3.OwnerObject != null && dimensionOwnerDetail3.OwnerObject.IsSelected;
            bool isEndOwned = dimensionOwnerDetail4.OwnerObject != null && dimensionOwnerDetail4.OwnerObject.IsSelected;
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
                targetPoint5 += offset;
                dimensionOwnerDetail3.Points[0] = targetPoint5;
                targetPoint6 += offset;
                dimensionOwnerDetail3.Points[^1] = targetPoint6;
            }
            if (isEndOwned)
            {
                targetPoint7 += offset;
                dimensionOwnerDetail4.Points[0] = targetPoint7;
                targetPoint8 += offset;
                dimensionOwnerDetail4.Points[^1] = targetPoint8;
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            OrderPointsAccordingToYValues(ref targetPoint5, ref targetPoint6);
            OrderPointsAccordingToYValues(ref targetPoint7, ref targetPoint8);
            UnitPoint intersectionPoint2 = GetIntersectionPoint(targetPoint5, targetPoint6, targetPoint7, targetPoint8);
            if (!intersectionPoint2.IsEmpty)
            {
                OldIntersectionPoint = intersectionPoint2;
                SwapPointsAccordingToIntersectionPoint(intersectionPoint2, ref targetPoint5, ref targetPoint6);
                SwapPointsAccordingToIntersectionPoint(intersectionPoint2, ref targetPoint7, ref targetPoint8);
                DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, intersectionPoint2, targetPoint5, targetPoint6, targetPoint7, targetPoint8);
            }
        }

        public override void MoveDimensionParameter(UnitPoint offset, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.NoOwner || participatedOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint empty = UnitPoint.Empty;
            UnitPoint empty2 = UnitPoint.Empty;
            UnitPoint empty3 = UnitPoint.Empty;
            UnitPoint empty4 = UnitPoint.Empty;
            if (DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
                DimensionOwnerDetail? dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
                if (IsNullOrEmpty(dimensionOwnerDetail2))
                {
                    dimensionOwnerDetail2 = dimensionOwnerDetail;
                    if (IsNullOrEmpty(dimensionOwnerDetail2))
                    {
                        return;
                    }
                    empty = dimensionOwnerDetail2.Points.First();
                    if (empty.IsEmpty)
                    {
                        return;
                    }
                    empty2 = dimensionOwnerDetail2.Points.Last();
                    if (empty2.IsEmpty)
                    {
                        return;
                    }
                }
                else
                {
                    empty = dimensionOwnerDetail2.Points.First();
                    if (empty.IsEmpty)
                    {
                        return;
                    }
                    empty2 = dimensionOwnerDetail2.Points.Last();
                    if (empty2.IsEmpty)
                    {
                        return;
                    }
                    empty += offset;
                    dimensionOwnerDetail2.Points[0] = empty;
                    empty2 += offset;
                    dimensionOwnerDetail2.Points[^1] = empty2;
                    if (!IsNullOrEmpty(dimensionOwnerDetail))
                    {
                        dimensionOwnerDetail.Points[0] = empty;
                        dimensionOwnerDetail.Points[^1] = empty2;
                    }
                }
                DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionOwnerDetails.LastOrDefault();
                DimensionOwnerDetail? dimensionOwnerDetail4 = participatedOwnerDetails.LastOrDefault();
                if (IsNullOrEmpty(dimensionOwnerDetail4))
                {
                    dimensionOwnerDetail4 = dimensionOwnerDetail3;
                    if (IsNullOrEmpty(dimensionOwnerDetail4))
                    {
                        return;
                    }
                    empty3 = dimensionOwnerDetail4.Points.First();
                    if (empty3.IsEmpty)
                    {
                        return;
                    }
                    empty4 = dimensionOwnerDetail4.Points.Last();
                    if (empty4.IsEmpty)
                    {
                        return;
                    }
                }
                else
                {
                    empty3 = dimensionOwnerDetail4.Points.First();
                    if (empty3.IsEmpty)
                    {
                        return;
                    }
                    empty4 = dimensionOwnerDetail4.Points.Last();
                    if (empty4.IsEmpty)
                    {
                        return;
                    }
                    empty3 += offset;
                    dimensionOwnerDetail4.Points[0] = empty3;
                    empty4 += offset;
                    dimensionOwnerDetail4.Points[^1] = empty4;
                    if (!IsNullOrEmpty(dimensionOwnerDetail3))
                    {
                        dimensionOwnerDetail3.Points[0] = empty3;
                        dimensionOwnerDetail3.Points[dimensionOwnerDetail4.Points.Count - 1] = empty4;
                    }
                }
                MousePoint += offset;
                Step1point += offset;
                Step2point += offset;
                Step3point += offset;
                OrderPointsAccordingToYValues(ref empty, ref empty2);
                OrderPointsAccordingToYValues(ref empty3, ref empty4);
                UnitPoint intersectionPoint = GetIntersectionPoint(empty, empty2, empty3, empty4);
                if (!intersectionPoint.IsEmpty)
                {
                    OldIntersectionPoint = intersectionPoint;
                    SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref empty, ref empty2);
                    SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref empty3, ref empty4);
                    DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, intersectionPoint, empty, empty2, empty3, empty4);
                }
                return;
            }
            bool flag = false;
            bool isEndShared = false;
            DimensionOwnerDetail? dimensionOwnerDetail5 = (DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value.")).FirstOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail6 = participatedOwnerDetails.FirstOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail6))
            {
                dimensionOwnerDetail6 = dimensionOwnerDetail5;
                if (IsNullOrEmpty(dimensionOwnerDetail6))
                {
                    return;
                }
                empty = dimensionOwnerDetail6.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                empty2 = dimensionOwnerDetail6.Points.Last();
                if (empty2.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                empty = dimensionOwnerDetail6.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                empty2 = dimensionOwnerDetail6.Points.Last();
                if (empty2.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail? dimensionOwnerDetail7 = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail8 = participatedOwnerDetails.LastOrDefault();
            if (IsNullOrEmpty(dimensionOwnerDetail8))
            {
                dimensionOwnerDetail8 = dimensionOwnerDetail7;
                if (IsNullOrEmpty(dimensionOwnerDetail8))
                {
                    return;
                }
                empty3 = dimensionOwnerDetail8.Points.First();
                if (empty3.IsEmpty)
                {
                    return;
                }
                empty4 = dimensionOwnerDetail8.Points.Last();
                if (empty4.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                empty3 = dimensionOwnerDetail8.Points.First();
                if (empty3.IsEmpty)
                {
                    return;
                }
                empty4 = dimensionOwnerDetail8.Points.Last();
                if (empty4.IsEmpty)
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
                dimensionOwnerDetail6.Points[0] = empty;
                empty2 += offset;
                dimensionOwnerDetail6.Points[^1] = empty2;
                if (!IsNullOrEmpty(dimensionOwnerDetail5))
                {
                    dimensionOwnerDetail5.Points[0] = empty;
                    dimensionOwnerDetail5.Points[^1] = empty2;
                }
            }
            if (isEndShared)
            {
                empty3 += offset;
                dimensionOwnerDetail8.Points[0] = empty3;
                empty4 += offset;
                dimensionOwnerDetail8.Points[^1] = empty4;
                if (!IsNullOrEmpty(dimensionOwnerDetail7))
                {
                    dimensionOwnerDetail7.Points[0] = empty3;
                    dimensionOwnerDetail7.Points[^1] = empty4;
                }
            }
            MousePoint += offset;
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
            OrderPointsAccordingToYValues(ref empty, ref empty2);
            OrderPointsAccordingToYValues(ref empty3, ref empty4);
            UnitPoint intersectionPoint2 = GetIntersectionPoint(empty, empty2, empty3, empty4);
            if (!intersectionPoint2.IsEmpty)
            {
                OldIntersectionPoint = intersectionPoint2;
                SwapPointsAccordingToIntersectionPoint(intersectionPoint2, ref empty, ref empty2);
                SwapPointsAccordingToIntersectionPoint(intersectionPoint2, ref empty3, ref empty4);
                DimensionObjects = GetAngularDimensionObjects(OldDimensionCurveRadius, intersectionPoint2, empty, empty2, empty3, empty4);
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
            DimensionOwnerDetail? dimensionOwnerDetail2 = DimensionOwnerDetails.LastOrDefault();
            if (dimensionOwnerDetail2 == null || dimensionOwnerDetail2.Points.IsNullOrEmpty())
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
            UnitPoint thirdUnitPoint = dimensionOwnerDetail2.Points.First();
            if (thirdUnitPoint.IsEmpty)
            {
                return;
            }
            UnitPoint fourthUnitPoint = dimensionOwnerDetail2.Points.Last();
            if (fourthUnitPoint.IsEmpty)
            {
                return;
            }
            bool flag = dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject.IsSelected;
            bool isEndOwned = dimensionOwnerDetail2.OwnerObject != null && dimensionOwnerDetail2.OwnerObject.IsSelected;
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
                    dimensionOwnerDetail2.Points[0] = thirdUnitPoint;
                    fourthUnitPoint = PointHelper.GetRotatedPoint(fourthUnitPoint, referencePoint, degree);
                    dimensionOwnerDetail2.Points[^1] = fourthUnitPoint;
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
            DimensionOwnerDetail? dimensionOwnerDetail2 = participatedOwnerDetails.FirstOrDefault();
            UnitPoint empty;
            UnitPoint empty2;
            if (IsNullOrEmpty(dimensionOwnerDetail2))
            {
                dimensionOwnerDetail2 = dimensionOwnerDetail;
                if (IsNullOrEmpty(dimensionOwnerDetail2))
                {
                    return;
                }
                empty = dimensionOwnerDetail2.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                empty2 = dimensionOwnerDetail2.Points.Last();
                if (empty2.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                empty = dimensionOwnerDetail2.Points.First();
                if (empty.IsEmpty)
                {
                    return;
                }
                empty2 = dimensionOwnerDetail2.Points.Last();
                if (empty2.IsEmpty)
                {
                    return;
                }
                flag = true;
            }
            DimensionOwnerDetail? dimensionOwnerDetail3 = DimensionOwnerDetails.LastOrDefault();
            DimensionOwnerDetail? dimensionOwnerDetail4 = participatedOwnerDetails.LastOrDefault();
            UnitPoint empty3;
            UnitPoint empty4;
            if (IsNullOrEmpty(dimensionOwnerDetail4))
            {
                dimensionOwnerDetail4 = dimensionOwnerDetail3;
                if (IsNullOrEmpty(dimensionOwnerDetail4))
                {
                    return;
                }
                empty3 = dimensionOwnerDetail4.Points.First();
                if (empty3.IsEmpty)
                {
                    return;
                }
                empty4 = dimensionOwnerDetail4.Points.Last();
                if (empty4.IsEmpty)
                {
                    return;
                }
            }
            else
            {
                empty3 = dimensionOwnerDetail4.Points.First();
                if (empty3.IsEmpty)
                {
                    return;
                }
                empty4 = dimensionOwnerDetail4.Points.Last();
                if (empty4.IsEmpty)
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
                dimensionOwnerDetail2.Points[0] = empty;
                empty2 = PointHelper.GetRotatedPoint(empty2, referencePoint, degree);
                dimensionOwnerDetail2.Points[^1] = empty2;
                if (!IsNullOrEmpty(dimensionOwnerDetail))
                {
                    dimensionOwnerDetail.Points[0] = empty;
                    dimensionOwnerDetail.Points[^1] = empty2;
                }
            }
            if (isEndShared)
            {
                empty3 = PointHelper.GetRotatedPoint(empty3, referencePoint, degree);
                dimensionOwnerDetail4.Points[0] = empty3;
                empty4 = PointHelper.GetRotatedPoint(empty4, referencePoint, degree);
                dimensionOwnerDetail4.Points[^1] = empty4;
                if (!IsNullOrEmpty(dimensionOwnerDetail3))
                {
                    dimensionOwnerDetail3.Points[0] = empty3;
                    dimensionOwnerDetail3.Points[^1] = empty4;
                }
            }
            MousePoint = PointHelper.GetRotatedPoint(MousePoint, referencePoint, degree);
            Step1point = PointHelper.GetRotatedPoint(Step1point, referencePoint, degree);
            Step2point = PointHelper.GetRotatedPoint(Step2point, referencePoint, degree);
            Step3point = PointHelper.GetRotatedPoint(Step3point, referencePoint, degree);
            DimensionObjects = GetAngularDimensionObjects(empty, empty2, empty3, empty4);
        }

        public UnitPoint GetArcCenterPoint()
        {
            return AngularArcCenterPoint;
        }

        public UnitPoint GetIntersectionPoint()
        {
            return OldIntersectionPoint;
        }

        private List<IDrawObject> GetAngularDimensionObjects(UnitPoint startPoint1, UnitPoint endPoint1, UnitPoint startPoint2, UnitPoint endPoint2)
        {
            OrderPointsAccordingToYValues(ref startPoint1, ref endPoint1);
            OrderPointsAccordingToYValues(ref startPoint2, ref endPoint2);
            UnitPoint intersectionPoint = GetIntersectionPoint(startPoint1, endPoint1, startPoint2, endPoint2);
            if (intersectionPoint.IsEmpty)
            {
                return [];
            }
            OldIntersectionPoint = intersectionPoint;
            SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref startPoint1, ref endPoint1);
            SwapPointsAccordingToIntersectionPoint(intersectionPoint, ref startPoint2, ref endPoint2);
            double num = PointHelper.Distance(intersectionPoint, MousePoint);
            if (num < 5.0)
            {
                num = 5.0;
            }
            OldDimensionCurveRadius = num;
            return GetAngularDimensionObjects(num, intersectionPoint, startPoint1, endPoint1, startPoint2, endPoint2);
        }

        private List<IDrawObject> GetAngularDimensionObjects(double dimensionCurveRadius, UnitPoint intersectionPoint, UnitPoint startPoint1, UnitPoint endPoint1, UnitPoint startPoint2, UnitPoint endPoint2)
        {
            List<IDrawObject> list = [];
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(endPoint1, intersectionPoint, 180.0);
            UnitPoint rotatedPoint2 = PointHelper.GetRotatedPoint(endPoint2, intersectionPoint, 180.0);
            Tuple<LineData, LineData> tuple = FindPairOfLines(intersectionPoint, MousePoint, endPoint1, endPoint2, rotatedPoint, rotatedPoint2);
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
            bool flag = IsDimensionLineRequired(tuple.Item1.Number, otherCurveParameter.StartPoint, startPoint1, endPoint1, startPoint2, endPoint2);
            bool isDimensionLineRequired = IsDimensionLineRequired(tuple.Item2.Number, otherCurveParameter.EndPoint, startPoint1, endPoint1, startPoint2, endPoint2);
            if (flag)
            {
                list.Add(GetDimensionLine(tuple.Item1.IsOppositeLine, tuple.Item1.Number, dimensionCurveRadius, otherCurveParameter.StartPoint, intersectionPoint, startPoint1, endPoint1, startPoint2, endPoint2));
            }
            if (isDimensionLineRequired)
            {
                list.Add(GetDimensionLine(tuple.Item2.IsOppositeLine, tuple.Item2.Number, dimensionCurveRadius, otherCurveParameter.EndPoint, intersectionPoint, startPoint1, endPoint1, startPoint2, endPoint2));
            }
            string dimensionText = GetDimensionText(tuple.Item1.Angle, tuple.Item2.Angle);
            Size dimensionTextBoundingBox = GetDimensionTextBounds(dimensionText);
            UnitPoint startPoint3 = new(otherCurveParameter.ArcCenter.X - (dimensionTextBoundingBox.Width / 2.0), otherCurveParameter.ArcCenter.Y + (dimensionTextBoundingBox.Height / 2.0));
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
                CurveTool curve2 = CurveTool.GetCurve(fourthCurveParameter);
                list.Add(curve);
                list.Add(curve2);
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
                IDrawObject arrow = GetArrow(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint);
                LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curve2, atStart: true);
                IDrawObject arrow2 = GetArrow(lineSegmentFragmentFromCurve2.LineParam.StartPoint, lineSegmentFragmentFromCurve2.LineParam.EndPoint);
                list.Add(arrow);
                list.Add(arrow2);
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
                    startPoint3 = new UnitPoint(line.LineParam.EndPoint.X + (dimensionTextBoundingBox.Height / 2.0), line.LineParam.EndPoint.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (num == 180.0)
                {
                    startPoint3 = new UnitPoint(line.LineParam.EndPoint.X - (dimensionTextBoundingBox.Width + (dimensionTextBoundingBox.Height / 2.0)), line.LineParam.EndPoint.Y + (dimensionTextBoundingBox.Height / 2.0));
                }
                else if (num == 90.0)
                {
                    startPoint3 = new UnitPoint(line.LineParam.EndPoint.X - (dimensionTextBoundingBox.Width / 2.0), line.LineParam.EndPoint.Y + dimensionTextBoundingBox.Height + (dimensionTextBoundingBox.Height / 2.0));
                }
            }
            else
            {
                double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(dimensionCurveRadius, dimensionTextBoundingBox.Width + (4.0 * CommonConstants.MMScan));
                double lineAngle = LineHelper.LineAngle(intersectionPoint, otherCurveParameter.ArcCenter);
                double endAngle2 = lineAngle - (arcSweepAngle2 / 2.0);
                CurveParameter curveParameter5 = new(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, otherCurveParameter.StartAngle, endAngle2)
                {
                    Direction = otherCurveParameter.Direction
                };
                CurveTool curve3 = CurveTool.GetCurve(curveParameter5);
                double startAngle2 = lineAngle + (arcSweepAngle2 / 2.0);
                CurveParameter curveParameter6 = new(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, startAngle2, otherCurveParameter.EndAngle)
                {
                    Direction = otherCurveParameter.Direction
                };
                CurveTool curve4 = CurveTool.GetCurve(curveParameter6);
                list.Add(curve3);
                list.Add(curve4);
                LineTool lineSegmentFragmentFromCurve3 = ShapeHelper.GetLineSegmentFragmentFromCurve(curve3, atStart: true);
                IDrawObject arrow3 = GetArrow(lineSegmentFragmentFromCurve3.LineParam.StartPoint, lineSegmentFragmentFromCurve3.LineParam.EndPoint);
                LineTool lineSegmentFragmentFromCurve4 = ShapeHelper.GetLineSegmentFragmentFromCurve(curve4, atStart: false);
                IDrawObject arrow4 = GetArrow(lineSegmentFragmentFromCurve4.LineParam.EndPoint, lineSegmentFragmentFromCurve4.LineParam.StartPoint);
                list.Add(arrow3);
                list.Add(arrow4);
            }
            IDrawObject dimensionText2 = GetDimensionText(startPoint3, dimensionText);
            if (dimensionText2 != null)
            {
                list.Add(dimensionText2);
            }
            DimensionText = dimensionText;
            return list;
        }

        private static UnitPoint GetIntersectionPoint(UnitPoint startPoint1, UnitPoint endPoint1, UnitPoint startPoint2, UnitPoint endPoint2)
        {
            return startPoint1.EqualsInPrecision4(startPoint2)
                ? startPoint1
                : startPoint1.EqualsInPrecision4(endPoint2)
                ? startPoint1
                : endPoint1.EqualsInPrecision4(startPoint2)
                ? endPoint1
                : endPoint1.EqualsInPrecision4(endPoint2)
                ? endPoint1
                : LineHelper.LinesIntersectPoint(startPoint1, endPoint1, startPoint2, endPoint2, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
        }

        private static void SwapPointsAccordingToIntersectionPoint(UnitPoint intersectionPoint, ref UnitPoint startPoint, ref UnitPoint endPoint)
        {
            if (PointHelper.Distance(intersectionPoint, endPoint) < PointHelper.Distance(intersectionPoint, startPoint))
            {
                PointHelper.SwapPoints(ref startPoint, ref endPoint);
            }
        }

        private static bool IsDimensionLineRequired(int lineNumber, UnitPoint targetPoint, UnitPoint startPoint1, UnitPoint endPoint1, UnitPoint startPoint2, UnitPoint endPoint2)
        {
            return lineNumber == 1
                ? !LineHelper.IsPointInLine(startPoint1, endPoint1, targetPoint, 0.0)
                : !LineHelper.IsPointInLine(startPoint2, endPoint2, targetPoint, 0.0);
        }

        private static LineTool GetDimensionLine(bool isOppositeLine, int lineNumber, double dimensionCurveRadius, UnitPoint targetPoint, UnitPoint intersectionPoint, UnitPoint startPoint1, UnitPoint endPoint1, UnitPoint startPoint2, UnitPoint endPoint2)
        {
            return isOppositeLine
                ? lineNumber == 1
                    ? LineHelper.IsPointInLine(startPoint1, endPoint1, intersectionPoint, 0.0)
                        ? LineTool.GetLine(new LineParameter(startPoint1, targetPoint))
                        : LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                    : LineHelper.IsPointInLine(startPoint2, endPoint2, intersectionPoint, 0.0)
                    ? LineTool.GetLine(new LineParameter(startPoint2, targetPoint))
                    : LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                : lineNumber == 1
                ? dimensionCurveRadius < PointHelper.Distance(intersectionPoint, startPoint1)
                    ? LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                    : LineTool.GetLine(new LineParameter(endPoint1, targetPoint))
                : dimensionCurveRadius < PointHelper.Distance(intersectionPoint, startPoint2)
                ? LineTool.GetLine(new LineParameter(intersectionPoint, targetPoint))
                : LineTool.GetLine(new LineParameter(endPoint2, targetPoint));
        }

        private static Tuple<LineData, LineData> FindPairOfLines(UnitPoint intersectionPoint, UnitPoint mousePoint, UnitPoint endPoint1, UnitPoint endPoint2, UnitPoint oppositeEndPoint1, UnitPoint oppositeEndPoint2)
        {
            double num = LineHelper.LineAngle(intersectionPoint, mousePoint);
            List<LineData> list =
            [
                new LineData(isOppositeLine: false, 1, LineHelper.LineAngle(intersectionPoint, endPoint1)),
                new LineData(isOppositeLine: false, 2, LineHelper.LineAngle(intersectionPoint, endPoint2)),
                new LineData(isOppositeLine: true, 1, LineHelper.LineAngle(intersectionPoint, oppositeEndPoint1)),
                new LineData(isOppositeLine: true, 2, LineHelper.LineAngle(intersectionPoint, oppositeEndPoint2)),
            ];
            List<LineData> source = list;
            source = [.. source.OrderBy(x => x.Angle)];
            int lineIndex = 0;
            LineData lineData;
            LineData lineData2;
            while (true)
            {
                if (lineIndex < source.Count)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(lineIndex, source.Count);
                    lineData = source[lineIndex];
                    lineData2 = source[nextIndex];
                    if (num > lineData.Angle && !(num >= lineData2.Angle))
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
            return Tuple.Create(lineData, lineData2);
        }

        public override void AddOffset(UnitPoint offset)
        {
            base.AddOffset(offset);
            Step1point += offset;
            Step2point += offset;
            Step3point += offset;
        }

        public void UpdateParametersForImportedDimension(IDrawObject targetParentObject1, IDrawObject? targetChildObject1, IDrawObject targetParentObject2, IDrawObject? targetChildObject2)
        {
            DimensionOwnerDetails =
            [
                new(targetParentObject1, GetTargetPoints(targetParentObject1, targetChildObject1)),
                new(targetParentObject2, GetTargetPoints(targetParentObject2, targetChildObject2))
            ];
            SetDimensionOwnerType(targetParentObject1);
            SetDimensionOwnerType(targetParentObject2);
            MousePoint = Step3point;
            DimensionObjects = GetDimensionObjects();
        }
    }
}
