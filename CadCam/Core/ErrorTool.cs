using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam;

public class ErrorTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class2203
	{
		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.ErrorColor, icanvas_0);
		}
	}

	private bool bool_0;

	private CommonEnums.eDrawingColorType eDrawingColorType_0 = CommonEnums.eDrawingColorType.SelectedObjectColor;

	[CompilerGenerated]
	private ErrorToolType errorToolType_0;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_0;

	public ErrorParameter ErrorParam => (ErrorParameter)ShapeParam;

	public bool IsFullOverlap
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
		}
	}

	public ErrorToolType ErrorType
	{
		[CompilerGenerated]
		get
		{
			return errorToolType_0;
		}
		[CompilerGenerated]
		set
		{
			errorToolType_0 = value;
		}
	}

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.ErrorTool;

	public override int MaxDrawingPoints
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public ErrorTool(ErrorParameter errorParameter_0, ErrorToolType errorToolType_1)
	{
		ShapeParam = new ErrorParameter(errorParameter_0.ShapesToDrawError, errorParameter_0.ShapesToCheckError);
		ErrorType = errorToolType_1;
		switch (ErrorType)
		{
		case ErrorToolType.Intersection:
			eDrawingColorType_0 = CommonEnums.eDrawingColorType.SelectedObjectColor;
			break;
		default:
			eDrawingColorType_0 = CommonEnums.eDrawingColorType.SelectedObjectColor;
			break;
		case ErrorToolType.Overlapping:
			eDrawingColorType_0 = CommonEnums.eDrawingColorType.MarkingColor;
			break;
		}
	}

	public ErrorTool(ErrorParameter errorParameter_0, ErrorToolType errorToolType_1, bool bool_1)
		: this(errorParameter_0, errorToolType_1)
	{
		bool_0 = bool_1;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		return new ErrorTool(ErrorParam, ErrorType);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (ErrorType == ErrorToolType.Overlapping)
		{
			if (ErrorParam.ShapesToCheckError.FirstOrDefault() != null)
			{
				ErrorParam.ShapesToCheckError.First().DrawShape(CommonEnums.eDrawingColorType.OverlappingColor, canvas);
			}
			method_0(canvas, ErrorParam.ShapesToDrawError);
		}
		else if (ErrorType == ErrorToolType.MultipleParent)
		{
			ErrorParam.ShapesToCheckError.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.ErrorColor, canvas);
			});
		}
		else
		{
			method_0(canvas, ErrorParam.ShapesToDrawError);
		}
	}

	private void method_0(ICanvas icanvas_0, List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		List<CAMShapeTool> list = list_0.OfType<CAMShapeTool>().ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			if (cAMShapeTool == null)
			{
				continue;
			}
			CAMShapeParameter cAMShapeParam = cAMShapeTool.CAMShapeParam;
			Display.DrawGeometryWithOpacity(cAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone(), CommonEnums.eDrawingColorType.ErrorColor, "Red", 0.2);
			if (!cAMShapeParam.ClosedShapeInnerObjects.IsNullOrEmpty())
			{
				cAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					Display.DrawGeometryWithOpacity(closeShapeTool_0.CloseShapeGeometry.Clone(), CommonEnums.eDrawingColorType.ErrorColor, "Red", 0.0);
				});
			}
		}
	}

	public override string GetInfoAsString()
	{
		throw new NotImplementedException();
	}

	public override RectangleF GetRectangle()
	{
		return RectangleF.Empty;
	}

	public override Envelope GetEnvelope()
	{
		return new Envelope();
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return false;
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		return -1;
	}

	public override UnitPoint GetCenterPoint()
	{
		throw new NotImplementedException();
	}

	public override Entity GetDXFEntity()
	{
		return null;
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return new UnitPoint[0];
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint Minimum()
	{
		throw new NotImplementedException();
	}

	public override UnitPoint Maximum()
	{
		throw new NotImplementedException();
	}

	public override EntityObject GetNetDXFEntity()
	{
		return null;
	}

	[CompilerGenerated]
	private static void smethod_0(CloseShapeTool closeShapeTool_0)
	{
		Display.DrawGeometryWithOpacity(closeShapeTool_0.CloseShapeGeometry.Clone(), CommonEnums.eDrawingColorType.ErrorColor, "Red", 0.0);
	}
}
