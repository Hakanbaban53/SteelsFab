using System;
using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.Printing;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SteelsCAM.Printing.Extensions;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.Views;
using Prism.Commands;
using Unity;

namespace SteelsCAM.Printing.ViewModels;

public class PrintControlViewModel : APrintControlViewModel, IPrintControlViewModel, IViewModel
{
	public static readonly DependencyProperty ScaleRatioProperty = DependencyProperty.Register("ScaleRatio", typeof(string), typeof(PrintControlViewModel), new FrameworkPropertyMetadata());

	public static readonly DependencyProperty ScaleProperty = DependencyProperty.Register("Scale", typeof(double), typeof(PrintControlViewModel), new FrameworkPropertyMetadata());

	private bool _fitToPaper;

	public DrawingVisual DrawingVisual { get; set; }

	public ICommand ResizeCommand { get; set; }

	public ICommand ApplyScaleCommand { get; set; }

	public ICommand CancelScaleCommand { get; set; }

	public ICommand ApplyFitToPaperCommand { get; set; }

	public ICommand ApplyFitToScaleRatioCommand { get; set; }

	public string ScaleRatio
	{
		get
		{
			return (string)GetValue(ScaleRatioProperty);
		}
		set
		{
			SetValue(ScaleRatioProperty, value);
		}
	}

	public double Scale
	{
		get
		{
			return (double)GetValue(ScaleProperty);
		}
		set
		{
			SetValue(ScaleProperty, value);
		}
	}

	public double ScaleFactor { get; set; }

	public PrintControlViewModel(PrintControlView view, IUnityContainer unityContainer)
		: base(view, unityContainer)
	{
		ResizeCommand = new DelegateCommand<object>(ExecuteResize);
		ApplyScaleCommand = new DelegateCommand<object>(ExecuteApplyScale);
		CancelScaleCommand = new DelegateCommand<object>(ExecuteCancelScale);
		ApplyFitToPaperCommand = new DelegateCommand<object>(ExecuteFitToPaper);
		ApplyFitToScaleRatioCommand = new DelegateCommand<object>(ExecuteFitToScaleRatio);
		PrintControlView.ResizeButtonVisibility(isVisible: true);
		PrintControlView.SetPageNumberVisibility(Visibility.Visible);
	}

	public void ExecuteResize(object parameter)
	{
		PrintControlView.ScalePreviewPaneVisibility(isVisible: true);
	}

	private void ExecuteCancelScale(object parameter)
	{
		ScaleCanceling = true;
		Scale = OldScale;
		PrintControlView.ScalePreviewPaneVisibility(isVisible: false);
		ScaleCanceling = false;
	}

	private void ExecuteApplyScale(object parameter)
	{
		OldScale = Scale;
		PrintControlView.ScalePreviewPaneVisibility(isVisible: false);
		ReloadPreview();
	}

	public override void InitializeProperties()
	{
		ResetScale();
		base.InitializeProperties();
	}

	public void ResetScale()
	{
		_fitToPaper = false;
		OldScale = 1.0;
		Scale = 1.0;
		ScaleRatio = "1";
		PrintControlView.ScalePreviewPaneVisibility(isVisible: false);
	}

	public override void ReloadPreview()
	{
		if (CurrentPaper == null || DrawingVisual?.Drawing == null)
		{
			return;
		}

		Size printSize = GetPrintSize(CurrentPaper, PageOrientation);
		Thickness margin = GetPrinterMargins(printSize);
		double scale = Scale;
		if (_fitToPaper)
		{
			Rect bounds = DrawingVisual.Drawing.Bounds;
			Thickness contentMargin = VisualPaginator.GetContentMargins(margin, IsMarkPageNumbers);
			scale = Math.Min(
				(printSize.Width - contentMargin.Left - contentMargin.Right) / bounds.Width,
				(printSize.Height - contentMargin.Top - contentMargin.Bottom) / bounds.Height);
			Scale = scale;
			ScaleRatio = scale.ToString("G4", CultureInfo.CurrentCulture);
		}
		ReloadPreview(scale, margin, PageOrientation, CurrentPaper);
	}

	public void ReloadPreview(double scale, Thickness margin, PageOrientation pageOrientation, PaperSize paperSize)
	{
		try
		{
			ReloadingPreview = true;
			ShowWaitScreen();
			Size printSize = GetPrintSize(paperSize, pageOrientation);
			CreatePaginator(GetScaledVisual(scale), margin, printSize);
			var paginator = (VisualPaginator)Paginator;
			paginator.Initialize(IsMarkPageNumbers);
			PagesAcross = paginator.HorizontalPageCount;
			ApproaxNumberOfPages = MaxCopies = paginator.PageCount;
			DisplayPagePreviewsAll(paginator);
		}
		catch (Exception)
		{
			Paginator = null;
			ApproaxNumberOfPages = 0;
			PrintControlView.GetPagePreviewContainer().Children.Clear();
		}
		finally
		{
			ReloadingPreview = false;
			WaitScreen.Hide();
		}
	}

	private Thickness GetPrinterMargins(Size paper)
	{
		try
		{
			PageImageableArea area = CurrentPrinter?.GetPrintCapabilities(CurrentPrinter.UserPrintTicket).PageImageableArea;
			if (area != null)
			{
				double left = Math.Max(0.0, area.OriginWidth);
				double top = Math.Max(0.0, area.OriginHeight);
				double right = Math.Max(0.0, paper.Width - left - area.ExtentWidth);
				double bottom = Math.Max(0.0, paper.Height - top - area.ExtentHeight);
				if (left + right < paper.Width && top + bottom < paper.Height)
				{
					return new Thickness(left, top, right, bottom);
				}
			}
		}
		catch (PrintSystemException)
		{
		}
		return default;
	}

	private DrawingVisual GetScaledVisual(double scale)
	{
		Rect bounds = DrawingVisual.Drawing.Bounds;
		if (scale == 1.0 && bounds.X == 0.0 && bounds.Y == 0.0)
		{
			return DrawingVisual;
		}
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.PushTransform(new ScaleTransform(scale, scale));
			drawingContext.PushTransform(new TranslateTransform(-bounds.X, -bounds.Y));
			drawingContext.DrawDrawing(DrawingVisual.Drawing);
		}
		return drawingVisual;
	}

	public static Size GetPrintSize(PaperSize paper, PageOrientation orientation)
	{
		const double dipsPerHundredthOfInch = 96.0 / 100.0;
		double width = paper.Width * dipsPerHundredthOfInch;
		double height = paper.Height * dipsPerHundredthOfInch;
		return orientation is PageOrientation.Landscape or PageOrientation.ReverseLandscape
			? new Size(height, width) : new Size(width, height);
	}

	private void ShowWaitScreen()
	{
		if (FullScreenPrintWindow != null)
		{
			WaitScreen.Show("Loading...");
		}
	}

	protected virtual void CreatePaginator(DrawingVisual visual, Thickness margin, Size printSize)
	{
		Paginator = new VisualPaginator(visual, printSize, margin, margin, preservePhysicalScale: true);
	}

	public void ShowPrintPreview()
	{
		if (FullScreenPrintWindow != null)
		{
			FullScreenPrintWindow.Content = null;
		}
		CreatePrintPreviewWindow();
		Loading = true;
		IsSetPrintingOptionsEnabled = false;
		IsCancelPrintingOptionsEnabled = false;
		if (FullScreenPrintWindow != null)
		{
			FullScreenPrintWindow.ShowDialog();
		}
		ApplicationExtention.MainWindow = null;
	}

	public void ShowPrintPreview(DataTable dataTable)
	{
		DataTableUtil.Validate(dataTable);
	}

	public static IPrintControlViewModel Create()
	{
		UnityContainer unityContainer = new UnityContainer();
		PrintEngineModule.Initialize(unityContainer);
		return unityContainer.Resolve<IPrintControlViewModel>();
	}

	private void ExecuteFitToPaper(object parameter)
	{
		_fitToPaper = true;
		ReloadPreview();
	}

	private void ExecuteFitToScaleRatio(object parameter)
	{
		if (!TryParseScale(ScaleRatio, CultureInfo.CurrentCulture, out double scale))
		{
			ScaleRatio = Scale.ToString("G4", CultureInfo.CurrentCulture);
			return;
		}
		_fitToPaper = false;
		Scale = scale;
		OldScale = scale;
		ReloadPreview();
	}

	public static bool TryParseScale(string input, CultureInfo culture, out double scale)
	{
		scale = 0.0;
		string[] terms = input?.Split(':');
		if (terms == null || terms.Length > 2 || !double.TryParse(terms[0], NumberStyles.Float, culture, out double numerator))
		{
			return false;
		}
		double denominator = 1.0;
		if (terms.Length == 2 && !double.TryParse(terms[1], NumberStyles.Float, culture, out denominator))
		{
			return false;
		}
		scale = numerator / denominator;
		return numerator > 0.0 && denominator > 0.0 && scale > 0.0 && !double.IsInfinity(scale);
	}
}
