using System;
using System.Collections.Generic;
using System.IO;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam;

public class BezierCurve : IDrawObject
{
	public BezierCurveParameter BezierCurveParam => (BezierCurveParameter)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.BezierCurve;

	public override int MaxDrawingPoints => 5;

	public BezierCurve(BezierCurveParameter bezierCurveparam)
	{
		ShapeParam = new BezierCurveParameter(bezierCurveparam);
	}

	public BezierCurve(UnitPoint unitPoint_0)
	{
		ShapeParam = new BezierCurveParameter(unitPoint_0, UnitPoint.Empty, UnitPoint.Empty, UnitPoint.Empty);
	}

	public static BezierCurve GetBezierCurve(BezierCurveParameter bezierCurveParam)
	{
		return new BezierCurve(bezierCurveParam);
	}

	public static BezierCurve GetBezierCurve(UnitPoint unitPoint_0)
	{
		return new BezierCurve(unitPoint_0);
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		List<EndPointsInfo> list = new List<EndPointsInfo>();
		list.Add(new EndPointsInfo(BezierCurveParam.StartPoint, BezierCurveParam.EndPoint, CommonEnums.eShape.BezierCurve));
		return list;
	}

	protected override IDrawObject CloneMembers()
	{
		throw new NotImplementedException();
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		if (PointToDraw < 4)
		{
			return CommonEnums.eDrawObjectMouseDown.Continue;
		}
		return CommonEnums.eDrawObjectMouseDown.Done;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		Display.DrawBezierCurve(BezierCurveParam.StartPoint.DrawingPoint, BezierCurveParam.ControlPoint1.DrawingPoint, BezierCurveParam.ControlPoint2.DrawingPoint, BezierCurveParam.EndPoint.DrawingPoint, colorType);
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		Display.QuickDrawBezier(BezierCurveParam.StartPoint.DrawingPoint, BezierCurveParam.ControlPoint1.DrawingPoint, BezierCurveParam.ControlPoint2.DrawingPoint, BezierCurveParam.EndPoint.DrawingPoint);
	}

	public override string GetInfoAsString()
	{
		return $"BezierCurve : StartPoint= {(float)BezierCurveParam.StartPoint.X},{(float)BezierCurveParam.StartPoint.Y} | EndPoint= {(float)BezierCurveParam.EndPoint.X},{(float)BezierCurveParam.EndPoint.Y} | Control Point1= {BezierCurveParam.ControlPoint1.X},{BezierCurveParam.ControlPoint1.Y} | Control Point2= {BezierCurveParam.ControlPoint2.X},{BezierCurveParam.ControlPoint2.Y}";
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(BezierCurveParam.Points);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return HitUtil.IsPointOnBezierCurve(BezierCurveParam.StartPoint, BezierCurveParam.ControlPoint1, BezierCurveParam.ControlPoint2, BezierCurveParam.EndPoint, point, canvas.CoOrdinateSys.GetHitWidth());
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		if (CircleHelper.PointInPoint(BezierCurveParam.StartPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
		{
			PointToEdit = 0;
			return PointToEdit;
		}
		if (CircleHelper.PointInPoint(BezierCurveParam.ControlPoint1, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
		{
			PointToEdit = 1;
			return PointToEdit;
		}
		if (CircleHelper.PointInPoint(BezierCurveParam.ControlPoint2, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
		{
			PointToEdit = 2;
			return PointToEdit;
		}
		if (CircleHelper.PointInPoint(BezierCurveParam.EndPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
		{
			PointToEdit = 3;
			return PointToEdit;
		}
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
