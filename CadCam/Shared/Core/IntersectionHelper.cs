using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class IntersectionHelper
    {
        public enum IntersectionResult
        {
            Intersection,
            NoIntersection,
            Parallel
        }

        public static CollisionStatus CheckIntersection(IReadOnlyList<IDrawObject> drawObjects, IReadOnlyList<IDrawObject> drawingObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(drawingObjects);
            List<IDrawObject> list = [.. drawObjects];
            List<IDrawObject> otherDrawObjects = [.. drawingObjects];
            List<IDrawObject> thirdDrawObjects = [];
            List<IDrawObject> fourthDrawObjects = [];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject otherDrawObject = list[i];
                SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRect = otherDrawObject.GetBoundingRect();
                for (int j = 0; j < otherDrawObjects.Count; j++)
                {
                    IDrawObject thirdDrawObject = otherDrawObjects[j];
                    SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRect2 = thirdDrawObject.GetBoundingRect();
                    if (RectangleHelper.IntersectsWithHavingZeroHeightOrWidth(boundingRect, boundingRect2) || boundingRect.IntersectsWith(boundingRect2) || boundingRect.ContainsIn4Precision(boundingRect2))
                    {
                        if (!thirdDrawObjects.Exists(drawObject3 => drawObject3 == otherDrawObject))
                        {
                            thirdDrawObjects.Add(otherDrawObject);
                            if (list.Count > 0 && i < list.Count)
                            {
                                list.RemoveAt(i);
                                i--;
                            }
                        }
                        if (!fourthDrawObjects.Exists(drawObject3 => drawObject3 == thirdDrawObject))
                        {
                            fourthDrawObjects.Add(thirdDrawObject);
                            if (otherDrawObjects.Count > 0 && j < otherDrawObjects.Count)
                            {
                                otherDrawObjects.RemoveAt(j);
                                j--;
                            }
                        }
                    }
                    if (list.Count == 0 || otherDrawObjects.Count == 0)
                    {
                        break;
                    }
                }
                if (list.Count == 0 || otherDrawObjects.Count == 0)
                {
                    break;
                }
            }
            for (int num = 0; num < thirdDrawObjects.Count; num++)
            {
                IDrawObject drawObject = thirdDrawObjects[num];
                for (int index = 0; index < fourthDrawObjects.Count; index++)
                {
                    IDrawObject secondDrawObject = fourthDrawObjects[index];
                    CollisionStatus? collisionStatus = CheckIntersection(drawObject, secondDrawObject);
                    if (collisionStatus is null)
                    {
                        continue;
                    }

                    if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        if (CheckObjectsIntersectingOrConnected(drawObject, secondDrawObject))
                        {
                            return collisionStatus;
                        }
                    }
                    else
                    {
                        if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            continue;
                        }
                        if ((drawObject.ObjectType != CommonEnums.EShape.Arc && drawObject.ObjectType != CommonEnums.EShape.Curve) || (secondDrawObject.ObjectType != CommonEnums.EShape.Arc && secondDrawObject.ObjectType != CommonEnums.EShape.Curve))
                        {
                            if (drawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter firstLine }
                                && secondDrawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter secondLine }
                                && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore && secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                            {
                                CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(firstLine, secondLine);
                                if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                                {
                                    return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                                }
                            }
                        }
                        else
                        {
                            CurveParameter? firstCurve = drawObject is ArcTool firstArc
                                ? ArcHelper.ConvertArcToCurve(firstArc).CurveParam : (drawObject.Clone() as CurveTool)?.CurveParam;
                            CurveParameter? secondCurve = secondDrawObject is ArcTool secondArc
                                ? ArcHelper.ConvertArcToCurve(secondArc).CurveParam : (secondDrawObject.Clone() as CurveTool)?.CurveParam;
                            if (firstCurve != null && secondCurve != null
                                && (ArcHelper.IsPointOnCurve(firstCurve, secondCurve.ArcCenter) || ArcHelper.IsPointOnCurve(secondCurve, firstCurve.ArcCenter)))
                            {
                                return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                            }
                        }
                    }
                }
            }
            return new CollisionStatus();
        }

        public static CollisionStatus? CheckIntersection(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject)
        {
            IDrawObject? first = firstDrawObject is ArcTool firstArc ? ArcHelper.ConvertArcToCurve(firstArc) : firstDrawObject;
            IDrawObject? second = secondDrawObject is ArcTool secondArc ? ArcHelper.ConvertArcToCurve(secondArc) : secondDrawObject;
            double tolerance = CommonConstants.IntersectionTestTolerance;
            return (first, second) switch
            {
                (LineTool line, LineTool other) => LineLineIntersection(line.LineParam, other.LineParam, CommonConstants.LineIntersectionTolerance),
                (LineTool line, CurveTool curve) => LineCurveIntersection(line.LineParam, curve.CurveParam, tolerance),
                (LineTool line, CircleTool circle) => LineCircleIntersection(line.LineParam, circle.CircleParam, tolerance),
                (LineTool line, EllipseTool ellipse) => LineEllipseIntersection(line, ellipse, checkForSegmentOnly: true).CollisionStatus,
                (CurveTool curve, LineTool line) => CurveLineIntersection(curve.CurveParam, line.LineParam, tolerance),
                (CurveTool curve, CurveTool other) => CurveCurveIntersection(curve.CurveParam, other.CurveParam, tolerance),
                (CurveTool curve, CircleTool circle) => CurveCircleIntersection(curve.CurveParam, circle.CircleParam, tolerance),
                (CircleTool circle, LineTool line) => CircleLineIntersection(circle.CircleParam, line.LineParam, tolerance),
                (CircleTool circle, CurveTool curve) => CircleCurveIntersection(circle.CircleParam, curve.CurveParam, tolerance),
                (CircleTool circle, CircleTool other) => CircleCircleIntersection(circle.CircleParam, other.CircleParam, tolerance),
                (EllipseTool ellipse, LineTool line) => LineEllipseIntersection(line, ellipse, checkForSegmentOnly: true).CollisionStatus,
                _ => null
            };
        }

        public static CollisionStatus? QuickCheckIntersectionOnly(IDrawObject? firstDrawObject, IDrawObject? secondDrawObject, double tolerance)
        {
            return (firstDrawObject, secondDrawObject) switch
            {
                (LineTool line, LineTool other) => QuickLineLineIntersectionOnly(line.LineParam, other.LineParam, tolerance),
                (LineTool line, CurveTool curve) => QuickLineCurveIntersection(line.LineParam, curve.CurveParam, tolerance),
                (LineTool line, CircleTool circle) => QuickLineCircleIntersectionOnly(line.LineParam, circle.CircleParam),
                (LineTool line, EllipseTool ellipse) => QuickLineEllipseIntersectionOnly(line, ellipse, checkForSegmentOnly: true),
                (LineTool line, RectangleTool rectangle) => QuickLineRectangleIntersectionOnly(line.LineParam, rectangle.RectangleParam, tolerance),
                (RectangleTool rectangle, LineTool line) => QuickLineRectangleIntersectionOnly(line.LineParam, rectangle.RectangleParam, tolerance),
                (CurveTool curve, LineTool line) => QuickCurveLineIntersectionOnly(curve.CurveParam, line.LineParam, tolerance),
                (CurveTool curve, CurveTool other) => QuickCurveCurveIntersectionOnly(curve.CurveParam, other.CurveParam, tolerance),
                (CurveTool curve, CircleTool circle) => QuickCurveCircleIntersectionOnly(curve.CurveParam, circle.CircleParam, tolerance),
                (CircleTool circle, LineTool line) => QuickCircleLineIntersectionOnly(circle.CircleParam, line.LineParam),
                (CircleTool circle, CurveTool curve) => QuickCircleCurveIntersectionOnly(circle.CircleParam, curve.CurveParam, tolerance),
                (CircleTool circle, CircleTool other) => QuickCircleCircleIntersectionOnly(circle.CircleParam, other.CircleParam),
                (EllipseTool ellipse, LineTool line) => QuickLineEllipseIntersectionOnly(line, ellipse, checkForSegmentOnly: true),
                _ => null
            };
        }

        public static bool CheckObjectsIntersectingOrConnected(IDrawObject firstDrawObject, IDrawObject secondDrawObject, double connectionTolerance = 0.01)
        {
            return (firstDrawObject, secondDrawObject) switch
            {
                ({ ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve },
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }) =>
                    LineCurveIntersectionOrConnected(line, curve, connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve },
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }) =>
                    CurveCurveIntersectionOrConnected(curve, arc.GetCurveParameter(), connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line },
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter other }) =>
                    LineLineIntersectionOrConnected(line, other, connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line },
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }) =>
                    LineCurveIntersectionOrConnected(line, arc.GetCurveParameter(), connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc },
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }) =>
                    LineCurveIntersectionOrConnected(line, arc.GetCurveParameter(), connectionTolerance),
                ({ ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc },
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter other }) =>
                    CurveCurveIntersectionOrConnected(arc.GetCurveParameter(), other.GetCurveParameter(), connectionTolerance),
                _ => false
            };
        }

        public static bool LineLineIntersectionOrConnected(LineParameter firstLineParameter, LineParameter secondLineParameter, double connectionTolerance = 0.01)
        {
            UnitPoint iP = UnitPoint.Empty;
            if (LineLineIntersection(firstLineParameter, secondLineParameter, CommonConstants.IntersectionTestTolerance, ref iP) != 0)
            {
                CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(firstLineParameter, secondLineParameter);
                if (lineOverLapType == CommonEnums.LineOverLapType.NoOverlap)
                {
                    LineTool line = LineTool.GetLine(firstLineParameter);
                    LineTool line2 = LineTool.GetLine(secondLineParameter);
                    if (ShapeHelper.IsObjectsConnected(line, line2, connectionTolerance))
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }

        public static bool LineCurveIntersectionOrConnected(LineParameter firstLineParameter, CurveParameter secondCurveParameter, double connectionTolerance = 0.01)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num = CurveLineIntersection(secondCurveParameter, firstLineParameter, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            if (num != 0)
            {
                if (num > 1)
                {
                    return true;
                }
                LineTool line = LineTool.GetLine(firstLineParameter);
                CurveTool curve = CurveTool.GetCurve(secondCurveParameter);
                return !ShapeHelper.IsObjectsConnected(line, curve, connectionTolerance);
            }
            return false;
        }

        public static bool CurveCurveIntersectionOrConnected(CurveParameter firstCurveParameter, CurveParameter secondCurveParameter, double connectionTolerance = 0.01)
        {
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num = CurveCurveIntersection(firstCurveParameter, secondCurveParameter, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            if (num != 0)
            {
                if (num > 1)
                {
                    ArgumentNullException.ThrowIfNull(firstCurveParameter);
                    double double_ = LineHelper.LineAngle(firstCurveParameter.CenterPoint, iP);
                    double double_2 = LineHelper.LineAngle(firstCurveParameter.CenterPoint, iP2);
                    ArgumentNullException.ThrowIfNull(secondCurveParameter);
                    double double_3 = LineHelper.LineAngle(secondCurveParameter.CenterPoint, iP);
                    double double_4 = LineHelper.LineAngle(secondCurveParameter.CenterPoint, iP2);
                    double double_5 = 0.1;
                    if (!Smethod0(firstCurveParameter.StartAngle, firstCurveParameter.EndAngle, double_, double_2, double_5) || !Smethod0(secondCurveParameter.StartAngle, secondCurveParameter.EndAngle, double_3, double_4, double_5))
                    {
                        return true;
                    }
                }
                CurveTool curve = CurveTool.GetCurve(firstCurveParameter);
                CurveTool curve2 = CurveTool.GetCurve(secondCurveParameter);
                return !ShapeHelper.IsObjectsConnected(curve, curve2, connectionTolerance);
            }
            return false;
        }

        private static bool Smethod0(double startAngle, double endAngle, double double_2, double double_3, double double_4)
        {
            return (startAngle.EqualsInPrecision(double_2, double_4) && startAngle.EqualsInPrecision(double_3, double_4)) || (endAngle.EqualsInPrecision(double_2, double_4) && endAngle.EqualsInPrecision(double_3, double_4));
        }

        public static CollisionStatus CheckIntersection(UnitPoint firstUnitPoint, double double0, UnitPoint secondUnitPoint, double double1, double double2)
        {
            CollisionStatus collisionStatus = new();
            if (firstUnitPoint.X == secondUnitPoint.X && firstUnitPoint.Y == secondUnitPoint.Y && double0 == double1)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                collisionStatus.CollisionRemovalDistanceY = (double0 * 2.0) + double2;
                return collisionStatus;
            }
            double num = secondUnitPoint.Y - firstUnitPoint.Y;
            double num2 = secondUnitPoint.X - firstUnitPoint.X;
            double num3 = double0 + double1;
            double num4 = num2 * num2;
            double num5 = num * num;
            double num6 = num4 + num5;
            double num7 = num3 * num3;
            if (num6 <= num7)
            {
                double num8 = Math.Sqrt(num7 - num4);
                double num9 = Math.Abs(double0 - double1);
                double num10 = Math.Abs(PointHelper.Distance(firstUnitPoint, secondUnitPoint));
                collisionStatus.Intersection = (!(num10 < num9)) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside;
                collisionStatus.CollisionRemovalDistanceY = num8 + double2;
            }
            else
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CheckIntersection(UnitPoint firstFirstUnitPoint, double double0, UnitPoint secondFirstUnitPoint, UnitPoint unitPoint, double double1)
        {
            CollisionStatus? collisionStatus = null;
            double num = 0.0;
            double num2 = 0.0;
            while (true)
            {
                UnitPoint otherUnitPoint = default;
                UnitPoint secondUnitPoint = default;
                CollisionStatus collisionStatus2 = Smethod1(firstFirstUnitPoint, double0, secondFirstUnitPoint, unitPoint, ref otherUnitPoint, ref secondUnitPoint);
                if (collisionStatus == null)
                {
                    CollisionStatus collisionStatus3 = new()
                    {
                        Intersection = collisionStatus2.Intersection
                    };
                    collisionStatus = collisionStatus3;
                }
                if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    break;
                }
                UnitPoint thirdUnitPoint = default;
                UnitPoint fourthUnitPoint = default;
                UnitPoint unitPoint_7 = default;
                UnitPoint unitPoint_8 = default;
                UnitPoint unitPoint_9 = default;
                UnitPoint unitPoint_10 = default;
                double num3 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(firstFirstUnitPoint, otherUnitPoint, 0.0)));
                double num4 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(firstFirstUnitPoint, secondUnitPoint, 0.0)));
                if (num3 >= 0.0 && num3 <= 180.0 && num4 >= 0.0 && num4 <= 180.0)
                {
                    UnitPoint otherSecondUnitPoint = default;
                    bool flag = false;
                    bool flag2 = false;
                    bool flag3 = true;
                    if (otherUnitPoint.X == secondFirstUnitPoint.X && otherUnitPoint.Y == secondFirstUnitPoint.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == secondFirstUnitPoint.X && secondUnitPoint.Y == secondFirstUnitPoint.Y)
                    {
                        flag2 = true;
                    }
                    if (otherUnitPoint.X == unitPoint.X && otherUnitPoint.Y == unitPoint.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == unitPoint.X && secondUnitPoint.Y == unitPoint.Y)
                    {
                        flag2 = true;
                    }
                    if (flag && !flag2)
                    {
                        double num5 = 0.0;
                        double num6 = 0.0;
                        UnitPoint unitPoint_12 = otherUnitPoint;
                        otherSecondUnitPoint.X = otherUnitPoint.X;
                        otherSecondUnitPoint.Y = otherUnitPoint.Y + (double0 * 2.0);
                        CollisionStatus collisionStatus4 = Smethod1(firstFirstUnitPoint, double0, unitPoint_12, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (collisionStatus4.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num5 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint unitPoint_13 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus collisionStatus5 = Smethod1(firstFirstUnitPoint, double0, unitPoint_13, new UnitPoint(unitPoint_13.X, unitPoint_13.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                        if (collisionStatus5.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num6 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        collisionStatus2.CollisionRemovalDistanceY = (num5 < num6) ? num6 : num5;
                    }
                    else if (flag2 && !flag)
                    {
                        double num7 = 0.0;
                        double num8 = 0.0;
                        UnitPoint unitPoint_12 = secondUnitPoint;
                        otherSecondUnitPoint.X = secondUnitPoint.X;
                        otherSecondUnitPoint.Y = secondUnitPoint.Y + (double0 * 2.0);
                        CollisionStatus collisionStatus6 = Smethod1(firstFirstUnitPoint, double0, unitPoint_12, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (collisionStatus6.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num7 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint unitPoint_14 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus collisionStatus7 = Smethod1(firstFirstUnitPoint, double0, unitPoint_14, new UnitPoint(unitPoint_14.X, unitPoint_14.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                        if (collisionStatus7.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num8 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        collisionStatus2.CollisionRemovalDistanceY = (num7 < num8) ? num8 : num7;
                    }
                    else if (flag2)
                    {
                        double num9 = 0.0;
                        double num10 = 0.0;
                        UnitPoint unitPoint_15 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        if (PointHelper.Distance(firstFirstUnitPoint, otherUnitPoint) < double0)
                        {
                            _ = Smethod1(firstFirstUnitPoint, double0, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y + (double0 * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                            num9 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        if (PointHelper.Distance(firstFirstUnitPoint, secondUnitPoint) < double0)
                        {
                            _ = Smethod1(firstFirstUnitPoint, double0, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                            num10 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        _ = Smethod1(firstFirstUnitPoint, double0, unitPoint_15, new UnitPoint(unitPoint_15.X, unitPoint_15.Y + (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                        double num11 = PointHelper.Distance(unitPoint_7, unitPoint_8);
                        if (num2 != 0.0 && num11 > num2)
                        {
                            num11 = 0.0;
                            flag3 = false;
                        }
                        double num12 = (num9 >= num10) ? num9 : num10;
                        if (num12 < num11)
                        {
                            num12 = num11;
                        }
                        collisionStatus2.CollisionRemovalDistanceY = num12;
                    }
                    else if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                    {
                        if (secondFirstUnitPoint.Y != unitPoint.Y)
                        {
                            collisionStatus2.CollisionRemovalDistanceY = (secondFirstUnitPoint.Y > unitPoint.Y) ? PointHelper.Distance(unitPoint, otherUnitPoint) : PointHelper.Distance(secondFirstUnitPoint, otherUnitPoint);
                        }
                        flag3 = false;
                    }
                    else
                    {
                        UnitPoint unitPoint_16 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        _ = Smethod1(firstFirstUnitPoint, double0, unitPoint_16, new UnitPoint(unitPoint_16.X, unitPoint_16.Y + (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                        collisionStatus2.CollisionRemovalDistanceY = PointHelper.Distance(unitPoint_7, unitPoint_8);
                    }
                    if (flag3)
                    {
                        secondFirstUnitPoint.X = secondFirstUnitPoint.X;
                        secondFirstUnitPoint.Y = secondFirstUnitPoint.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                        unitPoint.X = unitPoint.X;
                        unitPoint.Y = unitPoint.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                        num += collisionStatus2.CollisionRemovalDistanceY;
                        num2 = collisionStatus2.CollisionRemovalDistanceY;
                        continue;
                    }
                    num += collisionStatus2.CollisionRemovalDistanceY;
                    break;
                }
                double num13 = 0.0;
                double num14 = 0.0;
                UnitPoint unitPoint_17 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                if (num3 > 180.0)
                {
                    _ = Smethod1(firstFirstUnitPoint, double0, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y + (double0 * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                    num13 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                }
                if (num4 > 180.0)
                {
                    _ = Smethod1(firstFirstUnitPoint, double0, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                    num14 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                }
                _ = Smethod1(firstFirstUnitPoint, double0, unitPoint_17, new UnitPoint(unitPoint_17.X, unitPoint_17.Y + (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                double num15 = PointHelper.Distance(unitPoint_7, unitPoint_8);
                double num16 = (num13 >= num14) ? num13 : num14;
                if (num16 < num15)
                {
                    num16 = num15;
                }
                collisionStatus2.CollisionRemovalDistanceY = num16;
                bool flag4 = true;
                if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                {
                    if (secondFirstUnitPoint.Y == unitPoint.Y)
                    {
                        flag4 = false;
                    }
                    else if (unitPoint.Y >= otherUnitPoint.Y && secondFirstUnitPoint.Y >= otherUnitPoint.Y)
                    {
                        flag4 = false;
                    }
                }
                if (flag4)
                {
                    secondFirstUnitPoint.X = secondFirstUnitPoint.X;
                    secondFirstUnitPoint.Y = secondFirstUnitPoint.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                    unitPoint.X = unitPoint.X;
                    unitPoint.Y = unitPoint.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                    num += collisionStatus2.CollisionRemovalDistanceY;
                    num2 = collisionStatus2.CollisionRemovalDistanceY;
                    continue;
                }
                num += collisionStatus2.CollisionRemovalDistanceY;
                break;
            }
            if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
            {
                collisionStatus.CollisionRemovalDistanceY = num + double1 + 2.0;
            }
            return collisionStatus;
        }

        private static CollisionStatus Smethod1(UnitPoint firstUnitPoint, double double_0, UnitPoint unitPoint, UnitPoint secondUnitPoint, ref UnitPoint firstSecondUnitPoint, ref UnitPoint secondSecondUnitPoint)
        {
            double num = Math.Round(firstUnitPoint.X, 3);
            double num2 = Math.Round(firstUnitPoint.Y, 3);
            double num3 = Math.Round(unitPoint.X, 3);
            double num4 = Math.Round(unitPoint.Y, 3);
            double num5 = Math.Round(secondUnitPoint.X, 3);
            double num6 = Math.Round(secondUnitPoint.Y, 3);
            CollisionStatus collisionStatus = new();
            double num7 = num5 - num3;
            double num8 = num6 - num4;
            double num9 = (num7 * num7) + (num8 * num8);
            double num10 = 2.0 * ((num7 * (num3 - num)) + (num8 * (num4 - num2)));
            double num11 = ((num3 - num) * (num3 - num)) + ((num4 - num2) * (num4 - num2)) - (double_0 * double_0);
            double num12 = (num10 * num10) - (4.0 * num9 * num11);
            if ((num9 <= 1E-07) | (Math.Round(num12, 3) < 0.0))
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
            }
            else if (num12 == 0.0)
            {
                double num13 = (0.0 - num10) / (2.0 * num9);
                if (num13 is >= 0.0 and <= 1.0)
                {
                    firstSecondUnitPoint.X = num3 + (num13 * num7);
                    firstSecondUnitPoint.Y = num4 + (num13 * num8);
                    secondSecondUnitPoint = firstSecondUnitPoint;
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
                else
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
                }
            }
            else
            {
                bool flag = false;
                bool flag2 = false;
                double num13 = (0.0 - num10 + Math.Sqrt(Math.Round(num12, 3))) / (2.0 * num9);
                if (num13 is >= 0.0 and <= 1.0)
                {
                    flag = true;
                    firstSecondUnitPoint.X = num3 + (num13 * num7);
                    firstSecondUnitPoint.Y = num4 + (num13 * num8);
                }
                else
                {
                    firstSecondUnitPoint.X = secondUnitPoint.X;
                    firstSecondUnitPoint.Y = secondUnitPoint.Y;
                }
                num13 = (0.0 - num10 - Math.Sqrt(Math.Round(num12, 3))) / (2.0 * num9);
                if (num13 is >= 0.0 and <= 1.0)
                {
                    flag2 = true;
                    secondSecondUnitPoint.X = num3 + (num13 * num7);
                    secondSecondUnitPoint.Y = num4 + (num13 * num8);
                }
                else
                {
                    secondSecondUnitPoint.X = unitPoint.X;
                    secondSecondUnitPoint.Y = unitPoint.Y;
                }
                if (!flag && !flag2)
                {
                    double num14 = Math.Round(PointHelper.Distance(firstUnitPoint, firstSecondUnitPoint));
                    double num15 = Math.Round(PointHelper.Distance(firstUnitPoint, secondSecondUnitPoint));
                    double_0 = Math.Round(double_0);
                    collisionStatus.Intersection = (num14 <= double_0 && !(num15 > double_0)) ? CollisionStatus.IntersectionStatus.IsInside : ((!(num14 > double_0) || num15 <= double_0) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.NoIntersection);
                }
                else
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                }
            }
            return collisionStatus;
        }

        public static CollisionStatus CheckIntersection(UnitPoint firstFirstUnitPoint, UnitPoint unitPoint1, UnitPoint secondFirstUnitPoint, double double0, double double1)
        {
            CollisionStatus? collisionStatus = null;
            double num = 0.0;
            double num2 = 0.0;
            int num3 = 0;
            UnitPoint unitPoint = secondFirstUnitPoint;
            while (true)
            {
                UnitPoint otherUnitPoint = default;
                UnitPoint secondUnitPoint = default;
                num3++;
                CollisionStatus collisionStatus2 = Smethod1(secondFirstUnitPoint, double0, firstFirstUnitPoint, unitPoint1, ref otherUnitPoint, ref secondUnitPoint);
                if (collisionStatus == null)
                {
                    CollisionStatus collisionStatus3 = new()
                    {
                        Intersection = collisionStatus2.Intersection
                    };
                    collisionStatus = collisionStatus3;
                    if (collisionStatus2.Intersection != CollisionStatus.IntersectionStatus.NoIntersection && firstFirstUnitPoint.X == unitPoint1.X && otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                    {
                        num = PointHelper.Distance(otherUnitPoint, (firstFirstUnitPoint.Y > unitPoint1.Y) ? firstFirstUnitPoint : unitPoint1);
                        break;
                    }
                }
                if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    break;
                }
                UnitPoint thirdUnitPoint = default;
                UnitPoint fourthUnitPoint = default;
                UnitPoint unitPoint_7 = default;
                UnitPoint unitPoint_8 = default;
                UnitPoint unitPoint_9 = default;
                UnitPoint unitPoint_10 = default;
                double num4 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(secondFirstUnitPoint, otherUnitPoint, 0.0)));
                double num5 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(secondFirstUnitPoint, secondUnitPoint, 0.0)));
                if ((num4 >= 180.0 && num4 <= 360.0 && num5 >= 180.0 && num5 <= 360.0) || (Math.Round(num4) == 0.0 && Math.Round(num5) == 0.0))
                {
                    UnitPoint otherSecondUnitPoint = default;
                    bool flag = false;
                    bool flag2 = false;
                    bool flag3 = true;
                    if (otherUnitPoint.X == firstFirstUnitPoint.X && otherUnitPoint.Y == firstFirstUnitPoint.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == firstFirstUnitPoint.X && secondUnitPoint.Y == firstFirstUnitPoint.Y)
                    {
                        flag2 = true;
                    }
                    if (otherUnitPoint.X == unitPoint1.X && otherUnitPoint.Y == unitPoint1.Y)
                    {
                        flag = true;
                    }
                    if (secondUnitPoint.X == unitPoint1.X && secondUnitPoint.Y == unitPoint1.Y)
                    {
                        flag2 = true;
                    }
                    if (flag && !flag2)
                    {
                        double num6 = 0.0;
                        double num7 = 0.0;
                        UnitPoint unitPoint_12 = otherUnitPoint;
                        otherSecondUnitPoint.X = otherUnitPoint.X;
                        otherSecondUnitPoint.Y = otherUnitPoint.Y - (double0 * 2.0);
                        CollisionStatus collisionStatus4 = Smethod1(secondFirstUnitPoint, double0, unitPoint_12, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (collisionStatus4.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num6 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint unitPoint_13 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus collisionStatus5 = Smethod1(secondFirstUnitPoint, double0, unitPoint_13, new UnitPoint(unitPoint_13.X, unitPoint_13.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                        if (collisionStatus5.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num7 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        collisionStatus2.CollisionRemovalDistanceY = (num6 < num7) ? num7 : num6;
                    }
                    else if (flag2 && !flag)
                    {
                        double num8 = 0.0;
                        double num9 = 0.0;
                        UnitPoint unitPoint_12 = secondUnitPoint;
                        otherSecondUnitPoint.X = secondUnitPoint.X;
                        otherSecondUnitPoint.Y = secondUnitPoint.Y - (double0 * 2.0);
                        CollisionStatus collisionStatus6 = Smethod1(secondFirstUnitPoint, double0, unitPoint_12, otherSecondUnitPoint, ref thirdUnitPoint, ref fourthUnitPoint);
                        if (collisionStatus6.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num8 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        UnitPoint unitPoint_14 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        CollisionStatus collisionStatus7 = Smethod1(secondFirstUnitPoint, double0, unitPoint_14, new UnitPoint(unitPoint_14.X, unitPoint_14.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                        if (collisionStatus7.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num9 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        collisionStatus2.CollisionRemovalDistanceY = (num8 < num9) ? num9 : num8;
                    }
                    else if (flag2)
                    {
                        double num10 = 0.0;
                        double num11 = 0.0;
                        UnitPoint unitPoint_15 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        if (PointHelper.Distance(secondFirstUnitPoint, otherUnitPoint) < double0)
                        {
                            _ = Smethod1(secondFirstUnitPoint, double0, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y - (double0 * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                            num10 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                        }
                        if (PointHelper.Distance(secondFirstUnitPoint, secondUnitPoint) < double0)
                        {
                            _ = Smethod1(secondFirstUnitPoint, double0, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                            num11 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        _ = Smethod1(secondFirstUnitPoint, double0, unitPoint_15, new UnitPoint(unitPoint_15.X, unitPoint_15.Y - (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                        double num12 = PointHelper.Distance(unitPoint_7, unitPoint_8);
                        if (num2 != 0.0 && num12 > num2)
                        {
                            num12 = 0.0;
                            flag3 = false;
                        }
                        double num13 = (num10 >= num11) ? num10 : num11;
                        if (num13 < num12)
                        {
                            num13 = num12;
                        }
                        collisionStatus2.CollisionRemovalDistanceY = num13;
                    }
                    else if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                    {
                        if (firstFirstUnitPoint.Y != unitPoint1.Y)
                        {
                            collisionStatus2.CollisionRemovalDistanceY = (firstFirstUnitPoint.Y > unitPoint1.Y) ? PointHelper.Distance(unitPoint1, otherUnitPoint) : PointHelper.Distance(firstFirstUnitPoint, otherUnitPoint);
                        }
                        flag3 = false;
                    }
                    else
                    {
                        UnitPoint unitPoint_16 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                        _ = Smethod1(secondFirstUnitPoint, double0, unitPoint_16, new UnitPoint(unitPoint_16.X, unitPoint_16.Y - (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                        collisionStatus2.CollisionRemovalDistanceY = PointHelper.Distance(unitPoint_7, unitPoint_8);
                    }
                    if (flag3)
                    {
                        secondFirstUnitPoint.X = secondFirstUnitPoint.X;
                        secondFirstUnitPoint.Y = secondFirstUnitPoint.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                        num += collisionStatus2.CollisionRemovalDistanceY;
                        num2 = collisionStatus2.CollisionRemovalDistanceY;
                        continue;
                    }
                    num += collisionStatus2.CollisionRemovalDistanceY;
                    break;
                }
                double num14 = 0.0;
                double num15 = 0.0;
                UnitPoint unitPoint_17 = LineHelper.LineMidpoint(otherUnitPoint, secondUnitPoint);
                if (num4 < 180.0)
                {
                    _ = Smethod1(secondFirstUnitPoint, double0, otherUnitPoint, new UnitPoint(otherUnitPoint.X, otherUnitPoint.Y - (double0 * 2.0)), ref thirdUnitPoint, ref fourthUnitPoint);
                    num14 = PointHelper.Distance(thirdUnitPoint, fourthUnitPoint);
                }
                if (num5 < 180.0)
                {
                    _ = Smethod1(secondFirstUnitPoint, double0, secondUnitPoint, new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                    num15 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                }
                _ = Smethod1(secondFirstUnitPoint, double0, unitPoint_17, new UnitPoint(unitPoint_17.X, unitPoint_17.Y - (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                double num16 = PointHelper.Distance(unitPoint_7, unitPoint_8);
                double num17 = (num14 >= num15) ? num14 : num15;
                if (num17 < num16)
                {
                    num17 = num16;
                }
                collisionStatus2.CollisionRemovalDistanceY = num17;
                bool flag4 = true;
                if (otherUnitPoint.X == secondUnitPoint.X && secondUnitPoint.Y == otherUnitPoint.Y)
                {
                    if (firstFirstUnitPoint.Y == unitPoint1.Y)
                    {
                        flag4 = false;
                    }
                    else if (unitPoint1.Y >= otherUnitPoint.Y && firstFirstUnitPoint.Y >= otherUnitPoint.Y)
                    {
                        flag4 = false;
                    }
                }
                if (flag4)
                {
                    secondFirstUnitPoint.X = secondFirstUnitPoint.X;
                    secondFirstUnitPoint.Y = secondFirstUnitPoint.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                    num += collisionStatus2.CollisionRemovalDistanceY;
                    num2 = collisionStatus2.CollisionRemovalDistanceY;
                    continue;
                }
                num += collisionStatus2.CollisionRemovalDistanceY;
                break;
            }
            if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
            {
                collisionStatus.CollisionRemovalDistanceY = num + double1 + 2.0;
            }
            if (unitPoint.Y + collisionStatus.CollisionRemovalDistanceY < secondFirstUnitPoint.Y)
            {
                double num18 = secondFirstUnitPoint.Y - (unitPoint.Y + collisionStatus.CollisionRemovalDistanceY);
                collisionStatus.CollisionRemovalDistanceY += num18;
            }
            return collisionStatus;
        }

        public static bool CheckIntersection(double double0, double double1, double double2, double double3, double double4, double double5, double double6, double double7)
        {
            double num = double4;
            double num2 = double6;
            if (double4 > double6)
            {
                num = double6;
                num2 = double4;
            }
            if (num2 > double2)
            {
                num2 = double2;
            }
            if (num < double0)
            {
                num = double0;
            }
            if (num > num2)
            {
                return false;
            }
            double num3 = double5;
            double num4 = double7;
            double num5 = double6 - double4;
            if (Math.Abs(num5) > 1E-07)
            {
                double num6 = (double7 - double5) / num5;
                double num7 = double5 - (num6 * double4);
                num3 = (num6 * num) + num7;
                num4 = (num6 * num2) + num7;
            }
            if (num3 > num4)
            {
                (num3, num4) = (num4, num3);
            }
            if (num4 > double3)
            {
                num4 = double3;
            }
            if (num3 < double1)
            {
                num3 = double1;
            }
            return num3 <= num4;
        }

        public static IntersectionResult LineSegmentsIntersect(double firstXWhole, double firstYWhole, double secondXWhole, double secondYWhole, double thirdXWhole, double thirdYWhole, double fourthXWhole, double fourthYWhole, ref double double8, ref double double9)
        {
            double num = ((fourthYWhole - thirdYWhole) * (secondXWhole - firstXWhole)) - ((fourthXWhole - thirdXWhole) * (secondYWhole - firstYWhole));
            if ((float)num == 0f)
            {
                return IntersectionResult.Parallel;
            }
            double num2 = ((fourthXWhole - thirdXWhole) * (firstYWhole - thirdYWhole)) - ((fourthYWhole - thirdYWhole) * (firstXWhole - thirdXWhole));
            double num3 = ((secondXWhole - firstXWhole) * (firstYWhole - thirdYWhole)) - ((secondYWhole - firstYWhole) * (firstXWhole - thirdXWhole));
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!((double)(float)num4 < 0.0) && !((double)(float)num4 > 1.0) && !((double)(float)num5 < 0.0) && (double)(float)num5 <= 1.0)
            {
                double8 = firstXWhole + (num4 * (secondXWhole - firstXWhole));
                double9 = firstYWhole + (num4 * (secondYWhole - firstYWhole));
                return IntersectionResult.Intersection;
            }
            return IntersectionResult.NoIntersection;
        }

        public static IntersectionResult LineSegmentsIntersect(LineParameter line1, LineParameter line2, ref double ix, ref double iy)
        {
            ArgumentNullException.ThrowIfNull(line1);
            ArgumentNullException.ThrowIfNull(line2);
            return LineSegmentsIntersect(line1.StartPoint.XWhole, line1.StartPoint.YWhole, line1.EndPoint.XWhole, line1.EndPoint.YWhole, line2.StartPoint.XWhole, line2.StartPoint.YWhole, line2.EndPoint.XWhole, line2.EndPoint.YWhole, ref ix, ref iy);
        }

        public static int ArcArcIntersection(ArcParameter first, ArcParameter second, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.X, first.CenterPoint.Y, first.Radius, second.CenterPoint.X, second.CenterPoint.Y, second.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointOnArc(first, iP1) && ArcHelper.IsPointOnArc(second, iP1))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnArc(first, iP2) && ArcHelper.IsPointOnArc(second, iP2))
            {
                num++;
            }
            return num;
        }

        public static int ArcLineIntersection(ArcParameter arc, LineParameter line, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.X, arc.CenterPoint.Y, arc.Radius, line.StartPoint.X, line.StartPoint.Y, line.EndPoint.X, line.EndPoint.Y, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            if (iP1.EqualsInPrecision4(iP2))
            {
                num = 1;
            }
            if (num == 1)
            {
                return ArcHelper.IsPointOnArc(arc, iP1) && LineHelper.IsPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0) ? 1 : 0;
            }
            int num2 = 0;
            if (ArcHelper.IsPointOnArc(arc, iP1) && LineHelper.IsPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
            {
                num2++;
            }
            else
            {
                iP1 = iP2;
            }
            return num2 + ((ArcHelper.IsPointOnArc(arc, iP2) && LineHelper.IsPointInLine(line.StartPoint, line.EndPoint, iP2, 0.0)) ? 1 : 0);
        }

        public static CollisionStatus QuickCurveCurveIntersectionOnly(CurveParameter fixedCurve, CurveParameter movingCurve, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveCurveIntersection(fixedCurve, movingCurve, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CurveCurveIntersection(CurveParameter fixedCurve, CurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveCurveIntersection(fixedCurve, movingCurve, 0.0, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCurve, ciP, ciP2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static int CurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance) && ArcHelper.IsPointOnCurve(second, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance) && ArcHelper.IsPointOnCurve(second, iP2, tolerance))
            {
                num++;
            }
            if (num == 0)
            {
                iP1 = UnitPoint.Empty;
                iP2 = UnitPoint.Empty;
            }
            return num;
        }

        public static int CurveCurveIntersection(CurveParameter first, CurveParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            int num = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            ciP1 = new UnitPoint(double_, double_2);
            ciP2 = new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance) && ArcHelper.IsPointOnCurve(second, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance) && ArcHelper.IsPointOnCurve(second, iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        public static int CurveCurveIntersectionByConsideringCircles(CurveTool? firstCurve, CurveTool secondCurve, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(firstCurve);
            ArgumentNullException.ThrowIfNull(secondCurve);
            int num = CircleHelper.CircleCirlceIntersection(firstCurve.CurveParam.CenterPoint.XWhole, firstCurve.CurveParam.CenterPoint.YWhole, firstCurve.CurveParam.Radius, secondCurve.CurveParam.CenterPoint.XWhole, secondCurve.CurveParam.CenterPoint.YWhole, secondCurve.CurveParam.Radius, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            firstUnitPoint = new UnitPoint(double_, double_2);
            secondUnitPoint = new UnitPoint(double_3, double_4);
            return num;
        }

        public static CollisionStatus QuickCurveLineIntersectionOnly(CurveParameter fixedCurve, LineParameter movingLine, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(fixedCurve, movingLine, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CurveLineIntersection(CurveParameter fixedCurve, LineParameter movingLine, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(fixedCurve, movingLine, 0.0, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, movingLine, ciP, ciP2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static int CurveLineIntersection(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            if (iP1.EqualsInPrecision4(iP2))
            {
                num = 1;
            }
            if (num == 1)
            {
                return ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance)
                    ? 1
                    : 0;
            }
            int num2 = 0;
            if (ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
            {
                num2++;
            }
            else
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(arc, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance))
            {
                num2++;
            }
            else
            {
                iP2 = iP1;
            }
            return num2;
        }

        public static int CurveLineIntersection(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            ciP1 = new UnitPoint(double_, firstY);
            ciP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                return ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance)
                    ? 1
                    : 0;
            }
            int num2 = 0;
            if (ArcHelper.IsPointOnCurve(arc, iP1, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, tolerance))
            {
                num2++;
            }
            else
            {
                iP1 = iP2;
            }
            return num2 + ((ArcHelper.IsPointOnCurve(arc, iP2, tolerance) && LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, tolerance)) ? 1 : 0);
        }

        public static int CurveLineIntersection(CurveTool? curve, LineTool? line, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, bool bool0)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.XWhole, curve.CurveParam.CenterPoint.YWhole, curve.CurveParam.Radius, line.LineParam.StartPoint.XWhole, line.LineParam.StartPoint.YWhole, line.LineParam.EndPoint.XWhole, line.LineParam.EndPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            firstUnitPoint = new UnitPoint(double_, firstY);
            secondUnitPoint = new UnitPoint(secondX, secondY);
            if (num == 2)
            {
                firstUnitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(line, curve, firstUnitPoint, secondUnitPoint, bool0);
            }
            return num;
        }

        public static CollisionStatus QuickCurveCircleIntersectionOnly(CurveParameter fixedCurve, CircleParameter movingCircle, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(fixedCurve, movingCircle, tolerance, ref iP, ref iP2, ref c, ref c2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CurveCircleIntersection(CurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(fixedCurve, movingCircle, 0.0, ref iP, ref iP2, ref c, ref c2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCircle, c, c2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static int CurveCircleIntersection(CurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.X, first.CenterPoint.Y, first.Radius, second.CenterPoint.X, second.CenterPoint.Y, second.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        public static int CurveCircleIntersection(CurveParameter first, CircleParameter second, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint c1, ref UnitPoint c2)
        {
            int num = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            if (CircleHelper.CircleCirlceIntersection(first.CenterPoint.XWhole, first.CenterPoint.YWhole, first.Radius, second.CenterPoint.XWhole, second.CenterPoint.YWhole, second.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            c1 = new UnitPoint(double_, double_2);
            c2 = new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointOnCurve(first, iP1, tolerance))
            {
                num++;
            }
            if (iP1.IsEqual(iP2))
            {
                return num;
            }
            if (num == 0)
            {
                iP1 = iP2;
            }
            if (ArcHelper.IsPointOnCurve(first, iP2, tolerance))
            {
                num++;
            }
            return num;
        }

        public static CollisionStatus QuickLineCurveIntersection(LineParameter fixedLine, CurveParameter movingCurve, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(movingCurve, fixedLine, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus LineCurveIntersection(LineParameter fixedLine, CurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CurveLineIntersection(movingCurve, fixedLine, 0.0, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, movingCurve, ciP, ciP2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static CollisionStatus QuickLineCircleIntersectionOnly(LineParameter fixedLine, CircleParameter movingCircle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(movingCircle, fixedLine, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus LineCircleIntersection(LineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(movingCircle, fixedLine, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, movingCircle, ciP, ciP2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static int CircleLineIntersection(CircleParameter circle, LineParameter line, ref UnitPoint iP1, ref UnitPoint iP2, ref UnitPoint ciP1, ref UnitPoint ciP2)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, firstY);
            iP2 = new UnitPoint(secondX, secondY);
            if (num == 1)
            {
                ciP1 = new UnitPoint(double_, firstY);
                ciP2 = new UnitPoint(double_, firstY);
                return !LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0) ? 0 : 1;
            }
            ciP1 = new UnitPoint(double_, firstY);
            ciP2 = new UnitPoint(secondX, secondY);
            int num2 = 0;
            if (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
            {
                num2++;
            }
            else
            {
                iP1 = iP2;
            }
            return num2 + (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, 0.0) ? 1 : 0);
        }

        public static CollisionStatus QuickLineRectangleIntersectionOnly(LineParameter fixedLine, RectangleParameter movingRectangle, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(movingRectangle);
            List<LineParameter> lineParameters = movingRectangle.GetLineParameters();
            foreach (LineParameter item in lineParameters)
            {
                CollisionStatus collisionStatus = QuickLineLineIntersectionOnly(fixedLine, item, tolerance);
                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return collisionStatus;
                }
            }
            return new CollisionStatus();
        }

        public static CollisionStatus QuickLineLineIntersectionOnly(LineParameter fixedLine, LineParameter movingLine, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            if (LineLineIntersection(movingLine, fixedLine, tolerance, ref iP) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus LineLineIntersection(LineParameter fixedLine, LineParameter movingLine, double extraDistance)
        {
            ArgumentNullException.ThrowIfNull(fixedLine);
            ArgumentNullException.ThrowIfNull(movingLine);
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            switch (LineLineIntersection(movingLine, fixedLine, 0.0, ref iP))
            {
                case 0:
                    return collisionStatus2;
                case 2:
                    if (fixedLine.StartPoint.XWhole == movingLine.StartPoint.XWhole && fixedLine.EndPoint.XWhole == movingLine.StartPoint.XWhole)
                    {
                        double num = (movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
                        double num2 = (fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
                        double collisionRemovalDistanceY = num2 - num;
                        collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                        collisionStatus2.CollisionRemovalDistanceY = collisionRemovalDistanceY;
                        return collisionStatus2;
                    }
                    break;
                default:
                    break;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, movingLine, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static int LineLineIntersection(LineParameter fixedLine, LineParameter movingLine, double tolerance, ref UnitPoint iP1)
        {
            double ix = 0.0;
            double iy = 0.0;
            switch (LineSegmentsIntersect(fixedLine, movingLine, ref ix, ref iy))
            {
                case IntersectionResult.NoIntersection:
                    return 0;
                case IntersectionResult.Parallel:
                    if (!LineHelper.IsPointInLine(fixedLine, movingLine.StartPoint, tolerance) && !LineHelper.IsPointInLine(fixedLine, movingLine.EndPoint, tolerance))
                    {
                        return !LineHelper.IsPointInLine(movingLine, fixedLine.StartPoint, tolerance) && !LineHelper.IsPointInLine(movingLine, fixedLine.EndPoint, tolerance)
                            ? 0
                            : 2;
                    }
                    return 2;
                case IntersectionResult.Intersection:
                default:
                    iP1 = new UnitPoint(ix, iy);
                    return 1;
            }
        }

        public static CollisionStatus QuickCircleLineIntersectionOnly(CircleParameter fixedCircle, LineParameter movingLine)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(fixedCircle, movingLine, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CircleLineIntersection(CircleParameter fixedCircle, LineParameter movingLine, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (CircleLineIntersection(fixedCircle, movingLine, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, movingLine, ciP, ciP2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static CollisionStatus QuickCircleCurveIntersectionOnly(CircleParameter fixedCircle, CurveParameter movingCurve, double tolerance)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(movingCurve, fixedCircle, tolerance, ref iP, ref iP2, ref c, ref c2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CircleCurveIntersection(CircleParameter fixedCircle, CurveParameter movingCurve, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint c = UnitPoint.Empty;
            UnitPoint c2 = UnitPoint.Empty;
            if (CurveCircleIntersection(movingCurve, fixedCircle, 0.0, ref iP, ref iP2, ref c, ref c2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCurve, c, c2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCurve, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint centerPoint = new(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + num2);
                    CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    if (CurveCircleIntersection(curveParameter, fixedCircle, 0.0, ref p1, ref p2, ref c, ref c2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, curveParameter, c, c2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint c1, UnitPoint c2)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCircle.CenterPoint.YWhole + fixedCircle.Radius;
            double num2 = movingCurve.CenterPoint.YWhole + movingCurve.Radius;
            double double_ = ((num > num2) ? num : num2) + 1.0;
            UnitPoint verticalLineUpperPoint = new(movingCurve.StartPoint.XWhole, double_);
            double num3 = VerticalLineCircleIntersectionVerticalDistanceUpward(movingCurve.StartPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            verticalLineUpperPoint = new UnitPoint(movingCurve.EndPoint.XWhole, double_);
            num3 = VerticalLineCircleIntersectionVerticalDistanceUpward(movingCurve.EndPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            num3 = CircleToCurveVerticalDistanceUpward(fixedCircle, movingCurve, c1, c2).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        public static CollisionStatus QuickCircleCircleIntersectionOnly(CircleParameter fixedCircle, CircleParameter movingCircle)
        {
            CollisionStatus collisionStatus = new();
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            if (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2) != 0)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            if (CircleCircleIntersection(fixedCircle, movingCircle, ref p, ref p2) == 0)
            {
                return collisionStatus2;
            }
            collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCircle, p, p2, extraDistance);
            collisionStatus2.CollisionRemovalDistanceY = intersectionRemovalVerticalDistance + extraDistance;
            return collisionStatus2;
        }

        public static int CircleCircleIntersection(CircleParameter fixedCircle, CircleParameter movingCircle, ref UnitPoint p1, ref UnitPoint p2)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(fixedCircle);
            ArgumentNullException.ThrowIfNull(movingCircle);
            int result = CircleHelper.CircleCirlceIntersection(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, ref double_, ref double_2, ref double_3, ref double_4);
            p1 = new UnitPoint(double_, double_2);
            p2 = new UnitPoint(double_3, double_4);
            return result;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
                    CircleParameter movingCircle2 = new(p3, movingCircle.Radius);
                    if (CircleCircleIntersection(fixedCircle, movingCircle2, ref p1, ref p2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCircle, movingCircle2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle)
        {
            if (fixedCircle.FitInside && !(fixedCircle.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCircle.CenterPoint.YWhole)
            {
                double num = fixedCircle.CenterPoint.XWhole - fixedCircle.Radius;
                double num2 = fixedCircle.CenterPoint.XWhole + fixedCircle.Radius;
                double num3 = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
                double num4 = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
                if (!(num3 <= num) && num4 < num2)
                {
                    double num5 = fixedCircle.Radius - movingCircle.Radius;
                    double num6 = fixedCircle.CenterPoint.XWhole - movingCircle.CenterPoint.XWhole;
                    double num7 = Math.Sqrt((num5 * num5) - (num6 * num6));
                    double num8 = Math.Abs(fixedCircle.CenterPoint.YWhole - movingCircle.CenterPoint.YWhole);
                    return num8 - num7;
                }
                return CircleCircleVerticalDistance(fixedCircle, movingCircle);
            }
            return CircleCircleVerticalDistance(fixedCircle, movingCircle);
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCurve);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint centerPoint = new(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + num2);
                    CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveCurveIntersection(fixedCurve, curveParameter, 0.0, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, curveParameter);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
            double num2 = movingCurve.CenterPoint.YWhole - movingCurve.Radius;
            double num3 = fixedCurve.CenterPoint.YWhole + fixedCurve.Radius;
            double num4 = movingCurve.CenterPoint.Y + movingCurve.Radius;
            double double_ = ((num3 > num4) ? num3 : num4) + 1.0;
            double double_2 = ((num < num2) ? num : num2) - 1.0;
            UnitPoint endPoint = new(movingCurve.StartPoint.XWhole, double_);
            double num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingCurve.StartPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            endPoint = new UnitPoint(movingCurve.EndPoint.XWhole, double_);
            num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingCurve.EndPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            endPoint = new UnitPoint(fixedCurve.StartPoint.XWhole, double_2);
            num5 = CurveLineIntersectionVerticalDistanceDownwards(movingCurve, fixedCurve.StartPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            endPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, double_2);
            num5 = CurveLineIntersectionVerticalDistanceDownwards(movingCurve, fixedCurve.EndPoint, endPoint, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            num5 = CurveCurveVerticalDistance(fixedCurve, movingCurve).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, LineParameter movingLine, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCurve, movingLine, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint p3 = new(movingLine.StartPoint.XWhole, movingLine.StartPoint.YWhole + num2);
                    UnitPoint p4 = new(movingLine.EndPoint.XWhole, movingLine.EndPoint.YWhole + num2);
                    LineParameter lineParameter = new(p3, p4);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveLineIntersection(fixedCurve, lineParameter, 0.0, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, lineParameter, p1, p2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, LineParameter movingLine, UnitPoint p1, UnitPoint p2)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
            double num2 = (movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double num3 = fixedCurve.CenterPoint.YWhole + fixedCurve.Radius;
            double num4 = (movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double double_ = ((num3 > num2) ? num3 : num2) + 1.0;
            double double_2 = ((num < num4) ? num : num4) - 1.0;
            UnitPoint unitPoint = new(movingLine.StartPoint.XWhole, double_);
            double num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingLine.StartPoint, unitPoint, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(movingLine.EndPoint.XWhole, double_);
            num5 = CurveLineIntersectionVerticalDistanceUpward(fixedCurve, movingLine.EndPoint, unitPoint, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(fixedCurve.StartPoint.XWhole, double_2);
            num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedCurve.StartPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, double_2);
            num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedCurve.EndPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            num5 = LineMidPointToCurveVerticalDistance(fixedCurve, movingLine, p1, p2).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCurve, movingCircle);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint c = UnitPoint.Empty;
                    UnitPoint c2 = UnitPoint.Empty;
                    if (CurveCircleIntersection(fixedCurve, circleParameter, 0.0, ref p1, ref p2, ref c, ref c2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedCurve, circleParameter);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = fixedCurve.CenterPoint.YWhole - fixedCurve.Radius;
            double num2 = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
            double double_ = ((num < num2) ? num : num2) - 1.0;
            UnitPoint verticalLineLowerPoint = new(fixedCurve.StartPoint.XWhole, double_);
            double num3 = VerticalLineCircleIntersectionVerticalDistance(fixedCurve.StartPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            verticalLineLowerPoint = new UnitPoint(fixedCurve.EndPoint.XWhole, double_);
            num3 = VerticalLineCircleIntersectionVerticalDistance(fixedCurve.EndPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            num3 = CurveToCircleVerticalDistance(fixedCurve, movingCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedLine, movingCurve, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint centerPoint = new(movingCurve.CenterPoint.XWhole, movingCurve.CenterPoint.YWhole + num2);
                    CurveParameter curveParameter = CurveParameter.GetCurveParameter(centerPoint, movingCurve.Radius, movingCurve.StartAngle, movingCurve.EndAngle, movingCurve.Direction);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CurveLineIntersection(curveParameter, fixedLine, 0.0, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, curveParameter, p1, p2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CurveParameter movingCurve, UnitPoint c1, UnitPoint c2)
        {
            bool fitInside = CurveParameter.FitInside;
            List<double> list = [];
            double num = (fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double num2 = movingCurve.CenterPoint.YWhole - movingCurve.Radius;
            double num3 = (fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double num4 = movingCurve.CenterPoint.Y + movingCurve.Radius;
            double double_ = ((num3 > num4) ? num3 : num4) + 1.0;
            double double_2 = ((num < num2) ? num : num2) - 1.0;
            UnitPoint unitPoint = new(movingCurve.StartPoint.XWhole, double_);
            double num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingCurve.StartPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(movingCurve.EndPoint.XWhole, double_);
            num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingCurve.EndPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(fixedLine.StartPoint.XWhole, double_2);
            num5 = VerticalLineCurveIntersectionVerticalDistance(fixedLine.StartPoint, unitPoint, movingCurve, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(fixedLine.EndPoint.XWhole, double_2);
            num5 = VerticalLineCurveIntersectionVerticalDistance(fixedLine.EndPoint, unitPoint, movingCurve, 0.0).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            num5 = CurveMidPointToLineVerticalDistance(movingCurve, fixedLine, c1, c2).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            return list.Count == 0 ? 0.0 : fitInside ? list.Min() : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedLine, movingCircle, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint p3 = new(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole + num2);
                    CircleParameter circleParameter = new(p3, movingCircle.Radius);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CircleLineIntersection(circleParameter, fixedLine, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, circleParameter, ciP, ciP2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, CircleParameter movingCircle, UnitPoint c1, UnitPoint c2)
        {
            List<double> list = [];
            double num = (fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double num2 = movingCircle.CenterPoint.YWhole - movingCircle.Radius;
            double double_ = ((num < num2) ? num : num2) - 1.0;
            UnitPoint verticalLineLowerPoint = new(fixedLine.StartPoint.XWhole, double_);
            double num3 = LineCircleMaxVerticalDistanceDownward(fixedLine.StartPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            verticalLineLowerPoint = new UnitPoint(fixedLine.EndPoint.XWhole, double_);
            num3 = LineCircleMaxVerticalDistanceDownward(fixedLine.EndPoint, verticalLineLowerPoint, movingCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            num3 = CircleMidPointToLineVerticalDistance(movingCircle, fixedLine, c1, c2).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            return list.Count == 0 ? 0.0 : list.Max();
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, LineParameter movingLine, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedLine, movingLine);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    LineParameter lineParameter = new(new UnitPoint(movingLine.StartPoint.XWhole + num2, movingLine.StartPoint.YWhole + num2), new UnitPoint(movingLine.EndPoint.XWhole + num2, movingLine.EndPoint.YWhole + num2));
                    UnitPoint iP = UnitPoint.Empty;
                    if (LineLineIntersection(lineParameter, fixedLine, 0.0, ref iP) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(fixedLine, lineParameter);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(LineParameter fixedLine, LineParameter movingLine)
        {
            List<double> list = [];
            double num = (fixedLine.StartPoint.YWhole < fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double num2 = (movingLine.StartPoint.YWhole < movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double num3 = (fixedLine.StartPoint.YWhole > fixedLine.EndPoint.YWhole) ? fixedLine.StartPoint.YWhole : fixedLine.EndPoint.YWhole;
            double num4 = (movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double double_ = ((num3 > num4) ? num3 : num4) + 1.0;
            double double_2 = ((num < num2) ? num : num2) - 1.0;
            UnitPoint unitPoint = new(movingLine.StartPoint.XWhole, double_);
            double num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingLine.StartPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(movingLine.EndPoint.XWhole, double_);
            num5 = LineLineIntersectionVerticalDistanceUpward(fixedLine, movingLine.EndPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(fixedLine.StartPoint.XWhole, double_2);
            num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedLine.StartPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            unitPoint = new UnitPoint(fixedLine.EndPoint.XWhole, double_2);
            num5 = LineLineIntersectionVerticalDistanceDownward(movingLine, fixedLine.EndPoint, unitPoint).RoundToSystemPrecision();
            if (num5 > 0.0)
            {
                list.Add(num5);
            }
            return list.Count == 0 ? 0.0 : list.Min();
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, LineParameter movingLine, UnitPoint p1, UnitPoint p2, double extraDistance)
        {
            double num = GetIntersectionRemovalVerticalDistance(fixedCircle, movingLine, p1, p2);
            while (true)
            {
                if (num > 0.0)
                {
                    double num2 = num + extraDistance;
                    UnitPoint p3 = new(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole + num2);
                    CircleParameter circleParameter = new(p3, fixedCircle.Radius);
                    UnitPoint ciP = UnitPoint.Empty;
                    UnitPoint ciP2 = UnitPoint.Empty;
                    if (CircleLineIntersection(circleParameter, movingLine, ref p1, ref p2, ref ciP, ref ciP2) == 0)
                    {
                        break;
                    }
                    double intersectionRemovalVerticalDistance = GetIntersectionRemovalVerticalDistance(circleParameter, movingLine, p1, p2);
                    if (intersectionRemovalVerticalDistance > 0.0)
                    {
                        num += intersectionRemovalVerticalDistance;
                    }
                    num += extraDistance;
                    continue;
                }
                return num;
            }
            return num;
        }

        private static double GetIntersectionRemovalVerticalDistance(CircleParameter fixedCircle, LineParameter movingLine, UnitPoint c1, UnitPoint c2)
        {
            List<double> list = [];
            double num = (movingLine.StartPoint.YWhole > movingLine.EndPoint.YWhole) ? movingLine.StartPoint.YWhole : movingLine.EndPoint.YWhole;
            double num2 = fixedCircle.CenterPoint.Y + fixedCircle.Radius;
            double double_ = ((num > num2) ? num : num2) + 1.0;
            UnitPoint verticalLineUpperPoint = new(movingLine.StartPoint.XWhole, double_);
            double num3 = VerticalLineCircleIntersectionVerticalDistanceUpward(movingLine.StartPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            verticalLineUpperPoint = new UnitPoint(movingLine.EndPoint.XWhole, double_);
            num3 = VerticalLineCircleIntersectionVerticalDistanceUpward(movingLine.EndPoint, verticalLineUpperPoint, fixedCircle).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            num3 = CircleMidPointToLineVerticalDistanceUpward(fixedCircle, movingLine, c1, c2).RoundToSystemPrecision();
            if (num3 > 0.0)
            {
                list.Add(num3);
            }
            return list.Count == 0 ? 0.0 : list.Min();
        }

        public static double CurveLineIntersectionVerticalDistanceDownwards(CurveParameter arc, UnitPoint startPoint, UnitPoint endPoint, double tolerance)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(double_, firstY);
            UnitPoint otherUnitPoint = new(secondX, secondY);
            return num == 1
                ? ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                    ? startPoint.YWhole - unitPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                    ? !(unitPoint.YWhole > otherUnitPoint.YWhole) ? startPoint.YWhole - otherUnitPoint.YWhole : startPoint.YWhole - unitPoint.YWhole
                    : startPoint.YWhole - unitPoint.YWhole
                : ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                ? startPoint.YWhole - otherUnitPoint.YWhole
                : 0.0;
        }

        public static double CurveLineIntersectionVerticalDistanceUpward(CurveParameter arc, UnitPoint startPoint, UnitPoint endPoint, double tolerance)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(double_, firstY);
            UnitPoint otherUnitPoint = new(secondX, secondY);
            return num == 1
                ? ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                    ? unitPoint.YWhole - startPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                    ? !(unitPoint.YWhole < otherUnitPoint.YWhole) ? otherUnitPoint.YWhole - startPoint.YWhole : unitPoint.YWhole - startPoint.YWhole
                    : unitPoint.YWhole - startPoint.YWhole
                : ArcHelper.IsPointOnCurve(arc, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, otherUnitPoint, 0.0)
                ? otherUnitPoint.YWhole - startPoint.YWhole
                : 0.0;
        }

        public static double LineLineIntersectionVerticalDistanceDownward(LineParameter line, UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint)
        {
            ArgumentNullException.ThrowIfNull(line);
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, verticalLineUpperPoint, verticalLineLowerPoint);
            return unitPoint.IsEmpty ? 0.0 : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        public static double LineLineIntersectionVerticalDistanceUpward(LineParameter line, UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint)
        {
            ArgumentNullException.ThrowIfNull(line);
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, verticalLineLowerPoint, verticalLineUpperPoint);
            return unitPoint.IsEmpty ? 0.0 : unitPoint.YWhole - verticalLineLowerPoint.YWhole;
        }

        public static double VerticalLineCurveIntersectionVerticalDistance(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CurveParameter curve, double tolerance)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            int num = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(double_, firstY);
            UnitPoint otherUnitPoint = new(secondX, secondY);
            return num == 1
                ? ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(curve, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, otherUnitPoint, 0.0)
                    ? !(unitPoint.YWhole > otherUnitPoint.YWhole)
                        ? verticalLineUpperPoint.YWhole - otherUnitPoint.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                : ArcHelper.IsPointOnCurve(curve, otherUnitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, otherUnitPoint, 0.0)
                ? verticalLineUpperPoint.YWhole - otherUnitPoint.YWhole
                : 0.0;
        }

        public static double VerticalLineCircleIntersectionVerticalDistance(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter circle)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint_ = new(double_, firstY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                    ? 0.0
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? !(unitPoint_.YWhole > unitPoint.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? 0.0
                : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        public static double VerticalLineCircleIntersectionVerticalDistanceUpward(UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint, CircleParameter circle)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint_ = new(double_, firstY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                    ? 0.0
                    : unitPoint_.YWhole - verticalLineLowerPoint.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? !(unitPoint_.YWhole < unitPoint.YWhole)
                        ? unitPoint.YWhole - verticalLineLowerPoint.YWhole
                        : unitPoint_.YWhole - verticalLineLowerPoint.YWhole
                    : unitPoint_.YWhole - verticalLineLowerPoint.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? 0.0
                : unitPoint.YWhole - verticalLineLowerPoint.YWhole;
        }

        public static double LineMidPointToCurveVerticalDistance(CurveParameter curve, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            UnitPoint secondUnitPoint = (firstY > secondY) ? new UnitPoint(double_, firstY) : new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, secondUnitPoint, 1.0, curve.Direction))
            {
                double double_5 = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
                UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, secondUnitPoint, new UnitPoint(secondUnitPoint.XWhole, double_5));
                if (!thirdUnitPoint.IsEmpty)
                {
                    return secondUnitPoint.YWhole - thirdUnitPoint.YWhole;
                }
            }
            return 0.0;
        }

        public static double CurveMidPointToLineVerticalDistance(CurveParameter curve, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            UnitPoint secondUnitPoint = (firstY < secondY) ? new UnitPoint(double_, firstY) : new UnitPoint(secondX, secondY);
            if (ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, secondUnitPoint, 1.0, curve.Direction))
            {
                double double_5 = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
                UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, secondUnitPoint, new UnitPoint(secondUnitPoint.XWhole, double_5));
                if (!thirdUnitPoint.IsEmpty)
                {
                    return thirdUnitPoint.YWhole - secondUnitPoint.YWhole;
                }
            }
            return 0.0;
        }

        public static double CurveCircleVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCircle);
            return CircleCircleVerticalDistance(fixedCurve.CenterPoint, fixedCurve.Radius, movingCircle.CenterPoint, movingCircle.Radius);
        }

        public static double CurveCircleVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCurve);
            return CircleCircleVerticalDistance(fixedCurve.CenterPoint, fixedCurve.Radius, movingCurve.CenterPoint, movingCurve.Radius);
        }

        public static double CurveCurveVerticalDistance(CurveParameter fixedCurve, CurveParameter movingCurve)
        {
            ArgumentNullException.ThrowIfNull(fixedCurve);
            ArgumentNullException.ThrowIfNull(movingCurve);
            if (CurveParameter.FitInside && !(fixedCurve.Radius <= movingCurve.Radius) && movingCurve.CenterPoint.YWhole <= fixedCurve.CenterPoint.YWhole)
            {
                double num = fixedCurve.CenterPoint.XWhole - fixedCurve.Radius;
                double num2 = fixedCurve.CenterPoint.XWhole + fixedCurve.Radius;
                double num3 = movingCurve.CenterPoint.XWhole - movingCurve.Radius;
                double num4 = movingCurve.CenterPoint.XWhole + movingCurve.Radius;
                if (!(num3 <= num) && num4 < num2)
                {
                    double num5 = fixedCurve.Radius - movingCurve.Radius;
                    double num6 = fixedCurve.CenterPoint.XWhole - movingCurve.CenterPoint.XWhole;
                    double num7 = Math.Sqrt((num5 * num5) - (num6 * num6));
                    double num8 = Math.Abs(fixedCurve.CenterPoint.YWhole - movingCurve.CenterPoint.YWhole);
                    return num8 - num7;
                }
                return CurveCircleVerticalDistance(fixedCurve, movingCurve);
            }
            return CurveCircleVerticalDistance(fixedCurve, movingCurve);
        }

        public static double CircleCircleVerticalDistance(CircleParameter fixedCircle, CircleParameter movingCircle)
        {
            ArgumentNullException.ThrowIfNull(fixedCircle);
            ArgumentNullException.ThrowIfNull(movingCircle);
            return CircleCircleVerticalDistance(fixedCircle.CenterPoint, fixedCircle.Radius, movingCircle.CenterPoint, movingCircle.Radius);
        }

        public static double CircleCircleVerticalDistance(UnitPoint firstUnitPoint, double firstRadius, UnitPoint secondUnitPoint, double secondRadius)
        {
            double x = Math.Abs(firstUnitPoint.XWhole - secondUnitPoint.XWhole);
            double num = Math.Sqrt(Math.Pow(firstUnitPoint.XWhole - secondUnitPoint.XWhole, 2.0) + Math.Pow(firstUnitPoint.YWhole - secondUnitPoint.YWhole, 2.0));
            double num2 = firstRadius + secondRadius;
            if (num < num2)
            {
                double num3 = firstUnitPoint.YWhole + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
                return num3 - secondUnitPoint.YWhole;
            }
            return 0.0;
        }

        public static double CircleMidPointToLineVerticalDistance(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            UnitPoint unitPoint_ = (firstY < secondY) ? new UnitPoint(double_, firstY) : new UnitPoint(secondX, secondY);
            double double_5 = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
            UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint_, new UnitPoint(unitPoint_.XWhole, double_5));
            return !thirdUnitPoint.IsEmpty ? thirdUnitPoint.YWhole - unitPoint_.YWhole : 0.0;
        }

        public static double CircleMidPointToLineVerticalDistanceUpward(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            UnitPoint unitPoint_ = (firstY > secondY) ? new UnitPoint(double_, firstY) : new UnitPoint(secondX, secondY);
            double double_5 = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
            UnitPoint thirdUnitPoint = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint_, new UnitPoint(unitPoint_.XWhole, double_5));
            return !thirdUnitPoint.IsEmpty ? unitPoint_.YWhole - thirdUnitPoint.YWhole : 0.0;
        }

        private static double CurveToCircleVerticalDistance(CurveParameter fixedCurve, CircleParameter movingCircle)
        {
            if (CurveParameter.FitInside && !(fixedCurve.Radius <= movingCircle.Radius) && movingCircle.CenterPoint.YWhole <= fixedCurve.CenterPoint.YWhole)
            {
                double num = fixedCurve.CenterPoint.XWhole - fixedCurve.Radius;
                double num2 = fixedCurve.CenterPoint.XWhole + fixedCurve.Radius;
                double num3 = movingCircle.CenterPoint.XWhole - movingCircle.Radius;
                double num4 = movingCircle.CenterPoint.XWhole + movingCircle.Radius;
                if (!(num3 <= num) && num4 < num2)
                {
                    double num5 = fixedCurve.Radius - movingCircle.Radius;
                    double num6 = fixedCurve.CenterPoint.XWhole - movingCircle.CenterPoint.XWhole;
                    double num7 = Math.Sqrt((num5 * num5) - (num6 * num6));
                    double num8 = Math.Abs(fixedCurve.CenterPoint.YWhole - movingCircle.CenterPoint.YWhole);
                    return num8 - num7;
                }
                return CurveCircleVerticalDistance(fixedCurve, movingCircle);
            }
            return CurveCircleVerticalDistance(fixedCurve, movingCircle);
        }

        private static double CircleToCurveVerticalDistanceUpward(CircleParameter fixedCircle, CurveParameter movingCurve, UnitPoint p1, UnitPoint p2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p2);
            double num = LineHelper.LineAngleR(p1, p2, 0.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.FindLineCircleIntersections(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY) == 0)
            {
                return 0.0;
            }
            double double_5 = movingCurve.CenterPoint.YWhole - movingCurve.Radius - 1.0;
            UnitPoint p3 = (firstY > secondY) ? new UnitPoint(secondX, secondY) : new UnitPoint(double_, firstY);
            UnitPoint p4 = new(p3.XWhole, double_5);
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num2 = CurveLineIntersection(movingCurve, new LineParameter(p3, p4), 0.0, ref iP, ref iP2);
            if (num2 == 0)
            {
                p3 = (firstY < secondY) ? new UnitPoint(secondX, secondY) : new UnitPoint(double_, firstY);
                num2 = CurveLineIntersection(movingCurve, new LineParameter(P2: new UnitPoint(p3.XWhole, double_5), P1: p3), 0.0, ref iP, ref iP2);
                if (num2 == 0)
                {
                    return 0.0;
                }
            }
            return num2 == 1 ? p3.YWhole - iP.YWhole : p3.YWhole - ((iP.YWhole > iP2.YWhole) ? iP.YWhole : iP2.YWhole);
        }

        public static double LineCircleMaxVerticalDistanceDownward(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter movingCircle)
        {
            double double_ = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            ArgumentNullException.ThrowIfNull(movingCircle);
            int num = CircleHelper.FindLineCircleIntersections(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint_ = new(double_, firstY);
            UnitPoint unitPoint = new(secondX, secondY);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                    ? 0.0
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? !(unitPoint_.YWhole < unitPoint.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? 0.0
                : verticalLineUpperPoint.YWhole - unitPoint.YWhole;
        }

        /// <summary>The crossing nearer to the start, or the end, of the line.</summary>
        internal static UnitPoint ChooseLineCurveIntersection(LineTool line, UnitPoint first, UnitPoint second, bool nearEnd)
        {
            UnitPoint reference = nearEnd ? line.LineParam.EndPoint : line.LineParam.StartPoint;
            return PointHelper.Distance(reference, first) > PointHelper.Distance(reference, second) ? second : first;
        }

        internal static UnitPoint ChooseCurveCurveIntersection(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return Smethod5(firstCurve, secondCurve, firstUnitPoint, secondUnitPoint);
        }

        internal static UnitPoint Smethod5(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool flag2 = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool flag3 = flag && flag2;
            bool flag4 = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool flag5 = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool flag6 = flag4 && flag5;
            return flag3 ? firstUnitPoint : flag6 ? secondUnitPoint : Smethod6(firstCurve, secondCurve, firstUnitPoint, secondUnitPoint);
        }

        private static UnitPoint Smethod6(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double num = PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint);
            double num2 = PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint);
            double num3 = PointHelper.Distance(secondCurve.CurveParam.StartPoint, firstUnitPoint);
            double num4 = PointHelper.Distance(secondCurve.CurveParam.StartPoint, secondUnitPoint);
            return num + num3 > num2 + num4 ? secondUnitPoint : firstUnitPoint;
        }

        internal static bool ContainsPointOnEdge(IDrawObject drawObject, UnitPoint unitPoint, double tolerance = 0.0)
        {
            return drawObject switch
            {
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => LineHelper.IsPointInLine(line, unitPoint, tolerance),
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance),
                { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } => ArcHelper.IsPointOnArc(arc, unitPoint, tolerance),
                _ => false
            };
        }

        internal static List<UnitPoint>? GetLineSplineIntersections(LineParameter line, SplineTool spline)
        {
            List<UnitPoint> list = [];
            List<UnitPoint> controlPoints = spline.SplineParam.ControlPoints;
            List<List<UnitPoint>> unitPoints = [];
            List<UnitPoint> otherUnitPoints = [];
            for (int i = 0; i < controlPoints.Count; i++)
            {
                UnitPoint item = controlPoints[i];
                if (otherUnitPoints.Count < 4)
                {
                    otherUnitPoints.Add(item);
                    continue;
                }
                unitPoints.Add([.. otherUnitPoints]);
                otherUnitPoints.Clear();
                if (i != controlPoints.Count - 1)
                {
                    i -= 2;
                }
            }
            if (otherUnitPoints.Count == 4)
            {
                unitPoints.Add([.. otherUnitPoints]);
                otherUnitPoints.Clear();
            }
            else if (otherUnitPoints.Count is > 0 and < 4)
            {
                int num = 4 - otherUnitPoints.Count;
                List<UnitPoint>? thirdUnitPoints = unitPoints.LastOrDefault();
                if (thirdUnitPoints == null)
                {
                    return null;
                }
                int num2 = thirdUnitPoints.Count - 2;
                while (num2 >= 0 && num != 0)
                {
                    otherUnitPoints.Insert(0, thirdUnitPoints[num2]);
                    num--;
                    num2--;
                }
                unitPoints.Add([.. otherUnitPoints]);
                otherUnitPoints.Clear();
            }
            foreach (List<UnitPoint> fourthUnitPoints in unitPoints)
            {
                List<UnitPoint> list5 = Smethod12(fourthUnitPoints, line.StartPoint, line.EndPoint);
                if (list5 != null && list5.Count != 0)
                {
                    list.AddRange(list5);
                }
            }
            return [.. list.Distinct()];
        }

        private static List<UnitPoint> Smethod12(List<UnitPoint> unitPoints, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double num = secondUnitPoint.YWhole - firstUnitPoint.YWhole;
            double num2 = firstUnitPoint.XWhole - secondUnitPoint.XWhole;
            double num3 = (firstUnitPoint.XWhole * (firstUnitPoint.YWhole - secondUnitPoint.YWhole)) + (firstUnitPoint.YWhole * (secondUnitPoint.XWhole - firstUnitPoint.XWhole));
            List<double> list = Smethod13(unitPoints[0].XWhole, unitPoints[1].XWhole, unitPoints[2].XWhole, unitPoints[3].XWhole);
            List<double> list2 = Smethod13(unitPoints[0].YWhole, unitPoints[1].YWhole, unitPoints[2].YWhole, unitPoints[3].YWhole);
            double item = (num * list[0]) + (num2 * list2[0]);
            double item2 = (num * list[1]) + (num2 * list2[1]);
            double item3 = (num * list[2]) + (num2 * list2[2]);
            double item4 = (num * list[3]) + (num2 * list2[3]) + num3;
            List<double> list3 = [item, item2, item3, item4];
            List<double> list_1 = list3;
            List<double> list4 = Smethod14(list_1);
            List<UnitPoint> otherUnitPoints = [];
            for (int i = 0; i < 3; i++)
            {
                double num4 = list4[i];
                double num5 = (list[0] * num4 * num4 * num4) + (list[1] * num4 * num4) + (list[2] * num4) + list[3];
                double num6 = (list2[0] * num4 * num4 * num4) + (list2[1] * num4 * num4) + (list2[2] * num4) + list2[3];
                double num7 = (secondUnitPoint.XWhole - firstUnitPoint.XWhole == 0.0) ? ((num6 - firstUnitPoint.YWhole) / (secondUnitPoint.YWhole - firstUnitPoint.YWhole)) : ((num5 - firstUnitPoint.XWhole) / (secondUnitPoint.XWhole - firstUnitPoint.XWhole));
                if (num4 < 0.0 || num4 > 1.0 || num7 < 0.0 || num7 > 1.0)
                {
                    num5 = -100.0;
                    num6 = -100.0;
                }
                otherUnitPoints.Add(new UnitPoint(num5, num6));
            }
            return otherUnitPoints;
        }

        private static List<double> Smethod13(double double_0, double double_1, double double_2, double double_3)
        {
            double item = 0.0 - double_0 + (3.0 * double_1) + (-3.0 * double_2) + double_3;
            double item2 = (3.0 * double_0) - (6.0 * double_1) + (3.0 * double_2);
            double item3 = (-3.0 * double_0) + (3.0 * double_1);
            List<double> list = [item, item2, item3, double_0];
            return list;
        }

        private static List<double> Smethod14(List<double> list_0)
        {
            double num = list_0[0];
            double num2 = list_0[1];
            double num3 = list_0[2];
            double num4 = list_0[3];
            double num5 = num2 / num;
            double num6 = num3 / num;
            double num7 = num4 / num;
            double num8 = ((3.0 * num6) - Math.Pow(num5, 2.0)) / 9.0;
            double num9 = ((9.0 * num5 * num6) - (27.0 * num7) - (2.0 * Math.Pow(num5, 3.0))) / 54.0;
            double num10 = Math.Pow(num8, 3.0) + Math.Pow(num9, 2.0);
            List<double> list;
            if (num10 >= 0.0)
            {
                double num11 = Smethod15(num9 + Math.Sqrt(num10)) * Math.Pow(Math.Abs(num9 + Math.Sqrt(num10)), 0.0);
                double num12 = Smethod15(num9 - Math.Sqrt(num10)) * Math.Pow(Math.Abs(num9 - Math.Sqrt(num10)), 0.0);
                double item = ((0.0 - num5) / 3.0) + (num11 + num12);
                double item2 = ((0.0 - num5) / 3.0) - ((num11 + num12) / 2.0);
                double item3 = ((0.0 - num5) / 3.0) - ((num11 + num12) / 2.0);
                double num13 = Math.Abs(Math.Sqrt(3.0) * (num11 - num12) / 2.0);
                if (num13 != 0.0)
                {
                    item2 = -1.0;
                    item3 = -1.0;
                }
                List<double> list2 = [item, item2, item3];
                list = list2;
            }
            else
            {
                double num14 = Math.Acos(num9 / Math.Sqrt(0.0 - Math.Pow(num8, 3.0)));
                double item4 = (2.0 * Math.Sqrt(0.0 - num8) * Math.Cos(num14 / 3.0)) - (num5 / 3.0);
                double item5 = (2.0 * Math.Sqrt(0.0 - num8) * Math.Cos((num14 + (Math.PI * 2.0)) / 3.0)) - (num5 / 3.0);
                double item6 = (2.0 * Math.Sqrt(0.0 - num8) * Math.Cos((num14 + (Math.PI * 4.0)) / 3.0)) - (num5 / 3.0);
                List<double> list3 = [item4, item5, item6];
                list = list3;
            }
            for (int i = 0; i < 3; i++)
            {
                if (list[i] is < 0.0 or > 1.0)
                {
                    list[i] = -1.0;
                }
            }
            return Smethod16(list);
        }

        private static int Smethod15(double double_0)
        {
            return double_0 < 0.0 ? -1 : 1;
        }

        private static List<double> Smethod16(List<double> list_0)
        {
            bool flag;
            do
            {
                flag = false;
                for (int i = 0; i < list_0.Count - 1; i++)
                {
                    if ((list_0[i + 1] >= 0.0 && list_0[i] > list_0[i + 1]) || (list_0[i] < 0.0 && list_0[i + 1] >= 0.0))
                    {
                        flag = true;
                        (list_0[i + 1], list_0[i]) = (list_0[i], list_0[i + 1]);
                    }
                }
            }
            while (flag);
            return list_0;
        }

        public static CollisionStatus QuickLineEllipseIntersectionOnly(LineTool line, EllipseTool ellipse, bool checkForSegmentOnly)
        {
            UnitPoint rotationReferencePoint = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(ellipse);
            double angle = ellipse.EllipseParam.Angle;
            bool applyRotation;
            if (applyRotation = !angle.EqualsInPrecision4(0.0))
            {
                List<IDrawObject> list = [line, ellipse];
                SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF empty = RectangleHelper.GetFullBoundingRectangle(list);
                rotationReferencePoint = RectangleHelper.RectangleCenterPoint(empty);
            }
            ArgumentNullException.ThrowIfNull(line);
            return QuickLineEllipseIntersectionOnly(applyRotation, angle, rotationReferencePoint, line.LineParam, ellipse.EllipseParam, checkForSegmentOnly);
        }

        private static CollisionStatus QuickLineEllipseIntersectionOnly(bool applyRotation, double rotationAngle, UnitPoint rotationReferencePoint, LineParameter lineParameter, EllipseParameter ellipseParameter, bool checkForSegmentOnly)
        {
            CollisionStatus collisionStatus = new();
            _ = lineParameter.CloneParameter();
            _ = ellipseParameter.CloneParameter();
            UnitPoint unitPoint = ellipseParameter.CenterPoint;
            UnitPoint unitPoint_ = lineParameter.StartPoint;
            UnitPoint firstUnitPoint = lineParameter.EndPoint;
            if (applyRotation)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, rotationReferencePoint, 0.0 - rotationAngle);
                unitPoint_ = PointHelper.GetRotatedPoint(unitPoint_, rotationReferencePoint, 0.0 - rotationAngle);
                firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, rotationReferencePoint, 0.0 - rotationAngle);
            }
            unitPoint_ -= unitPoint;
            firstUnitPoint -= unitPoint;
            double xRadius = ellipseParameter.XRadius;
            double yRadius = ellipseParameter.YRadius;
            double num = ((firstUnitPoint.X - unitPoint_.X) * (firstUnitPoint.X - unitPoint_.X) / xRadius / xRadius) + ((firstUnitPoint.Y - unitPoint_.Y) * (firstUnitPoint.Y - unitPoint_.Y) / yRadius / yRadius);
            double num2 = (2.0 * unitPoint_.X * (firstUnitPoint.X - unitPoint_.X) / xRadius / xRadius) + (2.0 * unitPoint_.Y * (firstUnitPoint.Y - unitPoint_.Y) / yRadius / yRadius);
            double num3 = (unitPoint_.X * unitPoint_.X / xRadius / xRadius) + (unitPoint_.Y * unitPoint_.Y / yRadius / yRadius) - 1.0;
            List<double> list = [];
            double num4 = (num2 * num2) - (4.0 * num * num3);
            if (num4 == 0.0)
            {
                list.Add((0.0 - num2) / 2.0 / num);
            }
            else if (num4 > 0.0)
            {
                list.Add((0.0 - num2 + Math.Sqrt(num4)) / 2.0 / num);
                list.Add((0.0 - num2 - Math.Sqrt(num4)) / 2.0 / num);
            }
            foreach (double item in list)
            {
                double num5 = item;
                if (!checkForSegmentOnly || (num5 >= 0.0 && !(num5 > 1.0)))
                {
                    collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                    return collisionStatus;
                }
            }
            return collisionStatus;
        }

        public static IntersectionResultData LineEllipseIntersection(LineTool line, EllipseTool ellipse, bool checkForSegmentOnly)
        {
            UnitPoint rotationReferencePoint = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(ellipse);
            double angle = ellipse.EllipseParam.Angle;
            bool applyRotation;
            if (applyRotation = !angle.EqualsInPrecision4(0.0))
            {
                List<IDrawObject> list = [line, ellipse];
                SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF empty = RectangleHelper.GetFullBoundingRectangle(list);
                rotationReferencePoint = RectangleHelper.RectangleCenterPoint(empty);
            }
            ArgumentNullException.ThrowIfNull(line);
            return LineEllipseIntersection(applyRotation, angle, rotationReferencePoint, line.LineParam, ellipse.EllipseParam, checkForSegmentOnly);
        }

        private static IntersectionResultData LineEllipseIntersection(bool applyRotation, double rotationAngle, UnitPoint rotationReferencePoint, LineParameter lineParameter, EllipseParameter ellipseParameter, bool checkForSegmentOnly)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            _ = lineParameter.CloneParameter();
            _ = ellipseParameter.CloneParameter();
            UnitPoint unitPoint = ellipseParameter.CenterPoint;
            UnitPoint unitPoint_ = lineParameter.StartPoint;
            UnitPoint firstUnitPoint = lineParameter.EndPoint;
            if (applyRotation)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, rotationReferencePoint, 0.0 - rotationAngle);
                unitPoint_ = PointHelper.GetRotatedPoint(unitPoint_, rotationReferencePoint, 0.0 - rotationAngle);
                firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, rotationReferencePoint, 0.0 - rotationAngle);
            }
            unitPoint_ -= unitPoint;
            firstUnitPoint -= unitPoint;
            double xRadius = ellipseParameter.XRadius;
            double yRadius = ellipseParameter.YRadius;
            double num = ((firstUnitPoint.X - unitPoint_.X) * (firstUnitPoint.X - unitPoint_.X) / xRadius / xRadius) + ((firstUnitPoint.Y - unitPoint_.Y) * (firstUnitPoint.Y - unitPoint_.Y) / yRadius / yRadius);
            double num2 = (2.0 * unitPoint_.X * (firstUnitPoint.X - unitPoint_.X) / xRadius / xRadius) + (2.0 * unitPoint_.Y * (firstUnitPoint.Y - unitPoint_.Y) / yRadius / yRadius);
            double num3 = (unitPoint_.X * unitPoint_.X / xRadius / xRadius) + (unitPoint_.Y * unitPoint_.Y / yRadius / yRadius) - 1.0;
            List<double> list = [];
            double num4 = (num2 * num2) - (4.0 * num * num3);
            if (num4 == 0.0)
            {
                list.Add((0.0 - num2) / 2.0 / num);
            }
            else if (num4 > 0.0)
            {
                list.Add((0.0 - num2 + Math.Sqrt(num4)) / 2.0 / num);
                list.Add((0.0 - num2 - Math.Sqrt(num4)) / 2.0 / num);
            }
            List<UnitPoint> unitPoints = [];
            foreach (double item in list)
            {
                double num5 = item;
                if (!checkForSegmentOnly || (num5 >= 0.0 && num5 <= 1.0))
                {
                    double double_ = unitPoint_.X + ((firstUnitPoint.X - unitPoint_.X) * num5) + unitPoint.X;
                    double double_2 = unitPoint_.Y + ((firstUnitPoint.Y - unitPoint_.Y) * num5) + unitPoint.Y;
                    unitPoints.Add(new UnitPoint(double_, double_2));
                }
            }
            if (!unitPoints.IsNullOrEmpty())
            {
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                if (applyRotation)
                {
                    for (int i = 0; i < unitPoints.Count; i++)
                    {
                        unitPoints[i] = PointHelper.GetRotatedPoint(unitPoints[i], rotationReferencePoint, rotationAngle);
                    }
                }
            }
            return new IntersectionResultData(collisionStatus2, unitPoints);
        }

    }
}
