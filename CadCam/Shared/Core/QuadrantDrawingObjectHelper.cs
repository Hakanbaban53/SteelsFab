using System;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class QuadrantDrawingObjectHelper
    {
        public static List<QuadrantDrawingObject>? ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType quadrantWiseOperationType0, IReadOnlyList<IDrawObject>? list0)
        {
            return list0.IsNullOrEmpty()
                ? null
                : quadrantWiseOperationType0 switch
                {
                    CommonEnums.QuadrantWiseOperationType.DetectError => Describe(list0, static (result, drawObject) => AddErrorData(result, drawObject)),
                    CommonEnums.QuadrantWiseOperationType.DetectErrorAndCreateCloseShape => Describe(list0, static (result, drawObject) => result.CloseShapeData = Smethod12(AddErrorData(result, drawObject), drawObject)),
                    CommonEnums.QuadrantWiseOperationType.CreateCloseShape => Describe(list0, static (result, drawObject) => result.CloseShapeData = Smethod11(drawObject)),
                    CommonEnums.QuadrantWiseOperationType.GetContour => Describe(list0, static (result, drawObject) => result.CloseShapeData = Smethod10(drawObject)),
                    CommonEnums.QuadrantWiseOperationType.CreateCamShape => null,
                    _ => null,
                };
        }

        private static List<QuadrantDrawingObject> Describe(IReadOnlyList<IDrawObject> drawObjects, Action<QuadrantDrawingObject, IDrawObject> addDetails)
        {
            QuadrantDrawingObject?[] described = new QuadrantDrawingObject?[drawObjects.Count];
            _ = Parallel.For(0, drawObjects.Count, index =>
            {
                IDrawObject drawObject = drawObjects[index];
                if (drawObject != null && !Smethod16(drawObject))
                {
                    QuadrantDrawingObject result = new()
                    {
                        Id = index.ToString(System.Globalization.CultureInfo.CurrentCulture),
                        ObjectType = drawObject.ObjectType,
                        BoundingBox = drawObject.GetBoundingRect(),
                        DrawingObject = drawObject,
                        IsCloseShape = drawObject.IsCloseShape
                    };
                    addDetails(result, drawObject);
                    described[index] = result;
                }
            });
            return [.. described.OfType<QuadrantDrawingObject>()];
        }

        // Returns the perimeter.
        private static double AddErrorData(QuadrantDrawingObject result, IDrawObject drawObject)
        {
            List<UnitPoint> points = [.. drawObject.GetPolylinePoints(isAllPoints: false)];
            double perimeter = Smethod14(points);
            result.PolyPoints = points;
            result.DetectErrorData = new DetectErrorData
            {
                Points = [.. drawObject.ShapeParam.Points],
                Perimeter = perimeter,
                PolyPointsToCheck = [points.First(), points.Last()],
                ConnectionData = new QuadrantDrawingObjectConnectionData()
            };
            return perimeter;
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
            return idrawObject_0.ObjectType == CommonEnums.EShape.Line && PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]) == 0.0;
        }

        private static List<IShapeParameter> GetLightWeightDrawingObjectsParameters(IDrawObject drawingObject)
        {
            IShapeParameter? lightweightParameter = drawingObject switch
            {
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } => LightCurveParameter.NewCurve(curve),
                { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter arc } => arc.GetLightCurveParameter(),
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } => LightLineParameter.NewLine(line),
                { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle } => CircleParameter.NewCircle(circle),
                { ObjectType: CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2, ShapeParam: ArcParameter arc } => arc.GetLightCurveParameter(),
                _ => null
            };
            if (lightweightParameter != null)
            {
                lightweightParameter.OriginalDrawing = drawingObject.ObjectType == CommonEnums.EShape.Curve
                    ? drawingObject.ShapeParam.OriginalDrawing
                    : drawingObject;
                return [lightweightParameter];
            }

            List<IShapeParameter> lines = [];
            foreach (LightLineParameter line in LightLineParameter.GetLines(drawingObject.GetPolylinePoints(isAllPoints: true)))
            {
                line.OriginalDrawing = drawingObject;
                lines.Add(line);
            }
            return lines;
        }
    }
}
