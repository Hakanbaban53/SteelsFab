using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows;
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
[ProtoContract(SkipConstructor = true)]
public class PointTool : IDrawObject
{
	private double pointRadius = Configuration.GetConfiguration().PointRadius;

	private bool isPointAsLine;

	public PointParameter PointParam => (PointParameter)ShapeParam;

	public override bool IsCloseShape => true;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Point;

	public override int MaxDrawingPoints => 1;

	public PointTool(PointParameter pointParameter_0)
	{
		isPointAsLine = pointRadius <= CommonConstants.MMScan * 0.3;
		ShapeParam = new PointParameter(pointParameter_0);
	}

	public static PointTool GetPoint(PointParameter pointParameter_0)
	{
		return new PointTool(pointParameter_0);
	}

	public IDrawObject GetIDrawForCAM()
	{
		CommonEnums.eOperationMode mode = OperationMode.Mode;
		IDrawObject drawObject = ((!isPointAsLine) ? ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(PointParam.Point, pointRadius)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(PointParam.Point.XWhole - pointRadius, PointParam.Point.YWhole), new UnitPoint(PointParam.Point.XWhole + pointRadius, PointParam.Point.YWhole))));
		drawObject.ObjectTypePresentingFor = CommonEnums.eShape.Point;
		drawObject.OperationMode.Mode = mode;
		return drawObject;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		return new PointTool(PointParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (isPointAsLine)
		{
			UnitPoint unitPoint = new UnitPoint(PointParam.Point.XWhole - pointRadius, PointParam.Point.YWhole);
			UnitPoint unitPoint2 = new UnitPoint(PointParam.Point.XWhole + pointRadius, PointParam.Point.YWhole);
			SteelsCAM.CadCam.WPFCanvas.Display.DrawLine(unitPoint.DrawingPoint, unitPoint2.DrawingPoint, colorType);
		}
		else
		{
			Vector vector = PointParam.Point.DrawingPoint - new System.Windows.Point(pointRadius, pointRadius);
			double num = pointRadius * 2.0;
			SteelsCAM.CadCam.WPFCanvas.Display.FillRoundRectangle(new Rect(vector.X, vector.Y, num, num), pointRadius, bool_2: false, colorType);
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		if (isPointAsLine)
		{
			UnitPoint unitPoint_ = new UnitPoint(PointParam.Point.XWhole - pointRadius, PointParam.Point.YWhole);
			UnitPoint unitPoint_2 = new UnitPoint(PointParam.Point.XWhole + pointRadius, PointParam.Point.YWhole);
			SteelsCAM.CadCam.Directx2D.Display.Instance.DrawLine(target, lineBrush, strokeStyle, strokeWidth, unitPoint_, unitPoint_2);
			return;
		}
		var center = CanvasContour.ToContourPoint(PointParam.Point);
		var bounds = new Avalonia.Rect(center.X - pointRadius, center.Y - pointRadius, pointRadius * 2, pointRadius * 2);
		target.DrawAvaloniaLayer(bounds,
			context => context.DrawEllipse(lineBrush, null, center, pointRadius, pointRadius), Avalonia.Media.EdgeMode.Antialias);
	}

	public override string GetInfoAsString()
	{
		return string.Format("{0}: X= {1} ,Y= {2}", CustomResourceManager.GetUIMessage("POINT"), PointParam.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PointParam.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
	}

	public override SteelsCAM.DrawingGeometry.RectangleF GetRectangle()
	{
		return new SteelsCAM.DrawingGeometry.RectangleF(PointParam.X, PointParam.Y, 0.0, 0.0);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_1(PointParam.Point, pointRadius, pointRadius);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return CircleHelper.CircleHitPoint(PointParam.Point, pointRadius, point);
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		if (CircleHelper.CircleHitPoint(ShapeParam.Points[0], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
		{
			return 0;
		}
		return -1;
	}

	public override UnitPoint GetCenterPoint()
	{
		return PointParam.Point;
	}

	public override Entity GetDXFEntity()
	{
		return new DXFLibrary.Point("0", PointParam.X, PointParam.Y, PointParam.Thickness, OperationMode.ToColorCode());
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		sr.Write("G01 X" + Math.Round(ShapeParam.Points[0].X, 1) + " Y" + Math.Round(ShapeParam.Points[0].Y, 1) + " \n");
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return PointParam.Points;
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		return PointParam.Point;
	}

	public override UnitPoint Minimum()
	{
		return PointParam.Point;
	}

	public override UnitPoint Maximum()
	{
		return PointParam.Point;
	}

	public override EntityObject GetNetDXFEntity()
	{
		netDxf.Entities.Point point = new netDxf.Entities.Point(new netDxf.Vector2(PointParam.X, PointParam.Y));
		point.Color = new AciColor(OperationMode.ToColorCode());
		point.Thickness = PointParam.Thickness;
		return point;
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		if (snapPointSettings.NodeSnapPointEnable)
		{
			if (snapPointMode == CommonEnums.SnapPointMode.NonCalculative)
			{
				list.Add(new VertextSnapPoint(canvas, this, PointParam.Point));
			}
			else
			{
				list.Add(new Class1419(canvas, this, PointParam.Point));
			}
		}
		return list;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		list.Add(new VertextSnapPoint(canvas, this, PointParam.Point));
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.NodeSnapPoint, list);
	}
}
