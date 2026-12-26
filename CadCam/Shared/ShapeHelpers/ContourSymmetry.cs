using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class ContourSymmetry
    {
        private static bool AlignStartSegment(ref List<IDrawObject> shapes, IShapeParameter firstShapeParam)
        {
            UnitPoint[] unitPoints = firstShapeParam.Points;
            IDrawObject? drawObject = shapes.FirstOrDefault(drawObject2 =>
            {
                if (drawObject2.ShapeParam.Points.Length == unitPoints.Length)
                {
                    int pointIndex = 0;
                    while (true)
                    {
                        if (pointIndex >= unitPoints.Length)
                        {
                            return true;
                        }
                        if (!unitPoints[pointIndex].IsConnected(drawObject2.ShapeParam.Points[pointIndex], 0.09))
                        {
                            break;
                        }
                        pointIndex++;
                    }
                    return false;
                }
                return false;
            });
            if (drawObject == null)
            {
                return false;
            }
            int num = shapes.IndexOf(drawObject);
            List<IDrawObject> list = [.. shapes.Skip(num)];
            if (num != 0)
            {
                list.AddRange(shapes.Take(num));
            }
            shapes = list;
            return true;
        }

        private static void ReverseLineParameters(List<IDrawObject> objects)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                IDrawObject drawObject = objects[i];
                if (drawObject is LineTool)
                {
                    drawObject.ShapeParam.ChangeParameterOrder();
                }
            }
        }

        internal static bool IsSymmetricAfterYFlip(this CloseShapeTool contour, double tolerance)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)contour.Clone();
            closeShapeTool.UpdateMeasurementsAndLocation();
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            List<IDrawObject> list = [closeShape];
            CanvasCommandHelper.FlipSelectedCAMShapes(list, CommonEnums.EFlipType.YFlip);
            List<IDrawObject> drawingObjects3 = closeShape.CloseShapeParam.DrawingObjects;
            ReverseLineParameters(drawingObjects3);
            drawingObjects3.Reverse();
            IShapeParameter shapeParam = closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam;
            if (AlignStartSegment(ref drawingObjects3, shapeParam))
            {
                closeShape.CloseShapeParam.DrawingObjects = drawingObjects3;
            }
            closeShape.UpdateMeasurementsAndLocation();
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<IDrawObject> drawingObjects2 = closeShapeTool.CloseShapeParam.DrawingObjects;
            if (drawingObjects.Count != drawingObjects2.Count)
            {
                return false;
            }
            int num = 0;
            while (true)
            {
                if (num < drawingObjects.Count)
                {
                    IDrawObject drawObject = drawingObjects[num];
                    IDrawObject otherDrawObject = drawingObjects2[num];
                    UnitPoint[] points = drawObject.ShapeParam.Points;
                    UnitPoint[] points2 = otherDrawObject.ShapeParam.Points;
                    if (points.Length != points2.Length)
                    {
                        break;
                    }
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = points[i];
                        UnitPoint otherUnitPoint = points2[i];
                        if (!(Math.Abs(unitPoint.YWhole - otherUnitPoint.YWhole) <= tolerance) || Math.Abs(unitPoint.XWhole - otherUnitPoint.XWhole) > tolerance)
                        {
                            return false;
                        }
                    }
                    num++;
                    continue;
                }
                return true;
            }
            return false;
        }

        internal static bool IsSymmetricAfterXFlip(this CloseShapeTool contour, double tolerance)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)contour.Clone();
            closeShapeTool.UpdateMeasurementsAndLocation();
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            List<IDrawObject> list = [closeShape];
            CanvasCommandHelper.FlipSelectedCAMShapes(list, CommonEnums.EFlipType.XFlip);
            List<IDrawObject> drawingObjects3 = closeShape.CloseShapeParam.DrawingObjects;
            ReverseLineParameters(drawingObjects3);
            drawingObjects3.Reverse();
            IShapeParameter shapeParam = closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam;
            if (AlignStartSegment(ref drawingObjects3, shapeParam))
            {
                closeShape.CloseShapeParam.DrawingObjects = drawingObjects3;
            }
            closeShape.UpdateMeasurementsAndLocation();
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<IDrawObject> drawingObjects2 = closeShapeTool.CloseShapeParam.DrawingObjects;
            if (drawingObjects.Count != drawingObjects2.Count)
            {
                return false;
            }
            int num = 0;
            while (true)
            {
                if (num < drawingObjects.Count)
                {
                    IDrawObject drawObject = drawingObjects[num];
                    IDrawObject otherDrawObject = drawingObjects2[num];
                    UnitPoint[] points = drawObject.ShapeParam.Points;
                    UnitPoint[] points2 = otherDrawObject.ShapeParam.Points;
                    if (points.Length != points2.Length)
                    {
                        break;
                    }
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = points[i];
                        UnitPoint otherUnitPoint = points2[i];
                        if (!(Math.Abs(unitPoint.XWhole - otherUnitPoint.XWhole) <= tolerance) || Math.Abs(unitPoint.YWhole - otherUnitPoint.YWhole) > tolerance)
                        {
                            return false;
                        }
                    }
                    num++;
                    continue;
                }
                return true;
            }
            return false;
        }
    }
}
