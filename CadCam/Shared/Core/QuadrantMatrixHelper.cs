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
        public static QuadrantMatrix? DistributeDrawingObjects(IReadOnlyList<QuadrantDrawingObject>? list0)
        {
            if (list0.IsNullOrEmpty())
            {
                return null;
            }
            RectangleF rectangleF_ = Smethod5(list0);
            if (rectangleF_.IsEmpty)
            {
                return null;
            }
            QuadrantMatrix quadrantMatrix = Smethod0(rectangleF_);
            if (quadrantMatrix.Quadrants.IsNullOrEmpty())
            {
                return null;
            }
            Smethod1(quadrantMatrix.Quadrants, list0);
            return quadrantMatrix;
        }

        public static List<QuadrantDrawingObject> GetSharedQuadrantDrawingObjects(Quadrant quadrant0, QuadrantDrawingObject quadrantDrawingObject0, Dictionary<string, object> dictionary0)
        {
            ArgumentNullException.ThrowIfNull(quadrantDrawingObject0);
            if (quadrantDrawingObject0.Quadrants.Count < 2)
            {
                return [];
            }
            ArgumentNullException.ThrowIfNull(dictionary0);
            Dictionary<string, QuadrantDrawingObject> dictionary = [];
            foreach (Quadrant quadrant in quadrantDrawingObject0.Quadrants)
            {
                if (quadrant.IsProcessed || quadrant.QuadrantDrawingObjects.IsNullOrEmpty() || ReferenceEquals(quadrant, quadrant0))
                {
                    continue;
                }
                foreach (QuadrantDrawingObject value in quadrant.QuadrantDrawingObjects.Values)
                {
                    if (!value.CloseShapeData.IsLeftOverObject && !dictionary0.ContainsKey(value.Id) && !dictionary.ContainsKey(value.Id))
                    {
                        dictionary.Add(value.Id, value);
                    }
                }
            }
            return [.. dictionary.Values];
        }

        private static QuadrantMatrix Smethod0(RectangleF rectangleF_0)
        {
            Dictionary<string, Quadrant> dictionary = [];
            SizeF sizeF_ = Smethod6(rectangleF_0);
            int num = Convert.ToInt32(Math.Ceiling(rectangleF_0.Height / sizeF_.Height));
            int num2 = Convert.ToInt32(Math.Ceiling(rectangleF_0.Width / sizeF_.Width));
            double x = rectangleF_0.Location.X;
            double y = rectangleF_0.Location.Y;
            for (int i = 0; i < num; i++)
            {
                double double_ = y + (i * sizeF_.Height);
                for (int j = 0; j < num2; j++)
                {
                    double double_2 = x + (j * sizeF_.Width);
                    RectangleF rectangleF_1 = Smethod4(double_2, double_, sizeF_);
                    Quadrant quadrant = new(i, j, rectangleF_1);
                    dictionary.Add((quadrant.Location ?? throw new UnreachableException("Location has no value.")).Key, quadrant);
                }
            }
            return new QuadrantMatrix(num, num2, dictionary);
        }

        private static void Smethod1(Dictionary<string, Quadrant> dictionary_0, IReadOnlyList<QuadrantDrawingObject> list_0)
        {
            List<Quadrant> list_1 = [.. dictionary_0.Values];
            foreach (QuadrantDrawingObject item in list_0)
            {
                Smethod2(item, list_1);
            }
        }

        private static void Smethod2(QuadrantDrawingObject quadrantDrawingObject_0, List<Quadrant> list_0)
        {
            StartPointEndPointPair? endpoints = quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair;
            Quadrant?[] quadrant_0 = new Quadrant?[list_0.Count];
            _ = Parallel.For(0, list_0.Count, int_0 =>
            {
                Quadrant quadrant2 = list_0[int_0];
                RectangleF boundingBox = quadrant2.GetBoundingBox();
                if (endpoints != null && (Smethod3(boundingBox, endpoints.StartPoint) || Smethod3(boundingBox, endpoints.EndPoint)))
                {
                    quadrant_0[int_0] = quadrant2;
                }
            });
            bool flag = false;
            foreach (Quadrant? quadrant in quadrant_0)
            {
                if (quadrant != null)
                {
                    flag = true;
                    quadrant.AddObject(quadrantDrawingObject_0);
                    quadrantDrawingObject_0.Quadrants.Add(quadrant);
                }
            }
            if (!flag)
            {
                throw new QuadrantDistributionException("Invalid - No quadrant is associated with this object.");
            }
        }

        private static bool Smethod3(RectangleF rectangleF_0, UnitPoint unitPoint_0)
        {
            return rectangleF_0.Contains(new PointF(unitPoint_0.XWhole, unitPoint_0.YWhole));
        }

        private static RectangleF Smethod4(double double_2, double double_3, SizeF sizeF_0)
        {
            return new RectangleF(double_2, double_3, sizeF_0.Width, sizeF_0.Height);
        }

        private static RectangleF Smethod5(IReadOnlyList<QuadrantDrawingObject>? list_0)
        {
            if (list_0 is not { Count: > 0 })
            {
                return RectangleF.Empty;
            }
            RectangleF rectangleF = list_0[0].BoundingBox;
            for (int i = 1; i < list_0.Count; i++)
            {
                RectangleF boundingBox = list_0[i].BoundingBox;
                if (!boundingBox.IsNaN)
                {
                    rectangleF = RectangleF.Union(rectangleF, boundingBox);
                }
            }
            if (rectangleF.Width.EqualsInPrecision4(0.0))
            {
                rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, 100.0 * CommonConstants.MMScan, rectangleF.Height);
            }
            if (rectangleF.Height.EqualsInPrecision4(0.0))
            {
                rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, rectangleF.Width, 100.0 * CommonConstants.MMScan);
            }
            return rectangleF;
        }

        private static SizeF Smethod6(RectangleF rectangleF_0)
        {
            if (rectangleF_0.IsEmpty)
            {
                double num = 100.0 * CommonConstants.MMScan;
                return new SizeF(num, num);
            }
            double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
            double num2 = rectangleF_0.Height * 0.1;
            if (num2 < toleranceValue)
            {
                num2 = toleranceValue;
            }
            double num3 = rectangleF_0.Width * 0.1;
            if (num3 < toleranceValue)
            {
                num3 = toleranceValue;
            }
            return new SizeF(num3, num2);
        }
    }
}
