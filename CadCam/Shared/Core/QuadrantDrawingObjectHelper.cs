using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public static class QuadrantDrawingObjectHelper
    {
        public static List<QuadrantDrawingObject>? ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType quadrantWiseOperationType0, List<IDrawObject>? list0)
        {
            return list0.IsNullOrEmpty()
                ? null
                : quadrantWiseOperationType0 switch
                {
                    CommonEnums.QuadrantWiseOperationType.DetectError => smethod_0(list0),
                    CommonEnums.QuadrantWiseOperationType.DetectErrorAndCreateCloseShape => Smethod2(list0),
                    CommonEnums.QuadrantWiseOperationType.CreateCloseShape => smethod_4(list0),
                    CommonEnums.QuadrantWiseOperationType.GetContour => Smethod8(list0),
                    CommonEnums.QuadrantWiseOperationType.CreateCamShape => null,
                    _ => null,
                };
        }

        private static List<QuadrantDrawingObject> smethod_0(List<IDrawObject> list_0)
        {
            QuadrantDrawingObject?[] quadrantDrawingObject_0 = new QuadrantDrawingObject?[list_0.Count];
            _ = Parallel.For(0, list_0.Count, int_0 =>
            {
                IDrawObject drawObject = list_0[int_0];
                if (drawObject != null && !Smethod16(drawObject))
                {
                    quadrantDrawingObject_0[int_0] = Smethod1(int_0, drawObject);
                }
            });
            return [.. quadrantDrawingObject_0.OfType<QuadrantDrawingObject>()];
        }

        private static QuadrantDrawingObject Smethod1(int int_0, IDrawObject idrawObject_0)
        {
            List<UnitPoint> list = [.. idrawObject_0.GetPolylinePoints(isAllPoints: false)];
            QuadrantDrawingObject quadrantDrawingObject = new()
            {
                Id = int_0.ToString(System.Globalization.CultureInfo.CurrentCulture),
                ObjectType = idrawObject_0.ObjectType,
                BoundingBox = idrawObject_0.GetBoundingRect(),
                DrawingObject = idrawObject_0,
                IsCloseShape = idrawObject_0.IsCloseShape,
                PolyPoints = list,
                DetectErrorData = new DetectErrorData
                {
                    Points = [.. idrawObject_0.ShapeParam.Points],
                    Perimeter = Smethod14(list),
                    PolyPointsToCheck =
                    [
                        list.First(),
                        list.Last()
                    ],
                    ConnectionData = new QuadrantDrawingObjectConnectionData()
                }
            };
            return quadrantDrawingObject;
        }

        private static List<QuadrantDrawingObject> Smethod2(List<IDrawObject> list_0)
        {
            QuadrantDrawingObject?[] quadrantDrawingObject_0 = new QuadrantDrawingObject?[list_0.Count];
            _ = Parallel.For(0, list_0.Count, int_0 =>
            {
                IDrawObject drawObject = list_0[int_0];
                if (drawObject != null && !Smethod16(drawObject))
                {
                    quadrantDrawingObject_0[int_0] = smethod_3(int_0, drawObject);
                }
            });
            return [.. quadrantDrawingObject_0.OfType<QuadrantDrawingObject>()];
        }

        private static QuadrantDrawingObject smethod_3(int int_0, IDrawObject idrawObject_0)
        {
            List<UnitPoint> list = [.. idrawObject_0.GetPolylinePoints(isAllPoints: false)];
            double num = Smethod14(list);
            QuadrantDrawingObject quadrantDrawingObject = new()
            {
                Id = int_0.ToString(System.Globalization.CultureInfo.CurrentCulture),
                ObjectType = idrawObject_0.ObjectType,
                BoundingBox = idrawObject_0.GetBoundingRect(),
                DrawingObject = idrawObject_0,
                IsCloseShape = idrawObject_0.IsCloseShape,
                PolyPoints = list,
                DetectErrorData = new DetectErrorData
                {
                    Points = [.. idrawObject_0.ShapeParam.Points],
                    Perimeter = num,
                    PolyPointsToCheck =
                    [
                        list.First(),
                        list.Last()
                    ],
                    ConnectionData = new QuadrantDrawingObjectConnectionData()
                },
                CloseShapeData = Smethod12(num, idrawObject_0)
            };
            return quadrantDrawingObject;
        }

        private static List<QuadrantDrawingObject> smethod_4(List<IDrawObject> list_0)
        {
            QuadrantDrawingObject?[] quadrantDrawingObject_0 = new QuadrantDrawingObject?[list_0.Count];
            _ = Parallel.For(0, list_0.Count, int_0 =>
            {
                IDrawObject drawObject = list_0[int_0];
                if (drawObject != null && !Smethod16(drawObject))
                {
                    quadrantDrawingObject_0[int_0] = Smethod5(int_0, drawObject);
                }
            });
            return [.. quadrantDrawingObject_0.OfType<QuadrantDrawingObject>()];
        }

        private static QuadrantDrawingObject Smethod5(int int_0, IDrawObject idrawObject_0)
        {
            QuadrantDrawingObject quadrantDrawingObject = new()
            {
                Id = int_0.ToString(System.Globalization.CultureInfo.CurrentCulture),
                ObjectType = idrawObject_0.ObjectType,
                BoundingBox = idrawObject_0.GetBoundingRect(),
                DrawingObject = idrawObject_0,
                IsCloseShape = idrawObject_0.IsCloseShape,
                CloseShapeData = Smethod11(idrawObject_0),
                Quadrants = []
            };
            return quadrantDrawingObject;
        }

        private static List<QuadrantDrawingObject> Smethod8(List<IDrawObject> list_0)
        {
            QuadrantDrawingObject?[] quadrantDrawingObject_0 = new QuadrantDrawingObject?[list_0.Count];
            _ = Parallel.For(0, list_0.Count, int_0 =>
            {
                IDrawObject drawObject = list_0[int_0];
                if (drawObject != null && !Smethod16(drawObject))
                {
                    quadrantDrawingObject_0[int_0] = smethod_9(int_0, drawObject);
                }
            });
            return [.. quadrantDrawingObject_0.OfType<QuadrantDrawingObject>()];
        }

        private static QuadrantDrawingObject smethod_9(int int_0, IDrawObject idrawObject_0)
        {
            QuadrantDrawingObject quadrantDrawingObject = new()
            {
                Id = int_0.ToString(System.Globalization.CultureInfo.CurrentCulture),
                ObjectType = idrawObject_0.ObjectType,
                BoundingBox = idrawObject_0.GetBoundingRect(),
                DrawingObject = idrawObject_0,
                IsCloseShape = idrawObject_0.IsCloseShape,
                CloseShapeData = Smethod10(idrawObject_0),
                Quadrants = []
            };
            return quadrantDrawingObject;
        }

        private static CloseShapeData Smethod10(IDrawObject idrawObject_0)
        {
            CloseShapeData closeShapeData = new()
            {
                IsLeftOverObject = false,
                IsAlreadyCloseShape = idrawObject_0.IsCloseShape,
                StartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(idrawObject_0)
            };
            return closeShapeData;
        }

        private static CloseShapeData Smethod11(IDrawObject idrawObject_0)
        {
            CloseShapeData closeShapeData = new()
            {
                IsLeftOverObject = false,
                IsAlreadyCloseShape = idrawObject_0.IsCloseShape,
                StartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(idrawObject_0),
                LightWeightShapeParameters = GetLightWeightDrawingObjectsParameters(idrawObject_0)
            };
            return closeShapeData;
        }

        private static CloseShapeData Smethod12(double double_0, IDrawObject idrawObject_0)
        {
            CloseShapeData closeShapeData = Smethod11(idrawObject_0);
            closeShapeData.Perimeter = double_0;
            return closeShapeData;
        }

        private static double Smethod14(List<UnitPoint> list_0)
        {
            double num = 0.0;
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                num += PointHelper.Distance(list_0[i], list_0[i + 1]);
            }
            return num;
        }

        private static bool Smethod16(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ObjectType == CommonEnums.eShape.Line && PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]) == 0.0;
        }

        private static List<IShapeParameter> GetLightWeightDrawingObjectsParameters(IDrawObject drawingObject)
        {
            List<IShapeParameter> list = [];
            switch (drawingObject.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        LightCurveParameter lightCurveParameter = LightCurveParameter.NewCurve(drawingObject.ShapeParam as CurveParameter);
                        lightCurveParameter.OriginalDrawing = drawingObject.ShapeParam.OriginalDrawing;
                        list.Add(lightCurveParameter);
                        break;
                    }
                case CommonEnums.eShape.Arc3:
                    {
                        LightCurveParameter lightCurveParameter2 = (drawingObject.ShapeParam as Arc3Parameter).GetLightCurveParameter();
                        lightCurveParameter2.OriginalDrawing = drawingObject;
                        list.Add(lightCurveParameter2);
                        break;
                    }
                case CommonEnums.eShape.Line:
                    {
                        LightLineParameter lightLineParameter = LightLineParameter.NewLine(drawingObject.ShapeParam as LineParameter);
                        lightLineParameter.OriginalDrawing = drawingObject;
                        list.Add(lightLineParameter);
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = CircleParameter.NewCircle(drawingObject.ShapeParam as CircleParameter);
                        circleParameter.OriginalDrawing = drawingObject;
                        list.Add(circleParameter);
                        break;
                    }
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                    {
                        LightCurveParameter lightCurveParameter2 = (drawingObject.ShapeParam as ArcParameter).GetLightCurveParameter();
                        lightCurveParameter2.OriginalDrawing = drawingObject;
                        list.Add(lightCurveParameter2);
                        break;
                    }
                default:
                    {
                        IEnumerable<LightLineParameter> lines = LightLineParameter.GetLines(drawingObject.GetPolylinePoints(isAllPoints: true));
                        foreach (LightLineParameter item in lines)
                        {
                            item.OriginalDrawing = drawingObject;
                        }
                        list.AddRange(lines);
                        break;
                    }
            }
            return list;
        }
    }
}
