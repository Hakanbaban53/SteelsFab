using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam;

public class PolyBezierCurve : IDrawObject
{
	public PolyBezierCurveParameter PolybezierCurveParam => (PolyBezierCurveParameter)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.PolyBezierCurve;

	public override int MaxDrawingPoints => -1;

	private PolyBezierCurve(PolyBezierCurveParameter shapeParam)
	{
		ShapeParam = new PolyBezierCurveParameter(shapeParam);
	}

	private PolyBezierCurve(UnitPoint[] unitPoint_0)
	{
		ShapeParam = new PolyBezierCurveParameter(unitPoint_0);
	}

	public static PolyBezierCurve GetPolyBezierCurve(PolyBezierCurveParameter shapeParam)
	{
		return new PolyBezierCurve(shapeParam);
	}

	public static PolyBezierCurve GetPolyBezierCurve(UnitPoint[] unitPoint_0)
	{
		return new PolyBezierCurve(unitPoint_0);
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		return GetPolyBezierCurve(PolybezierCurveParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.Continue;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (PolybezierCurveParam.PolyBezierPoints.Count >= 2)
		{
			System.Windows.Point drawingPoint = PolybezierCurveParam.PolyBezierPoints[0].DrawingPoint;
			for (int i = 1; i < PolybezierCurveParam.PolyBezierPoints.Count - 3; i += 3)
			{
				Display.DrawBezierCurve(drawingPoint, PolybezierCurveParam.PolyBezierPoints[i].DrawingPoint, PolybezierCurveParam.PolyBezierPoints[i + 1].DrawingPoint, PolybezierCurveParam.PolyBezierPoints[i + 2].DrawingPoint, colorType);
				drawingPoint = PolybezierCurveParam.PolyBezierPoints[i + 2].DrawingPoint;
			}
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		if (PolybezierCurveParam.PolyBezierPoints.Count >= 2)
		{
			System.Windows.Point drawingPoint = PolybezierCurveParam.PolyBezierPoints[0].DrawingPoint;
			int num = PolybezierCurveParam.PolyBezierPoints.Count - 3;
			for (int i = 1; i < num; i += 3)
			{
				Display.QuickDrawBezier(drawingPoint, PolybezierCurveParam.PolyBezierPoints[i].DrawingPoint, PolybezierCurveParam.PolyBezierPoints[i + 1].DrawingPoint, PolybezierCurveParam.PolyBezierPoints[i + 2].DrawingPoint);
				drawingPoint = PolybezierCurveParam.PolyBezierPoints[i + 2].DrawingPoint;
			}
		}
	}

	public override string GetInfoAsString()
	{
		string text = "PolyBezierCurve:";
		for (int i = 0; i < PolybezierCurveParam.PolyBezierPoints.Count; i++)
		{
			text += string.Format(" Point" + i + "= {0},{1}", PolybezierCurveParam.PolyBezierPoints[i].X, PolybezierCurveParam.PolyBezierPoints[i].Y);
		}
		return text;
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(PolybezierCurveParam.Points);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(PolybezierCurveParam.Points);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		int num = 0;
		while (true)
		{
			if (num < PolybezierCurveParam.PolyBezierPoints.Count)
			{
				if (CircleHelper.CircleHitPoint(PolybezierCurveParam.PolyBezierPoints[num], canvas.CoOrdinateSys.GetHitWidth(), point))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		int num = 0;
		while (true)
		{
			if (num < PolybezierCurveParam.PolyBezierPoints.Count)
			{
				if (CircleHelper.CircleHitPoint(PolybezierCurveParam.PolyBezierPoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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

	public override UnitPoint GetCenterPoint()
	{
		throw new NotImplementedException();
	}

	public override Entity GetDXFEntity()
	{
		throw new NotImplementedException();
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		throw new NotImplementedException();
	}

	public override void OnKeyDown(ICanvas canvas, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			IsSelected = false;
			PolybezierCurveParam.PolyBezierPoints.RemoveAt(PolybezierCurveParam.PolyBezierPoints.Count - 1);
			canvas.DataModel.AddObject(this);
		}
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
		throw new NotImplementedException();
	}
}
