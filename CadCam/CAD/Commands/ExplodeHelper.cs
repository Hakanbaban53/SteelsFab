using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command.CommandHelper
{
    public class ExplodeHelper
    {
        public static List<IDrawObject> ExplodeObjects(List<IDrawObject> list_0, bool bool_0 = false)
        {
            List<IDrawObject> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject is PolygonTool)
                {
                    PolygonTool polygonTool = drawObject as PolygonTool;
                    list.AddRange(smethod_0(polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Count() - 1), bool_0: true));
                }
                else if (drawObject is PolyLineTool)
                {
                    PolyLineTool polyLineTool = drawObject as PolyLineTool;
                    list.AddRange(smethod_0(polyLineTool.PolyLineParam.Points, bool_0: false));
                }
                else if (drawObject is RectangleTool)
                {
                    RectangleTool rectangleTool = drawObject as RectangleTool;
                    list.AddRange(smethod_0(rectangleTool.RectangleParam.Points, bool_0: true));
                }
                else if (drawObject is OvalTool)
                {
                    OvalTool ovalTool = drawObject as OvalTool;
                    list.AddRange(ovalTool.OvalParam.DrawingObjects);
                }
                else if (drawObject is SplineTool)
                {
                    SplineTool splineTool = drawObject as SplineTool;
                    PolyLineTool polyLine = PolyLineTool.GetPolyLine(splineTool.SplineParam.SplinePoints.ToArray());
                    List<IDrawObject> list2 = new();
                    list2.Add(polyLine);
                    List<IDrawObject> list_1 = CorrectContourCommand.CorrectShapesForCam(list2);
                    list.AddRange(ExplodeObjects(list_1));
                }
                else if (drawObject is JoinTool { IsDxfHatch: false })
                {
                    JoinTool joinTool = drawObject as JoinTool;
                    list.AddRange(joinTool.JointToolParameter.DrawingObjects);
                }
                else if (drawObject is EllipseTool)
                {
                    EllipseTool ellipseTool = drawObject as EllipseTool;
                    UnitPoint[] polylinePoints = ellipseTool.GetPolylinePoints(isAllPoints: true);
                    list.AddRange(smethod_0(polylinePoints, bool_0: false));
                }
                else
                {
                    if (bool_0)
                    {
                        list.Add(drawObject);
                    }
                    list_0.RemoveAt(i);
                    i--;
                }
            }
            return list;
        }

        private static IEnumerable<LineTool> smethod_0(IEnumerable<UnitPoint> ienumerable_0, bool bool_0)
        {
            List<LineTool> list = new();
            if (ienumerable_0.Count() == 0)
            {
                return list;
            }
            UnitPoint p = ienumerable_0.First();
            foreach (UnitPoint item in ienumerable_0.Skip(1))
            {
                list.Add(LineTool.GetLine(new LineParameter(p, item)));
                p = item;
            }
            if (bool_0)
            {
                list.Add(LineTool.GetLine(new LineParameter(p, ienumerable_0.First())));
                List<IDrawObject> list_ = list.Cast<IDrawObject>().ToList();
                CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_);
                if (direction == CommonEnums.eArc3PDirection.kCCW)
                {
                    list_ = ShapeHelper.ArrangeShapesInContinuousOrder(list_, CommonEnums.eArc3PDirection.kCW);
                    list = list_.Cast<LineTool>().ToList();
                }
            }
            return list;
        }

        public static List<IDrawObject> ExplodeComplexToSimple(CommonCanvas wpfcommonCanvas_0, List<IDrawObject> list_0)
        {
            List<IDrawObject> list = smethod_1(list_0);
            if (list.Count > 0)
            {
                lock (wpfcommonCanvas_0.DataModel.UndoRedoBuffer)
                {
                    wpfcommonCanvas_0.DataModel.UndoRedoBuffer.CanCapture = false;
                    wpfcommonCanvas_0.DataModel.DeleteObjects(list_0);
                    list.ForEach(wpfcommonCanvas_0.DataModel.AddObject);
                    wpfcommonCanvas_0.DataModel.UndoRedoBuffer.CanCapture = true;
                }
            }
            return list;
        }

        private static List<IDrawObject> smethod_1(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject is LineTool)
                {
                    list.Add(drawObject);
                }
                else if (drawObject is PolygonTool)
                {
                    PolygonTool polygonTool = drawObject as PolygonTool;
                    list.AddRange(smethod_0(polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Count() - 1), bool_0: true));
                }
                else if (drawObject is PolyLineTool)
                {
                    PolyLineTool polyLineTool = drawObject as PolyLineTool;
                    list.AddRange(smethod_0(polyLineTool.PolyLineParam.Points, bool_0: false));
                }
                else if (drawObject is RectangleTool)
                {
                    RectangleTool rectangleTool = drawObject as RectangleTool;
                    list.AddRange(smethod_0(rectangleTool.RectangleParam.Points, bool_0: true));
                }
                else if (drawObject is OvalTool)
                {
                    OvalTool ovalTool = drawObject as OvalTool;
                    list.AddRange(ovalTool.OvalParam.DrawingObjects);
                }
                else if (drawObject is SplineTool)
                {
                    SplineTool splineTool = drawObject as SplineTool;
                    PolyLineTool polyLine = PolyLineTool.GetPolyLine(splineTool.SplineParam.SplinePoints.ToArray());
                    List<IDrawObject> list2 = new();
                    list2.Add(polyLine);
                    List<IDrawObject> collection = CorrectContourCommand.CorrectShapesForCam(list2);
                    list.AddRange(collection);
                }
                else if (drawObject is JoinTool { IsDxfHatch: false })
                {
                    JoinTool joinTool = drawObject as JoinTool;
                    list.AddRange(joinTool.JointToolParameter.DrawingObjects);
                }
                else
                {
                    list.Add(drawObject);
                }
            }
            return list;
        }
    }
}
