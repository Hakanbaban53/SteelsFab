using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class QuadrantHelper
    {
        private static double double_2;

        public static Quadrant DistributeDrawingObjectsAccordingToQuadrants(double double_3, List<QuadrantDrawingObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            RectangleF rectangleF = smethod_10(list_0);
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
            if (quadrant == null)
            {
                return null;
            }
            double_2 = double_3;
            quadrant.SetSmallestQuadrantSize(smethod_0(rectangleF));
            Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary = smethod_3(unitPoint, list_0, quadrant.GetQuadrantBoundingBoxes(), quadrant.GetInnerQuadrantLines(), quadrant.GetOuterQuadrantLines());
            if (!smethod_2(dictionary))
            {
                return null;
            }
            foreach (KeyValuePair<CommonEnums.Quadrant, List<QuadrantDrawingObject>> item in dictionary)
            {
                smethod_1(item.Key, quadrant, item.Value);
            }
            quadrant.CountDistributedDrawingObjects();
            return quadrant;
        }

        private static double smethod_0(RectangleF rectangleF_0)
        {
            double num = 50.0 * CommonConstants.MMScan;
            if (rectangleF_0.IsEmpty)
            {
                return num;
            }
            double num2 = (rectangleF_0.Width > rectangleF_0.Height) ? rectangleF_0.Height : rectangleF_0.Width;
            double num3 = num2 * 0.1;
            if (num2.LessOrEqualsInPrecision4(num))
            {
                double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
                if (!(num3 < toleranceValue))
                {
                    return num3;
                }
                return toleranceValue;
            }
            if (!(num3 < num))
            {
                return num3;
            }
            return num;
        }

        private static void smethod_1(CommonEnums.Quadrant quadrant_0, Quadrant quadrant_1, List<QuadrantDrawingObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            if (quadrant_1.CanCreateChildQuadrants())
            {
                Quadrant newChildQuadrant = quadrant_1.GetNewChildQuadrant(quadrant_0);
                List<LineTool> innerQuadrantLines = newChildQuadrant.GetInnerQuadrantLines();
                List<List<LineTool>> outerQuadrantLines = newChildQuadrant.GetOuterQuadrantLines();
                List<RectangleF> quadrantBoundingBoxes = newChildQuadrant.GetQuadrantBoundingBoxes();
                Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary = smethod_3(newChildQuadrant.GetOriginPoint(), list_0, quadrantBoundingBoxes, innerQuadrantLines, outerQuadrantLines);
                if (!smethod_2(dictionary))
                {
                    smethod_9(quadrant_1, list_0);
                    return;
                }
                innerQuadrantLines.Clear();
                outerQuadrantLines.Clear();
                quadrantBoundingBoxes.Clear();
                quadrant_1.AddChildQuadrant(newChildQuadrant);
                foreach (KeyValuePair<CommonEnums.Quadrant, List<QuadrantDrawingObject>> item in dictionary)
                {
                    smethod_1(item.Key, newChildQuadrant, item.Value);
                }
                newChildQuadrant.CountDistributedDrawingObjects();
                quadrant_1.CountDistributedDrawingObjects();
            }
            else
            {
                smethod_9(quadrant_1, list_0);
            }
        }

        private static bool smethod_2(Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary_0)
        {
            if (dictionary_0.IsNullOrEmpty())
            {
                return false;
            }
            return dictionary_0.Any((KeyValuePair<CommonEnums.Quadrant, List<QuadrantDrawingObject>> keyValuePair_0) => !keyValuePair_0.Value.IsNullOrEmpty());
        }

        private static Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> smethod_3(UnitPoint unitPoint_0, List<QuadrantDrawingObject> list_0, List<RectangleF> list_1, List<LineTool> list_2, List<List<LineTool>> list_3)
        {
            int count = list_0.Count;
            bool[] bool_0 = new bool[count];
            QuadrantDrawingObject[] quadrantDrawingObject_0 = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] quadrantDrawingObject_1 = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] quadrantDrawingObject_2 = new QuadrantDrawingObject[count];
            QuadrantDrawingObject[] quadrantDrawingObject_3 = new QuadrantDrawingObject[count];
            Parallel.For(0, count, (int int_0) =>
            {
                QuadrantDrawingObject quadrantDrawingObject = list_0[int_0];
                List<CommonEnums.Quadrant> list = smethod_4(quadrantDrawingObject, list_1, list_2, list_3);
                if (!list.IsNullOrEmpty())
                {
                    bool_0[int_0] = true;
                    for (int i = 0; i < list.Count; i++)
                    {
                        switch (list[i])
                        {
                            case CommonEnums.Quadrant.First:
                                quadrantDrawingObject_0[int_0] = quadrantDrawingObject;
                                break;
                            case CommonEnums.Quadrant.Second:
                                quadrantDrawingObject_1[int_0] = quadrantDrawingObject;
                                break;
                            case CommonEnums.Quadrant.Third:
                                quadrantDrawingObject_2[int_0] = quadrantDrawingObject;
                                break;
                            case CommonEnums.Quadrant.Fourth:
                                quadrantDrawingObject_3[int_0] = quadrantDrawingObject;
                                break;
                        }
                    }
                }
            });
            if (bool_0.Any((bool flag) => !flag))
            {
                throw new QuadrantDistributionException("Some drawing objects are missed out.");
            }
            Dictionary<CommonEnums.Quadrant, List<QuadrantDrawingObject>> dictionary = new();
            dictionary.Add(CommonEnums.Quadrant.First, quadrantDrawingObject_0.ToList());
            dictionary.Add(CommonEnums.Quadrant.Second, quadrantDrawingObject_1.ToList());
            dictionary.Add(CommonEnums.Quadrant.Third, quadrantDrawingObject_2.ToList());
            dictionary.Add(CommonEnums.Quadrant.Fourth, quadrantDrawingObject_3.ToList());
            return dictionary;
        }

        private static List<CommonEnums.Quadrant> smethod_4(QuadrantDrawingObject quadrantDrawingObject_0, List<RectangleF> list_0, List<LineTool> list_1, List<List<LineTool>> list_2)
        {
            IDrawObject drawingObject = quadrantDrawingObject_0.DrawingObject;
            bool bool_ = false;
            List<CommonEnums.Quadrant> list = smethod_6(drawingObject.ShapeParam.Points.First(), drawingObject.ShapeParam.Points.Last(), quadrantDrawingObject_0.BoundingBox, list_0, ref bool_);
            if (!bool_ && !list.IsNullOrEmpty())
            {
                return list.Distinct().ToList();
            }
            List<CommonEnums.Quadrant> list2 = smethod_7(drawingObject, quadrantDrawingObject_0.PolyPoints, list_1, list_2);
            List<CommonEnums.Quadrant> list3 = new();
            if (!list.IsNullOrEmpty())
            {
                list3.AddRange(list);
            }
            if (!list2.IsNullOrEmpty())
            {
                list3.AddRange(list2);
            }
            return list3.Distinct().ToList();
        }

        private static List<CommonEnums.Quadrant> smethod_6(UnitPoint unitPoint_0, UnitPoint unitPoint_1, RectangleF rectangleF_0, List<RectangleF> list_0, ref bool bool_0)
        {
            List<CommonEnums.Quadrant> list = new();
            if (rectangleF_0.IsEmpty)
            {
                return list;
            }
            double num = 0.01;
            for (int i = 0; i < list_0.Count; i++)
            {
                RectangleF rectangleF_1 = list_0[i];
                if (rectangleF_1.FullyContains(rectangleF_0) && RectangleHelper.IsPointInsideRectangle(rectangleF_1, unitPoint_0) && RectangleHelper.IsPointInsideRectangle(rectangleF_1, unitPoint_1))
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
                    }
                }
                if (rectangleF_1.IsOverlapppingAtAnySide(rectangleF_0, num) && (RectangleHelper.IsPointOnOrInsideRectangle(rectangleF_1, unitPoint_0, num) || RectangleHelper.IsPointOnOrInsideRectangle(rectangleF_1, unitPoint_1, num)))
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
                    }
                }
            }
            return list;
        }

        private static List<CommonEnums.Quadrant> smethod_7(IDrawObject idrawObject_0, List<UnitPoint> list_0, List<LineTool> list_1, List<List<LineTool>> list_2)
        {
            List<CommonEnums.Quadrant> list = new();
            for (int i = 0; i < list_1.Count; i++)
            {
                LineTool idrawObject_1 = list_1[i];
                CollisionStatus collisionStatus = IntersectionHelper.QuickCheckIntersectionOnly(idrawObject_0, idrawObject_1, double_2);
                if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection || smethod_8(idrawObject_0, idrawObject_1, list_0))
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
                    }
                }
            }
            if (list.Count >= 2)
            {
                return list;
            }
            for (int j = 0; j < list_2.Count; j++)
            {
                for (int k = 0; k < list_2[j].Count; k++)
                {
                    LineTool idrawObject_2 = list_2[j][k];
                    CollisionStatus collisionStatus2 = IntersectionHelper.QuickCheckIntersectionOnly(idrawObject_0, idrawObject_2, double_2);
                    if (collisionStatus2.Intersection != CollisionStatus.IntersectionStatus.NoIntersection || smethod_8(idrawObject_0, idrawObject_2, list_0))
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
                        }
                        break;
                    }
                }
            }
            return list;
        }

        private static bool smethod_8(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<UnitPoint> list_0)
        {
            if (list_0.Any((UnitPoint unitPoint_0) => ShapeHelper.smethod_105(idrawObject_1, unitPoint_0, double_2)))
            {
                return true;
            }
            return idrawObject_1.ShapeParam.Points.Any((UnitPoint unitPoint_0) => ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, double_2));
        }

        private static void smethod_9(Quadrant quadrant_0, List<QuadrantDrawingObject> list_0)
        {
            if (quadrant_0 == null || list_0.IsNullOrEmpty())
            {
                return;
            }
            foreach (QuadrantDrawingObject item in list_0)
            {
                if (quadrant_0.CanAddDrawingObject(item.DrawingObject))
                {
                    quadrant_0.AddObject(item);
                }
            }
        }

        private static RectangleF smethod_10(List<QuadrantDrawingObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return RectangleF.Empty;
            }
            RectangleF rectangleF = list_0.First().BoundingBox;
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
                rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, 50.0 * CommonConstants.MMScan, rectangleF.Height);
            }
            if (rectangleF.Height.EqualsInPrecision4(0.0))
            {
                rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, rectangleF.Width, 50.0 * CommonConstants.MMScan);
            }
            return rectangleF;
        }

    }
}
