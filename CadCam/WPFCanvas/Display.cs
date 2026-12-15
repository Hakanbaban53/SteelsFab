using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFCanvas;

public static class Display
{
	[CompilerGenerated]
	private sealed class Class2284
	{
		public StreamGeometryContext streamGeometryContext_0;

		public void method_0(System.Windows.Point point_0)
		{
			streamGeometryContext_0.LineTo(point_0, isStroked: true, isSmoothJoin: true);
		}
	}

	private const double double_0 = 1.2;

	private const double double_1 = 1.0;

	private const double double_2 = 1.75;

	private const double double_3 = 1.5;

	private const CommonEnums.eDrawingColorType eDrawingColorType_0 = CommonEnums.eDrawingColorType.DrawingColor;

	public static GeneralTransform CurrentTransform;

	private static bool bool_0;

	private static SolidColorBrush solidColorBrush_0;

	public static SolidColorBrush errorBrush;

	private static SolidColorBrush solidColorBrush_1;

	private static DrawingBrush drawingBrush_0;

	private static readonly DrawingBrush HatchedRemnantBrush = CreateHatchedRemnantBrush();

	private static System.Windows.Media.Pen pen_0;

	private static System.Windows.Media.Pen pen_1;

	private static System.Windows.Media.Pen pen_2;

	private static System.Windows.Media.Pen pen_3;

	private static System.Windows.Media.Pen pen_4;

	private static System.Windows.Media.Pen pen_5;

	private static System.Windows.Media.Pen pen_6;

	public static System.Windows.Media.Brush mFillBrushEven;

	public static System.Windows.Media.Brush mFillBrushOdd;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_0;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_1;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_2;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_3;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_4;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_5;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_6;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_7;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_8;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_9;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_10;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_11;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_12;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_13;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_14;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_15;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_16;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_17;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_18;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_19;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_20;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_21;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_22;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_23;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_24;

	[CompilerGenerated]
	private static System.Windows.Media.Color color_25;

	[CompilerGenerated]
	private static bool bool_1;

	[CompilerGenerated]
	private static DrawingContext drawingContext_0;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_7;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_8;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_9;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_10;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_11;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_12;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_13;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_14;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_15;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_16;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_17;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_18;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_19;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_20;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_21;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_22;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_23;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_24;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_25;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_26;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_27;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_28;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_29;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_30;

	[CompilerGenerated]
	private static System.Windows.Media.Pen pen_31;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_0;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_3;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_4;

	[CompilerGenerated]
	private static Action<IDrawObject> action_5;

	public static System.Windows.Media.Color BackgroundColor
	{
		[CompilerGenerated]
		get
		{
			return color_0;
		}
		[CompilerGenerated]
		set
		{
			color_0 = value;
		}
	}

	public static System.Windows.Media.Color DrawingColor
	{
		[CompilerGenerated]
		get
		{
			return color_1;
		}
		[CompilerGenerated]
		set
		{
			color_1 = value;
		}
	}

	public static System.Windows.Media.Color SelectedObjectColor
	{
		[CompilerGenerated]
		get
		{
			return color_2;
		}
		[CompilerGenerated]
		set
		{
			color_2 = value;
		}
	}

	public static System.Windows.Media.Color MarkingColor
	{
		[CompilerGenerated]
		get
		{
			return color_3;
		}
		[CompilerGenerated]
		set
		{
			color_3 = value;
		}
	}

	public static System.Windows.Media.Color OpenShapeColor
	{
		[CompilerGenerated]
		get
		{
			return color_4;
		}
		[CompilerGenerated]
		set
		{
			color_4 = value;
		}
	}

	public static System.Windows.Media.Color ToolPathColor
	{
		[CompilerGenerated]
		get
		{
			return color_5;
		}
		[CompilerGenerated]
		set
		{
			color_5 = value;
		}
	}

	public static System.Windows.Media.Color RemnantColor
	{
		[CompilerGenerated]
		get
		{
			return color_6;
		}
		[CompilerGenerated]
		set
		{
			color_6 = value;
		}
	}

	public static System.Windows.Media.Color InvalidRemnantColor
	{
		[CompilerGenerated]
		get
		{
			return color_7;
		}
		[CompilerGenerated]
		set
		{
			color_7 = value;
		}
	}

	public static System.Windows.Media.Color LeadInColor
	{
		[CompilerGenerated]
		get
		{
			return color_8;
		}
		[CompilerGenerated]
		set
		{
			color_8 = value;
		}
	}

	public static System.Windows.Media.Color LeadOutColor
	{
		[CompilerGenerated]
		get
		{
			return color_9;
		}
		[CompilerGenerated]
		set
		{
			color_9 = value;
		}
	}

	public static System.Windows.Media.Color ShadowShapeColor
	{
		[CompilerGenerated]
		get
		{
			return color_10;
		}
		[CompilerGenerated]
		set
		{
			color_10 = value;
		}
	}

	public static System.Windows.Media.Color CommonCutColor
	{
		[CompilerGenerated]
		get
		{
			return color_11;
		}
		[CompilerGenerated]
		set
		{
			color_11 = value;
		}
	}

	public static System.Windows.Media.Color SnapPointColor
	{
		[CompilerGenerated]
		get
		{
			return color_12;
		}
		[CompilerGenerated]
		set
		{
			color_12 = value;
		}
	}

	public static System.Windows.Media.Color TrackLineColor
	{
		[CompilerGenerated]
		get
		{
			return color_13;
		}
		[CompilerGenerated]
		set
		{
			color_13 = value;
		}
	}

	public static System.Windows.Media.Color AcquiredSnapPointColor
	{
		[CompilerGenerated]
		get
		{
			return color_14;
		}
		[CompilerGenerated]
		set
		{
			color_14 = value;
		}
	}

	public static System.Windows.Media.Color DimensionColor
	{
		[CompilerGenerated]
		get
		{
			return color_15;
		}
		[CompilerGenerated]
		set
		{
			color_15 = value;
		}
	}

	public static System.Windows.Media.Color GuideLineColor
	{
		[CompilerGenerated]
		get
		{
			return color_16;
		}
		[CompilerGenerated]
		set
		{
			color_16 = value;
		}
	}

	public static System.Windows.Media.Color PiercingHoleColor
	{
		[CompilerGenerated]
		get
		{
			return color_17;
		}
		[CompilerGenerated]
		set
		{
			color_17 = value;
		}
	}

	public static System.Windows.Media.Color BevelPiercingHoleColor
	{
		[CompilerGenerated]
		get
		{
			return color_18;
		}
		[CompilerGenerated]
		set
		{
			color_18 = value;
		}
	}

	public static System.Windows.Media.Color ZeroPiercingHoleColor
	{
		[CompilerGenerated]
		get
		{
			return color_19;
		}
		[CompilerGenerated]
		set
		{
			color_19 = value;
		}
	}

	public static System.Windows.Media.Color CrossHairLinesColor
	{
		[CompilerGenerated]
		get
		{
			return color_20;
		}
		[CompilerGenerated]
		set
		{
			color_20 = value;
		}
	}

	public static System.Windows.Media.Color TopBevelColor
	{
		[CompilerGenerated]
		get
		{
			return color_21;
		}
		[CompilerGenerated]
		set
		{
			color_21 = value;
		}
	}

	public static System.Windows.Media.Color BottomBevelColor
	{
		[CompilerGenerated]
		get
		{
			return color_22;
		}
		[CompilerGenerated]
		set
		{
			color_22 = value;
		}
	}

	public static System.Windows.Media.Color CutEdgeColor
	{
		[CompilerGenerated]
		get
		{
			return color_23;
		}
		[CompilerGenerated]
		set
		{
			color_23 = value;
		}
	}

	public static System.Windows.Media.Color NotCutEdgeColor
	{
		[CompilerGenerated]
		get
		{
			return color_24;
		}
		[CompilerGenerated]
		set
		{
			color_24 = value;
		}
	}

	public static System.Windows.Media.Color OriginPointColor
	{
		[CompilerGenerated]
		get
		{
			return color_25;
		}
		[CompilerGenerated]
		set
		{
			color_25 = value;
		}
	}

	public static bool IsFillCamShapes
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	private static DrawingContext DisplayDrawingContext
	{
		[CompilerGenerated]
		get
		{
			return drawingContext_0;
		}
		[CompilerGenerated]
		set
		{
			drawingContext_0 = value;
		}
	}

	private static System.Windows.Media.Pen BackgroundPen
	{
		[CompilerGenerated]
		get
		{
			return pen_7;
		}
		[CompilerGenerated]
		set
		{
			pen_7 = value;
		}
	}

	private static System.Windows.Media.Pen DrawingPen
	{
		[CompilerGenerated]
		get
		{
			return pen_8;
		}
		[CompilerGenerated]
		set
		{
			pen_8 = value;
		}
	}

	private static System.Windows.Media.Pen SelectedObjectPen
	{
		[CompilerGenerated]
		get
		{
			return pen_9;
		}
		[CompilerGenerated]
		set
		{
			pen_9 = value;
		}
	}

	private static System.Windows.Media.Pen MarkingPen
	{
		[CompilerGenerated]
		get
		{
			return pen_10;
		}
		[CompilerGenerated]
		set
		{
			pen_10 = value;
		}
	}

	private static System.Windows.Media.Pen OpenShapePen
	{
		[CompilerGenerated]
		get
		{
			return pen_11;
		}
		[CompilerGenerated]
		set
		{
			pen_11 = value;
		}
	}

	private static System.Windows.Media.Pen ToolPathPen
	{
		[CompilerGenerated]
		get
		{
			return pen_12;
		}
		[CompilerGenerated]
		set
		{
			pen_12 = value;
		}
	}

	private static System.Windows.Media.Pen RemnantPen
	{
		[CompilerGenerated]
		get
		{
			return pen_13;
		}
		[CompilerGenerated]
		set
		{
			pen_13 = value;
		}
	}

	private static System.Windows.Media.Pen InvalidRemnantPen
	{
		[CompilerGenerated]
		get
		{
			return pen_14;
		}
		[CompilerGenerated]
		set
		{
			pen_14 = value;
		}
	}

	private static System.Windows.Media.Pen LeadInPen
	{
		[CompilerGenerated]
		get
		{
			return pen_15;
		}
		[CompilerGenerated]
		set
		{
			pen_15 = value;
		}
	}

	private static System.Windows.Media.Pen LeadOutPen
	{
		[CompilerGenerated]
		get
		{
			return pen_16;
		}
		[CompilerGenerated]
		set
		{
			pen_16 = value;
		}
	}

	private static System.Windows.Media.Pen ShadowShapePen
	{
		[CompilerGenerated]
		get
		{
			return pen_17;
		}
		[CompilerGenerated]
		set
		{
			pen_17 = value;
		}
	}

	private static System.Windows.Media.Pen DimensionPen
	{
		[CompilerGenerated]
		get
		{
			return pen_18;
		}
		[CompilerGenerated]
		set
		{
			pen_18 = value;
		}
	}

	private static System.Windows.Media.Pen CommonCutPen
	{
		[CompilerGenerated]
		get
		{
			return pen_19;
		}
		[CompilerGenerated]
		set
		{
			pen_19 = value;
		}
	}

	private static System.Windows.Media.Pen SnapPointPen
	{
		[CompilerGenerated]
		get
		{
			return pen_20;
		}
		[CompilerGenerated]
		set
		{
			pen_20 = value;
		}
	}

	private static System.Windows.Media.Pen AcquiredSnapPointPen
	{
		[CompilerGenerated]
		get
		{
			return pen_21;
		}
		[CompilerGenerated]
		set
		{
			pen_21 = value;
		}
	}

	private static System.Windows.Media.Pen TrackLinePen
	{
		[CompilerGenerated]
		get
		{
			return pen_22;
		}
		[CompilerGenerated]
		set
		{
			pen_22 = value;
		}
	}

	private static System.Windows.Media.Pen GuideLinePen
	{
		[CompilerGenerated]
		get
		{
			return pen_23;
		}
		[CompilerGenerated]
		set
		{
			pen_23 = value;
		}
	}

	private static System.Windows.Media.Pen PiercingHolePen
	{
		[CompilerGenerated]
		get
		{
			return pen_24;
		}
		[CompilerGenerated]
		set
		{
			pen_24 = value;
		}
	}

	private static System.Windows.Media.Pen ZeroPiercingHolePen
	{
		[CompilerGenerated]
		get
		{
			return pen_25;
		}
		[CompilerGenerated]
		set
		{
			pen_25 = value;
		}
	}

	private static System.Windows.Media.Pen CrossHairLinesPen
	{
		[CompilerGenerated]
		get
		{
			return pen_26;
		}
		[CompilerGenerated]
		set
		{
			pen_26 = value;
		}
	}

	private static System.Windows.Media.Pen OverlapPen
	{
		get
		{
			if (pen_0 == null)
			{
				pen_0 = new System.Windows.Media.Pen(solidColorBrush_0, 2.0);
				pen_0.Freeze();
			}
			return pen_0;
		}
	}

	private static System.Windows.Media.Pen ErrorPen
	{
		get
		{
			if (pen_1 == null)
			{
				pen_1 = new System.Windows.Media.Pen(errorBrush, 2.0);
				pen_1.Freeze();
			}
			return pen_1;
		}
	}

	private static System.Windows.Media.Pen TransparentPen
	{
		get
		{
			if (pen_2 == null)
			{
				pen_2 = new System.Windows.Media.Pen(solidColorBrush_1, 1.0);
				pen_2.Freeze();
			}
			return pen_2;
		}
	}

	private static System.Windows.Media.Pen UsedSheetPortionPen
	{
		get
		{
			if (pen_3 == null)
			{
				pen_3 = new System.Windows.Media.Pen(new SolidColorBrush(DrawingColor), 1.0);
				pen_3.Freeze();
			}
			return pen_3;
		}
	}

	private static System.Windows.Media.Pen MicrojointPen
	{
		get
		{
			if (pen_4 == null)
			{
				pen_4 = new System.Windows.Media.Pen(new SolidColorBrush(Colors.White), 1.0);
				pen_4.Freeze();
			}
			return pen_4;
		}
	}

	private static System.Windows.Media.Pen CutEdgePen
	{
		[CompilerGenerated]
		get
		{
			return pen_27;
		}
		[CompilerGenerated]
		set
		{
			pen_27 = value;
		}
	}

	private static System.Windows.Media.Pen NotCutEdgePen
	{
		[CompilerGenerated]
		get
		{
			return pen_28;
		}
		[CompilerGenerated]
		set
		{
			pen_28 = value;
		}
	}

	private static System.Windows.Media.Pen TopBevelPen
	{
		[CompilerGenerated]
		get
		{
			return pen_29;
		}
		[CompilerGenerated]
		set
		{
			pen_29 = value;
		}
	}

	private static System.Windows.Media.Pen BottomBevelPen
	{
		[CompilerGenerated]
		get
		{
			return pen_30;
		}
		[CompilerGenerated]
		set
		{
			pen_30 = value;
		}
	}

	private static System.Windows.Media.Pen LastCutEdgePen
	{
		get
		{
			if (pen_5 == null)
			{
				pen_5 = new System.Windows.Media.Pen(new SolidColorBrush(Colors.Red), 1.0);
				pen_5.Freeze();
			}
			return pen_5;
		}
	}

	private static System.Windows.Media.Pen BevelPiercingHolePen
	{
		[CompilerGenerated]
		get
		{
			return pen_31;
		}
		[CompilerGenerated]
		set
		{
			pen_31 = value;
		}
	}

	private static System.Windows.Media.Pen BevelSelectedObjectPen
	{
		get
		{
			if (pen_6 == null)
			{
				pen_6 = new System.Windows.Media.Pen(new SolidColorBrush(Colors.Red), 1.75);
				pen_6.Freeze();
			}
			return pen_6;
		}
	}

	static Display()
	{
		bool_0 = false;
		solidColorBrush_0 = new SolidColorBrush(Colors.Orange)
		{
			Opacity = 0.5
		};
		errorBrush = new SolidColorBrush(Colors.Red)
		{
			Opacity = 0.5
		};
		solidColorBrush_1 = new SolidColorBrush(Colors.Transparent);
		pen_0 = null;
		pen_1 = null;
		pen_2 = null;
		pen_3 = null;
		pen_4 = null;
		pen_5 = null;
		pen_6 = null;
		mFillBrushEven = System.Windows.Media.Brushes.LightPink;
		mFillBrushOdd = new SolidColorBrush(DisplayColors.LightenPartFill(System.Drawing.Color.LightPink).ToMediaColor());
		DrawingVisual drawingVisual = new DrawingVisual();
		DisplayDrawingContext = drawingVisual.RenderOpen();
		ResetDrawingColors();
		ShadowShapeColor = CanvasTheme.ToWpfColor(DisplayColors.DefaultShadowShapeColor);
		CommonCutColor = CanvasTheme.ToWpfColor(DisplayColors.DefaultCommonCutColor);
		ShadowShapePen = new System.Windows.Media.Pen(new SolidColorBrush(ShadowShapeColor), 1.0);
		CommonCutPen = new System.Windows.Media.Pen(new SolidColorBrush(CommonCutColor), 1.0);
		drawingBrush_0 = new DrawingBrush();
		drawingBrush_0.Viewport = new Rect(0.0, 0.0, 0.05, 0.05);
		drawingBrush_0.TileMode = TileMode.Tile;
		GeometryGroup geometryGroup = new GeometryGroup();
		geometryGroup.Children = new GeometryCollection();
		geometryGroup.Children.Add(new LineGeometry
		{
			StartPoint = new System.Windows.Point(0.0, 50.0),
			EndPoint = new System.Windows.Point(50.0, 0.0)
		});
		drawingBrush_0.Drawing = new GeometryDrawing(DrawingPen.Brush, DrawingPen, geometryGroup);
	}

	[ThreadStatic]
	private static System.Windows.Media.Color? screenBackground;

	public static IDisposable UseScreenColors(Configuration configuration)
	{
		var scope = new ScreenColorScope(screenBackground);
		screenBackground = CanvasTheme.ToWpfColor(CanvasTheme.Background(configuration.BackgroundColor, AppTheme.IsDark));
		return scope;
	}

	private sealed class ScreenColorScope : IDisposable
	{
		private readonly System.Windows.Media.Color? previousBackground;

		public ScreenColorScope(System.Windows.Media.Color? previousBackground)
		{
			this.previousBackground = previousBackground;
		}

		public void Dispose()
		{
			screenBackground = previousBackground;
		}
	}

	internal static System.Windows.Media.Brush SheetBackground(Configuration configuration) => screenBackground.HasValue
		? new SolidColorBrush(CanvasTheme.Sheet(screenBackground.Value)) : new SolidColorBrush(CanvasTheme.ToWpfColor(configuration.BackgroundColor));

	private static System.Windows.Media.Brush ScreenBrush(System.Windows.Media.Brush brush)
	{
		if (screenBackground is not System.Windows.Media.Color background || brush is not SolidColorBrush solid)
		{
			return brush;
		}
		var color = CanvasTheme.Ink(solid.Color, background);
		if (color == solid.Color)
		{
			return brush;
		}
		var adjusted = solid.CloneCurrentValue();
		adjusted.Color = color;
		return adjusted;
	}

	private static System.Windows.Media.Pen ScreenPen(System.Windows.Media.Pen pen)
	{
		if (pen == null || screenBackground == null)
		{
			return pen;
		}
		var brush = ReferenceEquals(pen, BackgroundPen)
			? new SolidColorBrush(screenBackground.Value) : ScreenBrush(pen.Brush);
		if (ReferenceEquals(brush, pen.Brush))
		{
			return pen;
		}
		var adjusted = pen.CloneCurrentValue();
		adjusted.Brush = brush;
		return adjusted;
	}

	public static void SetDrawingContext(ref DrawingContext drawingContext_1)
	{
		DisplayDrawingContext = drawingContext_1;
		bool_0 = false;
	}

	public static void SetDrawingContext(DrawingContext drawingContext_1, bool bool_2)
	{
		DisplayDrawingContext = drawingContext_1;
		bool_0 = bool_2;
	}

	internal static (DrawingContext Context, bool FreezeGeometry) SwapDrawingContext(DrawingContext context, bool freezeGeometry)
	{
		var previous = (DisplayDrawingContext, bool_0);
		SetDrawingContext(context, freezeGeometry);
		return previous;
	}

	public static void ReleaseDrawingContext()
	{
		DisplayDrawingContext.Close();
		bool_0 = false;
	}

	public static void ResetDrawingColors()
	{
		Configuration configuration = Configuration.GetConfiguration();
		BackgroundColor = CanvasTheme.ToWpfColor(configuration.BackgroundColor);
		DrawingColor = CanvasTheme.ToWpfColor(configuration.DrawingColor);
		SelectedObjectColor = CanvasTheme.ToWpfColor(configuration.SelectedObjectColor);
		MarkingColor = CanvasTheme.ToWpfColor(configuration.MarkingColor);
		OpenShapeColor = CanvasTheme.ToWpfColor(configuration.OpenShapeColor);
		ToolPathColor = CanvasTheme.ToWpfColor(configuration.ToolPathColor);
		RemnantColor = CanvasTheme.ToWpfColor(configuration.RemnantColor);
		InvalidRemnantColor = CanvasTheme.ToWpfColor(configuration.InvalidRemnantColor);
		LeadInColor = CanvasTheme.ToWpfColor(configuration.LeadInColor);
		LeadOutColor = CanvasTheme.ToWpfColor(configuration.LeadOutColor);
		SnapPointColor = CanvasTheme.ToWpfColor(configuration.SnapPointColor);
		TrackLineColor = CanvasTheme.ToWpfColor(configuration.TrackLineColor);
		AcquiredSnapPointColor = CanvasTheme.ToWpfColor(configuration.AcquiredSnapPointColor);
		DimensionColor = CanvasTheme.ToWpfColor(configuration.DimensionColor);
		GuideLineColor = CanvasTheme.ToWpfColor(configuration.GuideLineColor);
		PiercingHoleColor = CanvasTheme.ToWpfColor(configuration.PiercingHoleColor);
		BevelPiercingHoleColor = CanvasTheme.ToWpfColor(configuration.BevelPiercingHoleColor);
		ZeroPiercingHoleColor = CanvasTheme.ToWpfColor(configuration.ZeroPiercingHoleColor);
		CrossHairLinesColor = CanvasTheme.ToWpfColor(configuration.CrossHairLinesColor);
		TopBevelColor = CanvasTheme.ToWpfColor(configuration.TopBevelColor);
		BottomBevelColor = CanvasTheme.ToWpfColor(configuration.BottomBevelColor);
		CutEdgeColor = CanvasTheme.ToWpfColor(configuration.CutEdgeColor);
		NotCutEdgeColor = CanvasTheme.ToWpfColor(configuration.NotCutEdgeColor);
		OriginPointColor = Colors.Red;
		BackgroundPen = new System.Windows.Media.Pen(new SolidColorBrush(BackgroundColor), 1.0);
		DrawingPen = new System.Windows.Media.Pen(new SolidColorBrush(DrawingColor), 1.0);
		SelectedObjectPen = new System.Windows.Media.Pen(new SolidColorBrush(SelectedObjectColor), 1.0);
		MarkingPen = new System.Windows.Media.Pen(new SolidColorBrush(MarkingColor), 1.0);
		OpenShapePen = new System.Windows.Media.Pen(new SolidColorBrush(OpenShapeColor), 1.0);
		ToolPathPen = new System.Windows.Media.Pen(new SolidColorBrush(ToolPathColor), 1.0);
		RemnantPen = new System.Windows.Media.Pen(new SolidColorBrush(RemnantColor), 1.0);
		InvalidRemnantPen = new System.Windows.Media.Pen(new SolidColorBrush(InvalidRemnantColor), 1.0);
		LeadInPen = new System.Windows.Media.Pen(new SolidColorBrush(LeadInColor), 1.0 * configuration.LeadInOutThickness);
		LeadOutPen = new System.Windows.Media.Pen(new SolidColorBrush(LeadOutColor), 1.0 * configuration.LeadInOutThickness);
		SnapPointPen = new System.Windows.Media.Pen(new SolidColorBrush(SnapPointColor), 1.2);
		AcquiredSnapPointPen = new System.Windows.Media.Pen(new SolidColorBrush(AcquiredSnapPointColor), 1.2);
		GuideLinePen = new System.Windows.Media.Pen(new SolidColorBrush(GuideLineColor), 1.0);
		PiercingHolePen = new System.Windows.Media.Pen(new SolidColorBrush(PiercingHoleColor), 1.0);
		BevelPiercingHolePen = new System.Windows.Media.Pen(new SolidColorBrush(BevelPiercingHoleColor), 1.0);
		ZeroPiercingHolePen = new System.Windows.Media.Pen(new SolidColorBrush(ZeroPiercingHoleColor), 1.0);
		CrossHairLinesPen = new System.Windows.Media.Pen(new SolidColorBrush(CrossHairLinesColor), 1.0);
		TopBevelPen = new System.Windows.Media.Pen(new SolidColorBrush(TopBevelColor), 1.0);
		BottomBevelPen = new System.Windows.Media.Pen(new SolidColorBrush(BottomBevelColor), 1.0);
		TrackLinePen = new System.Windows.Media.Pen(new SolidColorBrush(TrackLineColor), 1.0);
		TrackLinePen.DashStyle = DashStyles.Dash;
		DimensionPen = new System.Windows.Media.Pen(new SolidColorBrush(DimensionColor), 1.0);
		CutEdgePen = new System.Windows.Media.Pen(new SolidColorBrush(CutEdgeColor), 1.5);
		NotCutEdgePen = new System.Windows.Media.Pen(new SolidColorBrush(NotCutEdgeColor), 1.5);
		BackgroundPen.Freeze();
		DrawingPen.Freeze();
		SelectedObjectPen.Freeze();
		OpenShapePen.Freeze();
		MarkingPen.Freeze();
	}

	public static System.Windows.Media.Color ColorFromEnum(CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		return eDrawingColorType_1 switch
		{
			CommonEnums.eDrawingColorType.BackgroundColor => BackgroundColor, 
			CommonEnums.eDrawingColorType.DrawingColor => DrawingColor, 
			CommonEnums.eDrawingColorType.SelectedObjectColor => SelectedObjectColor, 
			CommonEnums.eDrawingColorType.MarkingColor => MarkingColor, 
			CommonEnums.eDrawingColorType.OpenShapeColor => OpenShapeColor, 
			CommonEnums.eDrawingColorType.ToolPathColor => ToolPathColor, 
			CommonEnums.eDrawingColorType.RemnantColor => RemnantColor, 
			CommonEnums.eDrawingColorType.LeadInColor => LeadInColor, 
			CommonEnums.eDrawingColorType.LeadOutColor => LeadOutColor, 
			CommonEnums.eDrawingColorType.ShadowShape => ShadowShapeColor, 
			CommonEnums.eDrawingColorType.CommonCutColor => CommonCutColor, 
			CommonEnums.eDrawingColorType.OverlappingColor => Colors.Orange, 
			CommonEnums.eDrawingColorType.ErrorColor => Colors.Red, 
			CommonEnums.eDrawingColorType.PiercingHoleColor => PiercingHoleColor, 
			CommonEnums.eDrawingColorType.TopBevelColor => TopBevelColor, 
			CommonEnums.eDrawingColorType.BottomBevelColor => BottomBevelColor, 
			CommonEnums.eDrawingColorType.BevelPiercingHoleColor => BevelPiercingHoleColor, 
			CommonEnums.eDrawingColorType.InvalidRemnantColor => InvalidRemnantColor, 
			CommonEnums.eDrawingColorType.SnapPointColor => SnapPointColor, 
			CommonEnums.eDrawingColorType.TrackLineColor => TrackLineColor, 
			CommonEnums.eDrawingColorType.AcquiredSnapPointColor => AcquiredSnapPointColor, 
			CommonEnums.eDrawingColorType.GuideLineColor => GuideLineColor, 
			CommonEnums.eDrawingColorType.ZeroPiercingHoleColor => ZeroPiercingHoleColor, 
			CommonEnums.eDrawingColorType.CrossHairLinesColor => CrossHairLinesColor, 
			CommonEnums.eDrawingColorType.CutEdgeColor => CutEdgeColor, 
			CommonEnums.eDrawingColorType.NotCutEdgeColor => NotCutEdgeColor, 
			CommonEnums.eDrawingColorType.OriginPointColor => OriginPointColor, 
			_ => DrawingColor, 
		};
	}

	public static System.Windows.Media.Pen PenFromEnum(CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		return eDrawingColorType_1 switch
		{
			CommonEnums.eDrawingColorType.BackgroundColor => BackgroundPen, 
			CommonEnums.eDrawingColorType.DrawingColor => DrawingPen, 
			CommonEnums.eDrawingColorType.SelectedObjectColor => SelectedObjectPen, 
			CommonEnums.eDrawingColorType.MarkingColor => MarkingPen, 
			CommonEnums.eDrawingColorType.OpenShapeColor => OpenShapePen, 
			CommonEnums.eDrawingColorType.ToolPathColor => ToolPathPen, 
			CommonEnums.eDrawingColorType.RemnantColor => RemnantPen, 
			CommonEnums.eDrawingColorType.LeadInColor => LeadInPen, 
			CommonEnums.eDrawingColorType.LeadOutColor => LeadOutPen, 
			CommonEnums.eDrawingColorType.ShadowShape => ShadowShapePen, 
			CommonEnums.eDrawingColorType.DimensionColor => DimensionPen, 
			CommonEnums.eDrawingColorType.CommonCutColor => CommonCutPen, 
			CommonEnums.eDrawingColorType.OverlappingColor => OverlapPen, 
			CommonEnums.eDrawingColorType.ErrorColor => ErrorPen, 
			CommonEnums.eDrawingColorType.UsedSheetPortion => UsedSheetPortionPen, 
			CommonEnums.eDrawingColorType.MicroJointShape => MicrojointPen, 
			CommonEnums.eDrawingColorType.PiercingHoleColor => PiercingHolePen, 
			CommonEnums.eDrawingColorType.TopBevelColor => TopBevelPen, 
			CommonEnums.eDrawingColorType.BottomBevelColor => BottomBevelPen, 
			CommonEnums.eDrawingColorType.LastCutEdge => LastCutEdgePen, 
			CommonEnums.eDrawingColorType.BevelPiercingHoleColor => BevelPiercingHolePen, 
			CommonEnums.eDrawingColorType.BevelSelectedObjectColor => BevelSelectedObjectPen, 
			CommonEnums.eDrawingColorType.InvalidRemnantColor => InvalidRemnantPen, 
			CommonEnums.eDrawingColorType.SnapPointColor => SnapPointPen, 
			CommonEnums.eDrawingColorType.TrackLineColor => TrackLinePen, 
			CommonEnums.eDrawingColorType.AcquiredSnapPointColor => AcquiredSnapPointPen, 
			CommonEnums.eDrawingColorType.GuideLineColor => GuideLinePen, 
			CommonEnums.eDrawingColorType.ZeroPiercingHoleColor => ZeroPiercingHolePen, 
			CommonEnums.eDrawingColorType.CrossHairLinesColor => CrossHairLinesPen, 
			CommonEnums.eDrawingColorType.CutEdgeColor => CutEdgePen, 
			CommonEnums.eDrawingColorType.NotCutEdgeColor => NotCutEdgePen, 
			_ => DrawingPen, 
		};
	}

	public static System.Windows.Media.Brush BrushFromEnum(CommonEnums.eDrawingColorType eDrawingColorType_1, string string_0)
	{
		if (eDrawingColorType_1 == CommonEnums.eDrawingColorType.UsedSheetPortion)
		{
			return drawingBrush_0;
		}
		return new BrushConverter().ConvertFrom(string_0) as System.Windows.Media.Brush;
	}

	public static System.Windows.Media.Brush GetHatchedBrush() => HatchedRemnantBrush;

	private static DrawingBrush CreateHatchedRemnantBrush()
	{
		const int tileSize = 8;
		var tile = new Rect(0, 0, tileSize, tileSize);
		var hatch = new GeometryGroup();
		for (int y = 0; y < tileSize; y++)
		{
			int x = (tileSize - y) % tileSize;
			hatch.Children.Add(new RectangleGeometry(new Rect(x, y, 1, 1)));
		}

		var drawing = new DrawingGroup();
		drawing.Children.Add(new GeometryDrawing(System.Windows.Media.Brushes.White, null, new RectangleGeometry(tile)));
		drawing.Children.Add(new GeometryDrawing(System.Windows.Media.Brushes.Lime, null, hatch));
		var brush = new DrawingBrush(drawing)
		{
			TileMode = TileMode.Tile,
			Viewport = tile,
			ViewportUnits = BrushMappingMode.Absolute,
		};
		brush.Freeze();
		return brush;
	}

	public static void PushTransform(Transform transform_0)
	{
		if (transform_0 != null)
		{
			DisplayDrawingContext.PushTransform(transform_0);
			CurrentTransform = transform_0.Inverse;
		}
	}

	public static void PopTransform()
	{
		if (CurrentTransform != null)
		{
			DisplayDrawingContext.Pop();
			CurrentTransform = null;
		}
	}

	public static T GetTransformedPoint<T>(T gparam_0) where T : struct
	{
		object obj = new object();
		lock (obj)
		{
			System.Windows.Point point = default;
			if (CurrentTransform == null)
			{
				return gparam_0;
			}
			if (gparam_0 is SteelsCAM.DrawingGeometry.PointF pointF)
			{
				point = CurrentTransform.Transform(new System.Windows.Point(pointF.X, pointF.Y));
				return (T)(object)new SteelsCAM.DrawingGeometry.PointF(point.X, point.Y);
			}
			if (gparam_0 is UnitPoint unitPoint)
			{
				point = CurrentTransform.Transform(new System.Windows.Point(unitPoint.XWhole, unitPoint.YWhole));
				return (T)(object)new UnitPoint(point.X, point.Y);
			}
			if (!(gparam_0 is System.Windows.Point point2))
			{
				throw new NotImplementedException();
			}
			point = CurrentTransform.Transform(point2);
			return (T)(object)point;
		}
	}

	public static T GetTransformedRectangle<T>(T gparam_0, bool bool_2) where T : struct
	{
		return GetTransformedRectangle(gparam_0, CurrentTransform as Transform, bool_2);
	}

	public static T GetTransformedRectangle<T>(T gparam_0, Transform transform_0, bool bool_2) where T : struct
	{
		Rect rect = default;
		object obj = new object();
		lock (obj)
		{
			if (transform_0 == null)
			{
				return gparam_0;
			}
			if (gparam_0 is SteelsCAM.DrawingGeometry.RectangleF rectangleF)
			{
				rect = transform_0.TransformBounds(new Rect(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height));
				SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = new SteelsCAM.DrawingGeometry.RectangleF(rect.X, rect.Y, rect.Width, rect.Height);
				if (bool_2)
				{
					rectangleF2.Inflate(rectangleF.Width - rect.Size.Width, rectangleF.Height - rect.Size.Height);
				}
				return (T)(object)rectangleF2;
			}
			if (gparam_0 is Rect rect2)
			{
				rect = transform_0.TransformBounds(rect2);
				if (bool_2)
				{
					double num = rect2.Width - rect.Size.Width;
					double num2 = rect2.Height - rect.Size.Height;
					rect.X = rect.Left - num / 2.0;
					rect.Y = rect.Top - num2 / 2.0;
					rect.Height += num2;
					rect.Width += num;
				}
				return (T)(object)rect;
			}
			throw new NotImplementedException();
		}
	}

	public static void QuickDrawLine(System.Windows.Point point_0, System.Windows.Point point_1)
	{
		DrawLine(point_0, point_1, CommonEnums.eDrawingColorType.DrawingColor);
	}

	public static void DrawTrackLine(System.Windows.Point point_0, System.Windows.Point point_1, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_0(point_0, point_1, PenFromEnum(eDrawingColorType_1));
	}

	public static void DrawTrackArc(System.Windows.Point point_0, System.Windows.Point point_1, double double_4, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_5, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_2(point_0, point_1, double_4, eArc3PDirection_0, double_5, PenFromEnum(eDrawingColorType_1));
	}

	public static void DrawLine(System.Windows.Point point_0, System.Windows.Point point_1, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_1(point_0, point_1, PenFromEnum(eDrawingColorType_1));
	}

	public static void DrawLine(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Media.Color color_26)
	{
		smethod_1(point_0, point_1, new System.Windows.Media.Pen(new SolidColorBrush(color_26), 1.0));
	}

	public static void DrawLine(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Media.Brush brush_0)
	{
		smethod_1(point_0, point_1, new System.Windows.Media.Pen(brush_0, 1.0));
	}

	private static void smethod_0(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Media.Pen pen_32)
	{
		if (CurrentTransform != null)
		{
			point_0 = GetTransformedPoint(point_0);
			point_1 = GetTransformedPoint(point_1);
		}
		DisplayDrawingContext.DrawLine(ScreenPen(pen_32), point_0, point_1);
	}

	private static void smethod_1(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Media.Pen pen_32)
	{
		if (CurrentTransform != null)
		{
			point_0 = GetTransformedPoint(point_0);
			point_1 = GetTransformedPoint(point_1);
		}
		DisplayDrawingContext.DrawLine(ScreenPen(pen_32), point_0, point_1);
	}

	public static void QuickDrawLine(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Media.Pen pen_32)
	{
		point_0 = ((CurrentTransform != null) ? GetTransformedPoint(point_0) : point_0);
		point_1 = ((CurrentTransform != null) ? GetTransformedPoint(point_1) : point_1);
		DisplayDrawingContext.DrawLine(ScreenPen(pen_32), point_0, point_1);
	}

	public static void DrawArc(double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_2, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_3(double_4, double_5, double_6, double_7, double_8, bool_2, PenFromEnum(eDrawingColorType_1));
	}

	public static void DrawArc(System.Windows.Point point_0, System.Windows.Point point_1, double double_4, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_5, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_4(point_0, point_1, double_4, eArc3PDirection_0, double_5, PenFromEnum(eDrawingColorType_1));
	}

	public static void QuickDrawArc(System.Windows.Point point_0, System.Windows.Point point_1, double double_4, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_5)
	{
		DrawArc(point_0, point_1, double_4, eArc3PDirection_0, double_5, CommonEnums.eDrawingColorType.DrawingColor);
	}

	private static void smethod_2(System.Windows.Point point_0, System.Windows.Point point_1, double double_4, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_5, System.Windows.Media.Pen pen_32)
	{
		System.Windows.Size size = new System.Windows.Size(double_4, double_4);
		SweepDirection sweepDirection = ((eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
		bool isLargeArc = Math.Abs(double_5) > 180.0;
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(point_1, isFilled: false, isClosed: false);
			streamGeometryContext.ArcTo(point_0, size, 0.0, isLargeArc, sweepDirection, isStroked: true, isSmoothJoin: true);
			streamGeometryContext.Close();
		}
		if (CurrentTransform != null)
		{
			streamGeometry.Transform = CurrentTransform as Transform;
		}
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), streamGeometry);
	}

	private static void smethod_3(double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_2, System.Windows.Media.Pen pen_32)
	{
		PathGeometry pathGeometry = new PathGeometry();
		PathFigure pathFigure = new PathFigure();
		pathGeometry.Figures.Add(pathFigure);
		double num = double_7 * (Math.PI / 180.0);
		double num2 = double_8 * (Math.PI / 180.0);
		double x = double_4 + double_6 * Math.Cos(num);
		double y = double_5 + double_6 * Math.Sin(num);
		pathFigure.StartPoint = new System.Windows.Point(x, y);
		x = double_4 + double_6 * Math.Cos(num2);
		y = double_5 + double_6 * Math.Sin(num2);
		SweepDirection sweepDirection = SweepDirection.Counterclockwise;
		if (bool_2)
		{
			sweepDirection = SweepDirection.Clockwise;
		}
		pathFigure.Segments.Add(new ArcSegment(new System.Windows.Point(x, y), new System.Windows.Size(double_6, double_6), 0.0, isLargeArc: false, sweepDirection, isStroked: true));
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), pathGeometry);
	}

	private static void smethod_4(System.Windows.Point point_0, System.Windows.Point point_1, double double_4, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_5, System.Windows.Media.Pen pen_32)
	{
		System.Windows.Size size = new System.Windows.Size(double_4, double_4);
		SweepDirection sweepDirection = ((eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
		bool isLargeArc = Math.Abs(double_5) > 180.0;
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(point_1, isFilled: false, isClosed: false);
			streamGeometryContext.ArcTo(point_0, size, 0.0, isLargeArc, sweepDirection, isStroked: true, isSmoothJoin: true);
			streamGeometryContext.Close();
		}
		if (CurrentTransform != null)
		{
			streamGeometry.Transform = CurrentTransform as Transform;
		}
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), streamGeometry);
	}

	public static void DrawBezierCurve(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Point point_2, System.Windows.Point point_3, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_5(point_0, point_1, point_2, point_3, PenFromEnum(eDrawingColorType_1));
	}

	public static void QuickDrawBezier(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Point point_2, System.Windows.Point point_3)
	{
		DrawBezierCurve(point_0, point_1, point_2, point_3, CommonEnums.eDrawingColorType.DrawingColor);
	}

	private static void smethod_5(System.Windows.Point point_0, System.Windows.Point point_1, System.Windows.Point point_2, System.Windows.Point point_3, System.Windows.Media.Pen pen_32)
	{
		_ = point_0.X;
		_ = point_0.Y;
		_ = point_1.X;
		_ = point_1.Y;
		_ = point_2.X;
		_ = point_2.Y;
		_ = point_3.X;
		_ = point_3.Y;
	}

	public static void DrawBezier(SteelsCAM.DrawingGeometry.PointF pointF_0, SteelsCAM.DrawingGeometry.PointF pointF_1, SteelsCAM.DrawingGeometry.PointF pointF_2, SteelsCAM.DrawingGeometry.PointF pointF_3, System.Windows.Media.Color color_26)
	{
		_ = pointF_0.X;
		_ = pointF_0.Y;
		_ = pointF_1.X;
		_ = pointF_1.Y;
		_ = pointF_2.X;
		_ = pointF_2.Y;
		_ = pointF_3.X;
		_ = pointF_3.Y;
	}

	public static void DrawBezier1(SteelsCAM.DrawingGeometry.PointF pointF_0, SteelsCAM.DrawingGeometry.PointF pointF_1, SteelsCAM.DrawingGeometry.PointF pointF_2, SteelsCAM.DrawingGeometry.PointF pointF_3, System.Windows.Media.Color color_26)
	{
	}

	public static void DrawPolyBezierCurve(SteelsCAM.DrawingGeometry.PointF[] pointF_0, System.Windows.Media.Color color_26)
	{
	}

	public static void DrawPolyBezierCurve1(SteelsCAM.DrawingGeometry.PointF[] pointF_0, System.Windows.Media.Color color_26)
	{
	}

	public static void QuickDrawCircle(System.Windows.Point point_0, double double_4)
	{
		DrawCircle(point_0, double_4, CommonEnums.eDrawingColorType.DrawingColor);
	}

	public static void DrawCircle(System.Windows.Point point_0, double double_4, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_6(point_0.X, point_0.Y, double_4, PenFromEnum(eDrawingColorType_1));
	}

	private static void smethod_6(double double_4, double double_5, double double_6, System.Windows.Media.Pen pen_32)
	{
		Rect gparam_ = new Rect(double_4, double_5, double_6, double_6);
		if (CurrentTransform != null)
		{
			gparam_ = GetTransformedRectangle(gparam_, bool_2: false);
		}
		DisplayDrawingContext.DrawEllipse(null, ScreenPen(pen_32), gparam_.Location, gparam_.Width, gparam_.Height);
	}

	public static void QuickDrawPolygon(IEnumerable<System.Windows.Point> ienumerable_0)
	{
		DrawPolygon(ienumerable_0, CommonEnums.eDrawingColorType.DrawingColor);
	}

	public static void DrawPolygon(IEnumerable<System.Windows.Point> ienumerable_0, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_7(ienumerable_0, PenFromEnum(eDrawingColorType_1));
	}

	public static void FillPolygon(IEnumerable<System.Windows.Point> ienumerable_0, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_8(ienumerable_0, PenFromEnum(eDrawingColorType_1));
	}

	public static void FillPolygonByPen(IEnumerable<System.Windows.Point> ienumerable_0, System.Windows.Media.Pen pen_32)
	{
		smethod_8(ienumerable_0, pen_32);
	}

	private static void smethod_7(IEnumerable<System.Windows.Point> ienumerable_0, System.Windows.Media.Pen pen_32)
	{
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), smethod_21(ienumerable_0, CurrentTransform as Transform));
	}

	private static void smethod_8(IEnumerable<System.Windows.Point> ienumerable_0, System.Windows.Media.Pen pen_32)
	{
		DisplayDrawingContext.DrawGeometry(ScreenPen(pen_32).Brush, ScreenPen(pen_32), smethod_21(ienumerable_0, CurrentTransform as Transform));
	}

	public static void DrawEllipse(double double_4, double double_5, double double_6, double double_7, double double_8, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		DrawEllipse(double_4, double_5, double_6, double_7, double_8, PenFromEnum(eDrawingColorType_1));
	}

	public static void QuickDrawEllipse(double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		DrawEllipse(double_4, double_5, double_6, double_7, double_8, CommonEnums.eDrawingColorType.DrawingColor);
	}

	public static void DrawEllipse(double double_4, double double_5, double double_6, double double_7, double double_8, System.Windows.Media.Pen pen_32)
	{
		Rect gparam_ = new Rect(double_6, double_7, double_4, double_5);
		if (CurrentTransform != null)
		{
			gparam_ = GetTransformedRectangle(gparam_, bool_2: false);
		}
		double_6 = gparam_.X;
		double_7 = gparam_.Y;
		double_4 = gparam_.Width;
		double_5 = gparam_.Height;
		EllipseGeometry ellipseGeometry = new EllipseGeometry(new System.Windows.Point(double_6, double_7), double_4, double_5, new RotateTransform(0.0 - double_8, double_6, double_7));
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), ellipseGeometry.GetFlattenedPathGeometry());
	}

	public static void DrawEllipticalArc(double double_4, double double_5, double double_6, double double_7, System.Windows.Point point_0, System.Windows.Point point_1, double double_8, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_9, System.Windows.Media.Pen pen_32)
	{
		Rect gparam_ = new Rect(double_4, double_5, double_6, double_7);
		if (CurrentTransform != null)
		{
			gparam_ = GetTransformedRectangle(gparam_, bool_2: false);
		}
		double_4 = gparam_.X;
		double_5 = gparam_.Y;
		System.Windows.Size size = gparam_.Size;
		point_0 = GetTransformedPoint(point_0);
		point_1 = GetTransformedPoint(point_1);
		SweepDirection sweepDirection = ((eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
		bool isLargeArc = Math.Abs(double_9 * (180.0 / Math.PI)) > 180.0;
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(point_1, isFilled: false, isClosed: false);
			streamGeometryContext.ArcTo(point_0, size, 0.0, isLargeArc, sweepDirection, isStroked: true, isSmoothJoin: true);
			streamGeometryContext.Close();
		}
		streamGeometry.Transform = new RotateTransform(0.0 - double_8, double_4, double_5);
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), streamGeometry);
	}

	public static void QuickDrawRectangle(IEnumerable<System.Windows.Point> ienumerable_0)
	{
		DrawRectangle(ienumerable_0, CommonEnums.eDrawingColorType.DrawingColor);
	}

	public static void DrawRectangle(IEnumerable<System.Windows.Point> ienumerable_0, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_9(ienumerable_0, PenFromEnum(eDrawingColorType_1));
	}

	public static void DrawFixedSizeRect(double double_4, double double_5, double double_6, double double_7, System.Windows.Media.Color color_26)
	{
		Rect rect_ = new Rect(double_4, double_5, double_6, double_7);
		System.Windows.Media.Pen pen_ = new System.Windows.Media.Pen(new SolidColorBrush(color_26), 1.0);
		smethod_10(rect_, bool_2: true, pen_);
	}

	public static void DrawRectangle(double double_4, double double_5, double double_6, double double_7, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_10(smethod_14(double_4, double_5, double_6, double_7), bool_2: false, PenFromEnum(eDrawingColorType_1));
	}

	public static void DrawRectangle(double double_4, double double_5, double double_6, double double_7, CommonEnums.eDrawingColorType eDrawingColorType_1, TransformGroup transformGroup_0)
	{
		smethod_11(smethod_14(double_4, double_5, double_6, double_7), bool_2: false, PenFromEnum(eDrawingColorType_1), transformGroup_0);
	}

	public static void DrawRectangle(double double_4, double double_5, double double_6, double double_7, System.Windows.Media.Color color_26)
	{
		System.Windows.Media.Pen pen_ = new System.Windows.Media.Pen(new SolidColorBrush(color_26), 1.0);
		smethod_10(smethod_14(double_4, double_5, double_6, double_7), bool_2: false, pen_);
	}

	public static void DrawRectangle(double double_4, double double_5, double double_6, double double_7, System.Windows.Media.Color color_26, double double_8)
	{
		System.Windows.Media.Pen pen_ = new System.Windows.Media.Pen(new SolidColorBrush(color_26), double_8);
		smethod_10(smethod_14(double_4, double_5, double_6, double_7), bool_2: false, pen_);
	}

	public static void FillRectangle(double double_4, double double_5, double double_6, double double_7, System.Windows.Media.Color color_26)
	{
		System.Windows.Media.Pen pen_ = new System.Windows.Media.Pen(new SolidColorBrush(color_26), 1.0);
		smethod_12(smethod_14(double_4, double_5, double_6, double_7), bool_2: false, pen_);
	}

	public static void FillRectangle(double double_4, double double_5, double double_6, double double_7, System.Windows.Media.Brush brush_0)
	{
		System.Windows.Media.Pen pen_ = new System.Windows.Media.Pen(brush_0, 1.0);
		smethod_12(smethod_14(double_4, double_5, double_6, double_7), bool_2: false, pen_);
	}

	public static void FillRectangle(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, bool bool_2, System.Windows.Media.Color color_26)
	{
		System.Windows.Media.Pen pen_ = new System.Windows.Media.Pen(new SolidColorBrush(color_26), 1.0);
		smethod_12(smethod_13(rectangleF_0), bool_2, pen_);
	}

	private static void smethod_9(IEnumerable<System.Windows.Point> ienumerable_0, System.Windows.Media.Pen pen_32)
	{
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), smethod_21(ienumerable_0, CurrentTransform as Transform));
	}

	private static void smethod_10(Rect rect_0, bool bool_2, System.Windows.Media.Pen pen_32)
	{
		if (CurrentTransform != null)
		{
			rect_0 = GetTransformedRectangle(rect_0, bool_2);
		}
		DisplayDrawingContext.DrawRectangle(null, ScreenPen(pen_32), rect_0);
	}

	private static void smethod_11(Rect rect_0, bool bool_2, System.Windows.Media.Pen pen_32, TransformGroup transformGroup_0)
	{
		if (transformGroup_0 != null)
		{
			DisplayDrawingContext.PushTransform(transformGroup_0);
		}
		if (CurrentTransform != null)
		{
			rect_0 = GetTransformedRectangle(rect_0, bool_2);
		}
		DisplayDrawingContext.DrawRectangle(null, ScreenPen(pen_32), rect_0);
		if (transformGroup_0 != null)
		{
			DisplayDrawingContext.Pop();
		}
	}

	private static void smethod_12(Rect rect_0, bool bool_2, System.Windows.Media.Pen pen_32)
	{
		if (CurrentTransform != null)
		{
			rect_0 = GetTransformedRectangle(rect_0, bool_2);
		}
		DisplayDrawingContext.DrawRectangle(ScreenPen(pen_32).Brush, ScreenPen(pen_32), rect_0);
	}

	private static Rect smethod_13(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		double y = rectangleF_0.Top;
		double x = rectangleF_0.Left;
		if (rectangleF_0.Height < 0.0)
		{
			y = rectangleF_0.Top + rectangleF_0.Height;
			rectangleF_0.Height = 0.0 - rectangleF_0.Height;
		}
		if (rectangleF_0.Width < 0.0)
		{
			x = rectangleF_0.Left + rectangleF_0.Width;
			rectangleF_0.Width = 0.0 - rectangleF_0.Width;
		}
		return new Rect(x, y, rectangleF_0.Width, rectangleF_0.Height);
	}

	private static Rect smethod_14(double double_4, double double_5, double double_6, double double_7)
	{
		double y = double_5;
		double x = double_4;
		if (double_7 < 0.0)
		{
			y = double_5 + double_7;
			double_7 = 0.0 - double_7;
		}
		if (double_6 < 0.0)
		{
			x = double_4 + double_6;
			double_6 = 0.0 - double_6;
		}
		return new Rect(x, y, double_6, double_7);
	}

	public static void FillRoundRectangle(Rect rect_0, double double_4, bool bool_2, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_15(rect_0, double_4, bool_2, PenFromEnum(eDrawingColorType_1));
	}

	public static void FillRoundRectangle(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, double double_4, bool bool_2, System.Windows.Media.Color color_26)
	{
		Rect rect_ = smethod_13(rectangleF_0);
		System.Windows.Media.Pen pen_ = new System.Windows.Media.Pen(new SolidColorBrush(color_26), 1.0);
		smethod_15(rect_, double_4, bool_2, pen_);
	}

	public static void FillRoundRectangle(Rect rect_0, double double_4, bool bool_2, System.Windows.Media.Pen pen_32)
	{
		smethod_15(rect_0, double_4, bool_2, pen_32);
	}

	public static void DrawPointTool(Rect rect_0, double double_4, bool bool_2, System.Windows.Media.Pen pen_32)
	{
		if (CurrentTransform != null)
		{
			rect_0 = GetTransformedRectangle(rect_0, bool_2);
			double_4 = GetTransformedPoint(new System.Windows.Point(double_4, double_4)).X;
		}
		DisplayDrawingContext.DrawRoundedRectangle(ScreenPen(pen_32).Brush, ScreenPen(pen_32), rect_0, double_4, double_4);
	}

	private static void smethod_15(Rect rect_0, double double_4, bool bool_2, System.Windows.Media.Pen pen_32)
	{
		if (CurrentTransform != null)
		{
			rect_0 = GetTransformedRectangle(rect_0, bool_2);
			double_4 = GetTransformedPoint(new System.Windows.Point(double_4, double_4)).X;
		}
		DisplayDrawingContext.DrawRoundedRectangle(ScreenPen(pen_32).Brush, ScreenPen(pen_32), rect_0, double_4, double_4);
	}

	public static void DrawPolyLine(IEnumerable<System.Windows.Point> ienumerable_0, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		smethod_16(ienumerable_0, PenFromEnum(eDrawingColorType_1));
	}

	public static void QuickDrawPolyLine(IEnumerable<System.Windows.Point> ienumerable_0)
	{
		DrawPolyLine(ienumerable_0, CommonEnums.eDrawingColorType.DrawingColor);
	}

	private static void smethod_16(IEnumerable<System.Windows.Point> ienumerable_0, System.Windows.Media.Pen pen_32)
	{
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), smethod_17(ienumerable_0, CurrentTransform as Transform));
	}

	private static Geometry smethod_17(IEnumerable<System.Windows.Point> ienumerable_0, Transform transform_0)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			System.Windows.Point startPoint = ienumerable_0.ElementAtOrDefault(0);
			streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: false);
			foreach (System.Windows.Point item in ienumerable_0.Skip(1))
			{
				streamGeometryContext.LineTo(item, isStroked: true, isSmoothJoin: true);
			}
		}
		streamGeometry.Transform = transform_0;
		return streamGeometry;
	}

	public static void DrawGeometry(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1, System.Windows.Media.Brush brush_0, bool bool_2 = true)
	{
		if (CurrentTransform != null)
		{
			if (geometry_0.Transform is TransformGroup)
			{
				(geometry_0.Transform as TransformGroup).Children[1] = CurrentTransform as Transform;
			}
			else
			{
				geometry_0.Transform = CurrentTransform as Transform;
			}
		}
		if (eDrawingColorType_1 == CommonEnums.eDrawingColorType.SelectedObjectColor)
		{
			brush_0 = PenFromEnum(eDrawingColorType_1).Brush;
			eDrawingColorType_1 = CommonEnums.eDrawingColorType.DrawingColor;
		}
		System.Windows.Media.Pen pen = PenFromEnum(eDrawingColorType_1);
		pen = new System.Windows.Media.Pen(brush_0, 1.0);
		if (!bool_0)
		{
			if (bool_2)
			{
				DisplayDrawingContext.DrawGeometry(brush_0, ScreenPen(pen), geometry_0);
			}
			else
			{
				DisplayDrawingContext.DrawGeometry(System.Windows.Media.Brushes.Transparent, ScreenPen(pen), geometry_0);
			}
		}
		else
		{
			Geometry geometry = geometry_0.Clone();
			geometry.Freeze();
			DisplayDrawingContext.DrawGeometry(brush_0, ScreenPen(pen), geometry);
		}
	}

	public static void DrawGeometry(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1, string string_0, double double_4 = 1.0)
	{
		System.Windows.Media.Brush brush = BrushFromEnum(eDrawingColorType_1, string_0);
		if (CurrentTransform != null)
		{
			if (geometry_0.Transform is TransformGroup)
			{
				(geometry_0.Transform as TransformGroup).Children[1] = CurrentTransform as Transform;
			}
			else
			{
				geometry_0.Transform = CurrentTransform as Transform;
			}
		}
		if (eDrawingColorType_1 == CommonEnums.eDrawingColorType.SelectedObjectColor)
		{
			brush = PenFromEnum(eDrawingColorType_1).Brush;
			eDrawingColorType_1 = CommonEnums.eDrawingColorType.DrawingColor;
		}
		System.Windows.Media.Pen pen = PenFromEnum(eDrawingColorType_1);
		if (!brush.IsFrozen)
		{
			brush.Opacity = double_4;
		}
		if (!bool_0)
		{
			DisplayDrawingContext.DrawGeometry(brush, ScreenPen(pen), geometry_0);
			return;
		}
		Geometry geometry = geometry_0.Clone();
		geometry.Freeze();
		DisplayDrawingContext.DrawGeometry(brush, ScreenPen(pen), geometry);
	}

	public static void DrawGeometry(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1)
	{
		if (CurrentTransform != null)
		{
			if (geometry_0.Transform is TransformGroup)
			{
				(geometry_0.Transform as TransformGroup).Children[1] = CurrentTransform as Transform;
			}
			else
			{
				geometry_0.Transform = CurrentTransform as Transform;
			}
		}
		System.Windows.Media.Pen pen = PenFromEnum(eDrawingColorType_1);
		if (!bool_0)
		{
			DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen), geometry_0);
			return;
		}
		Geometry geometry = geometry_0.Clone();
		geometry.Freeze();
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen), geometry);
	}

	public static void DrawGeometryWithOpacity(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1, string string_0)
	{
		DrawGeometryWithOpacity(geometry_0, eDrawingColorType_1, string_0, 0.5);
	}

	public static void DrawGeometryWithOpacity(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1, string string_0, double double_4)
	{
		new BrushConverter().ConvertFrom(string_0);
		if (CurrentTransform != null)
		{
			if (geometry_0.Transform is TransformGroup)
			{
				(geometry_0.Transform as TransformGroup).Children[1] = CurrentTransform as Transform;
			}
			else
			{
				geometry_0.Transform = CurrentTransform as Transform;
			}
		}
		if (eDrawingColorType_1 == CommonEnums.eDrawingColorType.SelectedObjectColor)
		{
			_ = PenFromEnum(eDrawingColorType_1).Brush;
			eDrawingColorType_1 = CommonEnums.eDrawingColorType.DrawingColor;
		}
		DisplayDrawingContext.DrawGeometry(new SolidColorBrush(ColorFromEnum(eDrawingColorType_1))
		{
			Opacity = double_4
		}, PenFromEnum(eDrawingColorType_1), geometry_0);
	}

	public static void DrawGeometry_Back(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1, string string_0)
	{
		System.Windows.Media.Brush brush = new BrushConverter().ConvertFrom(string_0) as System.Windows.Media.Brush;
		if (CurrentTransform != null)
		{
			geometry_0.Transform = CurrentTransform as Transform;
		}
		DisplayDrawingContext.DrawGeometry(brush, ScreenPen(PenFromEnum(eDrawingColorType_1)), geometry_0);
	}

	public static void DrawGeometry(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1, bool bool_2)
	{
		if (geometry_0 == null || geometry_0.Bounds.IsEmpty)
		{
			return;
		}
		if (CurrentTransform != null && bool_2)
		{
			if (geometry_0.Transform is TransformGroup)
			{
				(geometry_0.Transform as TransformGroup).Children.Add(CurrentTransform as Transform);
			}
			else
			{
				geometry_0.Transform = CurrentTransform as Transform;
			}
		}
		System.Windows.Media.Pen pen = PenFromEnum(eDrawingColorType_1);
		if (!bool_0)
		{
			DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen), geometry_0);
			return;
		}
		Geometry geometry = geometry_0.Clone();
		geometry.Freeze();
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen), geometry);
	}

	public static void DrawGeometry(Geometry geometry_0, CommonEnums.eDrawingColorType eDrawingColorType_1, bool bool_2, bool bool_3)
	{
		if (geometry_0 == null || geometry_0.Bounds.IsEmpty)
		{
			return;
		}
		if (CurrentTransform != null && bool_2)
		{
			if (geometry_0.Transform is TransformGroup)
			{
				(geometry_0.Transform as TransformGroup).Children.Add(CurrentTransform as Transform);
			}
			else
			{
				geometry_0.Transform = CurrentTransform as Transform;
			}
		}
		System.Windows.Media.Brush brush = null;
		System.Windows.Media.Pen pen = PenFromEnum(eDrawingColorType_1);
		if (bool_3)
		{
			brush = new SolidColorBrush(ColorFromEnum(eDrawingColorType_1));
		}
		if (!bool_0)
		{
			DisplayDrawingContext.DrawGeometry(brush, ScreenPen(pen), geometry_0);
			return;
		}
		Geometry geometry = geometry_0.Clone();
		geometry.Freeze();
		DisplayDrawingContext.DrawGeometry(brush, ScreenPen(pen), geometry);
	}

	public static void DrawGeometry(Geometry geometry_0, System.Windows.Media.Pen pen_32, bool bool_2)
	{
		if (geometry_0.Bounds.IsEmpty)
		{
			return;
		}
		if (CurrentTransform != null && bool_2)
		{
			if (geometry_0.Transform is TransformGroup)
			{
				(geometry_0.Transform as TransformGroup).Children.Add(CurrentTransform as Transform);
			}
			else
			{
				geometry_0.Transform = CurrentTransform as Transform;
			}
		}
		if (!bool_0)
		{
			DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), geometry_0);
			return;
		}
		Geometry geometry = geometry_0.Clone();
		geometry.Freeze();
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), geometry);
	}

	public static void DrawCamShapeExtended(CAMShapeTool camshapeTool_0, bool bool_2)
	{
		PathGeometry shapePathGeometry = ShapeHelper.GetShapePathGeometry(camshapeTool_0);
		if (CurrentTransform != null)
		{
			shapePathGeometry.Transform = CurrentTransform as Transform;
		}
		shapePathGeometry.FillRule = FillRule.EvenOdd;
		System.Windows.Media.Brush brush = smethod_23(camshapeTool_0.DrawingFillColor);
		if (!bool_2)
		{
			brush = smethod_23(ShapeHelper.TransparentColor);
		}
		DisplayDrawingContext.DrawGeometry(brush, ScreenPen(DrawingPen), shapePathGeometry);
		camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.MarkingColor, null);
		});
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.OpenShapeColor, null);
		});
		camshapeTool_0.CAMShapeParam.CommonCutObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.CommonCutColor, null);
		});
	}

	public static void DrawCamShapeExtendedWithOpacity(CAMShapeTool camshapeTool_0)
	{
		PathGeometry shapePathGeometry = ShapeHelper.GetShapePathGeometry(camshapeTool_0);
		if (CurrentTransform != null)
		{
			shapePathGeometry.Transform = CurrentTransform as Transform;
		}
		shapePathGeometry.FillRule = FillRule.EvenOdd;
		System.Windows.Media.Brush brush = smethod_23(camshapeTool_0.DrawingFillColor);
		brush = System.Windows.SystemColors.InactiveBorderBrush;
		System.Windows.Media.Pen pen = new System.Windows.Media.Pen(DrawingPen.Brush, DrawingPen.Thickness);
		DisplayDrawingContext.DrawGeometry(brush, ScreenPen(pen), shapePathGeometry);
		camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.MarkingColor, null);
		});
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.OpenShapeColor, null);
		});
		camshapeTool_0.CAMShapeParam.CommonCutObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.CommonCutColor, null);
		});
	}

	public static void DrawText(SteelsCAM.DrawingGeometry.PointF pointF_0, SteelsCAM.DrawingGeometry.PointF pointF_1, string string_0, Font font_0, double double_4, SteelsCAM.DrawingGeometry.PointF pointF_2, System.Windows.Media.Color color_26)
	{
		DrawText(pointF_0.X, pointF_0.Y, pointF_1.X, pointF_1.Y, string_0, font_0, double_4, pointF_2.X, pointF_2.Y, color_26);
	}

	public static void DrawText(double double_4, double double_5, double double_6, double double_7, string string_0, Font font_0, double double_8, double double_9, double double_10, System.Windows.Media.Color color_26)
	{
		QuickDrawText(double_4, double_5, double_6, double_7, string_0, font_0, double_8, double_9, double_10, color_26);
	}

	public static void QuickDrawText(SteelsCAM.DrawingGeometry.PointF pointF_0, SteelsCAM.DrawingGeometry.PointF pointF_1, string string_0, Font font_0, double double_4, SteelsCAM.DrawingGeometry.PointF pointF_2, System.Windows.Media.Color color_26)
	{
		System.Windows.Media.Brush foreground = ScreenBrush(new SolidColorBrush(color_26));
		FormattedText formattedText = new FormattedText(string_0, Thread.CurrentThread.CurrentUICulture, System.Windows.FlowDirection.LeftToRight, new Typeface("Verdana"), 32.0, foreground, 1.0);
		DisplayDrawingContext.DrawText(formattedText, new System.Windows.Point(pointF_0.X, pointF_0.Y));
	}

	public static void QuickDrawText(double double_4, double double_5, double double_6, double double_7, string string_0, Font font_0, double double_8, double double_9, double double_10, System.Windows.Media.Color color_26)
	{
		FormattedText formattedText = new FormattedText(string_0, Thread.CurrentThread.CurrentUICulture, System.Windows.FlowDirection.LeftToRight, new Typeface("Verdana"), 32.0, System.Windows.Media.Brushes.Red, 1.0);
		System.Windows.Point origin = new System.Windows.Point(double_4, double_5);
		if (CurrentTransform != null)
		{
			origin = GetTransformedPoint(new System.Windows.Point(double_4, double_5));
		}
		DisplayDrawingContext.DrawText(formattedText, origin);
	}

	public static void QuickDrawText(FormattedText formattedText_0, UnitPoint unitPoint_0)
	{
		DisplayDrawingContext.DrawText(formattedText_0, new System.Windows.Point(unitPoint_0.XWhole, unitPoint_0.YWhole));
	}

	public static void QuickDrawText2D(double double_4, double double_5, string string_0)
	{
		System.Windows.Media.Brush foreground = ScreenBrush(new SolidColorBrush(Colors.Black));
		FormattedText formattedText = new FormattedText(string_0, Thread.CurrentThread.CurrentUICulture, System.Windows.FlowDirection.LeftToRight, new Typeface("Verdana"), 32.0, foreground, 1.0);
		DisplayDrawingContext.DrawText(formattedText, new System.Windows.Point(double_4, double_5));
	}

	public static void DrawText2D(double double_4, double double_5, string string_0, System.Windows.Media.Color color_26)
	{
		QuickDrawText2D(double_4, double_5, string_0);
	}

	public static void QuickDrawSpline(IEnumerable<System.Windows.Point> ienumerable_0, IEnumerable<System.Windows.Point> ienumerable_1, bool bool_2)
	{
		DrawSpline(ienumerable_0, ienumerable_1, CommonEnums.eDrawingColorType.DrawingColor, bool_2);
	}

	public static void DrawSpline(IEnumerable<System.Windows.Point> ienumerable_0, IEnumerable<System.Windows.Point> ienumerable_1, CommonEnums.eDrawingColorType eDrawingColorType_1, bool bool_2)
	{
		smethod_18(ienumerable_0, ienumerable_1, PenFromEnum(eDrawingColorType_1), bool_2);
	}

	private static void smethod_18(IEnumerable<System.Windows.Point> ienumerable_0, IEnumerable<System.Windows.Point> ienumerable_1, System.Windows.Media.Pen pen_32, bool bool_2)
	{
		DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen_32), smethod_19(ienumerable_0, CurrentTransform as Transform));
		if (bool_2)
		{
			System.Windows.Media.Pen pen = new System.Windows.Media.Pen(new SolidColorBrush(System.Windows.Media.Color.FromRgb(150, 0, 0)), 0.5);
			pen.DashStyle = DashStyles.Dot;
			System.Windows.Media.Pen pen2 = pen;
			DisplayDrawingContext.DrawGeometry(null, ScreenPen(pen2), smethod_20(ienumerable_1, CurrentTransform as Transform));
		}
	}

	private static Geometry smethod_19(IEnumerable<System.Windows.Point> ienumerable_0, Transform transform_0)
	{
		List<System.Windows.Point> list = ienumerable_0.ToList();
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			System.Windows.Point startPoint = ienumerable_0.ElementAtOrDefault(0);
			streamGeometryContext.BeginFigure(startPoint, isFilled: false, isClosed: false);
			for (int i = 1; i < list.Count; i++)
			{
				streamGeometryContext.LineTo(list[i], isStroked: true, isSmoothJoin: true);
			}
		}
		streamGeometry.Transform = transform_0;
		return streamGeometry;
	}

	private static Geometry smethod_20(IEnumerable<System.Windows.Point> ienumerable_0, Transform transform_0)
	{
		List<System.Windows.Point> list = ienumerable_0.ToList();
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			System.Windows.Point startPoint = ienumerable_0.ElementAtOrDefault(0);
			streamGeometryContext.BeginFigure(startPoint, isFilled: false, isClosed: false);
			for (int i = 1; i < list.Count; i++)
			{
				streamGeometryContext.LineTo(list[i], isStroked: true, isSmoothJoin: true);
			}
		}
		streamGeometry.Transform = transform_0;
		return streamGeometry;
	}

	public static void DrawImage(string string_0, double double_4, double double_5, double double_6, double double_7)
	{
		BitmapImage bitmapImage = new BitmapImage(new Uri(string_0));
		if (CurrentTransform != null)
		{
			System.Windows.Point transformedPoint = GetTransformedPoint(new System.Windows.Point(double_4, double_5));
			System.Windows.Point transformedPoint2 = GetTransformedPoint(new System.Windows.Point(double_6, double_7));
			DisplayDrawingContext.DrawImage(bitmapImage, new Rect(transformedPoint.X, transformedPoint.Y, Math.Abs(transformedPoint2.X), Math.Abs(transformedPoint2.Y)));
		}
		else
		{
			DisplayDrawingContext.DrawImage(bitmapImage, new Rect(double_4, double_5, bitmapImage.Width, bitmapImage.Height));
		}
	}

	public static void DrawImage(string string_0, CAMShapeTool camshapeTool_0)
	{
		UnitPoint unitPoint = new UnitPoint(camshapeTool_0.BoundingBox.Left, camshapeTool_0.BoundingBox.Bottom);
		double width = camshapeTool_0.BoundingBox.Width;
		double height = camshapeTool_0.BoundingBox.Height;
		double x = unitPoint.DrawingPoint.X;
		double y = unitPoint.DrawingPoint.Y;
		BitmapImage bitmapImage = new BitmapImage(new Uri(string_0));
		if (CurrentTransform != null)
		{
			Rect transformedRectangle = GetTransformedRectangle(new Rect(x, y, width, height), bool_2: false);
			DisplayDrawingContext.DrawImage(bitmapImage, transformedRectangle);
		}
		else
		{
			DisplayDrawingContext.DrawImage(bitmapImage, new Rect(x, y, bitmapImage.Width, bitmapImage.Height));
		}
	}

	public static void DrawImage(ImageSource imageSource_0, double double_4, double double_5, double double_6, double double_7)
	{
		if (CurrentTransform != null)
		{
			System.Windows.Point transformedPoint = GetTransformedPoint(new System.Windows.Point(double_4, double_5));
			System.Windows.Point transformedPoint2 = GetTransformedPoint(new System.Windows.Point(double_6, double_7));
			DisplayDrawingContext.DrawImage(imageSource_0, new Rect(transformedPoint.X, transformedPoint.Y, Math.Abs(transformedPoint2.X), Math.Abs(transformedPoint2.Y)));
		}
		else
		{
			DisplayDrawingContext.DrawImage(imageSource_0, new Rect(double_4, double_5, imageSource_0.Width, imageSource_0.Height));
		}
	}

	public static void DrawImage(ImageSource imageSource_0, double double_4, double double_5, double double_6, double double_7, double double_8 = 1.0, TransformGroup transformGroup_0 = null)
	{
		if (transformGroup_0 != null)
		{
			DisplayDrawingContext.PushTransform(transformGroup_0);
		}
		if (double_8 != 1.0)
		{
			DisplayDrawingContext.PushOpacity(double_8);
		}
		if (CurrentTransform != null)
		{
			System.Windows.Point transformedPoint = GetTransformedPoint(new System.Windows.Point(double_4, double_5));
			System.Windows.Point transformedPoint2 = GetTransformedPoint(new System.Windows.Point(double_6, double_7));
			DisplayDrawingContext.DrawImage(imageSource_0, new Rect(transformedPoint.X, transformedPoint.Y, Math.Abs(transformedPoint2.X), Math.Abs(transformedPoint2.Y)));
		}
		else
		{
			DisplayDrawingContext.DrawImage(imageSource_0, new Rect(double_4, double_5, imageSource_0.Width, imageSource_0.Height));
		}
		if (double_8 != 1.0)
		{
			DisplayDrawingContext.Pop();
		}
		if (transformGroup_0 != null)
		{
			DisplayDrawingContext.Pop();
		}
	}

	private static Geometry smethod_21(IEnumerable<System.Windows.Point> ienumerable_0, Transform transform_0)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		StreamGeometryContext streamGeometryContext_0 = streamGeometry.Open();
		try
		{
			System.Windows.Point startPoint = ienumerable_0.ElementAtOrDefault(0);
			streamGeometryContext_0.BeginFigure(startPoint, isFilled: true, isClosed: true);
			ienumerable_0.ToList().ForEach((System.Windows.Point point_0) =>
			{
				streamGeometryContext_0.LineTo(point_0, isStroked: true, isSmoothJoin: true);
			});
		}
		finally
		{
			if (streamGeometryContext_0 != null)
			{
				((IDisposable)streamGeometryContext_0).Dispose();
			}
		}
		streamGeometry.Transform = transform_0;
		return streamGeometry;
	}

	private static Geometry smethod_22(IEnumerable<System.Windows.Point> ienumerable_0, Transform transform_0)
	{
		PathFigure pathFigure = new PathFigure();
		int num = 0;
		foreach (System.Windows.Point item in ienumerable_0)
		{
			if (num == 0)
			{
				pathFigure.StartPoint = item;
				num++;
			}
			else
			{
				pathFigure.Segments.Add(new LineSegment(item, isStroked: true));
			}
		}
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.Figures.Add(pathFigure);
		if (transform_0 != null)
		{
			pathGeometry.Transform = transform_0;
		}
		return pathGeometry;
	}

	private static System.Windows.Media.Brush smethod_23(string string_0)
	{
		return new BrushConverter().ConvertFromString(string_0) as System.Windows.Media.Brush;
	}

	[CompilerGenerated]
	private static void smethod_24(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.MarkingColor, null);
	}

	[CompilerGenerated]
	private static void smethod_25(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.OpenShapeColor, null);
	}

	[CompilerGenerated]
	private static void smethod_26(IDrawObject idrawObject_0)
	{
		idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.CommonCutColor, null);
	}

	[CompilerGenerated]
	private static void smethod_27(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.MarkingColor, null);
	}

	[CompilerGenerated]
	private static void smethod_28(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.OpenShapeColor, null);
	}

	[CompilerGenerated]
	private static void smethod_29(IDrawObject idrawObject_0)
	{
		idrawObject_0.DrawShape(CommonEnums.eDrawingColorType.CommonCutColor, null);
	}
}
