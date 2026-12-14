using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class RemnantTool : IDrawObject
{
	[ProtoMember(1)]
	public bool IsValidRemnant = true;

	public RemnantParameter RemnantParam => (RemnantParameter)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Remnant;

	public override int MaxDrawingPoints => -1;

	private RemnantTool(RemnantParameter remnantParameter_0)
	{
		ShapeParam = remnantParameter_0;
	}

	public static RemnantTool GetRemnantShape(RemnantParameter remnantParameter_0)
	{
		return new RemnantTool(remnantParameter_0);
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		return RemnantParam.Remnant.GetEndPointsInfo();
	}

	protected override IDrawObject CloneMembers()
	{
		RemnantTool remnantTool = new RemnantTool(new RemnantParameter(RemnantParam.Remnant.ShapeParam.Points));
		remnantTool.IsValidRemnant = IsValidRemnant;
		return remnantTool;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return RemnantParam.Remnant.GetMouseDownDrawingStatus();
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		RemnantParam.Remnant.DrawShape(colorType, canvas);
	}

	public void DrawShapeWithNodes(CommonEnums.eDrawingColorType eDrawingColorType_0, ICanvas icanvas_0)
	{
		RemnantParam.Remnant.DrawShape(eDrawingColorType_0, icanvas_0);
		if (ShowNodePoint)
		{
			UnitPoint[] points = ShapeParam.Points;
			foreach (UnitPoint unitPoint_ in points)
			{
				DrawUtils.DrawNode(icanvas_0, unitPoint_);
			}
		}
	}

	internal void DrawOverview(Avalonia.Media.DrawingContext context, DisplayColors colors, float strokeWidth, float viewScale)
	{
		var polyline = RemnantParam.Remnant;
		if (polyline.PolyLineParam.PolylinePoints is { Count: >= 2 } &&
			CanvasContour.CreateGeometry(polyline) is { } contour)
		{
			var color = IsValidRemnant ? colors.RemnantColor : colors.InvalidRemnantColor;
			context.DrawGeometry(null, new Avalonia.Media.Pen(colors.GetBrush(color), strokeWidth), contour);
		}
		if (!ShowNodePoint || !CanvasViewport.IsValidScale(viewScale))
			return;

		var node = new Avalonia.Media.Pen(colors.GetBrush(colors.SnapPointColor), strokeWidth);
		double side = Math.Sqrt(50) / viewScale;
		foreach (var point in ShapeParam.Points)
		{
			var center = CanvasContour.ToContourPoint(point);
			context.DrawRectangle(node, new Avalonia.Rect(center.X - side / 2, center.Y - side / 2, side, side));
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		RemnantParam.Remnant.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		RemnantParam.Remnant.QuickDrawShape(canvas);
	}

	public override string GetInfoAsString()
	{
		return RemnantParam.Remnant.GetInfoAsString();
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(RemnantParam.Points);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(RemnantParam.Points);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return RemnantParam.Remnant.GetPointInShape(canvas, point);
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		return RemnantParam.Remnant.IsHitPoint(canvas, pointToCheck);
	}

	public override UnitPoint GetCenterPoint()
	{
		return RemnantParam.Remnant.GetCenterPoint();
	}

	public override Entity GetDXFEntity()
	{
		return RemnantParam.Remnant.GetDXFEntity();
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		RemnantParam.Remnant.GetGCodeEntity(sr);
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return RemnantParam.Remnant.GetPolylinePoints(isAllPoints);
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		return RemnantParam.Remnant.GetNearestPointOnShape(referencePoint, type);
	}

	public override void OnKeyDown(ICanvas canvas, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			IsSelected = false;
			RemnantParam.Remnant.PolyLineParam.PolylinePoints.RemoveAt(RemnantParam.Remnant.PolyLineParam.PolylinePoints.Count - 1);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(RemnantParam.Remnant.PolyLineParam.PolylinePoints);
			if (direction == CommonEnums.eArc3PDirection.kCCW)
			{
				RemnantParam.Remnant.PolyLineParam.PolylinePoints.Reverse();
			}
		}
	}

	public override CommonEnums.eDrawObjectMouseDown OnMouseDown(ICanvas canvas, UnitPoint point)
	{
		WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
		if (wPFCamCanvas.CurrentCommand is RemnantCommand)
		{
			if (PointToDraw != MaxDrawingPoints - 1)
			{
				PointToDraw++;
			}
			ShapeParam.SetPoint(PointToDraw, point);
		}
		return GetMouseDownDrawingStatus();
	}

	public override void OnMouseMove(ICanvas canvas, UnitPoint point)
	{
		WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
		if (wPFCamCanvas.CurrentCommand is RemnantCommand)
		{
			ShapeParam.SetPoint(PointToDraw, point);
		}
	}

	public UnitPoint GetPointOnRemnantBorder(ICanvas icanvas_0, UnitPoint unitPoint_0, ref IDrawObject idrawObject_0, ref double double_0)
	{
		UnitPoint result = smethod_0(RemnantParam.Points, unitPoint_0, icanvas_0, ref double_0);
		if (!result.IsEmpty)
		{
			idrawObject_0 = this;
			return result;
		}
		return UnitPoint.Empty;
	}

	private static UnitPoint smethod_0(IList<UnitPoint> ilist_0, UnitPoint unitPoint_0, ICanvas icanvas_0, ref double double_0)
	{
		if (ilist_0 == null)
		{
			return UnitPoint.Empty;
		}
		int num = ilist_0.Count - 1;
		double num2 = icanvas_0.CoOrdinateSys.GetHitWidth();
		if (num2 > 3.0)
		{
			num2 = 3.0;
		}
		int num3 = 0;
		while (true)
		{
			if (num3 < num)
			{
				if (LineHelper.IsPointInLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, num2))
				{
					break;
				}
				num3++;
				continue;
			}
			return UnitPoint.Empty;
		}
		double_0 = LineHelper.LineAngle(ilist_0[num3], ilist_0[num3 + 1]);
		return LineHelper.NearestPointOnLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, bool_0: false);
	}

	public override UnitPoint Minimum()
	{
		return new UnitPoint(RemnantParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), RemnantParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint Maximum()
	{
		return new UnitPoint(RemnantParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), RemnantParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override EntityObject GetNetDXFEntity()
	{
		return RemnantParam.Remnant.GetNetDXFEntity();
	}

	public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
	{
		RemnantParam.Remnant.GetLXDEntity(list, pointOnShape);
	}

	[CompilerGenerated]
	private static double smethod_1(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_2(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_3(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_4(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}
}
