using SteelsFab.CadCam.Errors;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class QuadrantHelper
    {
        private static double double_2;

        public static Quadrant? DistributeDrawingObjectsAccordingToQuadrants(double toleranceValue, IReadOnlyList<QuadrantDrawingObject>? quadrantDrawingObjects)
        {
            if (quadrantDrawingObjects.IsNullOrEmpty())
            {
                return null;
            }
            RectangleF rectangleF = UnionBounds(quadrantDrawingObjects, 50.0 * CommonConstants.MMScan);
            if (rectangleF.IsEmpty)
            {
                return null;
            }
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF);
            if (unitPoint.IsEmpty)
            {
                return null;
            }
            Quadrant quadrant = new(unitPoint, rectangleF);
            double_2 = toleranceValue;
            quadrant.SetSmallestQuadrantSize(Smethod0(rectangleF));
            Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary = Smethod3(quadrantDrawingObjects, quadrant.GetQuadrantBoundingBoxes(), quadrant.GetInnerQuadrantLines(), quadrant.GetOuterQuadrantLines());
            if (!Smethod2(dictionary))
            {
                return null;
            }
            foreach (KeyValuePair<CommonEnums.Quadrant, List<QuadrantDrawingObject>> item in dictionary)
            {
                Smethod1(item.Key, quadrant, item.Value);
            }
            quadrant.CountDistributedDrawingObjects();
            return quadrant;
        }

        private static double Smethod0(RectangleF rectangleF)
        {
            double num = 50.0 * CommonConstants.MMScan;
            if (rectangleF.IsEmpty)
            {
                return num;
            }
            double num2 = (rectangleF.Width > rectangleF.Height) ? rectangleF.Height : rectangleF.Width;
            double num3 = num2 * 0.1;
            if (num2.LessOrEqualsInPrecision4(num))
            {
                double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
                return !(num3 < toleranceValue) ? num3 : toleranceValue;
            }
            return !(num3 < num) ? num3 : num;
        }

        private static void Smethod1(CommonEnums.Quadrant firstQuadrant, Quadrant secondQuadrant, List<QuadrantDrawingObject>? quadrantDrawingObjects)
        {
            if (quadrantDrawingObjects.IsNullOrEmpty())
            {
                return;
            }
            if (secondQuadrant.CanCreateChildQuadrants())
            {
                Quadrant newChildQuadrant = secondQuadrant.GetNewChildQuadrant(firstQuadrant);
                List<LineTool> innerQuadrantLines = newChildQuadrant.GetInnerQuadrantLines();
                List<List<LineTool>> outerQuadrantLines = newChildQuadrant.GetOuterQuadrantLines();
                List<RectangleF> quadrantBoundingBoxes = newChildQuadrant.GetQuadrantBoundingBoxes();
                Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary = Smethod3(quadrantDrawingObjects, quadrantBoundingBoxes, innerQuadrantLines, outerQuadrantLines);
                if (!Smethod2(dictionary))
                {
                    Smethod9(secondQuadrant, quadrantDrawingObjects);
                    return;
                }
                innerQuadrantLines.Clear();
                outerQuadrantLines.Clear();
                quadrantBoundingBoxes.Clear();
                secondQuadrant.AddChildQuadrant(newChildQuadrant);
                foreach (KeyValuePair<CommonEnums.Quadrant, List<QuadrantDrawingObject>> item in dictionary)
                {
                    Smethod1(item.Key, newChildQuadrant, item.Value);
                }
                newChildQuadrant.CountDistributedDrawingObjects();
                secondQuadrant.CountDistributedDrawingObjects();
            }
            else
            {
                Smethod9(secondQuadrant, quadrantDrawingObjects);
            }
        }

        private static bool Smethod2(Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary)
        {
            return !dictionary.IsNullOrEmpty() && dictionary.Any(keyValuePair_0 => !keyValuePair_0.Value.IsNullOrEmpty());
        }

        private static Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> Smethod3(IReadOnlyList<QuadrantDrawingObject> quadrantDrawingObjects, List<RectangleF> rectangleFs, List<LineTool> firstLines, List<List<LineTool>> secondLines)
        {
            int count = quadrantDrawingObjects.Count;
            bool[] bool_0 = new bool[count];
            QuadrantDrawingObject[] otherQuadrantDrawingObjects = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] thirdQuadrantDrawingObjects = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] fourthQuadrantDrawingObjects = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] quadrantDrawingObject_3 = new QuadrantDrawingObject[count];
            _ = Parallel.For(0, count, int_0 =>
            {
                QuadrantDrawingObject quadrantDrawingObject = quadrantDrawingObjects[int_0];
                List<CommonEnums.Quadrant> list = Smethod4(quadrantDrawingObject, rectangleFs, firstLines, secondLines);
                if (!list.IsNullOrEmpty())
                {
                    bool_0[int_0] = true;
                    for (int i = 0; i < list.Count; i++)
                    {
                        switch (list[i])
                        {
                            case CommonEnums.Quadrant.First:
                                otherQuadrantDrawingObjects[int_0] = quadrantDrawingObject;
                                break;
                            case CommonEnums.Quadrant.Second:
                                thirdQuadrantDrawingObjects[int_0] = quadrantDrawingObject;
                                break;
                            case CommonEnums.Quadrant.Third:
                                fourthQuadrantDrawingObjects[int_0] = quadrantDrawingObject;
                                break;
                            case CommonEnums.Quadrant.Fourth:
                                quadrantDrawingObject_3[int_0] = quadrantDrawingObject;
                                break;
                            default:
                                break;
                        }
                    }
                }
            });
            if (bool_0.Any(flag => !flag))
            {
                throw new QuadrantDistributionException("Some drawing objects are missed out.");
            }
            Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary = new()
            {
                { CommonEnums.Quadrant.First, otherQuadrantDrawingObjects.ToList() },
                { CommonEnums.Quadrant.Second, thirdQuadrantDrawingObjects.ToList() },
                { CommonEnums.Quadrant.Third, fourthQuadrantDrawingObjects.ToList() },
                { CommonEnums.Quadrant.Fourth, quadrantDrawingObject_3.ToList() }
            };
            return dictionary;
        }

        private static List<CommonEnums.Quadrant> Smethod4(QuadrantDrawingObject quadrantDrawingObject, List<RectangleF> rectangleFs, List<LineTool> firstLines, List<List<LineTool>> secondLines)
        {
            IDrawObject drawingObject = quadrantDrawingObject.DrawingObject;
            bool bool_ = false;
            List<CommonEnums.Quadrant> list = Smethod6(drawingObject.ShapeParam.Points.First(), drawingObject.ShapeParam.Points.Last(), quadrantDrawingObject.BoundingBox, rectangleFs, ref bool_);
            if (!bool_ && !list.IsNullOrEmpty())
            {
                return [.. list.Distinct()];
            }
            List<CommonEnums.Quadrant> quadrants = Smethod7(drawingObject, quadrantDrawingObject.PolyPoints, firstLines, secondLines);
            List<CommonEnums.Quadrant> otherQuadrants = [];
            if (!list.IsNullOrEmpty())
            {
                otherQuadrants.AddRange(list);
            }
            if (!quadrants.IsNullOrEmpty())
            {
                otherQuadrants.AddRange(quadrants);
            }
            return [.. otherQuadrants.Distinct()];
        }

        private static List<CommonEnums.Quadrant> Smethod6(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, RectangleF boundingBox, List<RectangleF> rectangleFs, ref bool bool_0)
        {
            List<CommonEnums.Quadrant> list = [];
            if (boundingBox.IsEmpty)
            {
                return list;
            }
            double num = 0.01;
            for (int i = 0; i < rectangleFs.Count; i++)
            {
                RectangleF rectangleF = rectangleFs[i];
                if (rectangleF.FullyContains(boundingBox) && RectangleHelper.IsPointInsideRectangle(rectangleF, firstUnitPoint) && RectangleHelper.IsPointInsideRectangle(rectangleF, secondUnitPoint))
                {
                    switch (i)
                    {
                        case 0:
                            list.Add(CommonEnums.Quadrant.First);
                            break;
                        case 1:
                            list.Add(CommonEnums.Quadrant.Second);
                            break;
                        case 2:
                            list.Add(CommonEnums.Quadrant.Third);
                            break;
                        case 3:
                            list.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        default:
                            break;
                    }
                }
                if (rectangleF.IsOverlapppingAtAnySide(boundingBox, num) && (RectangleHelper.IsPointOnOrInsideRectangle(rectangleF, firstUnitPoint, num) || RectangleHelper.IsPointOnOrInsideRectangle(rectangleF, secondUnitPoint, num)))
                {
                    bool_0 = true;
                    switch (i)
                    {
                        case 0:
                            list.Add(CommonEnums.Quadrant.First);
                            break;
                        case 1:
                            list.Add(CommonEnums.Quadrant.Second);
                            break;
                        case 2:
                            list.Add(CommonEnums.Quadrant.Third);
                            break;
                        case 3:
                            list.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        default:
                            break;
                    }
                }
            }
            return list;
        }

        private static List<CommonEnums.Quadrant> Smethod7(IDrawObject drawObject, List<UnitPoint>? unitPoints, List<LineTool> firstLines, List<List<LineTool>> secondLines)
        {
            List<CommonEnums.Quadrant> list = [];
            for (int i = 0; i < firstLines.Count; i++)
            {
                LineTool secondDrawObject = firstLines[i];
                CollisionStatus? collisionStatus = IntersectionHelper.QuickCheckIntersectionOnly(drawObject, secondDrawObject, double_2);
                if (collisionStatus is { Intersection: not CollisionStatus.IntersectionStatus.NoIntersection } || Smethod8(drawObject, secondDrawObject, unitPoints))
                {
                    switch (i)
                    {
                        case 0:
                            list.Add(CommonEnums.Quadrant.First);
                            list.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        case 1:
                            list.Add(CommonEnums.Quadrant.First);
                            list.Add(CommonEnums.Quadrant.Second);
                            break;
                        case 2:
                            list.Add(CommonEnums.Quadrant.Second);
                            list.Add(CommonEnums.Quadrant.Third);
                            break;
                        case 3:
                            list.Add(CommonEnums.Quadrant.Third);
                            list.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        default:
                            break;
                    }
                }
            }
            if (list.Count >= 2)
            {
                return list;
            }
            for (int j = 0; j < secondLines.Count; j++)
            {
                for (int k = 0; k < secondLines[j].Count; k++)
                {
                    LineTool line = secondLines[j][k];
                    CollisionStatus? collisionStatus2 = IntersectionHelper.QuickCheckIntersectionOnly(drawObject, line, double_2);
                    if (collisionStatus2 is { Intersection: not CollisionStatus.IntersectionStatus.NoIntersection } || Smethod8(drawObject, line, unitPoints))
                    {
                        switch (j)
                        {
                            case 0:
                                list.Add(CommonEnums.Quadrant.First);
                                break;
                            case 1:
                                list.Add(CommonEnums.Quadrant.Second);
                                break;
                            case 2:
                                list.Add(CommonEnums.Quadrant.Third);
                                break;
                            case 3:
                                list.Add(CommonEnums.Quadrant.Fourth);
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                }
            }
            return list;
        }

        private static bool Smethod8(IDrawObject firstDrawObject, IDrawObject secondDrawObject, List<UnitPoint>? unitPoints)
        {
            return (unitPoints ?? throw new UnreachableException("PolyPoints has no value.")).Any(unitPoint_0 => ShapeHelper.IsPointOnGeometry(secondDrawObject, unitPoint_0, double_2)) || secondDrawObject.ShapeParam.Points.Any(unitPoint_0 => ShapeHelper.IsPointOnGeometry(firstDrawObject, unitPoint_0, double_2));
        }

        private static void Smethod9(Quadrant quadrant, List<QuadrantDrawingObject> quadrantDrawingObjects)
        {
            if (quadrant == null || quadrantDrawingObjects.IsNullOrEmpty())
            {
                return;
            }
            foreach (QuadrantDrawingObject item in quadrantDrawingObjects)
            {
                if (quadrant.CanAddDrawingObject(item.DrawingObject))
                {
                    quadrant.AddObject(item);
                }
            }
        }

        /// <summary>Bounds of all the objects; a flat side is widened to <paramref name="flatSide"/>.</summary>
        internal static RectangleF UnionBounds(IReadOnlyList<QuadrantDrawingObject>? objects, double flatSide)
        {
            if (objects is not { Count: > 0 })
            {
                return RectangleF.Empty;
            }
            RectangleF bounds = objects[0].BoundingBox;
            for (int i = 1; i < objects.Count; i++)
            {
                RectangleF next = objects[i].BoundingBox;
                if (!next.IsNaN)
                {
                    bounds = RectangleF.Union(bounds, next);
                }
            }
            if (bounds.Width.EqualsInPrecision4(0.0))
            {
                bounds = new RectangleF(bounds.X, bounds.Y, flatSide, bounds.Height);
            }
            if (bounds.Height.EqualsInPrecision4(0.0))
            {
                bounds = new RectangleF(bounds.X, bounds.Y, bounds.Width, flatSide);
            }
            return bounds;
        }

    }
}
