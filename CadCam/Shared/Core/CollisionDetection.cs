using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam
{
    public class CollisionDetection
    {

        private static bool smethod_0(RectangleF rectangleF_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return IntersectionHelper.CheckIntersection(rectangleF_0.Left, rectangleF_0.Top, rectangleF_0.Right, rectangleF_0.Bottom, unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole);
        }

        private static bool smethod_1(RectangleF rectangleF_0, Edge edge_0)
        {
            return IntersectionHelper.CheckIntersection(rectangleF_0.Left, rectangleF_0.Top, rectangleF_0.Right, rectangleF_0.Bottom, edge_0.StartPoint.XWhole, edge_0.StartPoint.YWhole, edge_0.EndPoint.XWhole, edge_0.EndPoint.YWhole);
        }

        private static bool smethod_2(LWBoundingBox lwboundingBox_0, Edge edge_0)
        {
            return IntersectionHelper.CheckIntersection(lwboundingBox_0.Left, lwboundingBox_0.Top, lwboundingBox_0.Right, lwboundingBox_0.Bottom, edge_0.StartPoint.XWhole, edge_0.StartPoint.YWhole, edge_0.EndPoint.XWhole, edge_0.EndPoint.YWhole);
        }

        public static PolygonCollisionResult CheckCollision(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_0, double double_0)
        {
            PolygonCollisionResult result = new(bool_0: true);
            RectangleF boundingBox = closeShapeTool_0.BoundingBox;
            RectangleF boundingBox2 = closeShapeTool_1.BoundingBox;
            boundingBox.Inflate(double_0, double_0);
            boundingBox2.Inflate(double_0, double_0);
            if (!boundingBox.IntersectsWith(boundingBox2))
            {
                result.WillIntersect = false;
                result.Intersect = false;
                result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                return result;
            }
            if (closeShapeTool_0.IsCircle && closeShapeTool_1.IsCircle)
            {
                CircleParameter circleParameter = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
                CircleParameter circleParameter2 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
                CollisionStatus collisionStatus_ = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter.Radius + double_0, closeShapeTool_1.CenterOfGravityPoint, circleParameter2.Radius, 1.0);
                return smethod_8(collisionStatus_, closeShapeTool_0.CenterOfGravityPoint.Y, circleParameter2.Radius, closeShapeTool_1.DistanceOffset.Y);
            }
            if (closeShapeTool_0.IsCircle)
            {
                CircleParameter circleParameter3 = (CircleParameter)closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam;
                int num = closeShapeTool_1.PolylinePoints.Count - 1;
                int num2 = 1;
                CollisionStatus collisionStatus;
                while (true)
                {
                    if (num2 <= num)
                    {
                        collisionStatus = IntersectionHelper.CheckIntersection(closeShapeTool_0.CenterOfGravityPoint, circleParameter3.Radius + double_0, closeShapeTool_1.PolylinePoints[num2 - 1], closeShapeTool_1.PolylinePoints[num2], 1.0);
                        if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            break;
                        }
                        num2++;
                        continue;
                    }
                    result.IntersectionResult = closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect;
                    result.Intersect = false;
                    result.WillIntersect = false;
                    return result;
                }
                return smethod_7(collisionStatus);
            }
            if (closeShapeTool_1.IsCircle)
            {
                CircleParameter circleParameter4 = (CircleParameter)closeShapeTool_1.CloseShapeParam.DrawingObjects[0].ShapeParam;
                int num3 = closeShapeTool_0.PolylinePoints.Count - 1;
                int num4 = 1;
                CollisionStatus collisionStatus2;
                while (true)
                {
                    if (num4 <= num3)
                    {
                        collisionStatus2 = IntersectionHelper.CheckIntersection(closeShapeTool_0.PolylinePoints[num4 - 1], closeShapeTool_0.PolylinePoints[num4], closeShapeTool_1.CenterOfGravityPoint, circleParameter4.Radius + double_0, 1.0);
                        if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            break;
                        }
                        num4++;
                        continue;
                    }
                    result.IntersectionResult = closeShapeTool_0.IsPointInside(closeShapeTool_1.CenterOfGravityPoint) ? CommonEnums.eIntersectionResult.IsInSide : CommonEnums.eIntersectionResult.NotIntersect;
                    result.Intersect = false;
                    result.WillIntersect = false;
                    return result;
                }
                return smethod_8(collisionStatus2, closeShapeTool_1.CenterOfGravityPoint.Y, circleParameter4.Radius, closeShapeTool_1.DistanceOffset.Y);
            }
            List<Edge> list = [];
            List<Edge> list2 = [];
            List<Edge> edges = closeShapeTool_0.Edges;
            List<Edge> edges2 = closeShapeTool_1.Edges;
            int count = edges.Count;
            int count2 = edges2.Count;
            if (count > 20)
            {
                for (int i = 0; i < count; i++)
                {
                    if (smethod_0(closeShapeTool_1.BoundingBox, edges[i].StartPoint, edges[i].EndPoint))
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
                    if (smethod_0(closeShapeTool_0.BoundingBox, edges2[j].StartPoint, edges2[j].EndPoint))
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
                        if (smethod_2(list3[k].LWBoundingBox, list4[l]))
                        {
                            PolygonCollisionResult result2 = LineLineIntersection(list3[k].StartPoint, list3[k].EndPoint, list4[l].StartPoint, list4[l].EndPoint, int_0);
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
            if (closeShapeTool_0.IsPointInside(closeShapeTool_1.PolylinePoints[0]))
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
                if (IsShapeWithinHitWidth(closeShapeTool_0, closeShapeTool_1, double_0))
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

        public static PolygonCollisionResult LineLineIntersection(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, double double_0)
        {
            PolygonCollisionResult result = new(bool_0: true);
            double double_1 = 0.0;
            double double_2 = 0.0;
            switch (IntersectionHelper.LineSegmentsIntersect(unitPoint_0.X, unitPoint_0.Y, unitPoint_1.X, unitPoint_1.Y, unitPoint_2.X, unitPoint_2.Y, unitPoint_3.X, unitPoint_3.Y, ref double_1, ref double_2))
            {
                case IntersectionHelper.IntersectionResult.Intersection:
                    {
                        double num = IntersectionHelper.FindTranslationDistance(unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3, new UnitPoint(double_1, double_2), double_0);
                        result.MinimumTranslationVector = new Vector2(0f, (float)num + 1f);
                        result.WillIntersect = true;
                        result.Intersect = true;
                        result.IntersectionResult = CommonEnums.eIntersectionResult.IsIntersect;
                        return result;
                    }
                default:
                    result.WillIntersect = false;
                    result.Intersect = false;
                    result.IntersectionResult = CommonEnums.eIntersectionResult.NotIntersect;
                    return result;
                case IntersectionHelper.IntersectionResult.Parallel:
                    if (unitPoint_0.X == unitPoint_1.X && unitPoint_2.X == unitPoint_3.X && unitPoint_0.X == unitPoint_3.X)
                    {
                        double y;
                        double y2;
                        if (unitPoint_0.Y > unitPoint_1.Y)
                        {
                            y = unitPoint_0.Y;
                            y2 = unitPoint_1.Y;
                        }
                        else
                        {
                            y = unitPoint_1.Y;
                            y2 = unitPoint_0.Y;
                        }
                        double y3;
                        double y4;
                        if (unitPoint_2.Y > unitPoint_3.Y)
                        {
                            y3 = unitPoint_2.Y;
                            y4 = unitPoint_3.Y;
                        }
                        else
                        {
                            y3 = unitPoint_3.Y;
                            y4 = unitPoint_2.Y;
                        }
                        if ((y >= y4 && y <= y3) || (y2 >= y4 && y2 <= y3) || (y4 >= y2 && y4 <= y))
                        {
                            double num = Math.Abs(Math.Max(unitPoint_0.Y, unitPoint_1.Y) - Math.Min(unitPoint_2.Y, unitPoint_3.Y));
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
                    if (unitPoint_0.Y == unitPoint_1.Y && unitPoint_2.Y == unitPoint_3.Y && unitPoint_0.Y == unitPoint_3.Y)
                    {
                        double x;
                        double x2;
                        if (unitPoint_0.X > unitPoint_1.X)
                        {
                            x = unitPoint_0.X;
                            x2 = unitPoint_1.X;
                        }
                        else
                        {
                            x = unitPoint_1.X;
                            x2 = unitPoint_0.X;
                        }
                        double x3;
                        double x4;
                        if (unitPoint_2.X > unitPoint_3.X)
                        {
                            x3 = unitPoint_2.X;
                            x4 = unitPoint_3.X;
                        }
                        else
                        {
                            x3 = unitPoint_3.X;
                            x4 = unitPoint_2.X;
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

        public static bool IsShapeWithinHitWidth(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, double double_0)
        {
            RectangleF rectangleF_0 = closeShapeTool_1.BoundingBox;
            rectangleF_0.Inflate(double_0, double_0);
            RectangleF rectangleF_1 = closeShapeTool_0.BoundingBox;
            rectangleF_1.Inflate(double_0, double_0);
            IEnumerable<Edge> enumerable = closeShapeTool_1.Edges.Where(edge_0 => smethod_1(rectangleF_1, edge_0));
            IEnumerable<Edge> source = closeShapeTool_0.Edges.Where(edge_0 => smethod_1(rectangleF_0, edge_0));
            foreach (Edge item in enumerable)
            {
                RectangleF rectangleF_2 = ScreenUtils.GetRectInflated(item.StartPoint, item.EndPoint, double_0);
                IEnumerable<Edge> enumerable2 = source.Where(edge_0 => smethod_1(rectangleF_2, edge_0));
                foreach (Edge item2 in enumerable2)
                {
                    if (!(LineHelper.FindDistanceBetweenSegments(item.StartPoint, item.EndPoint, item2.StartPoint, item2.EndPoint) >= double_0))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static PolygonCollisionResult smethod_7(CollisionStatus collisionStatus_0)
        {
            PolygonCollisionResult result = new(bool_0: true)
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
            }
            result.MinimumTranslationVector = new Vector2(0f, (float)collisionStatus_0.CollisionRemovalDistanceY);
            return result;
        }

        private static PolygonCollisionResult smethod_8(CollisionStatus collisionStatus_0, double double_0, double double_1, double double_2)
        {
            PolygonCollisionResult result = new(bool_0: true)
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
            }
            result.MinimumTranslationVector = new Vector2(0f, (float)(double_0 + collisionStatus_0.CollisionRemovalDistanceY - double_1 - double_2));
            return result;
        }

    }
}
