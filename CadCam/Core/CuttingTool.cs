using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract]
public class CuttingTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class2458
	{
		public UnitPoint[] points;

		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		private static Converter<UnitPoint, System.Windows.Point> converter_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			points = closeShapeTool_0.GetPolylinePoints(isAllPoints: true);
			Display.FillPolygon(Array.ConvertAll(points, (UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), eDrawingColorType_0);
		}

		private static System.Windows.Point smethod_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.DrawingPoint;
		}
	}

	[CompilerGenerated]
	private sealed class Class2459
	{
		public UnitPoint[] points;

		private static Converter<UnitPoint, System.Windows.Point> converter_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			points = closeShapeTool_0.GetPolylinePoints(isAllPoints: true);
			Display.FillPolygon(Array.ConvertAll(points, (UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), CommonEnums.eDrawingColorType.DrawingColor);
		}

		private static System.Windows.Point smethod_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.DrawingPoint;
		}
	}

	[ProtoMember(1)]
	private bool mIsValidCuttingToolShape = true;

	[ProtoMember(2)]
	private Color mFillColor;

	[ProtoMember(3)]
	private Color mIdleColor = Color.Gray;

	[ProtoMember(4)]
	private Color mMovingColor = Color.Yellow;

	[ProtoMember(5)]
	private Color mCuttingColor = Color.Red;

	[ProtoMember(6)]
	private double halfWidth;

	public CuttingToolParameter CuttingToolParam
	{
		get
		{
			if (ShapeParam == null)
			{
				ShapeParam = new CuttingToolParameter();
			}
			return (CuttingToolParameter)ShapeParam;
		}
	}

	[ProtoMember(7)]
	public bool AlignCenter { get; set; }

	public bool IsValidCuttingToolShape
	{
		get
		{
			return mIsValidCuttingToolShape;
		}
		set
		{
			mIsValidCuttingToolShape = value;
		}
	}

	public Color FillColor
	{
		get
		{
			return mFillColor;
		}
		set
		{
			mFillColor = value;
		}
	}

	public Color IdleColor
	{
		get
		{
			return mIdleColor;
		}
		set
		{
			mIdleColor = value;
		}
	}

	public Color MovingColor
	{
		get
		{
			return mMovingColor;
		}
		set
		{
			mMovingColor = value;
		}
	}

	public Color CuttingColor
	{
		get
		{
			return mCuttingColor;
		}
		set
		{
			mCuttingColor = value;
		}
	}

	public double HalfWidth
	{
		get
		{
			if (halfWidth == 0.0)
			{
				halfWidth = method_0();
			}
			return halfWidth;
		}
	}

	public override bool IsCloseShape => true;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.CuttingTool;

	public override int MaxDrawingPoints => -1;

	public CuttingTool()
	{
	}

	public CuttingTool(CAMShapeTool camshapeTool_0)
	{
		CuttingToolParam.CAMShape = camshapeTool_0;
		FillColor = IdleColor;
	}

	public static CuttingTool GetCuttingTool(CuttingToolParameter cuttingToolParameter_0)
	{
		return new CuttingTool(cuttingToolParameter_0.CAMShape);
	}

	protected override IDrawObject CloneMembers()
	{
		CuttingTool cuttingTool = new CuttingTool();
		cuttingTool.FillColor = IdleColor;
		cuttingTool.CuttingToolParam.CAMShape = (CAMShapeTool)CuttingToolParam.CAMShape.Clone();
		cuttingTool.ShowNodePoint = ShowNodePoint;
		return cuttingTool;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.Done;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		UnitPoint[] points = CuttingToolParam.CAMShape.CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true);
		Display.FillPolygon(Array.ConvertAll(points, (UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), colorType);
		CuttingToolParam.CAMShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			points = closeShapeTool_0.GetPolylinePoints(isAllPoints: true);
			Display.FillPolygon(Array.ConvertAll(points, (UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), colorType);
		});
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		UnitPoint[] points = CuttingToolParam.CAMShape.CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true);
		Display.FillPolygon(Array.ConvertAll(points, (UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), CommonEnums.eDrawingColorType.DrawingColor);
		CuttingToolParam.CAMShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			points = closeShapeTool_0.GetPolylinePoints(isAllPoints: true);
			Display.FillPolygon(Array.ConvertAll(points, (UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), CommonEnums.eDrawingColorType.DrawingColor);
		});
	}

	public override string GetInfoAsString()
	{
		return "Cutting tool shape.";
	}

	public override SteelsCAM.DrawingGeometry.RectangleF GetRectangle()
	{
		SteelsCAM.DrawingGeometry.RectangleF boundingRectWOThreshold = GetBoundingRectWOThreshold();
		boundingRectWOThreshold.Inflate(2.0, 2.0);
		return boundingRectWOThreshold;
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(CuttingToolParam.CAMShape.GetPolylinePoints(isAllPoints: true));
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return CuttingToolParam.CAMShape.GetPointInShape(canvas, point);
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint PointToCheck)
	{
		return CuttingToolParam.CAMShape.IsHitPoint(canvas, PointToCheck);
	}

	public override UnitPoint GetCenterPoint()
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public override Entity GetDXFEntity()
	{
		return null;
	}

	public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		CuttingToolParam.CAMShape.GetGCodeEntity(sr);
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return CuttingToolParam.CAMShape.GetPolylinePoints(isAllPoints);
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return CuttingToolParam.CAMShape.GetPolyLinePointsForDirection();
	}

	public bool IsIntersectWith(CuttingTool cuttingTool_0)
	{
		return CuttingToolParam.CAMShape.IsIntersectWith(cuttingTool_0.CuttingToolParam.CAMShape);
	}

	public double GetMinimumAxisDistance()
	{
		return CuttingToolParam.CAMShape.GetMinimumAxisDistance();
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public override SteelsCAM.DrawingGeometry.RectangleF GetBoundingRectWOThreshold()
	{
		return ScreenUtils.GetRect(CuttingToolParam.CAMShape.GetPolylinePoints(isAllPoints: true));
	}

	public override UnitPoint Minimum()
	{
		throw new NotImplementedException();
	}

	public override UnitPoint Maximum()
	{
		throw new NotImplementedException();
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	public override void Move(UnitPoint offSet)
	{
		if (AlignCenter)
		{
			offSet.X -= HalfWidth;
		}
		base.Move(offSet);
	}

	private double method_0()
	{
		return GetRectangle().Width / 4.0;
	}

	public override EntityObject GetNetDXFEntity()
	{
		return null;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_0(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_1(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}
}
