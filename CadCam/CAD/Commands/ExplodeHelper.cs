using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal static class ExplodeHelper
    {
        public static List<IDrawObject> ExplodeObjects(IList<IDrawObject> list0, bool bool0 = false)
        {
            List<IDrawObject> list = [];
            System.ArgumentNullException.ThrowIfNull(list0);
            for (int i = 0; i < list0.Count; i++)
            {
                IDrawObject drawObject = list0[i];
                if (drawObject is PolygonTool polygonTool)
                {
                    list.AddRange(Smethod0(polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1), bool_0: true));
                }
                else if (drawObject is PolyLineTool polyLineTool)
                {
                    list.AddRange(Smethod0(polyLineTool.PolyLineParam.Points, bool_0: false));
                }
                else if (drawObject is RectangleTool rectangleTool)
                {
                    list.AddRange(Smethod0(rectangleTool.RectangleParam.Points, bool_0: true));
                }
                else if (drawObject is OvalTool ovalTool)
                {
                    list.AddRange(ovalTool.OvalParam.DrawingObjects);
                }
                else if (drawObject is SplineTool splineTool)
                {
                    PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. splineTool.SplineParam.SplinePoints]);
                    List<IDrawObject> list2 = [polyLine];
                    List<IDrawObject> list_1 = CorrectContourCommand.CorrectShapesForCam(list2);
                    list.AddRange(ExplodeObjects(list_1));
                }
                else if (drawObject is JoinTool { IsDxfHatch: false })
                {
                    JoinTool joinTool = (JoinTool)drawObject;
                    list.AddRange(joinTool.JointToolParameter.DrawingObjects);
                }
                else if (drawObject is EllipseTool ellipseTool)
                {
                    UnitPoint[] polylinePoints = ellipseTool.GetPolylinePoints(isAllPoints: true);
                    list.AddRange(Smethod0(polylinePoints, bool_0: false));
                }
                else
                {
                    if (bool0)
                    {
                        list.Add(drawObject);
                    }
                    list0.RemoveAt(i);
                    i--;
                }
            }
            return list;
        }

        private static List<LineTool> Smethod0(IEnumerable<UnitPoint> unitPoints, bool bool_0)
        {
            List<LineTool> list = [];
            using IEnumerator<UnitPoint> points = unitPoints.GetEnumerator();
            if (!points.MoveNext())
            {
                return list;
            }
            UnitPoint first = points.Current;
            UnitPoint p = first;
            while (points.MoveNext())
            {
                list.Add(LineTool.GetLine(new LineParameter(p, points.Current)));
                p = points.Current;
            }
            if (bool_0)
            {
                list.Add(LineTool.GetLine(new LineParameter(p, first)));
                List<IDrawObject> list_ = [.. list.Cast<IDrawObject>()];
                CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_);
                if (direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    list_ = ShapeHelper.ArrangeShapesInContinuousOrder(list_, CommonEnums.EArc3PDirection.kCW);
                    list = [.. list_.Cast<LineTool>()];
                }
            }
            return list;
        }

        public static List<IDrawObject> ExplodeComplexToSimple(CommonCanvas wpfcommonCanvas0, IReadOnlyList<IDrawObject> drawObjects)
        {
            System.ArgumentNullException.ThrowIfNull(drawObjects);
            List<IDrawObject> list = Smethod1(drawObjects);
            if (list.Count > 0)
            {
                System.ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
                lock (wpfcommonCanvas0.DataModel.UndoRedoBuffer)
                {
                    wpfcommonCanvas0.DataModel.UndoRedoBuffer.CanCapture = false;
                    wpfcommonCanvas0.DataModel.DeleteObjects(drawObjects);
                    list.ForEach(wpfcommonCanvas0.DataModel.AddObject);
                    wpfcommonCanvas0.DataModel.UndoRedoBuffer.CanCapture = true;
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod1(IReadOnlyList<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject is LineTool)
                {
                    list.Add(drawObject);
                }
                else if (drawObject is PolygonTool polygonTool)
                {
                    list.AddRange(Smethod0(polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1), bool_0: true));
                }
                else if (drawObject is PolyLineTool polyLineTool)
                {
                    list.AddRange(Smethod0(polyLineTool.PolyLineParam.Points, bool_0: false));
                }
                else if (drawObject is RectangleTool rectangleTool)
                {
                    list.AddRange(Smethod0(rectangleTool.RectangleParam.Points, bool_0: true));
                }
                else if (drawObject is OvalTool ovalTool)
                {
                    list.AddRange(ovalTool.OvalParam.DrawingObjects);
                }
                else if (drawObject is SplineTool splineTool)
                {
                    PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. splineTool.SplineParam.SplinePoints]);
                    List<IDrawObject> list2 = [polyLine];
                    List<IDrawObject> collection = CorrectContourCommand.CorrectShapesForCam(list2);
                    list.AddRange(collection);
                }
                else if (drawObject is JoinTool { IsDxfHatch: false })
                {
                    JoinTool joinTool = (JoinTool)drawObject;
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
