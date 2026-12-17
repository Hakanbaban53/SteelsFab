using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam;

public class IntersectionErrorParameter : ContourErrorParameter
{
	public UnitPoint IntersectionPoint { get; set; }

	public IDrawObject DrawingObject { get; set; }

	public IDrawObject IntersectingDrawingObject { get; set; }

	public ConnectionStatus DrawingObjectConnectionStatus { get; private set; }

	public ConnectionStatus IntersectingDrawingObjectConnectionStatus { get; private set; }

	public IntersectionErrorParameter(UnitPoint intersectionPoint, IDrawObject drawingObject, IDrawObject intersectingDrawingObject, ConnectionStatus drawingObjectConnectionStatus, ConnectionStatus intersectingDrawingObjectConnectionStatus)
	{
		IntersectionPoint = intersectionPoint;
		DrawingObject = drawingObject;
		IntersectingDrawingObject = intersectingDrawingObject;
		DrawingObjectConnectionStatus = drawingObjectConnectionStatus;
		IntersectingDrawingObjectConnectionStatus = intersectingDrawingObjectConnectionStatus;
		ErrorDrawingObjects = new List<IDrawObject> { DrawingObject, IntersectingDrawingObject };
		CreateErrorIndicatorDrawingObjects();
	}

	private IntersectionErrorParameter(UnitPoint intersectionPoint, IDrawObject drawingObject, IDrawObject intersectingDrawingObject, IDrawObject outerDrawingObject, List<IDrawObject> innerDrawingObjects, ConnectionStatus drawingObjectConnectionStatus, ConnectionStatus intersectingDrawingObjectConnectionStatus)
	{
		IntersectionPoint = intersectionPoint;
		DrawingObject = drawingObject;
		IntersectingDrawingObject = intersectingDrawingObject;
		OuterDrawingObject = outerDrawingObject;
		InnerDrawingObjects = innerDrawingObjects;
		DrawingObjectConnectionStatus = drawingObjectConnectionStatus;
		IntersectingDrawingObjectConnectionStatus = intersectingDrawingObjectConnectionStatus;
		ErrorDrawingObjects = new List<IDrawObject> { DrawingObject, IntersectingDrawingObject };
	}

	public bool CanResolveIntersection()
	{
		if (DrawingObjectConnectionStatus != null && IntersectingDrawingObjectConnectionStatus != null)
		{
			if (DrawingObjectConnectionStatus.IsConnected && IntersectingDrawingObjectConnectionStatus.IsConnected)
			{
				return true;
			}
			if (!DrawingObjectConnectionStatus.IsFirstPointConnected && !DrawingObjectConnectionStatus.IsLastPointConnected)
			{
				return false;
			}
			if (!IntersectingDrawingObjectConnectionStatus.IsFirstPointConnected && !IntersectingDrawingObjectConnectionStatus.IsLastPointConnected)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public override IShapeParameter CloneParameter()
	{
		IntersectionErrorParameter intersectionErrorParameter = new IntersectionErrorParameter(IntersectionPoint, DrawingObject, IntersectingDrawingObject, OuterDrawingObject.Clone(), InnerDrawingObjects.IsNullOrEmpty() ? null : InnerDrawingObjects.Select((IDrawObject x) => x.Clone()).ToList(), DrawingObjectConnectionStatus, IntersectingDrawingObjectConnectionStatus);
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
		InnerDrawingObjects = new List<IDrawObject>(xLines);
	}

	private List<LineTool> GetXLines(UnitPoint intersectionPoint)
	{
		double toolLength = GetToolLength();
		UnitPoint p = intersectionPoint - new UnitPoint(toolLength, toolLength);
		UnitPoint p2 = intersectionPoint + new UnitPoint(toolLength, toolLength);
		UnitPoint p3 = intersectionPoint + new UnitPoint(0.0 - toolLength, toolLength);
		UnitPoint p4 = intersectionPoint + new UnitPoint(toolLength, 0.0 - toolLength);
		List<LineTool> list = new List<LineTool>();
		list.Add(LineTool.GetLine(new LineParameter(p, p2)));
		list.Add(LineTool.GetLine(new LineParameter(p3, p4)));
		return list;
	}
}
