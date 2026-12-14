using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
public partial class LineTool : IDrawObject
{
	public LineParameter LineParam => (LineParameter)ShapeParam;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Line;

	public override int MaxDrawingPoints => 2;

	public override bool IsCloseShape => false;

	public LineTool()
	{
	}

	private LineTool(LineParameter lineParameter_0)
	{
		ShapeParam = new LineParameter(lineParameter_0);
	}

	private LineTool(UnitPoint unitPoint_0)
	{
		ShapeParam = new LineParameter(unitPoint_0, UnitPoint.Empty);
	}

	public static LineTool GetLine(LineParameter lineParameter_0)
	{
		LineTool lineTool = new LineTool(lineParameter_0);
		lineParameter_0.CloneExtraPropertiesTo(lineTool.LineParam);
		return lineTool;
	}

	public static LineTool GetLine(UnitPoint unitPoint_0)
	{
		return new LineTool(unitPoint_0);
	}

	public override string GetInfoAsString()
	{
		UnitPoint centerPoint = GetCenterPoint();
		return string.Format(CustomResourceManager.GetUIMessage("LINE") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={4}  : {5} | " + CustomResourceManager.GetUIMessage("LENGTH") + "={6} | " + CustomResourceManager.GetUIMessage("ANGLE") + "={7}", LineParam.StartPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.StartPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.EndPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineParam.EndPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), centerPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), centerPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PointHelper.Distance(LineParam.StartPoint, LineParam.EndPoint, bool_0: true).RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), LineHelper.LineAngle(LineParam.StartPoint, LineParam.EndPoint).RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
	}

	protected override IDrawObject CloneMembers()
	{
		LineTool line = GetLine(LineParam);
		line.OperationMode = OperationMode;
		return line;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		if (PointToDraw != 0)
		{
			return CommonEnums.eDrawObjectMouseDown.DoneRepeat;
		}
		return CommonEnums.eDrawObjectMouseDown.Continue;
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(LineParam.StartPoint, LineParam.EndPoint);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_0(LineParam.StartPoint, LineParam.EndPoint);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return LineHelper.IsPointInLine(LineParam.StartPoint, LineParam.EndPoint, point, canvas.CoOrdinateSys.GetHitWidth());
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		int num = 0;
		while (true)
		{
			if (num < ShapeParam.Points.Length)
			{
				if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
				{
					break;
				}
				num++;
				continue;
			}
			return PointToEdit;
		}
		PointToEdit = num;
		return PointToEdit;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.DrawLine(LineParam.StartPoint.DrawingPoint, LineParam.EndPoint.DrawingPoint, colorType);
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		SteelsCAM.CadCam.Directx2D.Display.Instance.DrawLine(target, lineBrush, strokeStyle, strokeWidth, LineParam.StartPoint, LineParam.EndPoint);
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.QuickDrawLine(LineParam.StartPoint.DrawingPoint, LineParam.EndPoint.DrawingPoint);
	}

	public override UnitPoint GetCenterPoint()
	{
		return LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint);
	}

	public override Entity GetDXFEntity()
	{
		string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
		return new DXFLibrary.Line("0", LineParam.StartPoint.XWhole, LineParam.StartPoint.YWhole, LineParam.EndPoint.XWhole, LineParam.EndPoint.YWhole, OperationMode.ToColorCode(), markgroupIdInCommentFormat);
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		string text = string.Empty;
		if (ShapeParam.HasBevel())
		{
			text = GenerateGCodeCommandV7.GetBevelString(ShapeParam.Bevel, ShapeParam.Bevel.CAxisStartAngle, bevelCutting);
		}
		string string_ = ("G01 X" + Math.Round(ShapeParam.Points[1].X, 1) + " Y" + Math.Round(ShapeParam.Points[1].Y, 1) + text).Trim();
		sr.WriteGcodeLine(string_);
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return ShapeParam.Points;
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
	{
		LineParameter shapeParam = OffsetHelper.OffsetLine(LineParam, offsetBy, isInsideOffset, closeShape);
		return ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
	}

	public override UnitPoint Minimum()
	{
		return new UnitPoint((LineParam.StartPoint.XWhole < LineParam.EndPoint.XWhole) ? LineParam.StartPoint.XWhole : LineParam.EndPoint.XWhole, (LineParam.StartPoint.YWhole < LineParam.EndPoint.YWhole) ? LineParam.StartPoint.YWhole : LineParam.EndPoint.YWhole);
	}

	public override UnitPoint Maximum()
	{
		return new UnitPoint((LineParam.StartPoint.XWhole > LineParam.EndPoint.XWhole) ? LineParam.StartPoint.XWhole : LineParam.EndPoint.XWhole, (LineParam.StartPoint.YWhole > LineParam.EndPoint.YWhole) ? LineParam.StartPoint.YWhole : LineParam.EndPoint.YWhole);
	}

	public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
	{
		LXDEntity lXDEntity = new LXDEntity(CommonEnums.eShape.Point);
		lXDEntity.AddCordinate(ShapeParam.Points[1]);
		list.Add(lXDEntity);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		return LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint);
	}

	private static UnitPoint smethod_0(ICanvas icanvas_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		UnitPoint unitPoint = LineHelper.LineMidpoint(unitPoint_0, unitPoint_1);
		double hitWidth = icanvas_0.CoOrdinateSys.GetHitWidth();
		if (!CircleHelper.CircleHitPoint(unitPoint, hitWidth, unitPoint_2))
		{
			return UnitPoint.Empty;
		}
		return unitPoint;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		List<EndPointsInfo> list = new List<EndPointsInfo>();
		list.Add(new EndPointsInfo(LineParam.StartPoint, LineParam.EndPoint, ObjectType));
		return list;
	}

	public override EntityObject GetNetDXFEntity()
	{
		string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
		var line = DxfGeometry.CreateLine(LineParam.StartPoint, LineParam.EndPoint);
		line.Color = new AciColor(OperationMode.ToColorCode());
		line.SetDxfComment(markgroupIdInCommentFormat);
		return line;
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		if (snapPointSettings.VertexSnapPointEnable)
		{
			list.Add(new VertextSnapPoint(canvas, this, LineParam.StartPoint));
			list.Add(new VertextSnapPoint(canvas, this, LineParam.EndPoint));
		}
		if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
		{
			if (snapPointSettings.MidPointSnapPointEnable)
			{
				list.Add(new MidPointSnapPoint(canvas, this, LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint)));
			}
			if (snapPointSettings.SnapPointEnable)
			{
				if (snapPointSettings.PerpendicularSnapPointEnable)
				{
					UnitPoint unitPoint = SnapPointHelper.smethod_2(canvas, newDrawingObject, this, mousePoint);
					if (unitPoint != UnitPoint.Empty)
					{
						list.Add(new PerpendicularSnapPoint(canvas, this, unitPoint));
					}
				}
				if (snapPointSettings.NearestSnapPointEnable)
				{
					UnitPoint unitPoint2 = SnapPointHelper.smethod_4(canvas, newDrawingObject, this, mousePoint);
					if (unitPoint2 != UnitPoint.Empty)
					{
						list.Add(new NearestSnapPoint(canvas, this, unitPoint2));
					}
				}
				if (snapPointSettings.IntersectSnapPointEnable && canvas.DataModel.ActiveDrawingObjects.Count >= 2)
				{
					list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
				}
			}
		}
		else if (snapPointSettings.MidPointSnapPointEnable)
		{
			VertextSnapPoint item = new VertextSnapPoint(canvas, this, LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint));
			list.Add(item);
		}
		return list;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		list.Add(new VertextSnapPoint(canvas, this, LineParam.StartPoint));
		list.Add(new VertextSnapPoint(canvas, this, LineParam.EndPoint));
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
		list = new List<ISnapPoint>();
		VertextSnapPoint item = new VertextSnapPoint(canvas, this, LineHelper.LineMidpoint(LineParam.StartPoint, LineParam.EndPoint));
		list.Add(item);
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
	}
}
