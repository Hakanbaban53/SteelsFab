using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcStockSheetImage : UserControl, IComponentConnector
{
	public static readonly DependencyProperty SheetInfoProperty = DependencyProperty.Register("SheetInfo", typeof(StockSheetInfo), typeof(UcStockSheetImage), new UIPropertyMetadata(null, smethod_0));

	public static readonly DependencyProperty ShowPartsProperty = DependencyProperty.Register("ShowParts", typeof(bool), typeof(UcStockSheetImage), new UIPropertyMetadata(true));

	public static readonly DependencyProperty ShowSheetSizeProperty = DependencyProperty.Register("ShowSheetSize", typeof(bool), typeof(UcStockSheetImage), new UIPropertyMetadata(false));

	public static readonly DependencyProperty SetSheetPositionProperty = DependencyProperty.Register("SetSheetPosition", typeof(bool), typeof(UcStockSheetImage), new UIPropertyMetadata(false));

	private readonly StockSheetPreview preview = new();

	public StockSheetInfo SheetInfo
	{
		get
		{
			return (StockSheetInfo)GetValue(SheetInfoProperty);
		}
		set
		{
			SetValue(SheetInfoProperty, value);
		}
	}

	public bool ShowParts
	{
		get
		{
			return (bool)GetValue(ShowPartsProperty);
		}
		set
		{
			SetValue(ShowPartsProperty, value);
		}
	}

	public bool ShowSheetSize
	{
		get
		{
			return (bool)GetValue(ShowSheetSizeProperty);
		}
		set
		{
			SetValue(ShowSheetSizeProperty, value);
		}
	}

	public bool SetSheetPosition
	{
		get
		{
			return (bool)GetValue(SetSheetPositionProperty);
		}
		set
		{
			SetValue(SetSheetPositionProperty, value);
		}
	}

	public List<RemnantTextMarkInfo> CloneRemnantMarkingInfolist
	{
		get => preview.CloneRemnantMarkingInfo;
		set => preview.CloneRemnantMarkingInfo = value;
	}

	public List<TextMarkTool> RemnantTextTools
	{
		get => preview.RemnantTextTools;
		set => preview.RemnantTextTools = value;
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		var preview = (UcStockSheetImage)dependencyObject_0;
		preview.RemnantTextTools = null;
		preview.CloneRemnantMarkingInfolist = null;
		preview.Invalidate();
	}

	public UcStockSheetImage()
	{
		InitializeComponent();
		Loaded += (sender, args) =>
		{
			AppTheme.Changed -= ThemeChanged;
			AppTheme.Changed += ThemeChanged;
			Invalidate();
		};
		Unloaded += (sender, args) => AppTheme.Changed -= ThemeChanged;
	}

	private void ThemeChanged(object sender, EventArgs e)
	{
		if (Dispatcher.CheckAccess())
		{
			Invalidate();
		}
		else
		{
			Dispatcher.BeginInvoke(new Action(Invalidate));
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Invalidate();
	}

	public void Invalidate()
	{
		if (SheetInfo == null || !(SheetInfo.Width > 0) || !(SheetInfo.Height > 0))
		{
			img.Source = null;
			return;
		}
		double width = SheetInfo.Width;
		double height = SheetInfo.Height;
		Size size_;
		if (Width > 0.0 && Height > 0.0)
		{
			size_ = new Size(Width, Height);
		}
		else
		{
			if (!(ActualWidth > 0.0) || !(ActualHeight > 0.0))
			{
				return;
			}
			size_ = new Size(ActualWidth, ActualHeight);
		}
		List<UsedPortionTool> usedPortions = null;
		if (SheetInfo is StockUsedSheetInfo stock && stock.UsedPortionInfo != null)
		{
			preview.LoadRemnantText(stock);
			usedPortions = StockHelper.CreateUsedPortionTools(stock);
		}
		if (ShowSheetSize)
		{
			img.Source = GetBitmapImageFromDrawObj(usedPortions, RemnantTextTools, ShowParts, size_, new Size(width, height));
			return;
		}
		var dpi = VisualTreeHelper.GetDpi(this);
		bool rotated = SetSheetPosition && Configuration.GetConfiguration().SheetPosition == CommonEnums.SheetPosition.Type2;
		try
		{
			using var bitmap = preview.Render(usedPortions, width, height, new Avalonia.Size(size_.Width, size_.Height),
				new Avalonia.Vector(dpi.PixelsPerInchX, dpi.PixelsPerInchY), rotated);
			img.Source = WPFStaticCanvas.ToWpfBitmap(bitmap);
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
			img.Source = null;
		}
	}

	public List<TextMarkTool> GetRemnantTextTools(List<RemnantTextMarkInfo> markings) => preview.GetRemnantTextTools(markings);

	public BitmapSource GetBitmapImageFromDrawObj(List<UsedPortionTool> list_2, List<TextMarkTool> list_3, bool bool_1, Size size_0, Size size_1)
	{
		Configuration configuration = Configuration.GetConfiguration();
		try
		{
			CommonEnums.SheetPosition sheetPosition = configuration.SheetPosition;
			if (!SetSheetPosition)
			{
				sheetPosition = CommonEnums.SheetPosition.Type1;
			}
			RectangleF rectangleF = new RectangleF(0.0, 0.0, size_1.Width, size_1.Height);
			RectangleF rectangleF_ = rectangleF;
			if (sheetPosition == CommonEnums.SheetPosition.Type2)
			{
				rectangleF_ = new RectangleF(0.0, 0.0, rectangleF_.Height, rectangleF_.Width);
			}
			UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_);
			UnitPoint unitPoint2 = new UnitPoint(size_0.Width / 2.0, size_0.Height / 2.0);
			double val = size_0.Width / rectangleF_.Width;
			double val2 = size_0.Height / rectangleF_.Height;
			double num = Math.Min(val2, val);
			UnitPoint unitPoint3 = new UnitPoint(unitPoint.X * num, unitPoint.Y * num);
			if (sheetPosition == CommonEnums.SheetPosition.Type2)
			{
				unitPoint3 = new UnitPoint(unitPoint.Y * num, unitPoint.X * num);
			}
			UnitPoint unitPoint4 = unitPoint2 - unitPoint3;
			ScaleTransform currentTransform = new ScaleTransform(num, num);
			TranslateTransform value = new TranslateTransform(unitPoint4.X, size_0.Height - unitPoint4.Y);
			RotateTransform rotateTransformForSheetPosition = SheetHelper.GetRotateTransformForSheetPosition(sheetPosition);
			rotateTransformForSheetPosition.CenterX = unitPoint2.X;
			rotateTransformForSheetPosition.CenterY = unitPoint2.Y;
			TransformGroup transformGroup = new TransformGroup();
			transformGroup.Children.Add(value);
			transformGroup.Children.Add(rotateTransformForSheetPosition);
		using var screenColors = Display.UseScreenColors(configuration);
		Color sheetColor = CanvasTheme.Sheet(CanvasTheme.Background(configuration));
		var outline = new Pen(new SolidColorBrush(CanvasTheme.Ink(configuration.DrawingColor, sheetColor)), 1);
			DrawingVisual drawingVisual = new DrawingVisual();
			DrawingContext drawingContext_ = drawingVisual.RenderOpen();
			Display.SetDrawingContext(ref drawingContext_);
			Display.CurrentTransform = currentTransform;
			drawingContext_.PushTransform(transformGroup);
			WPFStaticCanvas canvas = new WPFStaticCanvas();
			Rect transformedRectangle = Display.GetTransformedRectangle(new Rect(0.0, 0.0 - rectangleF.Height, rectangleF.Width, rectangleF.Height), bool_2: false);
			transformedRectangle.Inflate(-0.5, -0.5);
			Geometry geometry = new RectangleGeometry(transformedRectangle);
			if (list_2 != null)
			{
				Geometry geometry2 = Geometry.Empty;
				foreach (UsedPortionTool item in list_2)
				{
					Geometry geometry3 = item.CloseShapesGeometry.Clone();
					geometry3.Transform = Display.CurrentTransform as Transform;
					geometry2 = Geometry.Combine(geometry2, geometry3, GeometryCombineMode.Union, Transform.Identity);
				}
				geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
			}
			drawingContext_.DrawGeometry(new SolidColorBrush(sheetColor), outline, geometry);
			if (ShowSheetSize)
			{
				method_1(drawingContext_, geometry, rectangleF, num);
			}
			if (!list_3.IsNullOrEmpty())
			{
				foreach (TextMarkTool item2 in list_3)
				{
					foreach (CloseShapeTool textMarkCloseShape in item2.TextMarkToolParam.TextMarkCloseShapes)
					{
						textMarkCloseShape.IsSelected = false;
						textMarkCloseShape.Draw(canvas);
					}
				}
			}
			drawingContext_.Pop();
			Display.CurrentTransform = null;
			drawingContext_.Close();
			var dpi = VisualTreeHelper.GetDpi(this);
			var renderTargetBitmap = new RenderTargetBitmap((int)Math.Ceiling(size_0.Width * dpi.DpiScaleX),
				(int)Math.Ceiling(size_0.Height * dpi.DpiScaleY), dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			return renderTargetBitmap;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new BitmapImage();
		}
	}

	private void method_1(DrawingContext drawingContext_0, Geometry geometry_0, RectangleF rectangleF_0, double double_0)
	{
		TextTool textTool = RemnantHelper.smethod_39(geometry_0, rectangleF_0, bool_0: true, double_0);
		if (textTool != null)
		{
			Geometry textGeometry = textTool.GetTextGeometry();
			if (!textGeometry.IsEmpty())
			{
				drawingContext_0.DrawGeometry(Display.PenFromEnum(CommonEnums.eDrawingColorType.DrawingColor).Brush, Display.PenFromEnum(CommonEnums.eDrawingColorType.DrawingColor), textGeometry);
			}
		}
	}

}
