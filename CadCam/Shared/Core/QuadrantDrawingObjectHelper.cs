using System;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class QuadrantDrawingObjectHelper
    {
        public static List<QuadrantDrawingObject>? ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType operationType, IReadOnlyList<IDrawObject>? drawObjects)
        {
            return drawObjects.IsNullOrEmpty()
                ? null
                : operationType switch
                {
                    CommonEnums.QuadrantWiseOperationType.DetectError => Describe(drawObjects, static (result, drawObject) => AddErrorData(result, drawObject)),
                    CommonEnums.QuadrantWiseOperationType.DetectErrorAndCreateCloseShape => Describe(drawObjects, static (result, drawObject) => result.CloseShapeData = DescribeCloseShapeWithPerimeter(AddErrorData(result, drawObject), drawObject)),
                    CommonEnums.QuadrantWiseOperationType.CreateCloseShape => Describe(drawObjects, static (result, drawObject) => result.CloseShapeData = DescribeCloseShape(drawObject)),
                    CommonEnums.QuadrantWiseOperationType.GetContour => Describe(drawObjects, static (result, drawObject) => result.CloseShapeData = DescribeContour(drawObject)),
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
                if (drawObject != null && !IsZeroLengthLine(drawObject))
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
            double perimeter = GetLength(points);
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

        private static CloseShapeData DescribeContour(IDrawObject drawObject)
        {
            CloseShapeData closeShapeData = new()
            {
                IsLeftOverObject = false,
                IsAlreadyCloseShape = drawObject.IsCloseShape,
                StartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject)
            };
            return closeShapeData;
        }

        private static CloseShapeData DescribeCloseShape(IDrawObject drawObject)
        {
            CloseShapeData closeShapeData = new()
            {
                IsLeftOverObject = false,
                IsAlreadyCloseShape = drawObject.IsCloseShape,
                StartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject),
                LightWeightShapeParameters = GetLightWeightDrawingObjectsParameters(drawObject)
            };
            return closeShapeData;
        }

        private static CloseShapeData DescribeCloseShapeWithPerimeter(double perimeter, IDrawObject drawObject)
        {
            CloseShapeData closeShapeData = DescribeCloseShape(drawObject);
            closeShapeData.Perimeter = perimeter;
            return closeShapeData;
        }

        private static double GetLength(List<UnitPoint> points)
        {
            double length = 0.0;
            for (int i = 0; i < points.Count - 1; i++)
            {
                length += PointHelper.Distance(points[i], points[i + 1]);
            }
            return length;
        }

        private static bool IsZeroLengthLine(IDrawObject drawObject)
        {
            return drawObject.ObjectType == CommonEnums.EShape.Line && PointHelper.Distance(drawObject.ShapeParam.Points[0], drawObject.ShapeParam.Points[1]) == 0.0;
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
