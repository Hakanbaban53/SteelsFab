using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam;

internal static class Class1909
{

    private static bool ReArrangeShapes(ref List<IDrawObject> shapes, IShapeParameter firstShapeParam)
    {
        UnitPoint[] unitPoint_0 = firstShapeParam.Points;
        IDrawObject drawObject = shapes.Where((IDrawObject idrawObject_0) =>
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
        }).FirstOrDefault();
        if (drawObject == null)
        {
            return false;
        }
        int num = shapes.IndexOf(drawObject);
        List<IDrawObject> list = new();
        list.AddRange(shapes.Skip(num));
        if (num != 0)
        {
            list.AddRange(shapes.Take(num));
        }
        shapes = list;
        return true;
    }

    private static void smethod_1(ref List<IDrawObject> list_0)
    {
        for (int i = 0; i < list_0.Count; i++)
        {
            IDrawObject drawObject = list_0[i];
            if (drawObject is LineTool)
            {
                drawObject.ShapeParam.ChangeParameterOrder();
            }
        }
    }

    internal static bool smethod_2(this CloseShapeTool closeShapeTool_0, double double_0)
    {
        CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
        closeShapeTool.UpdateMeasurementsAndLocation();
        CloseShapeTool closeShapeTool2 = closeShapeTool.Clone() as CloseShapeTool;
        List<IDrawObject> list = new();
        list.Add(closeShapeTool2);
        CanvasCommandHelper.FlipSelectedCAMShapes(list, CommonEnums.eFlipType.YFlip);
        List<IDrawObject> list_ = closeShapeTool2.CloseShapeParam.DrawingObjects;
        smethod_1(ref list_);
        list_.Reverse();
        IShapeParameter shapeParam = closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam;
        if (ReArrangeShapes(ref list_, shapeParam))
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
                    if (!(Math.Abs(unitPoint.YWhole - unitPoint2.YWhole) <= double_0) || Math.Abs(unitPoint.XWhole - unitPoint2.XWhole) > double_0)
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

    internal static bool smethod_3(this CloseShapeTool closeShapeTool_0, double double_0)
    {
        CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
        closeShapeTool.UpdateMeasurementsAndLocation();
        CloseShapeTool closeShapeTool2 = closeShapeTool.Clone() as CloseShapeTool;
        List<IDrawObject> list = new();
        list.Add(closeShapeTool2);
        CanvasCommandHelper.FlipSelectedCAMShapes(list, CommonEnums.eFlipType.XFlip);
        List<IDrawObject> list_ = closeShapeTool2.CloseShapeParam.DrawingObjects;
        smethod_1(ref list_);
        list_.Reverse();
        IShapeParameter shapeParam = closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam;
        if (ReArrangeShapes(ref list_, shapeParam))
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
                    if (!(Math.Abs(unitPoint.XWhole - unitPoint2.XWhole) <= double_0) || Math.Abs(unitPoint.YWhole - unitPoint2.YWhole) > double_0)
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
