using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFCanvas;

public class WPFPreviewCanvas : WPFCommonCanvas
{
	private ScaleTransform scaleTransform_0;

	private TranslateTransform translateTransform_0 = new TranslateTransform();

	private UnitPoint unitPoint_1 = new UnitPoint(0.0, 0.0);

	[CompilerGenerated]
	private RectangleF rectangleF_2;

	[CompilerGenerated]
	private bool bool_6;

	[CompilerGenerated]
	private bool bool_7;

	[CompilerGenerated]
	private List<TextMarkTool> list_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.Preview;

	private RectangleF sheetRectangle
	{
		[CompilerGenerated]
		get
		{
			return rectangleF_2;
		}
		[CompilerGenerated]
		set
		{
			rectangleF_2 = value;
		}
	}

	private bool isFillCamShapes
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	private bool isDrawSheet
	{
		[CompilerGenerated]
		get
		{
			return bool_7;
		}
		[CompilerGenerated]
		set
		{
			bool_7 = value;
		}
	}

	public List<TextMarkTool> RemanantMarkingTexts
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public void SetUpCanvas(RectangleF rectangleF_3, bool bool_8, bool bool_9, CommonEnums.SheetPosition sheetPosition_0)
	{
		sheetRectangle = rectangleF_3;
		RectangleF rectangleF = rectangleF_3;
		if (sheetPosition_0 == CommonEnums.SheetPosition.Type2)
		{
			rectangleF = new RectangleF(rectangleF.Left, rectangleF.Top, rectangleF.Height, rectangleF.Width);
		}
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF);
		UnitPoint unitPoint2 = new UnitPoint(ActualWidth / 2.0, ActualHeight / 2.0);
		double val = ActualWidth / rectangleF.Width;
		double val2 = ActualHeight / rectangleF.Height;
		double num = Math.Min(val2, val);
		UnitPoint unitPoint3 = new UnitPoint(unitPoint.X * num, unitPoint.Y * num);
		if (sheetPosition_0 == CommonEnums.SheetPosition.Type2)
		{
			unitPoint3 = new UnitPoint(unitPoint.Y * num, unitPoint.X * num);
		}
		UnitPoint unitPoint4 = (unitPoint_1 = unitPoint2 - unitPoint3);
		scaleTransform_0 = new ScaleTransform(num, num);
		translateTransform_0 = new TranslateTransform(unitPoint4.X, ActualHeight - unitPoint4.Y);
		RotateTransform rotateTransformForSheetPosition = SheetHelper.GetRotateTransformForSheetPosition(sheetPosition_0);
		rotateTransformForSheetPosition.CenterX = unitPoint2.X;
		rotateTransformForSheetPosition.CenterY = unitPoint2.Y;
		TransformGroup transformGroup = new TransformGroup();
		transformGroup.Children.Add(translateTransform_0);
		transformGroup.Children.Add(rotateTransformForSheetPosition);
		RenderTransform = transformGroup;
		isFillCamShapes = bool_9;
		isDrawSheet = bool_8;
	}

	public new UnitPoint GetMousePoint(MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		PointF mousePoint = base.GetMousePoint(mouseButtonEventArgs_0);
		return MCoOrdinateSystem.ToUnit(new UnitPoint(mousePoint));
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		lock (this)
		{
			base.OnRender(drawingContext);
			if (scaleTransform_0 == null || translateTransform_0 == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
			{
				return;
			}
			using var screenColors = Display.UseScreenColors(Configuration.GetConfiguration());
			Display.SetDrawingContext(ref drawingContext);
			Display.CurrentTransform = scaleTransform_0;
			if (isDrawSheet)
			{
				Display.DrawRectangle(sheetRectangle.Left, 0.0 - sheetRectangle.Bottom, sheetRectangle.Width, sheetRectangle.Height, Colors.Black, 1.0);
			}
			DataModel.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			bool flag = Display.IsFillCamShapes;
			Display.IsFillCamShapes = isFillCamShapes;
			DrawLayersAndObjects();
			Display.IsFillCamShapes = flag;
			if (!RemanantMarkingTexts.IsNullOrEmpty())
			{
				foreach (TextMarkTool remanantMarkingText in RemanantMarkingTexts)
				{
					if (!(remanantMarkingText.CloneDrawingObjectWithSameId() is TextMarkTool textMarkTool))
					{
						continue;
					}
					textMarkTool.IsSelected = false;
					foreach (CloseShapeTool textMarkCloseShape in textMarkTool.TextMarkToolParam.TextMarkCloseShapes)
					{
						textMarkCloseShape.IsSelected = false;
						textMarkCloseShape.Draw(this);
					}
				}
			}
			Display.CurrentTransform = null;
		}
	}

	[CompilerGenerated]
	private static void smethod_23(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}
}
