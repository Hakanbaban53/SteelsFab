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
        private static double intersectionTolerance;

        public static Quadrant? DistributeDrawingObjectsAccordingToQuadrants(double toleranceValue, IReadOnlyList<QuadrantDrawingObject>? quadrantDrawingObjects)
        {
            if (quadrantDrawingObjects.IsNullOrEmpty())
            {
                return null;
            }
            RectangleF bounds = UnionBounds(quadrantDrawingObjects, 50.0 * CommonConstants.MMScan);
            if (bounds.IsEmpty)
            {
                return null;
            }
            UnitPoint center = RectangleHelper.RectangleCenterPoint(bounds);
            if (center.IsEmpty)
            {
                return null;
            }
            Quadrant quadrant = new(center, bounds);
            intersectionTolerance = toleranceValue;
            quadrant.SetSmallestQuadrantSize(GetSmallestQuadrantSize(bounds));
            Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> objectsByQuadrant = SplitByQuadrant(quadrantDrawingObjects, quadrant.GetQuadrantBoundingBoxes(), quadrant.GetInnerQuadrantLines(), quadrant.GetOuterQuadrantLines());
            if (!HasObjects(objectsByQuadrant))
            {
                return null;
            }
            foreach (KeyValuePair<CommonEnums.Quadrant, List<QuadrantDrawingObject>> item in objectsByQuadrant)
            {
                DistributeIntoChildQuadrant(item.Key, quadrant, item.Value);
            }
            quadrant.CountDistributedDrawingObjects();
            return quadrant;
        }

        private static double GetSmallestQuadrantSize(RectangleF bounds)
        {
            double maximumSize = 50.0 * CommonConstants.MMScan;
            if (bounds.IsEmpty)
            {
                return maximumSize;
            }
            double shortSide = (bounds.Width > bounds.Height) ? bounds.Height : bounds.Width;
            double tenth = shortSide * 0.1;
            if (shortSide.LessOrEqualsInPrecision4(maximumSize))
            {
                double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
                return !(tenth < toleranceValue) ? tenth : toleranceValue;
            }
            return !(tenth < maximumSize) ? tenth : maximumSize;
        }

        private static void DistributeIntoChildQuadrant(CommonEnums.Quadrant position, Quadrant parent, List<QuadrantDrawingObject>? objects)
        {
            if (objects.IsNullOrEmpty())
            {
                return;
            }
            if (parent.CanCreateChildQuadrants())
            {
                Quadrant child = parent.GetNewChildQuadrant(position);
                List<LineTool> innerQuadrantLines = child.GetInnerQuadrantLines();
                List<List<LineTool>> outerQuadrantLines = child.GetOuterQuadrantLines();
                List<RectangleF> quadrantBoundingBoxes = child.GetQuadrantBoundingBoxes();
                Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> objectsByQuadrant = SplitByQuadrant(objects, quadrantBoundingBoxes, innerQuadrantLines, outerQuadrantLines);
                if (!HasObjects(objectsByQuadrant))
                {
                    AddToQuadrant(parent, objects);
                    return;
                }
                innerQuadrantLines.Clear();
                outerQuadrantLines.Clear();
                quadrantBoundingBoxes.Clear();
                parent.AddChildQuadrant(child);
                foreach (KeyValuePair<CommonEnums.Quadrant, List<QuadrantDrawingObject>> item in objectsByQuadrant)
                {
                    DistributeIntoChildQuadrant(item.Key, child, item.Value);
                }
                child.CountDistributedDrawingObjects();
                parent.CountDistributedDrawingObjects();
            }
            else
            {
                AddToQuadrant(parent, objects);
            }
        }

        private static bool HasObjects(Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> objectsByQuadrant)
        {
            return !objectsByQuadrant.IsNullOrEmpty() && objectsByQuadrant.Any(entry => !entry.Value.IsNullOrEmpty());
        }

        private static Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> SplitByQuadrant(IReadOnlyList<QuadrantDrawingObject> objects, List<RectangleF> quadrantBounds, List<LineTool> innerLines, List<List<LineTool>> outerLines)
        {
            int count = objects.Count;
            bool[] assigned = new bool[count];
            QuadrantDrawingObject[] first = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] second = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] third = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] fourth = new QuadrantDrawingObject[count];
            _ = Parallel.For(0, count, index =>
            {
                QuadrantDrawingObject item = objects[index];
                List<CommonEnums.Quadrant> positions = FindQuadrants(item, quadrantBounds, innerLines, outerLines);
                if (!positions.IsNullOrEmpty())
                {
                    assigned[index] = true;
                    for (int i = 0; i < positions.Count; i++)
                    {
                        switch (positions[i])
                        {
                            case CommonEnums.Quadrant.First:
                                first[index] = item;
                                break;
                            case CommonEnums.Quadrant.Second:
                                second[index] = item;
                                break;
                            case CommonEnums.Quadrant.Third:
                                third[index] = item;
                                break;
                            case CommonEnums.Quadrant.Fourth:
                                fourth[index] = item;
                                break;
                            default:
                                break;
                        }
                    }
                }
            });
            if (assigned.Any(isAssigned => !isAssigned))
            {
                throw new QuadrantDistributionException("Some drawing objects are missed out.");
            }
            Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> objectsByQuadrant = new()
            {
                { CommonEnums.Quadrant.First, first.ToList() },
                { CommonEnums.Quadrant.Second, second.ToList() },
                { CommonEnums.Quadrant.Third, third.ToList() },
                { CommonEnums.Quadrant.Fourth, fourth.ToList() }
            };
            return objectsByQuadrant;
        }

        private static List<CommonEnums.Quadrant> FindQuadrants(QuadrantDrawingObject item, List<RectangleF> quadrantBounds, List<LineTool> innerLines, List<List<LineTool>> outerLines)
        {
            IDrawObject drawingObject = item.DrawingObject;
            bool needsLineCheck = false;
            List<CommonEnums.Quadrant> byBounds = FindQuadrantsByBoundingBox(drawingObject.ShapeParam.Points.First(), drawingObject.ShapeParam.Points.Last(), item.BoundingBox, quadrantBounds, ref needsLineCheck);
            if (!needsLineCheck && !byBounds.IsNullOrEmpty())
            {
                return [.. byBounds.Distinct()];
            }
            List<CommonEnums.Quadrant> byLines = FindQuadrantsByQuadrantLines(drawingObject, item.PolyPoints, innerLines, outerLines);
            List<CommonEnums.Quadrant> combined = [];
            if (!byBounds.IsNullOrEmpty())
            {
                combined.AddRange(byBounds);
            }
            if (!byLines.IsNullOrEmpty())
            {
                combined.AddRange(byLines);
            }
            return [.. combined.Distinct()];
        }

        private static List<CommonEnums.Quadrant> FindQuadrantsByBoundingBox(UnitPoint start, UnitPoint end, RectangleF boundingBox, List<RectangleF> quadrantBounds, ref bool needsLineCheck)
        {
            List<CommonEnums.Quadrant> positions = [];
            if (boundingBox.IsEmpty)
            {
                return positions;
            }
            double tolerance = 0.01;
            for (int i = 0; i < quadrantBounds.Count; i++)
            {
                RectangleF quadrant = quadrantBounds[i];
                if (quadrant.FullyContains(boundingBox) && RectangleHelper.IsPointInsideRectangle(quadrant, start) && RectangleHelper.IsPointInsideRectangle(quadrant, end))
                {
                    switch (i)
                    {
                        case 0:
                            positions.Add(CommonEnums.Quadrant.First);
                            break;
                        case 1:
                            positions.Add(CommonEnums.Quadrant.Second);
                            break;
                        case 2:
                            positions.Add(CommonEnums.Quadrant.Third);
                            break;
                        case 3:
                            positions.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        default:
                            break;
                    }
                }
                if (quadrant.IsOverlapppingAtAnySide(boundingBox, tolerance) && (RectangleHelper.IsPointOnOrInsideRectangle(quadrant, start, tolerance) || RectangleHelper.IsPointOnOrInsideRectangle(quadrant, end, tolerance)))
                {
                    needsLineCheck = true;
                    switch (i)
                    {
                        case 0:
                            positions.Add(CommonEnums.Quadrant.First);
                            break;
                        case 1:
                            positions.Add(CommonEnums.Quadrant.Second);
                            break;
                        case 2:
                            positions.Add(CommonEnums.Quadrant.Third);
                            break;
                        case 3:
                            positions.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        default:
                            break;
                    }
                }
            }
            return positions;
        }

        private static List<CommonEnums.Quadrant> FindQuadrantsByQuadrantLines(IDrawObject drawObject, List<UnitPoint>? polyPoints, List<LineTool> innerLines, List<List<LineTool>> outerLines)
        {
            List<CommonEnums.Quadrant> positions = [];
            for (int i = 0; i < innerLines.Count; i++)
            {
                LineTool innerLine = innerLines[i];
                CollisionStatus? innerCollision = IntersectionHelper.QuickCheckIntersectionOnly(drawObject, innerLine, intersectionTolerance);
                if (innerCollision is { Intersection: not CollisionStatus.IntersectionStatus.NoIntersection } || HasPointOnOther(drawObject, innerLine, polyPoints))
                {
                    switch (i)
                    {
                        case 0:
                            positions.Add(CommonEnums.Quadrant.First);
                            positions.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        case 1:
                            positions.Add(CommonEnums.Quadrant.First);
                            positions.Add(CommonEnums.Quadrant.Second);
                            break;
                        case 2:
                            positions.Add(CommonEnums.Quadrant.Second);
                            positions.Add(CommonEnums.Quadrant.Third);
                            break;
                        case 3:
                            positions.Add(CommonEnums.Quadrant.Third);
                            positions.Add(CommonEnums.Quadrant.Fourth);
                            break;
                        default:
                            break;
                    }
                }
            }
            if (positions.Count >= 2)
            {
                return positions;
            }
            for (int j = 0; j < outerLines.Count; j++)
            {
                for (int k = 0; k < outerLines[j].Count; k++)
                {
                    LineTool line = outerLines[j][k];
                    CollisionStatus? outerCollision = IntersectionHelper.QuickCheckIntersectionOnly(drawObject, line, intersectionTolerance);
                    if (outerCollision is { Intersection: not CollisionStatus.IntersectionStatus.NoIntersection } || HasPointOnOther(drawObject, line, polyPoints))
                    {
                        switch (j)
                        {
                            case 0:
                                positions.Add(CommonEnums.Quadrant.First);
                                break;
                            case 1:
                                positions.Add(CommonEnums.Quadrant.Second);
                                break;
                            case 2:
                                positions.Add(CommonEnums.Quadrant.Third);
                                break;
                            case 3:
                                positions.Add(CommonEnums.Quadrant.Fourth);
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                }
            }
            return positions;
        }

        private static bool HasPointOnOther(IDrawObject drawObject, IDrawObject other, List<UnitPoint>? polyPoints)
        {
            return (polyPoints ?? throw new UnreachableException("PolyPoints has no value.")).Any(point => ShapeHelper.IsPointOnGeometry(other, point, intersectionTolerance)) || other.ShapeParam.Points.Any(point => ShapeHelper.IsPointOnGeometry(drawObject, point, intersectionTolerance));
        }

        private static void AddToQuadrant(Quadrant quadrant, List<QuadrantDrawingObject> objects)
        {
            if (quadrant == null || objects.IsNullOrEmpty())
            {
                return;
            }
            foreach (QuadrantDrawingObject item in objects)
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
