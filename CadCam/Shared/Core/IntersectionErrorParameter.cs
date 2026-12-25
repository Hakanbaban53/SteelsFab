using SteelsFab.CadCam.CAM.Connections;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectionErrorParameter : ContourErrorParameter
    {
        public UnitPoint IntersectionPoint { get; set; }

        public IDrawObject DrawingObject { get; set; }

        public IDrawObject IntersectingDrawingObject { get; set; }

        public ConnectionStatus DrawingObjectConnectionStatus { get; private set; }

        public ConnectionStatus IntersectingDrawingObjectConnectionStatus { get; private set; }

        public IntersectionErrorParameter(UnitPoint intersectionPoint, IDrawObject drawingObject, IDrawObject intersectingDrawingObject, ConnectionStatus drawingObjectConnectionStatus, ConnectionStatus intersectingDrawingObjectConnectionStatus)
            : base([drawingObject, intersectingDrawingObject])
        {
            IntersectionPoint = intersectionPoint;
            DrawingObject = drawingObject;
            IntersectingDrawingObject = intersectingDrawingObject;
            DrawingObjectConnectionStatus = drawingObjectConnectionStatus;
            IntersectingDrawingObjectConnectionStatus = intersectingDrawingObjectConnectionStatus;
            CreateErrorIndicatorDrawingObjects();
        }

        private IntersectionErrorParameter(UnitPoint intersectionPoint, IDrawObject drawingObject, IDrawObject intersectingDrawingObject, IDrawObject outerDrawingObject, List<IDrawObject>? innerDrawingObjects, ConnectionStatus drawingObjectConnectionStatus, ConnectionStatus intersectingDrawingObjectConnectionStatus)
            : base([drawingObject, intersectingDrawingObject])
        {
            IntersectionPoint = intersectionPoint;
            DrawingObject = drawingObject;
            IntersectingDrawingObject = intersectingDrawingObject;
            OuterDrawingObject = outerDrawingObject;
            InnerDrawingObjects = innerDrawingObjects;
            DrawingObjectConnectionStatus = drawingObjectConnectionStatus;
            IntersectingDrawingObjectConnectionStatus = intersectingDrawingObjectConnectionStatus;
        }

        public override IShapeParameter CloneParameter()
        {
            IntersectionErrorParameter intersectionErrorParameter = new(IntersectionPoint, DrawingObject, IntersectingDrawingObject, (OuterDrawingObject ?? throw new UnreachableException("OuterDrawingObject has no value.")).Clone(), InnerDrawingObjects.IsNullOrEmpty() ? null : [.. InnerDrawingObjects.Select((IDrawObject x) => x.Clone())], DrawingObjectConnectionStatus, IntersectingDrawingObjectConnectionStatus);
            CloneExtraPropertiesTo(intersectionErrorParameter);
            return intersectionErrorParameter;
        }

        private void CreateErrorIndicatorDrawingObjects()
        {
            List<LineTool> xLines = GetXLines(IntersectionPoint);
            LineTool lineTool = xLines.First();
            LineTool lineTool2 = xLines.Last();
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint));
            if (rectangle != null)
            {
                OuterDrawingObject = rectangle;
            }
            InnerDrawingObjects = [.. xLines];
        }

        private static List<LineTool> GetXLines(UnitPoint intersectionPoint)
        {
            double toolLength = GetToolLength();
            UnitPoint p = intersectionPoint - new UnitPoint(toolLength, toolLength);
            UnitPoint p2 = intersectionPoint + new UnitPoint(toolLength, toolLength);
            UnitPoint p3 = intersectionPoint + new UnitPoint(0.0 - toolLength, toolLength);
            UnitPoint p4 = intersectionPoint + new UnitPoint(toolLength, 0.0 - toolLength);
            List<LineTool> list = [LineTool.GetLine(new LineParameter(p, p2)), LineTool.GetLine(new LineParameter(p3, p4))];
            return list;
        }
    }
}
