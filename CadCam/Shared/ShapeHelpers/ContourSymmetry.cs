using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal static class ContourSymmetry
    {
        private static bool AlignStartSegment(ref List<IDrawObject> shapes, IShapeParameter firstShapeParam)
        {
            UnitPoint[] unitPoint_0 = firstShapeParam.Points;
            IDrawObject? drawObject = shapes.FirstOrDefault(idrawObject_0 =>
            {
                if (idrawObject_0.ShapeParam.Points.Length == unitPoint_0.Length)
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >= unitPoint_0.Length)
                        {
                            return true;
                        }
                        if (!unitPoint_0[num2].IsConnected(idrawObject_0.ShapeParam.Points[num2], 0.09))
                        {
                            break;
                        }
                        num2++;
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
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            List<IDrawObject> list = [closeShapeTool2];
            CanvasCommandHelper.FlipSelectedCAMShapes(list, CommonEnums.eFlipType.YFlip);
            List<IDrawObject> list_ = closeShapeTool2.CloseShapeParam.DrawingObjects;
            ReverseLineParameters(list_);
            list_.Reverse();
            IShapeParameter shapeParam = closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam;
            if (AlignStartSegment(ref list_, shapeParam))
            {
                closeShapeTool2.CloseShapeParam.DrawingObjects = list_;
            }
            closeShapeTool2.UpdateMeasurementsAndLocation();
            List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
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
                    IDrawObject drawObject2 = drawingObjects2[num];
                    UnitPoint[] points = drawObject.ShapeParam.Points;
                    UnitPoint[] points2 = drawObject2.ShapeParam.Points;
                    if (points.Length != points2.Length)
                    {
                        break;
                    }
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = points[i];
                        UnitPoint unitPoint2 = points2[i];
                        if (!(Math.Abs(unitPoint.YWhole - unitPoint2.YWhole) <= tolerance) || Math.Abs(unitPoint.XWhole - unitPoint2.XWhole) > tolerance)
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
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            List<IDrawObject> list = [closeShapeTool2];
            CanvasCommandHelper.FlipSelectedCAMShapes(list, CommonEnums.eFlipType.XFlip);
            List<IDrawObject> list_ = closeShapeTool2.CloseShapeParam.DrawingObjects;
            ReverseLineParameters(list_);
            list_.Reverse();
            IShapeParameter shapeParam = closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam;
            if (AlignStartSegment(ref list_, shapeParam))
            {
                closeShapeTool2.CloseShapeParam.DrawingObjects = list_;
            }
            closeShapeTool2.UpdateMeasurementsAndLocation();
            List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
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
                    IDrawObject drawObject2 = drawingObjects2[num];
                    UnitPoint[] points = drawObject.ShapeParam.Points;
                    UnitPoint[] points2 = drawObject2.ShapeParam.Points;
                    if (points.Length != points2.Length)
                    {
                        break;
                    }
                    for (int i = 0; i < points.Length; i++)
                    {
                        UnitPoint unitPoint = points[i];
                        UnitPoint unitPoint2 = points2[i];
                        if (!(Math.Abs(unitPoint.XWhole - unitPoint2.XWhole) <= tolerance) || Math.Abs(unitPoint.YWhole - unitPoint2.YWhole) > tolerance)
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
