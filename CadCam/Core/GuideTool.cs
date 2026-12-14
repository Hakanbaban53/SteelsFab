using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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
public class GuideTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1377
	{
		public CommonEnums.eShape eShape_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.ObjectType == eShape_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1378
	{
		public WPFCommonCanvas wpfcommonCanvas_0;

		public CommonEnums.eShape eShape_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			wpfcommonCanvas_0.DataModel.TemporaryLayer.DeleteGuideObject(idrawObject_0);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.ObjectType != eShape_0)
			{
				return idrawObject_0 is GuideLineTool;
			}
			return true;
		}
	}

	public GuideParameter GuideParam => (GuideParameter)ShapeParam;

	[ProtoMember(2)]
	private CommonEnums.GuideType mGuideType { get; set; }

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => method_0();

	public override int MaxDrawingPoints
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	private GuideTool(GuideParameter guideParameter_0)
	{
		mGuideType = guideParameter_0.GuideType;
		ShapeParam = new GuideParameter(guideParameter_0);
	}

	public static bool IsExistOnCanvas(WPFCommonCanvas wpfcommonCanvas_0, CommonEnums.eShape eShape_0)
	{
		if (wpfcommonCanvas_0.DataModel.TemporaryLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == eShape_0).FirstOrDefault() == null)
		{
			return false;
		}
		return true;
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
		throw new NotImplementedException();
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (GuideParam.GuideObjects == null)
		{
			return;
		}
		foreach (IDrawObject guideObject in GuideParam.GuideObjects)
		{
			if (guideObject is CAMShapeTool)
			{
				CAMShapeTool cAMShapeTool = guideObject as CAMShapeTool;
				SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometryWithOpacity(cAMShapeTool.CloseShapesGeometry, CommonEnums.eDrawingColorType.DrawingColor, cAMShapeTool.DrawingFillColor);
			}
			else if (guideObject is CloseShapeTool)
			{
				CloseShapeTool closeShapeTool = guideObject as CloseShapeTool;
				SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometryWithOpacity(closeShapeTool.CloseShapeGeometry, CommonEnums.eDrawingColorType.DrawingColor, "Yellow");
			}
			else
			{
				guideObject?.DrawShape(CommonEnums.eDrawingColorType.DrawingColor, canvas);
			}
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		if (GuideParam.GuideObjects == null)
			return;

		var pen = new Avalonia.Media.Pen(lineBrush, strokeWidth);
		var fill = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(((Avalonia.Media.ISolidColorBrush)lineBrush).Color, 0.5);
		foreach (IDrawObject guideObject in GuideParam.GuideObjects)
		{
			if (guideObject is not (CAMShapeTool or CloseShapeTool))
			{
				guideObject?.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
				continue;
			}
			if (CanvasContour.CreateGeometry(guideObject) is not { } geometry)
				continue;
			target.DrawAvaloniaLayer(CanvasOperationPaths.IncludeStrokeBounds(null, geometry, strokeWidth), context =>
			{
				context.DrawGeometry(null, pen, geometry);
				context.DrawGeometry(fill, null, geometry);
			}, Avalonia.Media.EdgeMode.Antialias);
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		foreach (IDrawObject guideObject in GuideParam.GuideObjects)
		{
			guideObject.QuickDrawShape(canvas);
		}
	}

	public override string GetInfoAsString()
	{
		return string.Empty;
	}

	public override RectangleF GetRectangle()
	{
		return RectangleHelper.GetFullBoundingRectangle(GuideParam.GuideObjects);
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
		return UnitPoint.Empty;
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
		return null;
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		return UnitPoint.Empty;
	}

	public override UnitPoint Minimum()
	{
		return UnitPoint.Empty;
	}

	public override UnitPoint Maximum()
	{
		return UnitPoint.Empty;
	}

	public static GuideTool GetGuide(GuideParameter guideParameter_0)
	{
		return new GuideTool(guideParameter_0);
	}

	public static void RemoveGuideFromCanvas(WPFCommonCanvas wpfcommonCanvas_0, CommonEnums.eShape eShape_0)
	{
		wpfcommonCanvas_0.DataModel.TemporaryLayer.GuideObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == eShape_0 || idrawObject_0 is GuideLineTool).ToList().ForEach((IDrawObject idrawObject_0) =>
		{
			wpfcommonCanvas_0.DataModel.TemporaryLayer.DeleteGuideObject(idrawObject_0);
		});
	}

	public static void RemoveGuideFromCanvas(WPFCommonCanvas wpfcommonCanvas_0, GuideTool guideTool_0)
	{
		if (guideTool_0 != null)
		{
			wpfcommonCanvas_0.DataModel.TemporaryLayer.DeleteGuideObject(guideTool_0);
		}
	}

	private CommonEnums.eShape method_0()
	{
		CommonEnums.eShape result = CommonEnums.eShape.CommonCutGuide;
		switch (mGuideType)
		{
		case CommonEnums.GuideType.CommonCutGuide:
			result = CommonEnums.eShape.CommonCutGuide;
			break;
		case CommonEnums.GuideType.CommonCutLeadGuide:
			result = CommonEnums.eShape.CommonCutLeadGuide;
			break;
		case CommonEnums.GuideType.CommonCutLeadDirectionGuide:
			result = CommonEnums.eShape.CommonCutLeadDirectionGuide;
			break;
		}
		return result;
	}
}
