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
        public static List<IDrawObject> ExplodeObjects(IList<IDrawObject> drawObjects, bool keepSource = false)
        {
            List<IDrawObject> list = [];
            System.ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject is PolygonTool polygonTool)
                {
                    list.AddRange(CreateLines(polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1), closeLoop: true));
                }
                else if (drawObject is PolyLineTool polyLineTool)
                {
                    list.AddRange(CreateLines(polyLineTool.PolyLineParam.Points, closeLoop: false));
                }
                else if (drawObject is RectangleTool rectangleTool)
                {
                    list.AddRange(CreateLines(rectangleTool.RectangleParam.Points, closeLoop: true));
                }
                else if (drawObject is OvalTool ovalTool)
                {
                    list.AddRange(ovalTool.OvalParam.DrawingObjects);
                }
                else if (drawObject is SplineTool splineTool)
                {
                    PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. splineTool.SplineParam.SplinePoints]);
                    List<IDrawObject> otherDrawObjects = [polyLine];
                    List<IDrawObject> thirdDrawObjects = CorrectContourCommand.CorrectShapesForCam(otherDrawObjects);
                    list.AddRange(ExplodeObjects(thirdDrawObjects));
                }
                else if (drawObject is JoinTool { IsDxfHatch: false })
                {
                    JoinTool joinTool = (JoinTool)drawObject;
                    list.AddRange(joinTool.JointToolParameter.DrawingObjects);
                }
                else if (drawObject is EllipseTool ellipseTool)
                {
                    UnitPoint[] polylinePoints = ellipseTool.GetPolylinePoints(isAllPoints: true);
                    list.AddRange(CreateLines(polylinePoints, closeLoop: false));
                }
                else
                {
                    if (keepSource)
                    {
                        list.Add(drawObject);
                    }
                    drawObjects.RemoveAt(i);
                    i--;
                }
            }
            return list;
        }

        private static List<LineTool> CreateLines(IEnumerable<UnitPoint> unitPoints, bool closeLoop)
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
            if (closeLoop)
            {
                list.Add(LineTool.GetLine(new LineParameter(p, first)));
                List<IDrawObject> drawObjects = [.. list.Cast<IDrawObject>()];
                CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects);
                if (direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    drawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW);
                    list = [.. drawObjects.Cast<LineTool>()];
                }
            }
            return list;
        }

        public static List<IDrawObject> ExplodeComplexToSimple(CommonCanvas wpfcommonCanvas0, IReadOnlyList<IDrawObject> drawObjects)
        {
            System.ArgumentNullException.ThrowIfNull(drawObjects);
            List<IDrawObject> list = ExplodeShapes(drawObjects);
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

        private static List<IDrawObject> ExplodeShapes(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject is LineTool)
                {
                    list.Add(drawObject);
                }
                else if (drawObject is PolygonTool polygonTool)
                {
                    list.AddRange(CreateLines(polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1), closeLoop: true));
                }
                else if (drawObject is PolyLineTool polyLineTool)
                {
                    list.AddRange(CreateLines(polyLineTool.PolyLineParam.Points, closeLoop: false));
                }
                else if (drawObject is RectangleTool rectangleTool)
                {
                    list.AddRange(CreateLines(rectangleTool.RectangleParam.Points, closeLoop: true));
                }
                else if (drawObject is OvalTool ovalTool)
                {
                    list.AddRange(ovalTool.OvalParam.DrawingObjects);
                }
                else if (drawObject is SplineTool splineTool)
                {
                    PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. splineTool.SplineParam.SplinePoints]);
                    List<IDrawObject> otherDrawObjects = [polyLine];
                    List<IDrawObject> collection = CorrectContourCommand.CorrectShapesForCam(otherDrawObjects);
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
