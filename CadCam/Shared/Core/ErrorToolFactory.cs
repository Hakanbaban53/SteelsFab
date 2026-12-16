using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam;

public class ErrorToolFactory
{
	private const string string_0 = "Red";

	public static ErrorTool CreateErrorTool(ErrorToolData errorToolData_0)
	{
		if (errorToolData_0 == null)
		{
			return null;
		}
		return errorToolData_0.Type switch
		{
			ErrorToolType.Intersection => smethod_0(errorToolData_0 as IntersectionErrorToolData), 
			ErrorToolType.NotConnectedPoint => smethod_3(errorToolData_0 as ConnectionErrorToolData), 
			ErrorToolType.Overlapping => smethod_4(errorToolData_0 as OverlapErrorToolData), 
			_ => null, 
		};
	}

	public static List<IntersectionErrorTool> CreateIntersectionErrorToolsV7(IntersectionErrorToolData intersectionErrorToolData_0)
	{
		List<IntersectionErrorTool> list = new List<IntersectionErrorTool>();
		IDrawObject drawingObject = intersectionErrorToolData_0.ShapesToCheck.First();
		IDrawObject intersectingDrawingObject = intersectionErrorToolData_0.ShapesToCheck.Last();
		ConnectionStatus targetObjectConnectionStatus = intersectionErrorToolData_0.GetTargetObjectConnectionStatus();
		ConnectionStatus intersectingObjectConnectionStatus = intersectionErrorToolData_0.GetIntersectingObjectConnectionStatus();
		for (int i = 0; i < intersectionErrorToolData_0.IntersectionPoints.Count; i++)
		{
			IntersectionErrorTool errorTool = IntersectionErrorTool.GetErrorTool(new IntersectionErrorParameter(intersectionErrorToolData_0.IntersectionPoints[i], drawingObject, intersectingDrawingObject, targetObjectConnectionStatus, intersectingObjectConnectionStatus));
			if (errorTool != null)
			{
				list.Add(errorTool);
			}
		}
		return list;
	}

	private static ErrorTool smethod_0(IntersectionErrorToolData intersectionErrorToolData_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		for (int i = 0; i < intersectionErrorToolData_0.IntersectionPoints.Count; i++)
		{
			CAMShapeTool cAMShapeTool = smethod_1(intersectionErrorToolData_0.IntersectionPoints[i]);
			if (cAMShapeTool != null)
			{
				list.Add(cAMShapeTool);
			}
		}
		return new ErrorTool(new ErrorParameter(list, intersectionErrorToolData_0.ShapesToCheck), ErrorToolType.Intersection);
	}

	private static CAMShapeTool smethod_1(UnitPoint unitPoint_0)
	{
		List<LineTool> source = smethod_2(unitPoint_0);
		LineTool lineTool = source.First();
		LineTool lineTool2 = source.Last();
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint));
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
		if (closeShapeTool == null)
		{
			return null;
		}
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateDirectCAMShape(closeShapeTool);
		if (cAMShapeTool == null)
		{
			return null;
		}
		CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool);
		if (closeShapeTool2 != null)
		{
			cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool2);
		}
		CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool2);
		if (closeShapeTool3 != null)
		{
			cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool3);
		}
		return cAMShapeTool;
	}

	private static List<LineTool> smethod_2(UnitPoint unitPoint_0)
	{
		double toolLength = ErrorToolDimension.GetToolLength();
		UnitPoint p = unitPoint_0 - new UnitPoint(toolLength, toolLength);
		UnitPoint p2 = unitPoint_0 + new UnitPoint(toolLength, toolLength);
		UnitPoint p3 = unitPoint_0 + new UnitPoint(0.0 - toolLength, toolLength);
		UnitPoint p4 = unitPoint_0 + new UnitPoint(toolLength, 0.0 - toolLength);
		List<LineTool> list = new List<LineTool>();
		list.Add(LineTool.GetLine(new LineParameter(p, p2)));
		list.Add(LineTool.GetLine(new LineParameter(p3, p4)));
		return list;
	}

	public static List<ConnectionErrorTool> CreateConnectionErrorToolV7(ConnectionErrorToolData connectionErrorToolData_0)
	{
		ConnectionErrorTool errorTool = ConnectionErrorTool.GetErrorTool(new ConnectionErrorParameter(connectionErrorToolData_0.DisConnectedPointType, connectionErrorToolData_0.TargetPoint, connectionErrorToolData_0.ShapesToCheck.First(), connectionErrorToolData_0.ConnectionStatus));
		if (errorTool == null)
		{
			return null;
		}
		List<ConnectionErrorTool> list = new List<ConnectionErrorTool>();
		list.Add(errorTool);
		return list;
	}

	private static ErrorTool smethod_3(ConnectionErrorToolData connectionErrorToolData_0)
	{
		CircleTool circle = CircleTool.GetCircle(new CircleParameter(connectionErrorToolData_0.TargetPoint, ErrorToolDimension.GetToolLength()));
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(circle);
		if (closeShapeTool == null)
		{
			return null;
		}
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateDirectCAMShape(closeShapeTool);
		if (cAMShapeTool == null)
		{
			return null;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(cAMShapeTool);
		return new ErrorTool(new ErrorParameter(list, connectionErrorToolData_0.ShapesToCheck), ErrorToolType.NotConnectedPoint);
	}

	public static List<OverlapErrorTool> CreateOverlappingErrorToolV7(OverlapErrorToolData overlapErrorToolData_0)
	{
		OverlapErrorTool errorTool = OverlapErrorTool.GetErrorTool(new OverlapErrorParameter(overlapErrorToolData_0.IsFullOverlap, overlapErrorToolData_0.TargetPoint, overlapErrorToolData_0.ShapesToCheck.First(), overlapErrorToolData_0.ShapesToCheck.Last()));
		if (errorTool == null)
		{
			return null;
		}
		List<OverlapErrorTool> list = new List<OverlapErrorTool>();
		list.Add(errorTool);
		return list;
	}

	private static ErrorTool smethod_4(OverlapErrorToolData overlapErrorToolData_0)
	{
		IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolygonUsingInputDialog, new PolygonParameter(overlapErrorToolData_0.TargetPoint, ErrorToolDimension.GetToolLength(), 3));
		smethod_5(drawObject.ShapeParam as PolygonParameter);
		CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromDrawObject(drawObject);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateDirectCAMShape(closeShapeTool_);
		cAMShapeTool.DrawingFillColor = "Red";
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(cAMShapeTool);
		return new ErrorTool(new ErrorParameter(list, overlapErrorToolData_0.ShapesToCheck), ErrorToolType.Overlapping, overlapErrorToolData_0.IsFullOverlap);
	}

	private static void smethod_5(PolygonParameter polygonParameter_0)
	{
		int num = 360 / polygonParameter_0.Sides;
		UnitPoint[] array = new UnitPoint[polygonParameter_0.Sides];
		for (int i = 0; i < polygonParameter_0.Sides; i++)
		{
			double double_ = polygonParameter_0.InclinedAngle + (double)(i * num);
			double num2 = ConversionHelper.DegressToRadians(double_);
			double double_2 = polygonParameter_0.CenterPoint.XWhole + polygonParameter_0.Radius * Math.Cos(num2);
			double double_3 = polygonParameter_0.CenterPoint.YWhole + polygonParameter_0.Radius * Math.Sin(num2);
			ref UnitPoint reference = ref array[i];
			reference = new UnitPoint(double_2, double_3);
		}
		polygonParameter_0.PolygonPoints = array.ToList();
		polygonParameter_0.PolygonPoints.Add(polygonParameter_0.CenterPoint);
	}

	public static List<MultipleParentErrorTool> CreateMultipleParentErrorToolsV7(MultipleParentErrorToolData multipleParentErrorToolData_0)
	{
		List<MultipleParentErrorTool> list = new List<MultipleParentErrorTool>();
		MultipleParentErrorTool errorTool = MultipleParentErrorTool.GetErrorTool(new MultipleParentErrorParameter(multipleParentErrorToolData_0.ShapesToCheck));
		if (errorTool != null)
		{
			list.Add(errorTool);
		}
		return list;
	}
}
