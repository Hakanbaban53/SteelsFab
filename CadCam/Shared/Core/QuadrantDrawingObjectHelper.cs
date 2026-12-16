using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam;

public class QuadrantDrawingObjectHelper
{
	[CompilerGenerated]
	private sealed class Class1183
	{
		public QuadrantDrawingObject[] quadrantDrawingObject_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_1(int_0, drawObject);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1184
	{
		public QuadrantDrawingObject[] quadrantDrawingObject_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_3(int_0, drawObject);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1185
	{
		public QuadrantDrawingObject[] quadrantDrawingObject_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_5(int_0, drawObject);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1186
	{
		public QuadrantDrawingObject[] quadrantDrawingObject_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null)
			{
				quadrantDrawingObject_0[int_0] = smethod_7(int_0, drawObject as CloseShapeTool);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1187
	{
		public QuadrantDrawingObject[] quadrantDrawingObject_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_9(int_0, drawObject);
			}
		}
	}

	public static List<QuadrantDrawingObject> ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType quadrantWiseOperationType_0, List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		return quadrantWiseOperationType_0 switch
		{
			CommonEnums.QuadrantWiseOperationType.DetectError => smethod_0(list_0), 
			CommonEnums.QuadrantWiseOperationType.DetectErrorAndCreateCloseShape => smethod_2(list_0), 
			CommonEnums.QuadrantWiseOperationType.CreateCloseShape => smethod_4(list_0), 
			CommonEnums.QuadrantWiseOperationType.GetContour => smethod_8(list_0), 
			_ => null, 
		};
	}

	private static List<QuadrantDrawingObject> smethod_0(List<IDrawObject> list_0)
	{
		QuadrantDrawingObject[] quadrantDrawingObject_0 = new QuadrantDrawingObject[list_0.Count];
		Parallel.For(0, list_0.Count, (int int_0) =>
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_1(int_0, drawObject);
			}
		});
		return quadrantDrawingObject_0.ToList();
	}

	private static QuadrantDrawingObject smethod_1(int int_0, IDrawObject idrawObject_0)
	{
		List<UnitPoint> list = idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList();
		QuadrantDrawingObject quadrantDrawingObject = new QuadrantDrawingObject();
		quadrantDrawingObject.Id = int_0.ToString();
		quadrantDrawingObject.ObjectType = idrawObject_0.ObjectType;
		quadrantDrawingObject.BoundingBox = idrawObject_0.GetBoundingRect();
		quadrantDrawingObject.DrawingObject = idrawObject_0;
		quadrantDrawingObject.IsCloseShape = idrawObject_0.IsCloseShape;
		quadrantDrawingObject.PolyPoints = list;
		quadrantDrawingObject.DetectErrorData = new DetectErrorData
		{
			Points = idrawObject_0.ShapeParam.Points.ToList(),
			Perimeter = smethod_14(list),
			PolyPointsToCheck = new List<UnitPoint>
			{
				list.First(),
				list.Last()
			},
			ConnectionData = new QuadrantDrawingObjectConnectionData()
		};
		return quadrantDrawingObject;
	}

	private static List<QuadrantDrawingObject> smethod_2(List<IDrawObject> list_0)
	{
		QuadrantDrawingObject[] quadrantDrawingObject_0 = new QuadrantDrawingObject[list_0.Count];
		Parallel.For(0, list_0.Count, (int int_0) =>
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_3(int_0, drawObject);
			}
		});
		return quadrantDrawingObject_0.ToList();
	}

	private static QuadrantDrawingObject smethod_3(int int_0, IDrawObject idrawObject_0)
	{
		List<UnitPoint> list = idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList();
		double num = smethod_14(list);
		QuadrantDrawingObject quadrantDrawingObject = new QuadrantDrawingObject();
		quadrantDrawingObject.Id = int_0.ToString();
		quadrantDrawingObject.ObjectType = idrawObject_0.ObjectType;
		quadrantDrawingObject.BoundingBox = idrawObject_0.GetBoundingRect();
		quadrantDrawingObject.DrawingObject = idrawObject_0;
		quadrantDrawingObject.IsCloseShape = idrawObject_0.IsCloseShape;
		quadrantDrawingObject.PolyPoints = list;
		quadrantDrawingObject.DetectErrorData = new DetectErrorData
		{
			Points = idrawObject_0.ShapeParam.Points.ToList(),
			Perimeter = num,
			PolyPointsToCheck = new List<UnitPoint>
			{
				list.First(),
				list.Last()
			},
			ConnectionData = new QuadrantDrawingObjectConnectionData()
		};
		quadrantDrawingObject.CloseShapeData = smethod_12(num, idrawObject_0);
		return quadrantDrawingObject;
	}

	private static List<QuadrantDrawingObject> smethod_4(List<IDrawObject> list_0)
	{
		QuadrantDrawingObject[] quadrantDrawingObject_0 = new QuadrantDrawingObject[list_0.Count];
		Parallel.For(0, list_0.Count, (int int_0) =>
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_5(int_0, drawObject);
			}
		});
		return quadrantDrawingObject_0.ToList();
	}

	private static QuadrantDrawingObject smethod_5(int int_0, IDrawObject idrawObject_0)
	{
		QuadrantDrawingObject quadrantDrawingObject = new QuadrantDrawingObject();
		quadrantDrawingObject.Id = int_0.ToString();
		quadrantDrawingObject.ObjectType = idrawObject_0.ObjectType;
		quadrantDrawingObject.BoundingBox = idrawObject_0.GetBoundingRect();
		quadrantDrawingObject.DrawingObject = idrawObject_0;
		quadrantDrawingObject.IsCloseShape = idrawObject_0.IsCloseShape;
		quadrantDrawingObject.CloseShapeData = smethod_11(idrawObject_0);
		quadrantDrawingObject.Quadrants = new List<Quadrant>();
		return quadrantDrawingObject;
	}

	private static List<QuadrantDrawingObject> smethod_6(List<IDrawObject> list_0)
	{
		QuadrantDrawingObject[] quadrantDrawingObject_0 = new QuadrantDrawingObject[list_0.Count];
		Parallel.For(0, list_0.Count, (int int_0) =>
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null)
			{
				quadrantDrawingObject_0[int_0] = smethod_7(int_0, drawObject as CloseShapeTool);
			}
		});
		return quadrantDrawingObject_0.ToList();
	}

	private static QuadrantDrawingObject smethod_7(int int_0, CloseShapeTool closeShapeTool_0)
	{
		RectangleTool rectangleTool = RectangleHelper.GetRectangleTool(closeShapeTool_0.BoundingBox);
		List<UnitPoint> polyPoints = rectangleTool.GetPolylinePoints(isAllPoints: false).ToList();
		QuadrantDrawingObject quadrantDrawingObject = new QuadrantDrawingObject();
		quadrantDrawingObject.Id = int_0.ToString();
		quadrantDrawingObject.ObjectType = closeShapeTool_0.ObjectType;
		quadrantDrawingObject.BoundingBox = closeShapeTool_0.BoundingBox;
		quadrantDrawingObject.DrawingObject = rectangleTool;
		quadrantDrawingObject.IsCloseShape = closeShapeTool_0.IsCloseShape;
		quadrantDrawingObject.PolyPoints = polyPoints;
		quadrantDrawingObject.CamShapeData = smethod_13(closeShapeTool_0);
		return quadrantDrawingObject;
	}

	private static List<QuadrantDrawingObject> smethod_8(List<IDrawObject> list_0)
	{
		QuadrantDrawingObject[] quadrantDrawingObject_0 = new QuadrantDrawingObject[list_0.Count];
		Parallel.For(0, list_0.Count, (int int_0) =>
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !smethod_16(drawObject))
			{
				quadrantDrawingObject_0[int_0] = smethod_9(int_0, drawObject);
			}
		});
		return quadrantDrawingObject_0.ToList();
	}

	private static QuadrantDrawingObject smethod_9(int int_0, IDrawObject idrawObject_0)
	{
		QuadrantDrawingObject quadrantDrawingObject = new QuadrantDrawingObject();
		quadrantDrawingObject.Id = int_0.ToString();
		quadrantDrawingObject.ObjectType = idrawObject_0.ObjectType;
		quadrantDrawingObject.BoundingBox = idrawObject_0.GetBoundingRect();
		quadrantDrawingObject.DrawingObject = idrawObject_0;
		quadrantDrawingObject.IsCloseShape = idrawObject_0.IsCloseShape;
		quadrantDrawingObject.CloseShapeData = smethod_10(idrawObject_0);
		quadrantDrawingObject.Quadrants = new List<Quadrant>();
		return quadrantDrawingObject;
	}

	private static CloseShapeData smethod_10(IDrawObject idrawObject_0)
	{
		CloseShapeData closeShapeData = new CloseShapeData();
		closeShapeData.IsLeftOverObject = false;
		closeShapeData.IsAlreadyCloseShape = idrawObject_0.IsCloseShape;
		closeShapeData.StartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(idrawObject_0);
		return closeShapeData;
	}

	private static CloseShapeData smethod_11(IDrawObject idrawObject_0)
	{
		CloseShapeData closeShapeData = new CloseShapeData();
		closeShapeData.IsLeftOverObject = false;
		closeShapeData.IsAlreadyCloseShape = idrawObject_0.IsCloseShape;
		closeShapeData.StartPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(idrawObject_0);
		closeShapeData.LightWeightShapeParameters = GetLightWeightDrawingObjectsParameters(idrawObject_0);
		return closeShapeData;
	}

	private static CloseShapeData smethod_12(double double_0, IDrawObject idrawObject_0)
	{
		CloseShapeData closeShapeData = smethod_11(idrawObject_0);
		closeShapeData.Perimeter = double_0;
		return closeShapeData;
	}

	private static CamShapeData smethod_13(CloseShapeTool closeShapeTool_0)
	{
		CamShapeData camShapeData = new CamShapeData();
		camShapeData.IsParentSet = false;
		camShapeData.Area = closeShapeTool_0.BoundingBox.Area();
		camShapeData.CloseShape = closeShapeTool_0;
		return camShapeData;
	}

	private static double smethod_14(List<UnitPoint> list_0)
	{
		double num = 0.0;
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			num += PointHelper.Distance(list_0[i], list_0[i + 1]);
		}
		return num;
	}

	private static bool smethod_15(IDrawObject idrawObject_0)
	{
		switch (idrawObject_0.ObjectType)
		{
		default:
			switch (idrawObject_0.OperationMode.Mode)
			{
			default:
				if (smethod_16(idrawObject_0))
				{
					return false;
				}
				return true;
			case CommonEnums.eOperationMode.Marking:
			case CommonEnums.eOperationMode.OpenShape:
				return false;
			}
		case CommonEnums.eShape.Text:
		case CommonEnums.eShape.Dimension:
		case CommonEnums.eShape.Insert:
		case CommonEnums.eShape.MText:
		case CommonEnums.eShape.ErrorTool:
			return false;
		}
	}

	private static bool smethod_16(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
		{
			return false;
		}
		return PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]) == 0.0;
	}

	private static List<IShapeParameter> GetLightWeightDrawingObjectsParameters(IDrawObject drawingObject)
	{
		List<IShapeParameter> list = new List<IShapeParameter>();
		switch (drawingObject.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			LightCurveParameter lightCurveParameter = LightCurveParameter.NewCurve(drawingObject.ShapeParam as CurveParameter);
			lightCurveParameter.OriginalDrawing = drawingObject.ShapeParam.OriginalDrawing;
			list.Add(lightCurveParameter);
			break;
		}
		case CommonEnums.eShape.Arc3:
		{
			LightCurveParameter lightCurveParameter2 = (drawingObject.ShapeParam as Arc3Parameter).GetLightCurveParameter();
			lightCurveParameter2.OriginalDrawing = drawingObject;
			list.Add(lightCurveParameter2);
			break;
		}
		case CommonEnums.eShape.Line:
		{
			LightLineParameter lightLineParameter = LightLineParameter.NewLine(drawingObject.ShapeParam as LineParameter);
			lightLineParameter.OriginalDrawing = drawingObject;
			list.Add(lightLineParameter);
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			CircleParameter circleParameter = CircleParameter.NewCircle(drawingObject.ShapeParam as CircleParameter);
			circleParameter.OriginalDrawing = drawingObject;
			list.Add(circleParameter);
			break;
		}
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
		{
			LightCurveParameter lightCurveParameter2 = (drawingObject.ShapeParam as ArcParameter).GetLightCurveParameter();
			lightCurveParameter2.OriginalDrawing = drawingObject;
			list.Add(lightCurveParameter2);
			break;
		}
		default:
		{
			IEnumerable<LightLineParameter> lines = LightLineParameter.GetLines(drawingObject.GetPolylinePoints(isAllPoints: true));
			foreach (LightLineParameter item in lines)
			{
				item.OriginalDrawing = drawingObject;
			}
			list.AddRange(lines);
			break;
		}
		}
		return list;
	}
}
