using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcCursorImage : UserControl, IComponentConnector
{
	private CommonEnums.eApplicationMode eApplicationMode_0;

	private bool bool_0;

	[CompilerGenerated]
	private WPFCommonCanvas wpfcommonCanvas_0;

	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	public WPFCommonCanvas CurrentCanvas
	{
		[CompilerGenerated]
		get
		{
			return wpfcommonCanvas_0;
		}
		[CompilerGenerated]
		set
		{
			wpfcommonCanvas_0 = value;
		}
	}

	public double WidthCenter
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public double HeightCenter
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	private UcCursorImage()
	{
		InitializeComponent();
	}

	public UcCursorImage(CommonEnums.eApplicationMode eApplicationMode_1, WPFCommonCanvas wpfcommonCanvas_1)
	{
		InitializeComponent();
		eApplicationMode_0 = eApplicationMode_1;
		CurrentCanvas = wpfcommonCanvas_1;
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (eApplicationMode_0 == CommonEnums.eApplicationMode.CAM || eApplicationMode_0 == CommonEnums.eApplicationMode.PipeCam)
		{
			SetCursorImage(CommonEnums.CursorType.DefaultArrow);
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (CurrentCanvas != null)
		{
			CurrentCanvas.OnMouseLeftButtonDown(this, e);
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		if (CurrentCanvas != null)
		{
			CurrentCanvas.OnMouseLeftButtonUp(this, e);
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (CurrentCanvas != null)
		{
			CurrentCanvas.OnMouseMove(this, e);
		}
	}

	protected override void OnMouseRightButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseRightButtonDown(e);
		if (CurrentCanvas != null)
		{
			CurrentCanvas.OnMouseRightButtonDown(this, e);
		}
	}

	public void SetToolTip(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			labelToolTip.Content = string_0.Trim();
			labelToolTip.Visibility = Visibility.Visible;
		}
		else
		{
			labelToolTip.Visibility = Visibility.Collapsed;
		}
	}

	public void SetCursorImage(CommonEnums.CursorType cursorType_0)
	{
		string text = string.Empty;
		switch (cursorType_0)
		{
		case CommonEnums.CursorType.DefaultArrow:
			text = "imgDefaultArrow";
			break;
		case CommonEnums.CursorType.ArrowWithSquare:
			text = "imgArrowWithSquare";
			break;
		case CommonEnums.CursorType.Crosshair:
			text = "imgCrossHair";
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Image image = FindResource(text) as Image;
		gridContainer.Children.Clear();
		gridContainer.Children.Add(image);
		WidthCenter = image.Width / 2.0;
		HeightCenter = image.Height / 2.0;
		switch (cursorType_0)
		{
		case CommonEnums.CursorType.ArrowWithSquare:
			WidthCenter = 4.0;
			HeightCenter = 4.0;
			break;
		case CommonEnums.CursorType.DefaultArrow:
			WidthCenter = 0.0;
			HeightCenter = 0.0;
			break;
		}
		switch (eApplicationMode_0)
		{
		case CommonEnums.eApplicationMode.CAD:
			method_0(cursorType_0);
			break;
		case CommonEnums.eApplicationMode.CAM:
		case CommonEnums.eApplicationMode.PipeCam:
			method_1(cursorType_0);
			break;
		}
		bool disableResize = CanvasDirect2D.DisableResize;
		try
		{
			CanvasDirect2D.DisableResize = true;
			UpdateLayout();
		}
		finally
		{
			CanvasDirect2D.DisableResize = disableResize;
		}
	}

	private void method_0(CommonEnums.CursorType cursorType_0)
	{
		labelToolTip.Margin = new Thickness(-34.0, 0.0, 0.0, 8.0);
		switch (cursorType_0)
		{
		case CommonEnums.CursorType.ArrowWithSquare:
			labelToolTip.Margin = new Thickness(-10.0, 22.0, 0.0, 0.0);
			break;
		case CommonEnums.CursorType.DefaultArrow:
			labelToolTip.Margin = new Thickness(-18.0, 0.0, 0.0, -10.0);
			break;
		}
	}

	private void method_1(CommonEnums.CursorType cursorType_0)
	{
		labelToolTip.Margin = new Thickness(-34.0, 0.0, 0.0, 8.0);
		switch (cursorType_0)
		{
		case CommonEnums.CursorType.ArrowWithSquare:
			labelToolTip.Margin = new Thickness(-14.0, 0.0, 0.0, -12.0);
			break;
		case CommonEnums.CursorType.DefaultArrow:
			labelToolTip.Margin = new Thickness(-18.0, 0.0, 0.0, 10.0);
			break;
		}
	}
}
