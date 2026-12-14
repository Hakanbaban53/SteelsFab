using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;
using Av = Avalonia;
using AvMedia = Avalonia.Media;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class ImageTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1352
	{
		public UnitPoint unitPoint_0;

		public bool method_0(ISnapPoint isnapPoint_0)
		{
			return isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1353
	{
		public UnitPoint unitPoint_0;

		public bool method_0(ISnapPoint isnapPoint_0)
		{
			return isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0);
		}
	}

	public ImageParameter ImageParameter => (ImageParameter)ShapeParam;

	public override bool IsCloseShape => true;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Image;

	public override int MaxDrawingPoints => 4;

	public ImageTool(ImageParameter imageParameter_0)
	{
		ShapeParam = imageParameter_0;
	}

	public static ImageTool GetImageTool(ImageParameter imageParameter_0)
	{
		return new ImageTool(imageParameter_0);
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		return null;
	}

	public override EntityObject GetNetDXFEntity()
	{
		return null;
	}

	protected override IDrawObject CloneMembers()
	{
		return new ImageTool(ImageParameter.CloneParameter() as ImageParameter);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override void Draw(ICanvas canvas)
	{
		method_2(canvas);
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		method_2(canvas);
	}

	public override void DrawDx(RenderTargetD2D target, ICanvas canvas)
	{
		method_0(target, canvas, target.StrokeWidth);
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		method_0(target, canvas, strokeWidth);
	}

	public override void QuickDraw(ICanvas canvas)
	{
		method_2(canvas);
	}

	public override string GetInfoAsString()
	{
		return string.Format("{0}: {1}={2} | {3}={4} | {5}={6} | {7}={8}%", CustomResourceManager.GetUIMessage("IMAGE"), CustomResourceManager.GetUIMessage("NAME"), ImageParameter.FileName, CustomResourceManager.GetUIMessage("HEIGHT"), ImageParameter.FixedBoundingRectangle.Height, CustomResourceManager.GetUIMessage("WIDTH"), ImageParameter.FixedBoundingRectangle.Width, CustomResourceManager.GetUIMessage("TRANSPARENCY"), ImageParameter.Opacity.ToPercentage(2));
	}

	public override SteelsCAM.DrawingGeometry.RectangleF GetRectangle()
	{
		return ImageParameter.DisplayBoundingRectangle.GetRectangle();
	}

	public override Envelope GetEnvelope()
	{
		return ImageParameter.DisplayBoundingRectangle.GetEnvelope();
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		if (ImageParameter == null)
		{
			return false;
		}
		return RectangleHelper.IsPointInsideRectangle(ImageParameter.DisplayBoundingRectangle, point);
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		return -1;
	}

	public override UnitPoint GetCenterPoint()
	{
		return ImageParameter.DisplayBoundingRectangle.GetCenterPoint();
	}

	public override void Move(UnitPoint offSet)
	{
		ShapeParam.AddOffset(offSet);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		ImageParameter.Rotate(degree, referencePoint);
	}

	public void Scale(double double_0, double double_1)
	{
		ImageParameter.Scale(double_0, double_1);
	}

	public void Scale(UnitPoint unitPoint_0, double double_0, double double_1)
	{
		ImageParameter.Scale(unitPoint_0, double_0, double_1);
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
		return new UnitPoint(ImageParameter.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), ImageParameter.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint Maximum()
	{
		return new UnitPoint(ImageParameter.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), ImageParameter.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		if (snapPointSettings.VertexSnapPointEnable)
		{
			List<UnitPoint> list2 = ShapeParam.Points.ToList();
			for (int i = 0; i < list2.Count; i++)
			{
				UnitPoint unitPoint_0 = list2[i];
				if (!list.Exists((ISnapPoint isnapPoint_0) => isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0)))
				{
					list.Add(new VertextSnapPoint(canvas, this, unitPoint_0));
				}
			}
		}
		if (snapPointSettings.CenterSnapPointEnable)
		{
			list.Add(new CenterSnapPoint(canvas, this, ImageParameter.DisplayBoundingRectangle.GetCenterPoint()));
		}
		return list;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		List<UnitPoint> list2 = ShapeParam.Points.ToList();
		for (int i = 0; i < list2.Count; i++)
		{
			UnitPoint unitPoint_0 = list2[i];
			if (!list.Exists((ISnapPoint isnapPoint_0) => isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0)))
			{
				list.Add(new VertextSnapPoint(canvas, this, unitPoint_0));
			}
		}
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
		list = new List<ISnapPoint>();
		list.Add(new CenterSnapPoint(canvas, this, ImageParameter.DisplayBoundingRectangle.GetCenterPoint()));
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
	}

	public override void OnDeSelect()
	{
		ImageParameter.ResetOpacity();
		base.OnDeSelect();
	}

	public void ResetOpacity()
	{
		ImageParameter.ResetOpacity();
	}

	public void UpdateOpacity(double double_0)
	{
		ImageParameter.UpdateOpacity(double_0);
	}

	public void CommitOpacity()
	{
		ImageParameter.CommitOpacity();
	}

	internal void DrawRaster(AvMedia.DrawingContext context, AvMedia.IPen outline = null, bool rotate = true)
	{
		var parameter = ImageParameter;
		if (parameter?.CanvasImage is not { } bitmap)
			return;

		var rectangle = parameter.FixedBoundingRectangle;
		var bounds = new Av.Rect(rectangle.X, -rectangle.Bottom, rectangle.Width, rectangle.Height);
		if (bounds.Width <= 0 || bounds.Height <= 0)
			return;
		var angle = parameter.RotationAngle;
		var rotation = rotate && !double.IsNaN(angle)
			? Av.Matrix.CreateRotation(ConversionHelper.DegressToRadians(angle),
				CanvasContour.ToContourPoint(parameter.DisplayBoundingRectangle.GetCenterPoint()))
			: Av.Matrix.Identity;
		using var transform = context.PushTransform(rotation);
		if (parameter.Opacity.GreaterOrEqualsInPrecision4(0.05))
		{
			var fill = new AvMedia.ImageBrush(bitmap) { Stretch = AvMedia.Stretch.Fill, Opacity = parameter.Opacity };
			context.FillRectangle(fill, bounds);
		}
		if (outline != null)
			context.DrawRectangle(outline, bounds);
	}

	private void method_0(RenderTargetD2D target, ICanvas canvas, float float_0)
	{
		if (ImageParameter?.Image == null)
		{
			return;
		}
		SetMouseHover(isTrue: false);
		var colors = target.DisplayBrush.DisplayColor;
		var outline = IsSelected || IsMouseHover ? new AvMedia.Pen(colors.GetBrush(colors.SelectedObjectColor), float_0) : null;
		var drawing = new AvMedia.DrawingGroup();
		using (var context = drawing.Open())
			DrawRaster(context, outline);
		target.DrawAvaloniaLayer(drawing, float_0);
		if (outline != null)
			method_1(target, canvas);
	}

	private void method_1(RenderTargetD2D target, ICanvas canvas)
	{
		if (canvas.Type != CommonEnums.CanvasType.CAD)
		{
			return;
		}
		WPFCadCanvas wPFCadCanvas = canvas as WPFCadCanvas;
		if (!CanDrawCADSnapPoints(wPFCadCanvas) || !CanDrawCADSnapPointsForCurrentObject() || !wPFCadCanvas.CanDrawNonCalculativeSnapPoints(this))
		{
			return;
		}
		List<ISnapPoint> snapPoints = GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, canvas.ConfigurationSettings.SnapPointSettings, wPFCadCanvas.MousePoint, wPFCadCanvas.NewDrawingObject);
		if (snapPoints.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < snapPoints.Count; i++)
		{
			if (snapPoints[i] != null)
			{
				if (wPFCadCanvas.SnapPoint != null && snapPoints[i].SnapPoint.EqualsInPrecision4(wPFCadCanvas.SnapPoint.SnapPoint))
				{
					snapPoints[i].IsAcquired = wPFCadCanvas.SnapPoint.IsAcquired;
				}
				SteelsCAM.CadCam.Directx2D.Display.DrawSnapPoint(target, snapPoints[i]);
			}
		}
	}

	private void method_2(ICanvas icanvas_0)
	{
		if (ImageParameter == null)
		{
			return;
		}
		SetMouseHover(isTrue: false);
		if (icanvas_0 is WPFCadCanvas && !IsSelected && !IsMouseHover)
		{
			SetMouseHover(ShapeFinder.smethod_21(icanvas_0, this, (icanvas_0 as WPFCadCanvas).MousePoint));
		}
		ImageParameter imageParameter = ImageParameter;
		if (imageParameter.Opacity.GreaterOrEqualsInPrecision4(0.05))
		{
			SteelsCAM.CadCam.WPFCanvas.Display.DrawImage(imageParameter.Image, imageParameter.FixedBoundingRectangle.X, 0.0 - imageParameter.FixedBoundingRectangle.Bottom, imageParameter.FixedBoundingRectangle.Width, imageParameter.FixedBoundingRectangle.Height, imageParameter.Opacity, method_4());
		}
		if (IsSelected || IsMouseHover)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.DrawRectangle(imageParameter.DisplayBoundingRectangle.ShapeParam.Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList(), CommonEnums.eDrawingColorType.SelectedObjectColor);
			method_3(icanvas_0);
		}
	}

	private void method_3(ICanvas icanvas_0)
	{
		if (!(icanvas_0 is WPFCadCanvas))
		{
			return;
		}
		WPFCadCanvas wPFCadCanvas = icanvas_0 as WPFCadCanvas;
		if (!CanDrawCADSnapPoints(wPFCadCanvas) || !CanDrawCADSnapPointsForCurrentObject() || !wPFCadCanvas.CanDrawNonCalculativeSnapPoints(this))
		{
			return;
		}
		List<ISnapPoint> snapPoints = GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, icanvas_0, icanvas_0.ConfigurationSettings.SnapPointSettings, wPFCadCanvas.MousePoint, wPFCadCanvas.NewDrawingObject);
		if (snapPoints.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < snapPoints.Count; i++)
		{
			if (snapPoints[i] != null)
			{
				if (wPFCadCanvas.SnapPoint != null && snapPoints[i].SnapPoint.EqualsInPrecision4(wPFCadCanvas.SnapPoint.SnapPoint))
				{
					snapPoints[i].IsAcquired = wPFCadCanvas.SnapPoint.IsAcquired;
				}
				snapPoints[i].DrawGeometry(icanvas_0);
			}
		}
	}

	private TransformGroup method_4()
	{
		if (double.IsNaN(ImageParameter.RotationAngle))
		{
			return null;
		}
		System.Windows.Point gparam_ = ImageParameter.DisplayBoundingRectangle.GetCenterPoint().DrawingPoint;
		if (SteelsCAM.CadCam.WPFCanvas.Display.CurrentTransform != null)
		{
			gparam_ = SteelsCAM.CadCam.WPFCanvas.Display.GetTransformedPoint(gparam_);
		}
		TransformGroup transformGroup = new TransformGroup();
		transformGroup.Children = new TransformCollection
		{
			new RotateTransform(ImageParameter.RotationAngle, gparam_.X, gparam_.Y)
		};
		return transformGroup;
	}

	[CompilerGenerated]
	private static double smethod_0(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_1(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_2(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_3(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_4(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}
}
