using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class TextMarkTool : IDrawObject
{
	public TextMarkParameters TextMarkToolParam => (TextMarkParameters)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.TextMark;

	public override int MaxDrawingPoints => -1;

	private TextMarkTool(TextMarkParameters textMarkParameters_0)
	{
		ShapeParam = textMarkParameters_0;
	}

	public static TextMarkTool GetTextmarkShape(TextMarkParameters textMarkParameters_0)
	{
		return new TextMarkTool(textMarkParameters_0);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		if (TextMarkToolParam == null || TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
		{
			return;
		}
		foreach (CloseShapeTool textMarkCloseShape in TextMarkToolParam.TextMarkCloseShapes)
		{
			textMarkCloseShape.RotateShape(degree, referencePoint);
			textMarkCloseShape.UpdateMeasurementsAndLocation();
		}
	}

	public override void Move(UnitPoint offSet)
	{
		if (TextMarkToolParam == null || TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
		{
			return;
		}
		foreach (CloseShapeTool textMarkCloseShape in TextMarkToolParam.TextMarkCloseShapes)
		{
			if (!offSet.IsEmpty)
			{
				textMarkCloseShape.Move(offSet);
			}
			textMarkCloseShape.UpdateMeasurementsAndLocation();
		}
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	public override EntityObject GetNetDXFEntity()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		IShapeParameter shapeParameter = ShapeParam.CloneParameter();
		return new TextMarkTool(shapeParameter as TextMarkParameters);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override string GetInfoAsString()
	{
		throw new NotImplementedException();
	}

	public override RectangleF GetRectangle()
	{
		return GetBoundingRectWOThreshold();
	}

	public override RectangleF GetBoundingRectWOThreshold()
	{
		RectangleF result = default;
		if (TextMarkToolParam != null && !TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
		{
			return RectangleHelper.GetBoundingRectangle(TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
		}
		return result;
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		throw new NotImplementedException();
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		throw new NotImplementedException();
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
}
