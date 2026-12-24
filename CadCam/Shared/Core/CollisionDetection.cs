using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class CollisionDetection
    {

        private static bool Smethod0(RectangleF rectangleF_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return IntersectionHelper.CheckIntersection(rectangleF_0.Left, rectangleF_0.Top, rectangleF_0.Right, rectangleF_0.Bottom, unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole);
        }

        private static bool Smethod1(RectangleF rectangleF_0, Edge edge_0)
        {
            return IntersectionHelper.CheckIntersection(rectangleF_0.Left, rectangleF_0.Top, rectangleF_0.Right, rectangleF_0.Bottom, edge_0.StartPoint.XWhole, edge_0.StartPoint.YWhole, edge_0.EndPoint.XWhole, edge_0.EndPoint.YWhole);
        }

        private static bool Smethod2(LWBoundingBox lwboundingBox_0, Edge edge_0)
        {
            return IntersectionHelper.CheckIntersection(lwboundingBox_0.Left, lwboundingBox_0.Top, lwboundingBox_0.Right, lwboundingBox_0.Bottom, edge_0.StartPoint.XWhole, edge_0.StartPoint.YWhole, edge_0.EndPoint.XWhole, edge_0.EndPoint.YWhole);
        }

        public static PolygonCollisionResult CheckCollision(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, int int0, double double0)
        {
            PolygonCollisionResult result = new(bool0: true);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            RectangleF boundingBox = closeShapeTool0.BoundingBox;
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            RectangleF boundingBox2 = closeShapeTool1.BoundingBox;
            boundingBox.Inflate(double0, double0);
            boundingBox2.Inflate(double0, double0);
            if (!boundingBox.IntersectsWith(boundingBox2))
            {
                result.WillIntersect = false;
                result.Intersect = false;
                result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                return result;
            }
            if (closeShapeTool0.IsCircle && closeShapeTool1.IsCircle)
            {
                CircleParameter circleParameter = (CircleParameter)closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam;
                CircleParameter circleParameter2 = (CircleParameter)closeShapeTool1.CloseShapeParam.DrawingObjects[0].ShapeParam;
                CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool0.CenterOfGravityPoint, circleParameter.Radius + double0, closeShapeTool1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
                return Smethod8(collisionStatus_, closeShapeTool0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool1.DistanceOffset.Y);
            }
            if (closeShapeTool0.IsCircle)
            {
                CircleParameter circleParameter3 = (CircleParameter)closeShapeTool0.CloseShapeParam.DrawingObjects[0].ShapeParam;
                int num = closeShapeTool1.PolylinePoints.Count - 1;
                int num2 = 1;
                CollisionStatus collisionStatus;
                while (true)
                {
                    if (num2 <= num)
                    {
                        collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool0.CenterOfGravityPoint, circleParameter3.Radius + double0, closeShapeTool1.PolylinePoints[num2 - 1], closeShapeTool1.PolylinePoints[num2], 1.0);
                        if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            break;
                        }
                        num2++;
                        continue;
                    }
                    result.IntersectionResult = closeShapeTool0.IsPointInside(closeShapeTool1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect;
                    result.Intersect = false;
                    result.WillIntersect = false;
                    return result;
                }
                return Smethod7(collisionStatus);
            }
            if (closeShapeTool1.IsCircle)
            {
                CircleParameter circleParameter4 = (CircleParameter)closeShapeTool1.CloseShapeParam.DrawingObjects[0].ShapeParam;
                int num3 = closeShapeTool0.PolylinePoints.Count - 1;
                int num4 = 1;
                CollisionStatus collisionStatus2;
                while (true)
                {
                    if (num4 <= num3)
                    {
                        collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool0.PolylinePoints[num4 - 1], closeShapeTool0.PolylinePoints[num4], closeShapeTool1.CenterOfGravityPoint, circleParameter4.Radius + double0, 1.0);
                        if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            break;
                        }
                        num4++;
                        continue;
                    }
                    result.IntersectionResult = closeShapeTool0.IsPointInside(closeShapeTool1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect;
                    result.Intersect = false;
                    result.WillIntersect = false;
                    return result;
                }
                return Smethod8(collisionStatus2, closeShapeTool1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool1.DistanceOffset.Y);
            }
            List<Edge> list = [];
            List<Edge> list2 = [];
            List<Edge> edges = closeShapeTool0.Edges;
            List<Edge> edges2 = closeShapeTool1.Edges;
            int count = edges.Count;
            int count2 = edges2.Count;
            if (count > 20)
            {
                for (int i = 0; i < count; i++)
                {
                    if (Smethod0(closeShapeTool1.BoundingBox, edges[i].StartPoint, edges[i].EndPoint))
                    {
                        list.Add(edges[i]);
                    }
                }
            }
            else
            {
                list = edges;
            }
            if (count2 > 20)
            {
                for (int j = 0; j < count2; j++)
                {
                    if (Smethod0(closeShapeTool0.BoundingBox, edges2[j].StartPoint, edges2[j].EndPoint))
                    {
                        list2.Add(edges2[j]);
                    }
                }
            }
            else
            {
                list2 = edges2;
            }
            List<Edge> list3 = list;
            List<Edge> list4 = list2;
            if (list3.Count != 0 && list4.Count != 0)
            {
                for (int k = 0; k < list3.Count; k++)
                {
                    for (int l = 0; l < list4.Count; l++)
                    {
                        if (Smethod2(list3[k].LWBoundingBox, list4[l]))
                        {
                            PolygonCollisionResult result2 = LineLineIntersection(list3[k].StartPoint, list3[k].EndPoint, list4[l].StartPoint, list4[l].EndPoint, int0);
                            if (result2.IntersectionResult == CommonEnums.eIntersectionResult.IsIntersect)
                            {
                                result2.MinimumTranslationVector = new Vector2(0f, result2.MinimumTranslationVector.Y);
                                result2.WillIntersect = true;
                                result2.Intersect = true;
                                result2.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                                return result2;
                            }
                        }
                    }
                }
            }
            result.WillIntersect = false;
            result.Intersect = false;
            if (closeShapeTool0.IsPointInside(closeShapeTool1.PolylinePoints[0]))
            {
                result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
                if (list2.Count > 0)
                {
                    double num5 = Math.Abs(list2[0].StartPoint.Y - list2[0].EndPoint.Y) + 1.0;
                    result.MinimumTranslationVector = new Vector2(0f, (float)num5);
                }
                else
                {
                    result.MinimumTranslationVector = new Vector2(0f, 1f);
                }
            }
            else
            {
                if (IsShapeWithinHitWidth(closeShapeTool0, closeShapeTool1, double0))
                {
                    result.WillIntersect = true;
                    result.Intersect = true;
                    result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                    result.MinimumTranslationVector = new Vector2(0f, 1f);
                    return result;
                }
                result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
            }
            return result;
        }

        public static PolygonCollisionResult LineLineIntersection(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2, UnitPoint unitPoint3, double double0)
        {
            PolygonCollisionResult result = new(bool0: true);
            double double_1 = 0.0;
            double double_2 = 0.0;
            switch (IntersectionHelper.LineSegmentsIntersect(unitPoint0.X, unitPoint0.Y, unitPoint1.X, unitPoint1.Y, unitPoint2.X, unitPoint2.Y, unitPoint3.X, unitPoint3.Y, ref double_1, ref double_2))
            {
                case IntersectionHelper.IntersectionResult.Intersection:
                    {
                        double num = IntersectionHelper.FindTranslationDistance(unitPoint0, unitPoint1, unitPoint2, unitPoint3, new UnitPoint(double_1, double_2), double0);
                        result.MinimumTranslationVector = new Vector2(0f, (float)num + 1f);
                        result.WillIntersect = true;
                        result.Intersect = true;
                        result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                        return result;
                    }
                case IntersectionHelper.IntersectionResult.NoIntersection:
                default:
                    result.WillIntersect = false;
                    result.Intersect = false;
                    result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                    return result;
                case IntersectionHelper.IntersectionResult.Parallel:
                    if (unitPoint0.X == unitPoint1.X && unitPoint2.X == unitPoint3.X && unitPoint0.X == unitPoint3.X)
                    {
                        double y;
                        double y2;
                        if (unitPoint0.Y > unitPoint1.Y)
                        {
                            y = unitPoint0.Y;
                            y2 = unitPoint1.Y;
                        }
                        else
                        {
                            y = unitPoint1.Y;
                            y2 = unitPoint0.Y;
                        }
                        double y3;
                        double y4;
                        if (unitPoint2.Y > unitPoint3.Y)
                        {
                            y3 = unitPoint2.Y;
                            y4 = unitPoint3.Y;
                        }
                        else
                        {
                            y3 = unitPoint3.Y;
                            y4 = unitPoint2.Y;
                        }
                        if ((y >= y4 && y <= y3) || (y2 >= y4 && y2 <= y3) || (y4 >= y2 && y4 <= y))
                        {
                            double num = Math.Abs(Math.Max(unitPoint0.Y, unitPoint1.Y) - Math.Min(unitPoint2.Y, unitPoint3.Y));
                            result.WillIntersect = true;
                            result.Intersect = true;
                            result.MinimumTranslationVector = new Vector2(0f, (float)num + 1f);
                            result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                            return result;
                        }
                        result.WillIntersect = false;
                        result.Intersect = false;
                        result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                        return result;
                    }
                    if (unitPoint0.Y == unitPoint1.Y && unitPoint2.Y == unitPoint3.Y && unitPoint0.Y == unitPoint3.Y)
                    {
                        double x;
                        double x2;
                        if (unitPoint0.X > unitPoint1.X)
                        {
                            x = unitPoint0.X;
                            x2 = unitPoint1.X;
                        }
                        else
                        {
                            x = unitPoint1.X;
                            x2 = unitPoint0.X;
                        }
                        double x3;
                        double x4;
                        if (unitPoint2.X > unitPoint3.X)
                        {
                            x3 = unitPoint2.X;
                            x4 = unitPoint3.X;
                        }
                        else
                        {
                            x3 = unitPoint3.X;
                            x4 = unitPoint2.X;
                        }
                        if ((x >= x4 && x <= x3) || (x2 >= x4 && x2 <= x3) || (x4 >= x2 && x4 <= x))
                        {
                            result.WillIntersect = true;
                            result.Intersect = true;
                            result.MinimumTranslationVector = new Vector2(0f, 1f);
                            result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                            return result;
                        }
                        result.WillIntersect = false;
                        result.Intersect = false;
                        result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                        return result;
                    }
                    result.WillIntersect = false;
                    result.Intersect = false;
                    result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                    return result;
            }
        }

        public static bool IsShapeWithinHitWidth(CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, double double0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            RectangleF rectangleF_0 = closeShapeTool1.BoundingBox;
            rectangleF_0.Inflate(double0, double0);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            RectangleF rectangleF_1 = closeShapeTool0.BoundingBox;
            rectangleF_1.Inflate(double0, double0);
            IEnumerable<Edge> enumerable = closeShapeTool1.Edges.Where(edge_0 => Smethod1(rectangleF_1, edge_0));
            IEnumerable<Edge> source = closeShapeTool0.Edges.Where(edge_0 => Smethod1(rectangleF_0, edge_0));
            foreach (Edge item in enumerable)
            {
                RectangleF rectangleF_2 = ScreenUtils.GetRectInflated(item.StartPoint, item.EndPoint, double0);
                IEnumerable<Edge> enumerable2 = source.Where(edge_0 => Smethod1(rectangleF_2, edge_0));
                foreach (Edge item2 in enumerable2)
                {
                    if (!(LineHelper.FindDistanceBetweenSegments(item.StartPoint, item.EndPoint, item2.StartPoint, item2.EndPoint) >= double0))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static PolygonCollisionResult Smethod7(CollisionStatus collisionStatus_0)
        {
            PolygonCollisionResult result = new(bool0: true)
            {
                WillIntersect = false,
                Intersect = false
            };
            switch (collisionStatus_0.Intersection)
            {
                case CollisionStatus.IntersectionStatus.NoIntersection:
                    result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                    return result;
                case CollisionStatus.IntersectionStatus.Intersection:
                    result.Intersect = true;
                    result.WillIntersect = true;
                    result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                    break;
                case CollisionStatus.IntersectionStatus.IsInside:
                    result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
                    break;
                default:
                    break;
            }
            result.MinimumTranslationVector = new Vector2(0f, (float)collisionStatus_0.CollisionRemovalDistanceY);
            return result;
        }

        private static PolygonCollisionResult Smethod8(CollisionStatus collisionStatus_0, double double_0, double double_1, double double_2)
        {
            PolygonCollisionResult result = new(bool0: true)
            {
                WillIntersect = false,
                Intersect = false
            };
            switch (collisionStatus_0.Intersection)
            {
                case CollisionStatus.IntersectionStatus.NoIntersection:
                    result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                    return result;
                case CollisionStatus.IntersectionStatus.Intersection:
                    result.Intersect = true;
                    result.WillIntersect = true;
                    result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                    break;
                case CollisionStatus.IntersectionStatus.IsInside:
                    result.IntersectionResult = CommonEnums.eIntersectionResult.IsInSide;
                    break;
                default:
                    break;
            }
            result.MinimumTranslationVector = new Vector2(0f, (float)(double_0 + collisionStatus_0.CollisionRemovalDistanceY - double_1 - double_2));
            return result;
        }

    }
}
