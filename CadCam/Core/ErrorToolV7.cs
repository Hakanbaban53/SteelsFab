using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam;

public class ErrorToolV7 : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1341
	{
		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.ErrorColor, icanvas_0);
		}
	}

	[CompilerGenerated]
	private ErrorToolType errorToolType_0;

	public ErrorToolType ErrorToolType
	{
		[CompilerGenerated]
		get
		{
			return errorToolType_0;
		}
		[CompilerGenerated]
		private set
		{
			errorToolType_0 = value;
		}
	}

	public ErrorParameterV7 ErrorParameter => (ErrorParameterV7)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.ErrorTool;

	public override int MaxDrawingPoints
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	protected string FillColor => Colors.Red.ToString();

	protected double Opacity => 0.2;

	protected ErrorToolV7(ErrorToolType errorToolType_1, ErrorParameterV7 errorParameterV7_0)
	{
		ErrorToolType = errorToolType_1;
		ShapeParam = errorParameterV7_0;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	public override EntityObject GetNetDXFEntity()
	{
		return null;
	}

	protected override IDrawObject CloneMembers()
	{
		return null;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (ErrorParameter == null)
		{
			return;
		}
		if (ErrorParameter.OuterDrawingObject != null)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometryWithOpacity(ErrorParameter.OuterDrawingObjectGeometry.Clone(), CommonEnums.eDrawingColorType.ErrorColor, FillColor, Opacity);
		}
		if (!ErrorParameter.InnerDrawingObjects.IsNullOrEmpty())
		{
			ErrorParameter.InnerDrawingObjects.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.ErrorColor, canvas);
			});
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		if (ErrorParameter == null)
			return;

		if (ErrorParameter.OverlayGeometry is { } marker)
		{
			var pen = new Avalonia.Media.Pen(DisplayColors.ErrorBrush, strokeWidth);
			var fill = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Avalonia.Media.Colors.Red, Opacity);
			target.DrawAvaloniaLayer(CanvasOperationPaths.IncludeStrokeBounds(null, marker, strokeWidth), context =>
			{
				context.DrawGeometry(null, pen, marker);
				context.DrawGeometry(fill, null, marker);
			}, Avalonia.Media.EdgeMode.Antialias);
		}
		foreach (var item in ErrorParameter.InnerDrawingObjects ?? [])
			item.DrawShapeDx(target, canvas, target.DisplayBrush.ErrorBrush, strokeStyle, strokeWidth);
	}

	public override string GetInfoAsString()
	{
		throw new NotImplementedException();
	}

	public override RectangleF GetRectangle()
	{
		if (ErrorParameter.OuterDrawingObject == null)
		{
			return RectangleF.Empty;
		}
		return ErrorParameter.OuterDrawingObject.GetBoundingRect();
	}

	public override Envelope GetEnvelope()
	{
		if (ErrorParameter.OuterDrawingObject == null)
		{
			return new Envelope();
		}
		return ErrorParameter.OuterDrawingObject.GetEnvelope();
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
}
