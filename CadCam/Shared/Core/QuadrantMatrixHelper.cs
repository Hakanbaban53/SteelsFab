using SteelsFab.CadCam.Errors;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class QuadrantMatrixHelper
    {
        public static QuadrantMatrix? DistributeDrawingObjects(IReadOnlyList<QuadrantDrawingObject>? drawingObjects)
        {
            if (drawingObjects.IsNullOrEmpty())
            {
                return null;
            }
            RectangleF bounds = QuadrantHelper.UnionBounds(drawingObjects, 100.0 * CommonConstants.MMScan);
            if (bounds.IsEmpty)
            {
                return null;
            }
            QuadrantMatrix quadrantMatrix = CreateMatrix(bounds);
            if (quadrantMatrix.Quadrants.IsNullOrEmpty())
            {
                return null;
            }
            AssignObjects(quadrantMatrix.Quadrants, drawingObjects);
            return quadrantMatrix;
        }

        public static List<QuadrantDrawingObject> GetSharedQuadrantDrawingObjects(Quadrant excludedQuadrant, QuadrantDrawingObject drawingObject, Dictionary<string, object> excludedObjects)
        {
            ArgumentNullException.ThrowIfNull(drawingObject);
            if (drawingObject.Quadrants.Count < 2)
            {
                return [];
            }
            ArgumentNullException.ThrowIfNull(excludedObjects);
            Dictionary<string, QuadrantDrawingObject> shared = [];
            foreach (Quadrant quadrant in drawingObject.Quadrants)
            {
                if (quadrant.IsProcessed || quadrant.QuadrantDrawingObjects.IsNullOrEmpty() || ReferenceEquals(quadrant, excludedQuadrant))
                {
                    continue;
                }
                foreach (QuadrantDrawingObject value in quadrant.QuadrantDrawingObjects.Values)
                {
                    if (!value.CloseShapeData.IsLeftOverObject && !excludedObjects.ContainsKey(value.Id) && !shared.ContainsKey(value.Id))
                    {
                        shared.Add(value.Id, value);
                    }
                }
            }
            return [.. shared.Values];
        }

        private static QuadrantMatrix CreateMatrix(RectangleF bounds)
        {
            Dictionary<string, Quadrant> quadrants = [];
            SizeF cellSize = GetCellSize(bounds);
            int rowCount = Convert.ToInt32(Math.Ceiling(bounds.Height / cellSize.Height));
            int columnCount = Convert.ToInt32(Math.Ceiling(bounds.Width / cellSize.Width));
            double x = bounds.Location.X;
            double y = bounds.Location.Y;
            for (int i = 0; i < rowCount; i++)
            {
                double top = y + (i * cellSize.Height);
                for (int j = 0; j < columnCount; j++)
                {
                    double left = x + (j * cellSize.Width);
                    RectangleF cell = CreateCell(left, top, cellSize);
                    Quadrant quadrant = new(i, j, cell);
                    quadrants.Add((quadrant.Location ?? throw new UnreachableException("Location has no value.")).Key, quadrant);
                }
            }
            return new QuadrantMatrix(rowCount, columnCount, quadrants);
        }

        private static void AssignObjects(Dictionary<string, Quadrant> quadrants, IReadOnlyList<QuadrantDrawingObject> drawingObjects)
        {
            List<Quadrant> quadrantList = [.. quadrants.Values];
            foreach (QuadrantDrawingObject item in drawingObjects)
            {
                AssignObject(item, quadrantList);
            }
        }

        private static void AssignObject(QuadrantDrawingObject drawingObject, List<Quadrant> quadrants)
        {
            StartPointEndPointPair? endpoints = drawingObject.CloseShapeData.StartPointEndPointPair;
            Quadrant?[] matches = new Quadrant?[quadrants.Count];
            _ = Parallel.For(0, quadrants.Count, index =>
            {
                Quadrant candidate = quadrants[index];
                RectangleF boundingBox = candidate.GetBoundingBox();
                if (endpoints != null && (ContainsPoint(boundingBox, endpoints.StartPoint) || ContainsPoint(boundingBox, endpoints.EndPoint)))
                {
                    matches[index] = candidate;
                }
            });
            bool isAssigned = false;
            foreach (Quadrant? quadrant in matches)
            {
                if (quadrant != null)
                {
                    isAssigned = true;
                    quadrant.AddObject(drawingObject);
                    drawingObject.Quadrants.Add(quadrant);
                }
            }
            if (!isAssigned)
            {
                throw new QuadrantDistributionException("Invalid - No quadrant is associated with this object.");
            }
        }

        private static bool ContainsPoint(RectangleF cell, UnitPoint point)
        {
            return cell.Contains(new PointF(point.XWhole, point.YWhole));
        }

        private static RectangleF CreateCell(double left, double top, SizeF size)
        {
            return new RectangleF(left, top, size.Width, size.Height);
        }

        private static SizeF GetCellSize(RectangleF bounds)
        {
            if (bounds.IsEmpty)
            {
                double fallback = 100.0 * CommonConstants.MMScan;
                return new SizeF(fallback, fallback);
            }
            double minimum = Configuration.GetConfiguration().ToleranceValue;
            double height = bounds.Height * 0.1;
            if (height < minimum)
            {
                height = minimum;
            }
            double width = bounds.Width * 0.1;
            if (width < minimum)
            {
                width = minimum;
            }
            return new SizeF(width, height);
        }
    }
}
