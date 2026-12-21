using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public static class IntersectionHelper
    {
        public enum IntersectionResult
        {
            Intersection,
            NoIntersection,
            Parallel
        }

        private enum Enum24
        {

        }

        public static CollisionStatus CheckIntersection(IReadOnlyList<IDrawObject> list0, IReadOnlyList<IDrawObject> list1)
        {
            List<IDrawObject> list = [.. list0];
            List<IDrawObject> list2 = [.. list1];
            List<IDrawObject> list3 = [];
            List<IDrawObject> list4 = [];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject idrawObject_0 = list[i];
                DrawingGeometry.RectangleF boundingRect = idrawObject_0.GetBoundingRect();
                for (int j = 0; j < list2.Count; j++)
                {
                    IDrawObject idrawObject_1 = list2[j];
                    DrawingGeometry.RectangleF boundingRect2 = idrawObject_1.GetBoundingRect();
                    if (RectangleHelper.IntersectsWithHavingZeroHeightOrWidth(boundingRect, boundingRect2) || boundingRect.IntersectsWith(boundingRect2) || boundingRect.ContainsIn4Precision(boundingRect2))
                    {
                        if (!list3.Exists(drawObject3 => drawObject3 == idrawObject_0))
                        {
                            list3.Add(idrawObject_0);
                            if (list.Count > 0 && i < list.Count)
                            {
                                list.RemoveAt(i);
                                i--;
                            }
                        }
                        if (!list4.Exists(drawObject3 => drawObject3 == idrawObject_1))
                        {
                            list4.Add(idrawObject_1);
                            if (list2.Count > 0 && j < list2.Count)
                            {
                                list2.RemoveAt(j);
                                j--;
                            }
                        }
                    }
                    if (list.Count == 0 || list2.Count == 0)
                    {
                        break;
                    }
                }
                if (list.Count == 0 || list2.Count == 0)
                {
                    break;
                }
            }
            CollisionStatus collisionStatus = new();
            for (int num = 0; num < list3.Count; num++)
            {
                IDrawObject drawObject = list3[num];
                for (int num2 = 0; num2 < list4.Count; num2++)
                {
                    IDrawObject drawObject2 = list4[num2];
                    collisionStatus = CheckIntersection(drawObject, drawObject2);
                    if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                    {
                        if (CheckObjectsIntersectingOrConnected(drawObject, drawObject2))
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
                        if ((drawObject.ObjectType != CommonEnums.eShape.Arc && drawObject.ObjectType != CommonEnums.eShape.Curve) || (drawObject2.ObjectType != CommonEnums.eShape.Arc && drawObject2.ObjectType != CommonEnums.eShape.Curve))
                        {
                            if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
                            {
                                CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(drawObject.ShapeParam as LineParameter, drawObject2.ShapeParam as LineParameter);
                                if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                                {
                                    return collisionStatus = new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                                }
                            }
                        }
                        else
                        {
                            CurveTool? curveTool = (drawObject.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject as ArcTool) : (drawObject.Clone() as CurveTool);
                            CurveTool? curveTool2 = (drawObject2.ObjectType == CommonEnums.eShape.Arc) ? ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool) : (drawObject2.Clone() as CurveTool);
                            if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, curveTool2.CurveParam.ArcCenter) || ArcHelper.IsPointOnCurve(curveTool2.CurveParam, curveTool.CurveParam.ArcCenter))
                            {
                                return collisionStatus = new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                            }
                        }
                    }
                }
            }
            return new CollisionStatus();
        }

        public static CollisionStatus CheckIntersection(IDrawObject idrawObject0, IDrawObject idrawObject1)
        {
            CollisionStatus? result = null;
            IDrawObject drawObject = idrawObject0 is not ArcTool ? idrawObject0 : ArcHelper.ConvertArcToCurve(idrawObject0 as ArcTool);
            IDrawObject drawObject2 = idrawObject1 is not ArcTool ? idrawObject1 : ArcHelper.ConvertArcToCurve(idrawObject1 as ArcTool);
            if (drawObject is LineTool && drawObject2 is LineTool)
            {
                result = LineLineIntersection(drawObject.ShapeParam as LineParameter, drawObject2.ShapeParam as LineParameter, CommonConstants.LineIntersectionTolerance);
            }
            else if (drawObject is LineTool && drawObject2 is CurveTool)
            {
                result = LineCurveIntersection(drawObject.ShapeParam as LineParameter, drawObject2.ShapeParam as CurveParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is LineTool && drawObject2 is CircleTool)
            {
                result = LineCircleIntersection(drawObject.ShapeParam as LineParameter, drawObject2.ShapeParam as CircleParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is LineTool && drawObject2 is EllipseTool)
            {
                IntersectionResultData intersectionResultData = LineEllipseIntersection(drawObject as LineTool, drawObject2 as EllipseTool, bool0: true);
                result = intersectionResultData.CollisionStatus;
            }
            else if (drawObject is CurveTool && drawObject2 is LineTool)
            {
                result = CurveLineIntersection(drawObject.ShapeParam as CurveParameter, drawObject2.ShapeParam as LineParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is CurveTool && drawObject2 is CurveTool)
            {
                result = CurveCurveIntersection(drawObject.ShapeParam as CurveParameter, drawObject2.ShapeParam as CurveParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is CurveTool && drawObject2 is CircleTool)
            {
                result = CurveCircleIntersection(drawObject.ShapeParam as CurveParameter, drawObject2.ShapeParam as CircleParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is CircleTool && drawObject2 is LineTool)
            {
                result = CircleLineIntersection(drawObject.ShapeParam as CircleParameter, drawObject2.ShapeParam as LineParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is CircleTool && drawObject2 is CurveTool)
            {
                result = CircleCurveIntersection(drawObject.ShapeParam as CircleParameter, drawObject2.ShapeParam as CurveParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is CircleTool && drawObject2 is CircleTool)
            {
                result = CircleCircleIntersection(drawObject.ShapeParam as CircleParameter, drawObject2.ShapeParam as CircleParameter, CommonConstants.IntersectionTestTolerance);
            }
            else if (drawObject is EllipseTool && drawObject2 is LineTool)
            {
                IntersectionResultData intersectionResultData2 = LineEllipseIntersection(drawObject2 as LineTool, drawObject as EllipseTool, bool0: true);
                result = intersectionResultData2.CollisionStatus;
            }
            return result;
        }

        public static CollisionStatus QuickCheckIntersectionOnly(IDrawObject idrawObject0, IDrawObject idrawObject1, double double0)
        {
            CollisionStatus? result = null;
            if (idrawObject0 is LineTool && idrawObject1 is LineTool)
            {
                result = QuickLineLineIntersectionOnly(idrawObject0.ShapeParam as LineParameter, idrawObject1.ShapeParam as LineParameter, double0);
            }
            else if (idrawObject0 is LineTool && idrawObject1 is CurveTool)
            {
                result = QuickLineCurveIntersection(idrawObject0.ShapeParam as LineParameter, idrawObject1.ShapeParam as CurveParameter, double0);
            }
            else if (idrawObject0 is LineTool && idrawObject1 is CircleTool)
            {
                result = QuickLineCircleIntersectionOnly(idrawObject0.ShapeParam as LineParameter, idrawObject1.ShapeParam as CircleParameter);
            }
            else if (idrawObject0 is LineTool && idrawObject1 is EllipseTool)
            {
                result = QuickLineEllipseIntersectionOnly(idrawObject0 as LineTool, idrawObject1 as EllipseTool, bool0: true);
            }
            else if (idrawObject0 is LineTool && idrawObject1 is RectangleTool)
            {
                result = QuickLineRectangleIntersectionOnly(idrawObject0.ShapeParam as LineParameter, idrawObject1.ShapeParam as RectangleParameter, double0);
            }
            else if (idrawObject0 is RectangleTool && idrawObject1 is LineTool)
            {
                result = QuickLineRectangleIntersectionOnly(idrawObject1.ShapeParam as LineParameter, idrawObject0.ShapeParam as RectangleParameter, double0);
            }
            else if (idrawObject0 is CurveTool && idrawObject1 is LineTool)
            {
                result = QuickCurveLineIntersectionOnly(idrawObject0.ShapeParam as CurveParameter, idrawObject1.ShapeParam as LineParameter, double0);
            }
            else if (idrawObject0 is CurveTool && idrawObject1 is CurveTool)
            {
                result = QuickCurveCurveIntersectionOnly(idrawObject0.ShapeParam as CurveParameter, idrawObject1.ShapeParam as CurveParameter, double0);
            }
            else if (idrawObject0 is CurveTool && idrawObject1 is CircleTool)
            {
                result = QuickCurveCircleIntersectionOnly(idrawObject0.ShapeParam as CurveParameter, idrawObject1.ShapeParam as CircleParameter, double0);
            }
            else if (idrawObject0 is CircleTool && idrawObject1 is LineTool)
            {
                result = QuickCircleLineIntersectionOnly(idrawObject0.ShapeParam as CircleParameter, idrawObject1.ShapeParam as LineParameter);
            }
            else if (idrawObject0 is CircleTool && idrawObject1 is CurveTool)
            {
                result = QuickCircleCurveIntersectionOnly(idrawObject0.ShapeParam as CircleParameter, idrawObject1.ShapeParam as CurveParameter, double0);
            }
            else if (idrawObject0 is CircleTool && idrawObject1 is CircleTool)
            {
                result = QuickCircleCircleIntersectionOnly(idrawObject0.ShapeParam as CircleParameter, idrawObject1.ShapeParam as CircleParameter);
            }
            else if (idrawObject0 is EllipseTool && idrawObject1 is LineTool)
            {
                result = QuickLineEllipseIntersectionOnly(idrawObject1 as LineTool, idrawObject0 as EllipseTool, bool0: true);
            }
            return result;
        }

        public static bool CheckObjectsIntersectingOrConnected(IDrawObject idrawObject0, IDrawObject idrawObject1, double double0 = 0.01)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            switch (idrawObject0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    switch (idrawObject1.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            if (LineCurveIntersectionOrConnected(idrawObject1.ShapeParam as LineParameter, idrawObject0.ShapeParam as CurveParameter, double0))
                            {
                                return true;
                            }
                            break;
                        case CommonEnums.eShape.Arc:
                            if (CurveCurveIntersectionOrConnected(idrawObject0.ShapeParam as CurveParameter, (idrawObject1.ShapeParam as ArcParameter).GetCurveParameter(), double0))
                            {
                                return true;
                            }
                            break;
                    }
                    break;
                case CommonEnums.eShape.Line:
                    switch (idrawObject1.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            if (LineLineIntersectionOrConnected(idrawObject0.ShapeParam as LineParameter, idrawObject1.ShapeParam as LineParameter, double0))
                            {
                                return true;
                            }
                            break;
                        case CommonEnums.eShape.Arc:
                            if (LineCurveIntersectionOrConnected(idrawObject0.ShapeParam as LineParameter, (idrawObject1.ShapeParam as ArcParameter).GetCurveParameter(), double0))
                            {
                                return true;
                            }
                            break;
                    }
                    break;
                case CommonEnums.eShape.Arc:
                    switch (idrawObject1.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            if (LineCurveIntersectionOrConnected(idrawObject1.ShapeParam as LineParameter, (idrawObject0.ShapeParam as ArcParameter).GetCurveParameter(), double0))
                            {
                                return true;
                            }
                            break;
                        case CommonEnums.eShape.Arc:
                            if (CurveCurveIntersectionOrConnected((idrawObject0.ShapeParam as ArcParameter).GetCurveParameter(), (idrawObject1.ShapeParam as ArcParameter).GetCurveParameter(), double0))
                            {
                                return true;
                            }
                            break;
                    }
                    break;
            }
            return false;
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
                    if (!smethod_0(firstCurveParameter.StartAngle, firstCurveParameter.EndAngle, double_, double_2, double_5) || !smethod_0(secondCurveParameter.StartAngle, secondCurveParameter.EndAngle, double_3, double_4, double_5))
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

        private static bool smethod_0(double double_0, double double_1, double double_2, double double_3, double double_4)
        {
            return (double_0.EqualsInPrecision(double_2, double_4) && double_0.EqualsInPrecision(double_3, double_4)) || (double_1.EqualsInPrecision(double_2, double_4) && double_1.EqualsInPrecision(double_3, double_4));
        }

        public static CollisionStatus CheckIntersection(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1, double double1, double double2)
        {
            CollisionStatus collisionStatus = new();
            if (unitPoint0.X == unitPoint1.X && unitPoint0.Y == unitPoint1.Y && double0 == double1)
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                collisionStatus.CollisionRemovalDistanceY = (double0 * 2.0) + double2;
                return collisionStatus;
            }
            double num = unitPoint1.Y - unitPoint0.Y;
            double num2 = unitPoint1.X - unitPoint0.X;
            double num3 = double0 + double1;
            double num4 = num2 * num2;
            double num5 = num * num;
            double num6 = num4 + num5;
            double num7 = num3 * num3;
            if (num6 <= num7)
            {
                double num8 = Math.Sqrt(num7 - num4);
                double num9 = Math.Abs(double0 - double1);
                double num10 = Math.Abs(PointHelper.Distance(unitPoint0, unitPoint1));
                collisionStatus.Intersection = (!(num10 < num9)) ? CollisionStatus.IntersectionStatus.Intersection : CollisionStatus.IntersectionStatus.IsInside;
                collisionStatus.CollisionRemovalDistanceY = num8 + double2;
            }
            else
            {
                collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
            }
            return collisionStatus;
        }

        public static CollisionStatus CheckIntersection(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1, UnitPoint unitPoint2, double double1)
        {
            CollisionStatus? collisionStatus = null;
            double num = 0.0;
            double num2 = 0.0;
            while (true)
            {
                UnitPoint unitPoint_3 = default;
                UnitPoint unitPoint_4 = default;
                CollisionStatus collisionStatus2 = Smethod1(unitPoint0, double0, unitPoint1, unitPoint2, ref unitPoint_3, ref unitPoint_4);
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
                UnitPoint unitPoint_5 = default;
                UnitPoint unitPoint_6 = default;
                UnitPoint unitPoint_7 = default;
                UnitPoint unitPoint_8 = default;
                UnitPoint unitPoint_9 = default;
                UnitPoint unitPoint_10 = default;
                double num3 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint0, unitPoint_3, 0.0)));
                double num4 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint0, unitPoint_4, 0.0)));
                if (num3 >= 0.0 && num3 <= 180.0 && num4 >= 0.0 && num4 <= 180.0)
                {
                    UnitPoint unitPoint_11 = default;
                    bool flag = false;
                    bool flag2 = false;
                    bool flag3 = true;
                    if (unitPoint_3.X == unitPoint1.X && unitPoint_3.Y == unitPoint1.Y)
                    {
                        flag = true;
                    }
                    if (unitPoint_4.X == unitPoint1.X && unitPoint_4.Y == unitPoint1.Y)
                    {
                        flag2 = true;
                    }
                    if (unitPoint_3.X == unitPoint2.X && unitPoint_3.Y == unitPoint2.Y)
                    {
                        flag = true;
                    }
                    if (unitPoint_4.X == unitPoint2.X && unitPoint_4.Y == unitPoint2.Y)
                    {
                        flag2 = true;
                    }
                    if (flag && !flag2)
                    {
                        double num5 = 0.0;
                        double num6 = 0.0;
                        UnitPoint unitPoint_12 = unitPoint_3;
                        unitPoint_11.X = unitPoint_3.X;
                        unitPoint_11.Y = unitPoint_3.Y + (double0 * 2.0);
                        CollisionStatus collisionStatus4 = Smethod1(unitPoint0, double0, unitPoint_12, unitPoint_11, ref unitPoint_5, ref unitPoint_6);
                        if (collisionStatus4.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num5 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                        }
                        UnitPoint unitPoint_13 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        CollisionStatus collisionStatus5 = Smethod1(unitPoint0, double0, unitPoint_13, new UnitPoint(unitPoint_13.X, unitPoint_13.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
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
                        UnitPoint unitPoint_12 = unitPoint_4;
                        unitPoint_11.X = unitPoint_4.X;
                        unitPoint_11.Y = unitPoint_4.Y + (double0 * 2.0);
                        CollisionStatus collisionStatus6 = Smethod1(unitPoint0, double0, unitPoint_12, unitPoint_11, ref unitPoint_5, ref unitPoint_6);
                        if (collisionStatus6.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num7 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                        }
                        UnitPoint unitPoint_14 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        CollisionStatus collisionStatus7 = Smethod1(unitPoint0, double0, unitPoint_14, new UnitPoint(unitPoint_14.X, unitPoint_14.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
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
                        UnitPoint unitPoint_15 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        if (PointHelper.Distance(unitPoint0, unitPoint_3) < double0)
                        {
                            _ = Smethod1(unitPoint0, double0, unitPoint_3, new UnitPoint(unitPoint_3.X, unitPoint_3.Y + (double0 * 2.0)), ref unitPoint_5, ref unitPoint_6);
                            num9 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                        }
                        if (PointHelper.Distance(unitPoint0, unitPoint_4) < double0)
                        {
                            _ = Smethod1(unitPoint0, double0, unitPoint_4, new UnitPoint(unitPoint_4.X, unitPoint_4.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                            num10 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        _ = Smethod1(unitPoint0, double0, unitPoint_15, new UnitPoint(unitPoint_15.X, unitPoint_15.Y + (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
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
                    else if (unitPoint_3.X == unitPoint_4.X && unitPoint_4.Y == unitPoint_3.Y)
                    {
                        if (unitPoint1.Y != unitPoint2.Y)
                        {
                            collisionStatus2.CollisionRemovalDistanceY = (unitPoint1.Y > unitPoint2.Y) ? PointHelper.Distance(unitPoint2, unitPoint_3) : PointHelper.Distance(unitPoint1, unitPoint_3);
                        }
                        flag3 = false;
                    }
                    else
                    {
                        UnitPoint unitPoint_16 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        _ = Smethod1(unitPoint0, double0, unitPoint_16, new UnitPoint(unitPoint_16.X, unitPoint_16.Y + (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                        collisionStatus2.CollisionRemovalDistanceY = PointHelper.Distance(unitPoint_7, unitPoint_8);
                    }
                    if (flag3)
                    {
                        unitPoint1.X = unitPoint1.X;
                        unitPoint1.Y = unitPoint1.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                        unitPoint2.X = unitPoint2.X;
                        unitPoint2.Y = unitPoint2.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                        num += collisionStatus2.CollisionRemovalDistanceY;
                        num2 = collisionStatus2.CollisionRemovalDistanceY;
                        continue;
                    }
                    num += collisionStatus2.CollisionRemovalDistanceY;
                    break;
                }
                double num13 = 0.0;
                double num14 = 0.0;
                UnitPoint unitPoint_17 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                if (num3 > 180.0)
                {
                    _ = Smethod1(unitPoint0, double0, unitPoint_3, new UnitPoint(unitPoint_3.X, unitPoint_3.Y + (double0 * 2.0)), ref unitPoint_5, ref unitPoint_6);
                    num13 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                }
                if (num4 > 180.0)
                {
                    _ = Smethod1(unitPoint0, double0, unitPoint_4, new UnitPoint(unitPoint_4.X, unitPoint_4.Y + (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                    num14 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                }
                _ = Smethod1(unitPoint0, double0, unitPoint_17, new UnitPoint(unitPoint_17.X, unitPoint_17.Y + (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                double num15 = PointHelper.Distance(unitPoint_7, unitPoint_8);
                double num16 = (num13 >= num14) ? num13 : num14;
                if (num16 < num15)
                {
                    num16 = num15;
                }
                collisionStatus2.CollisionRemovalDistanceY = num16;
                bool flag4 = true;
                if (unitPoint_3.X == unitPoint_4.X && unitPoint_4.Y == unitPoint_3.Y)
                {
                    if (unitPoint1.Y == unitPoint2.Y)
                    {
                        flag4 = false;
                    }
                    else if (unitPoint2.Y >= unitPoint_3.Y && unitPoint1.Y >= unitPoint_3.Y)
                    {
                        flag4 = false;
                    }
                }
                if (flag4)
                {
                    unitPoint1.X = unitPoint1.X;
                    unitPoint1.Y = unitPoint1.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                    unitPoint2.X = unitPoint2.X;
                    unitPoint2.Y = unitPoint2.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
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

        private static CollisionStatus Smethod1(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, ref UnitPoint unitPoint_3, ref UnitPoint unitPoint_4)
        {
            double num = Math.Round(unitPoint_0.X, 3);
            double num2 = Math.Round(unitPoint_0.Y, 3);
            double num3 = Math.Round(unitPoint_1.X, 3);
            double num4 = Math.Round(unitPoint_1.Y, 3);
            double num5 = Math.Round(unitPoint_2.X, 3);
            double num6 = Math.Round(unitPoint_2.Y, 3);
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
                    unitPoint_3.X = num3 + (num13 * num7);
                    unitPoint_3.Y = num4 + (num13 * num8);
                    unitPoint_4 = unitPoint_3;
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
                    unitPoint_3.X = num3 + (num13 * num7);
                    unitPoint_3.Y = num4 + (num13 * num8);
                }
                else
                {
                    unitPoint_3.X = unitPoint_2.X;
                    unitPoint_3.Y = unitPoint_2.Y;
                }
                num13 = (0.0 - num10 - Math.Sqrt(Math.Round(num12, 3))) / (2.0 * num9);
                if (num13 is >= 0.0 and <= 1.0)
                {
                    flag2 = true;
                    unitPoint_4.X = num3 + (num13 * num7);
                    unitPoint_4.Y = num4 + (num13 * num8);
                }
                else
                {
                    unitPoint_4.X = unitPoint_1.X;
                    unitPoint_4.Y = unitPoint_1.Y;
                }
                if (!flag && !flag2)
                {
                    double num14 = Math.Round(PointHelper.Distance(unitPoint_0, unitPoint_3));
                    double num15 = Math.Round(PointHelper.Distance(unitPoint_0, unitPoint_4));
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

        public static CollisionStatus CheckIntersection(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2, double double0, double double1)
        {
            CollisionStatus? collisionStatus = null;
            double num = 0.0;
            double num2 = 0.0;
            int num3 = 0;
            UnitPoint unitPoint = unitPoint2;
            while (true)
            {
                UnitPoint unitPoint_3 = default;
                UnitPoint unitPoint_4 = default;
                num3++;
                CollisionStatus collisionStatus2 = Smethod1(unitPoint2, double0, unitPoint0, unitPoint1, ref unitPoint_3, ref unitPoint_4);
                if (collisionStatus == null)
                {
                    CollisionStatus collisionStatus3 = new()
                    {
                        Intersection = collisionStatus2.Intersection
                    };
                    collisionStatus = collisionStatus3;
                    if (collisionStatus2.Intersection != CollisionStatus.IntersectionStatus.NoIntersection && unitPoint0.X == unitPoint1.X && unitPoint_3.X == unitPoint_4.X && unitPoint_4.Y == unitPoint_3.Y)
                    {
                        num = PointHelper.Distance(unitPoint_3, (unitPoint0.Y > unitPoint1.Y) ? unitPoint0 : unitPoint1);
                        break;
                    }
                }
                if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    break;
                }
                UnitPoint unitPoint_5 = default;
                UnitPoint unitPoint_6 = default;
                UnitPoint unitPoint_7 = default;
                UnitPoint unitPoint_8 = default;
                UnitPoint unitPoint_9 = default;
                UnitPoint unitPoint_10 = default;
                double num4 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint2, unitPoint_3, 0.0)));
                double num5 = Math.Round(ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint2, unitPoint_4, 0.0)));
                if ((num4 >= 180.0 && num4 <= 360.0 && num5 >= 180.0 && num5 <= 360.0) || (Math.Round(num4) == 0.0 && Math.Round(num5) == 0.0))
                {
                    UnitPoint unitPoint_11 = default;
                    bool flag = false;
                    bool flag2 = false;
                    bool flag3 = true;
                    if (unitPoint_3.X == unitPoint0.X && unitPoint_3.Y == unitPoint0.Y)
                    {
                        flag = true;
                    }
                    if (unitPoint_4.X == unitPoint0.X && unitPoint_4.Y == unitPoint0.Y)
                    {
                        flag2 = true;
                    }
                    if (unitPoint_3.X == unitPoint1.X && unitPoint_3.Y == unitPoint1.Y)
                    {
                        flag = true;
                    }
                    if (unitPoint_4.X == unitPoint1.X && unitPoint_4.Y == unitPoint1.Y)
                    {
                        flag2 = true;
                    }
                    if (flag && !flag2)
                    {
                        double num6 = 0.0;
                        double num7 = 0.0;
                        UnitPoint unitPoint_12 = unitPoint_3;
                        unitPoint_11.X = unitPoint_3.X;
                        unitPoint_11.Y = unitPoint_3.Y - (double0 * 2.0);
                        CollisionStatus collisionStatus4 = Smethod1(unitPoint2, double0, unitPoint_12, unitPoint_11, ref unitPoint_5, ref unitPoint_6);
                        if (collisionStatus4.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num6 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                        }
                        UnitPoint unitPoint_13 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        CollisionStatus collisionStatus5 = Smethod1(unitPoint2, double0, unitPoint_13, new UnitPoint(unitPoint_13.X, unitPoint_13.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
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
                        UnitPoint unitPoint_12 = unitPoint_4;
                        unitPoint_11.X = unitPoint_4.X;
                        unitPoint_11.Y = unitPoint_4.Y - (double0 * 2.0);
                        CollisionStatus collisionStatus6 = Smethod1(unitPoint2, double0, unitPoint_12, unitPoint_11, ref unitPoint_5, ref unitPoint_6);
                        if (collisionStatus6.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                        {
                            num8 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                        }
                        UnitPoint unitPoint_14 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        CollisionStatus collisionStatus7 = Smethod1(unitPoint2, double0, unitPoint_14, new UnitPoint(unitPoint_14.X, unitPoint_14.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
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
                        UnitPoint unitPoint_15 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        if (PointHelper.Distance(unitPoint2, unitPoint_3) < double0)
                        {
                            _ = Smethod1(unitPoint2, double0, unitPoint_3, new UnitPoint(unitPoint_3.X, unitPoint_3.Y - (double0 * 2.0)), ref unitPoint_5, ref unitPoint_6);
                            num10 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                        }
                        if (PointHelper.Distance(unitPoint2, unitPoint_4) < double0)
                        {
                            _ = Smethod1(unitPoint2, double0, unitPoint_4, new UnitPoint(unitPoint_4.X, unitPoint_4.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                            num11 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                        }
                        _ = Smethod1(unitPoint2, double0, unitPoint_15, new UnitPoint(unitPoint_15.X, unitPoint_15.Y - (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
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
                    else if (unitPoint_3.X == unitPoint_4.X && unitPoint_4.Y == unitPoint_3.Y)
                    {
                        if (unitPoint0.Y != unitPoint1.Y)
                        {
                            collisionStatus2.CollisionRemovalDistanceY = (unitPoint0.Y > unitPoint1.Y) ? PointHelper.Distance(unitPoint1, unitPoint_3) : PointHelper.Distance(unitPoint0, unitPoint_3);
                        }
                        flag3 = false;
                    }
                    else
                    {
                        UnitPoint unitPoint_16 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                        _ = Smethod1(unitPoint2, double0, unitPoint_16, new UnitPoint(unitPoint_16.X, unitPoint_16.Y - (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                        collisionStatus2.CollisionRemovalDistanceY = PointHelper.Distance(unitPoint_7, unitPoint_8);
                    }
                    if (flag3)
                    {
                        unitPoint2.X = unitPoint2.X;
                        unitPoint2.Y = unitPoint2.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
                        num += collisionStatus2.CollisionRemovalDistanceY;
                        num2 = collisionStatus2.CollisionRemovalDistanceY;
                        continue;
                    }
                    num += collisionStatus2.CollisionRemovalDistanceY;
                    break;
                }
                double num14 = 0.0;
                double num15 = 0.0;
                UnitPoint unitPoint_17 = LineHelper.LineMidpoint(unitPoint_3, unitPoint_4);
                if (num4 < 180.0)
                {
                    _ = Smethod1(unitPoint2, double0, unitPoint_3, new UnitPoint(unitPoint_3.X, unitPoint_3.Y - (double0 * 2.0)), ref unitPoint_5, ref unitPoint_6);
                    num14 = PointHelper.Distance(unitPoint_5, unitPoint_6);
                }
                if (num5 < 180.0)
                {
                    _ = Smethod1(unitPoint2, double0, unitPoint_4, new UnitPoint(unitPoint_4.X, unitPoint_4.Y - (double0 * 2.0)), ref unitPoint_9, ref unitPoint_10);
                    num15 = PointHelper.Distance(unitPoint_9, unitPoint_10);
                }
                _ = Smethod1(unitPoint2, double0, unitPoint_17, new UnitPoint(unitPoint_17.X, unitPoint_17.Y - (double0 * 2.0)), ref unitPoint_7, ref unitPoint_8);
                double num16 = PointHelper.Distance(unitPoint_7, unitPoint_8);
                double num17 = (num14 >= num15) ? num14 : num15;
                if (num17 < num16)
                {
                    num17 = num16;
                }
                collisionStatus2.CollisionRemovalDistanceY = num17;
                bool flag4 = true;
                if (unitPoint_3.X == unitPoint_4.X && unitPoint_4.Y == unitPoint_3.Y)
                {
                    if (unitPoint0.Y == unitPoint1.Y)
                    {
                        flag4 = false;
                    }
                    else if (unitPoint1.Y >= unitPoint_3.Y && unitPoint0.Y >= unitPoint_3.Y)
                    {
                        flag4 = false;
                    }
                }
                if (flag4)
                {
                    unitPoint2.X = unitPoint2.X;
                    unitPoint2.Y = unitPoint2.Y + collisionStatus2.CollisionRemovalDistanceY + 1.0;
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
            if (unitPoint.Y + collisionStatus.CollisionRemovalDistanceY < unitPoint2.Y)
            {
                double num18 = unitPoint2.Y - (unitPoint.Y + collisionStatus.CollisionRemovalDistanceY);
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

        public static IntersectionResult LineSegmentsIntersect(double double0, double double1, double double2, double double3, double double4, double double5, double double6, double double7, ref double double8, ref double double9)
        {
            double num = ((double7 - double5) * (double2 - double0)) - ((double6 - double4) * (double3 - double1));
            if ((float)num == 0f)
            {
                return IntersectionResult.Parallel;
            }
            double num2 = ((double6 - double4) * (double1 - double5)) - ((double7 - double5) * (double0 - double4));
            double num3 = ((double2 - double0) * (double1 - double5)) - ((double3 - double1) * (double0 - double4));
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!((double)(float)num4 < 0.0) && !((double)(float)num4 > 1.0) && !((double)(float)num5 < 0.0) && (double)(float)num5 <= 1.0)
            {
                double8 = double0 + (num4 * (double2 - double0));
                double9 = double1 + (num4 * (double3 - double1));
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

        public static UnitPoint LineSegmentsIntersectAt(double double0, double double1, double double2, double double3, double double4, double double5, double double6, double double7)
        {
            double num = ((double7 - double5) * (double2 - double0)) - ((double6 - double4) * (double3 - double1));
            if ((float)num == 0f)
            {
                return UnitPoint.Empty;
            }
            double num2 = ((double6 - double4) * (double1 - double5)) - ((double7 - double5) * (double0 - double4));
            double num3 = ((double2 - double0) * (double1 - double5)) - ((double3 - double1) * (double0 - double4));
            double num4 = num2 / num;
            double num5 = num3 / num;
            if (!((double)(float)num4 < 0.0) && !((double)(float)num4 > 1.0) && !((double)(float)num5 < 0.0) && (double)(float)num5 <= 1.0)
            {
                double double_8 = double0 + (num4 * (double2 - double0));
                double double_9 = double1 + (num4 * (double3 - double1));
                return new UnitPoint(double_8, double_9);
            }
            return UnitPoint.Empty;
        }

        public static double FindTranslationDistance(UnitPoint firstStart, UnitPoint firstEnd, UnitPoint secondStart, UnitPoint secondEnd, UnitPoint intersection, double verticalLimit)
        {
            UnitPoint secondLeft = UnitPoint.Null;
            UnitPoint secondRight = UnitPoint.Null;
            UnitPoint firstLeft = UnitPoint.Null;
            UnitPoint firstRight = UnitPoint.Null;
            if (secondStart.X == secondEnd.X)
            {
                return intersection.Y - Math.Min(secondStart.Y, secondEnd.Y);
            }
            if (firstStart.X == firstEnd.X)
            {
                return Math.Max(firstStart.Y, firstEnd.Y) - intersection.Y;
            }
            if (secondStart.IsEqual(intersection))
            {
                if (secondEnd.X < intersection.X)
                {
                    secondLeft = secondEnd;
                }
                else
                {
                    secondRight = secondEnd;
                }
            }
            else if (secondEnd.IsEqual(intersection))
            {
                if (secondStart.X < intersection.X)
                {
                    secondLeft = secondStart;
                }
                else
                {
                    secondRight = secondStart;
                }
            }
            else if (secondStart.X < intersection.X)
            {
                secondLeft = secondStart;
                secondRight = secondEnd;
            }
            else
            {
                secondLeft = secondEnd;
                secondRight = secondStart;
            }
            if (firstStart.IsEqual(intersection))
            {
                if (firstEnd.X < intersection.X)
                {
                    firstLeft = firstEnd;
                }
                else
                {
                    firstRight = firstEnd;
                }
            }
            else if (firstEnd.IsEqual(intersection))
            {
                if (firstStart.X < intersection.X)
                {
                    firstLeft = firstStart;
                }
                else
                {
                    firstRight = firstStart;
                }
            }
            else if (firstStart.X < intersection.X)
            {
                firstLeft = firstStart;
                firstRight = firstEnd;
            }
            else
            {
                firstLeft = firstEnd;
                firstRight = firstStart;
            }
            if (!secondLeft.IsNull && !firstLeft.IsNull && secondLeft.Y < firstLeft.Y)
            {
                double num = LineSegmentsIntersectAt(secondLeft.X, secondLeft.Y, secondLeft.X, verticalLimit, firstStart.X, firstStart.Y, firstEnd.X, firstEnd.Y).Y - secondLeft.Y;
                if (!double.IsNaN(num))
                {
                    return num;
                }
                num = firstLeft.Y - LineSegmentsIntersectAt(firstLeft.X, firstLeft.Y, firstLeft.X, 0.0 - verticalLimit, secondStart.X, secondStart.Y, secondEnd.X, secondEnd.Y).Y;
                if (!double.IsNaN(num))
                {
                    return num;
                }
            }
            if (!secondRight.IsNull && !firstRight.IsNull)
            {
                double num = LineSegmentsIntersectAt(secondRight.X, secondRight.Y, secondRight.X, verticalLimit, firstStart.X, firstStart.Y, firstEnd.X, firstEnd.Y).Y - secondRight.Y;
                if (!double.IsNaN(num))
                {
                    return num;
                }
                num = firstRight.Y - LineSegmentsIntersectAt(firstRight.X, firstRight.Y, firstRight.X, 0.0 - verticalLimit, secondStart.X, secondStart.Y, secondEnd.X, secondEnd.Y).Y;
                if (!double.IsNaN(num))
                {
                    return num;
                }
            }
            return 0.0;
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.X, arc.CenterPoint.Y, arc.Radius, line.StartPoint.X, line.StartPoint.Y, line.EndPoint.X, line.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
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

        public static int CurveCurveIntersectionByConsideringCircles(CurveTool curveTool0, CurveTool curveTool1, ref UnitPoint unitPoint0, ref UnitPoint unitPoint1)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(curveTool1);
            int num = CircleHelper.CircleCirlceIntersection(curveTool0.CurveParam.CenterPoint.XWhole, curveTool0.CurveParam.CenterPoint.YWhole, curveTool0.CurveParam.Radius, curveTool1.CurveParam.CenterPoint.XWhole, curveTool1.CurveParam.CenterPoint.YWhole, curveTool1.CurveParam.Radius, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            unitPoint0 = new UnitPoint(double_, double_2);
            unitPoint1 = new UnitPoint(double_3, double_4);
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            ciP1 = new UnitPoint(double_, double_2);
            ciP2 = new UnitPoint(double_3, double_4);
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

        public static int CurveLineIntersection(CurveTool curveTool0, LineTool lineTool0, ref UnitPoint unitPoint0, ref UnitPoint unitPoint1, bool bool0)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(curveTool0);
            ArgumentNullException.ThrowIfNull(lineTool0);
            int num = CircleHelper.FindLineCircleIntersections(curveTool0.CurveParam.CenterPoint.XWhole, curveTool0.CurveParam.CenterPoint.YWhole, curveTool0.CurveParam.Radius, lineTool0.LineParam.StartPoint.XWhole, lineTool0.LineParam.StartPoint.YWhole, lineTool0.LineParam.EndPoint.XWhole, lineTool0.LineParam.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            unitPoint0 = new UnitPoint(double_, double_2);
            unitPoint1 = new UnitPoint(double_3, double_4);
            if (num == 2)
            {
                unitPoint0 = ShapeHelper.SelectLineAndArcIntersectionPointExtended(lineTool0, curveTool0, unitPoint0, unitPoint1, bool0);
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            ArgumentNullException.ThrowIfNull(line);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            if (num == 1)
            {
                ciP1 = new UnitPoint(double_, double_2);
                ciP2 = new UnitPoint(double_, double_2);
                return !LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0) ? 0 : 1;
            }
            ciP1 = new UnitPoint(double_, double_2);
            ciP2 = new UnitPoint(double_3, double_4);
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(double_, double_2);
            UnitPoint unitPoint2 = new(double_3, double_4);
            return num == 1
                ? ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                    ? startPoint.YWhole - unitPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint2, 0.0)
                    ? !(unitPoint.YWhole > unitPoint2.YWhole) ? startPoint.YWhole - unitPoint2.YWhole : startPoint.YWhole - unitPoint.YWhole
                    : startPoint.YWhole - unitPoint.YWhole
                : ArcHelper.IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint2, 0.0)
                ? startPoint.YWhole - unitPoint2.YWhole
                : 0.0;
        }

        public static double CurveLineIntersectionVerticalDistanceUpward(CurveParameter arc, UnitPoint startPoint, UnitPoint endPoint, double tolerance)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(arc);
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(double_, double_2);
            UnitPoint unitPoint2 = new(double_3, double_4);
            return num == 1
                ? ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                    ? unitPoint.YWhole - startPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(arc, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint2, 0.0)
                    ? !(unitPoint.YWhole < unitPoint2.YWhole) ? unitPoint2.YWhole - startPoint.YWhole : unitPoint.YWhole - startPoint.YWhole
                    : unitPoint.YWhole - startPoint.YWhole
                : ArcHelper.IsPointOnCurve(arc, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(startPoint, endPoint, unitPoint2, 0.0)
                ? unitPoint2.YWhole - startPoint.YWhole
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            int num = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint = new(double_, double_2);
            UnitPoint unitPoint2 = new(double_3, double_4);
            return num == 1
                ? ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                    ? verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : 0.0
                : ArcHelper.IsPointOnCurve(curve, unitPoint, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint, 0.0)
                ? ArcHelper.IsPointOnCurve(curve, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint2, 0.0)
                    ? !(unitPoint.YWhole > unitPoint2.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint2.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint.YWhole
                : ArcHelper.IsPointOnCurve(curve, unitPoint2, tolerance) && LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint2, 0.0)
                ? verticalLineUpperPoint.YWhole - unitPoint2.YWhole
                : 0.0;
        }

        public static double VerticalLineCircleIntersectionVerticalDistance(UnitPoint verticalLineUpperPoint, UnitPoint verticalLineLowerPoint, CircleParameter circle)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint_ = new(double_, double_2);
            UnitPoint unitPoint_2 = new(double_3, double_4);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                    ? 0.0
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, 0.0)
                    ? !(unitPoint_.YWhole > unitPoint_2.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint_2.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, 0.0)
                ? 0.0
                : verticalLineUpperPoint.YWhole - unitPoint_2.YWhole;
        }

        public static double VerticalLineCircleIntersectionVerticalDistanceUpward(UnitPoint verticalLineLowerPoint, UnitPoint verticalLineUpperPoint, CircleParameter circle)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint_ = new(double_, double_2);
            UnitPoint unitPoint_2 = new(double_3, double_4);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                    ? 0.0
                    : unitPoint_.YWhole - verticalLineLowerPoint.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, 0.0)
                    ? !(unitPoint_.YWhole < unitPoint_2.YWhole)
                        ? unitPoint_2.YWhole - verticalLineLowerPoint.YWhole
                        : unitPoint_.YWhole - verticalLineLowerPoint.YWhole
                    : unitPoint_.YWhole - verticalLineLowerPoint.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, 0.0)
                ? 0.0
                : unitPoint_2.YWhole - verticalLineLowerPoint.YWhole;
        }

        public static double LineMidPointToCurveVerticalDistance(CurveParameter curve, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            UnitPoint unitPoint3 = (double_2 > double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, unitPoint3, 1.0, curve.Direction))
            {
                double double_5 = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
                UnitPoint unitPoint4 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint3, new UnitPoint(unitPoint3.XWhole, double_5));
                if (!unitPoint4.IsEmpty)
                {
                    return unitPoint3.YWhole - unitPoint4.YWhole;
                }
            }
            return 0.0;
        }

        public static double CurveMidPointToLineVerticalDistance(CurveParameter curve, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(curve);
            _ = CircleHelper.FindLineCircleIntersections(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            UnitPoint unitPoint3 = (double_2 < double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, unitPoint3, 1.0, curve.Direction))
            {
                double double_5 = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
                UnitPoint unitPoint4 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint3, new UnitPoint(unitPoint3.XWhole, double_5));
                if (!unitPoint4.IsEmpty)
                {
                    return unitPoint4.YWhole - unitPoint3.YWhole;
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

        public static double CircleCircleVerticalDistance(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1, double double1)
        {
            double x = Math.Abs(unitPoint0.XWhole - unitPoint1.XWhole);
            double num = Math.Sqrt(Math.Pow(unitPoint0.XWhole - unitPoint1.XWhole, 2.0) + Math.Pow(unitPoint0.YWhole - unitPoint1.YWhole, 2.0));
            double num2 = double0 + double1;
            if (num < num2)
            {
                double num3 = unitPoint0.YWhole + Math.Abs(Math.Sqrt(Math.Pow(num2, 2.0) - Math.Pow(x, 2.0)));
                return num3 - unitPoint1.YWhole;
            }
            return 0.0;
        }

        public static double CircleMidPointToLineVerticalDistance(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            UnitPoint unitPoint_ = (double_2 < double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4);
            double double_5 = ((line.StartPoint.YWhole > line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) + 1.0;
            UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint_, new UnitPoint(unitPoint_.XWhole, double_5));
            return !unitPoint3.IsEmpty ? unitPoint3.YWhole - unitPoint_.YWhole : 0.0;
        }

        public static double CircleMidPointToLineVerticalDistanceUpward(CircleParameter circle, LineParameter line, UnitPoint ip1, UnitPoint ip2)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(ip1, ip2);
            ArgumentNullException.ThrowIfNull(line);
            double num = LineHelper.LineAngleR(line.StartPoint, line.EndPoint, 0.0);
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(circle);
            _ = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            UnitPoint unitPoint_ = (double_2 > double_4) ? new UnitPoint(double_, double_2) : new UnitPoint(double_3, double_4);
            double double_5 = ((line.StartPoint.YWhole < line.EndPoint.YWhole) ? line.StartPoint.YWhole : line.EndPoint.YWhole) - 1.0;
            UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(line.StartPoint, line.EndPoint, unitPoint_, new UnitPoint(unitPoint_.XWhole, double_5));
            return !unitPoint3.IsEmpty ? unitPoint_.YWhole - unitPoint3.YWhole : 0.0;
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
            UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num + (Math.PI / 2.0), 1.0, bool0: false);
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (CircleHelper.FindLineCircleIntersections(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return 0.0;
            }
            double double_5 = movingCurve.CenterPoint.YWhole - movingCurve.Radius - 1.0;
            UnitPoint p3 = (double_2 > double_4) ? new UnitPoint(double_3, double_4) : new UnitPoint(double_, double_2);
            UnitPoint p4 = new(p3.XWhole, double_5);
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num2 = CurveLineIntersection(movingCurve, new LineParameter(p3, p4), 0.0, ref iP, ref iP2);
            if (num2 == 0)
            {
                p3 = (double_2 < double_4) ? new UnitPoint(double_3, double_4) : new UnitPoint(double_, double_2);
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
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            ArgumentNullException.ThrowIfNull(movingCircle);
            int num = CircleHelper.FindLineCircleIntersections(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, verticalLineUpperPoint.XWhole, verticalLineUpperPoint.YWhole, verticalLineLowerPoint.XWhole, verticalLineLowerPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0.0;
            }
            UnitPoint unitPoint_ = new(double_, double_2);
            UnitPoint unitPoint_2 = new(double_3, double_4);
            return num == 1
                ? !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                    ? 0.0
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_, 0.0)
                ? LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, 0.0)
                    ? !(unitPoint_.YWhole < unitPoint_2.YWhole)
                        ? verticalLineUpperPoint.YWhole - unitPoint_2.YWhole
                        : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                    : verticalLineUpperPoint.YWhole - unitPoint_.YWhole
                : !LineHelper.IsFloatingPointInLine(verticalLineUpperPoint, verticalLineLowerPoint, unitPoint_2, 0.0)
                ? 0.0
                : verticalLineUpperPoint.YWhole - unitPoint_2.YWhole;
        }

        internal static UnitPoint smethod_3(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
        {
            bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, 0.0);
            bool flag3;
            bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance)) && flag;
            bool flag4 = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, 0.0);
            bool flag6;
            bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.LineIntersectionTolerance)) && flag4;
            if (flag2 && flag5)
            {
                UnitPoint result = (!bool_0) ? ((PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0) : ((PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
                return result;
            }
            if (!flag3 && !flag6)
            {
                if (!flag && !flag4)
                {
                    return bool_0
                        ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                        : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                }
                UnitPoint result2 = bool_0
                    ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                    : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                return result2;
            }
            UnitPoint result3 = bool_0
                ? (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0
                : (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
            return result3;
        }

        internal static UnitPoint smethod_4(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return Smethod5(curveTool_0, curveTool_1, unitPoint_0, unitPoint_1);
        }

        internal static UnitPoint Smethod5(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag3 = flag && flag2;
            bool flag4 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag5 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag6 = flag4 && flag5;
            return flag3 ? unitPoint_0 : flag6 ? unitPoint_1 : smethod_6(curveTool_0, curveTool_1, unitPoint_0, unitPoint_1);
        }

        private static UnitPoint smethod_6(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double num = PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0);
            double num2 = PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_1);
            double num3 = PointHelper.Distance(curveTool_1.CurveParam.StartPoint, unitPoint_0);
            double num4 = PointHelper.Distance(curveTool_1.CurveParam.StartPoint, unitPoint_1);
            return num + num3 > num2 + num4 ? unitPoint_1 : unitPoint_0;
        }

        internal static bool smethod_10(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_0 = 0.0)
        {
            return idrawObject_0.ObjectType == CommonEnums.eShape.Line
                ? LineHelper.IsPointInLine((idrawObject_0 as LineTool).LineParam, unitPoint_0, double_0)
                : idrawObject_0.ObjectType == CommonEnums.eShape.Curve
                ? ArcHelper.IsPointOnCurve((idrawObject_0 as CurveTool).CurveParam, unitPoint_0, double_0)
                : idrawObject_0.ObjectType == CommonEnums.eShape.Arc && ArcHelper.IsPointOnArc((idrawObject_0 as ArcTool).ArcParam, unitPoint_0, double_0);
        }

        internal static List<UnitPoint>? Smethod11(LineTool lineTool_0, SplineTool splineTool_0)
        {
            List<UnitPoint> list = [];
            List<UnitPoint> controlPoints = splineTool_0.SplineParam.ControlPoints;
            List<List<UnitPoint>> list2 = [];
            List<UnitPoint> list3 = [];
            for (int i = 0; i < controlPoints.Count; i++)
            {
                UnitPoint item = controlPoints[i];
                if (list3.Count < 4)
                {
                    list3.Add(item);
                    continue;
                }
                list2.Add([.. list3]);
                list3.Clear();
                if (i != controlPoints.Count - 1)
                {
                    i -= 2;
                }
            }
            if (list3.Count == 4)
            {
                list2.Add([.. list3]);
                list3.Clear();
            }
            else if (list3.Count is > 0 and < 4)
            {
                int num = 4 - list3.Count;
                List<UnitPoint>? list4 = list2.LastOrDefault();
                if (list4 == null)
                {
                    return null;
                }
                int num2 = list4.Count - 2;
                while (num2 >= 0 && num != 0)
                {
                    list3.Insert(0, list4[num2]);
                    num--;
                    num2--;
                }
                list2.Add([.. list3]);
                list3.Clear();
            }
            foreach (List<UnitPoint> item2 in list2)
            {
                List<UnitPoint> list5 = Smethod12(item2, lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
                if (list5 != null && list5.Count != 0)
                {
                    list.AddRange(list5);
                }
            }
            return [.. list.Distinct()];
        }

        private static List<UnitPoint> Smethod12(List<UnitPoint> list_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double num = unitPoint_1.YWhole - unitPoint_0.YWhole;
            double num2 = unitPoint_0.XWhole - unitPoint_1.XWhole;
            double num3 = (unitPoint_0.XWhole * (unitPoint_0.YWhole - unitPoint_1.YWhole)) + (unitPoint_0.YWhole * (unitPoint_1.XWhole - unitPoint_0.XWhole));
            List<double> list = Smethod13(list_0[0].XWhole, list_0[1].XWhole, list_0[2].XWhole, list_0[3].XWhole);
            List<double> list2 = Smethod13(list_0[0].YWhole, list_0[1].YWhole, list_0[2].YWhole, list_0[3].YWhole);
            double item = (num * list[0]) + (num2 * list2[0]);
            double item2 = (num * list[1]) + (num2 * list2[1]);
            double item3 = (num * list[2]) + (num2 * list2[2]);
            double item4 = (num * list[3]) + (num2 * list2[3]) + num3;
            List<double> list3 = [item, item2, item3, item4];
            List<double> list_1 = list3;
            List<double> list4 = Smethod14(list_1);
            List<UnitPoint> list5 = [];
            for (int i = 0; i < 3; i++)
            {
                double num4 = list4[i];
                double num5 = (list[0] * num4 * num4 * num4) + (list[1] * num4 * num4) + (list[2] * num4) + list[3];
                double num6 = (list2[0] * num4 * num4 * num4) + (list2[1] * num4 * num4) + (list2[2] * num4) + list2[3];
                double num7 = (unitPoint_1.XWhole - unitPoint_0.XWhole == 0.0) ? ((num6 - unitPoint_0.YWhole) / (unitPoint_1.YWhole - unitPoint_0.YWhole)) : ((num5 - unitPoint_0.XWhole) / (unitPoint_1.XWhole - unitPoint_0.XWhole));
                if (num4 < 0.0 || num4 > 1.0 || num7 < 0.0 || num7 > 1.0)
                {
                    num5 = -100.0;
                    num6 = -100.0;
                }
                list5.Add(new UnitPoint(num5, num6));
            }
            return list5;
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

        public static CollisionStatus QuickLineEllipseIntersectionOnly(LineTool lineTool0, EllipseTool ellipseTool0, bool bool0)
        {
            UnitPoint rotationReferencePoint = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(ellipseTool0);
            double angle = ellipseTool0.EllipseParam.Angle;
            bool applyRotation;
            if (applyRotation = !angle.EqualsInPrecision4(0.0))
            {
                List<IDrawObject> list = [lineTool0, ellipseTool0];
                DrawingGeometry.RectangleF empty = RectangleHelper.GetFullBoundingRectangle(list);
                rotationReferencePoint = RectangleHelper.RectangleCenterPoint(empty);
            }
            ArgumentNullException.ThrowIfNull(lineTool0);
            return QuickLineEllipseIntersectionOnly(applyRotation, angle, rotationReferencePoint, lineTool0.LineParam, ellipseTool0.EllipseParam, bool0);
        }

        private static CollisionStatus QuickLineEllipseIntersectionOnly(bool applyRotation, double rotationAngle, UnitPoint rotationReferencePoint, LineParameter lineParameter, EllipseParameter ellipseParameter, bool checkForSegmentOnly)
        {
            CollisionStatus collisionStatus = new();
            _ = lineParameter.CloneParameter();
            _ = ellipseParameter.CloneParameter();
            UnitPoint unitPoint = ellipseParameter.CenterPoint;
            UnitPoint unitPoint_ = lineParameter.StartPoint;
            UnitPoint unitPoint_2 = lineParameter.EndPoint;
            if (applyRotation)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, rotationReferencePoint, 0.0 - rotationAngle);
                unitPoint_ = PointHelper.GetRotatedPoint(unitPoint_, rotationReferencePoint, 0.0 - rotationAngle);
                unitPoint_2 = PointHelper.GetRotatedPoint(unitPoint_2, rotationReferencePoint, 0.0 - rotationAngle);
            }
            unitPoint_ -= unitPoint;
            unitPoint_2 -= unitPoint;
            double xRadius = ellipseParameter.XRadius;
            double yRadius = ellipseParameter.YRadius;
            double num = ((unitPoint_2.X - unitPoint_.X) * (unitPoint_2.X - unitPoint_.X) / xRadius / xRadius) + ((unitPoint_2.Y - unitPoint_.Y) * (unitPoint_2.Y - unitPoint_.Y) / yRadius / yRadius);
            double num2 = (2.0 * unitPoint_.X * (unitPoint_2.X - unitPoint_.X) / xRadius / xRadius) + (2.0 * unitPoint_.Y * (unitPoint_2.Y - unitPoint_.Y) / yRadius / yRadius);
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

        public static IntersectionResultData LineEllipseIntersection(LineTool lineTool0, EllipseTool ellipseTool0, bool bool0)
        {
            UnitPoint rotationReferencePoint = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(ellipseTool0);
            double angle = ellipseTool0.EllipseParam.Angle;
            bool applyRotation;
            if (applyRotation = !angle.EqualsInPrecision4(0.0))
            {
                List<IDrawObject> list = [lineTool0, ellipseTool0];
                DrawingGeometry.RectangleF empty = RectangleHelper.GetFullBoundingRectangle(list);
                rotationReferencePoint = RectangleHelper.RectangleCenterPoint(empty);
            }
            ArgumentNullException.ThrowIfNull(lineTool0);
            return LineEllipseIntersection(applyRotation, angle, rotationReferencePoint, lineTool0.LineParam, ellipseTool0.EllipseParam, bool0);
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
            UnitPoint unitPoint_2 = lineParameter.EndPoint;
            if (applyRotation)
            {
                unitPoint = PointHelper.GetRotatedPoint(unitPoint, rotationReferencePoint, 0.0 - rotationAngle);
                unitPoint_ = PointHelper.GetRotatedPoint(unitPoint_, rotationReferencePoint, 0.0 - rotationAngle);
                unitPoint_2 = PointHelper.GetRotatedPoint(unitPoint_2, rotationReferencePoint, 0.0 - rotationAngle);
            }
            unitPoint_ -= unitPoint;
            unitPoint_2 -= unitPoint;
            double xRadius = ellipseParameter.XRadius;
            double yRadius = ellipseParameter.YRadius;
            double num = ((unitPoint_2.X - unitPoint_.X) * (unitPoint_2.X - unitPoint_.X) / xRadius / xRadius) + ((unitPoint_2.Y - unitPoint_.Y) * (unitPoint_2.Y - unitPoint_.Y) / yRadius / yRadius);
            double num2 = (2.0 * unitPoint_.X * (unitPoint_2.X - unitPoint_.X) / xRadius / xRadius) + (2.0 * unitPoint_.Y * (unitPoint_2.Y - unitPoint_.Y) / yRadius / yRadius);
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
            List<UnitPoint> list2 = [];
            foreach (double item in list)
            {
                double num5 = item;
                if (!checkForSegmentOnly || (num5 >= 0.0 && num5 <= 1.0))
                {
                    double double_ = unitPoint_.X + ((unitPoint_2.X - unitPoint_.X) * num5) + unitPoint.X;
                    double double_2 = unitPoint_.Y + ((unitPoint_2.Y - unitPoint_.Y) * num5) + unitPoint.Y;
                    list2.Add(new UnitPoint(double_, double_2));
                }
            }
            if (!list2.IsNullOrEmpty())
            {
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
                if (applyRotation)
                {
                    for (int i = 0; i < list2.Count; i++)
                    {
                        list2[i] = PointHelper.GetRotatedPoint(list2[i], rotationReferencePoint, rotationAngle);
                    }
                }
            }
            return new IntersectionResultData(collisionStatus2, list2);
        }

    }
}
