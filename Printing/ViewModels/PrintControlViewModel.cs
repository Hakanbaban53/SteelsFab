using System;
using System.Drawing.Printing;
using System.Globalization;
using System.Printing;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Prism.Commands;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.ViewModels;

public sealed class PrintControlViewModel : APrintControlViewModel
{
	private bool _fitToPaper;
	private string _scaleRatio;
	private double _scale;

	public DrawingVisual DrawingVisual { get; init; }

	public ICommand ApplyFitToPaperCommand { get; }
	public ICommand ApplyFitToScaleRatioCommand { get; }

	public string ScaleRatio
	{
		get => _scaleRatio;
		set => SetProperty(ref _scaleRatio, value);
	}

	public PrintControlViewModel(PrintControlView view) : base(view)
	{
		ApplyFitToPaperCommand = new DelegateCommand(async () => await UpdatePreviewAsync(() => _fitToPaper = true));
		ApplyFitToScaleRatioCommand = new DelegateCommand(ExecuteFitToScaleRatio);
	}

	protected override void ResetScale()
	{
		_fitToPaper = false;
		_scale = 1.0;
		ScaleRatio = "1";
	}

	protected override void ReloadPreview()
	{
		if (CurrentPaper == null || DrawingVisual?.Drawing == null)
		{
			return;
		}

		Size printSize = GetPrintSize(CurrentPaper, PageOrientation);
		Thickness margin = GetPrinterMargins(printSize);
		double scale = _scale;
		if (_fitToPaper)
		{
			Rect bounds = DrawingVisual.Drawing.Bounds;
			Thickness contentMargin = VisualPaginator.GetContentMargins(margin, IsMarkPageNumbers);
			scale = Math.Min(
				(printSize.Width - contentMargin.Left - contentMargin.Right) / bounds.Width,
				(printSize.Height - contentMargin.Top - contentMargin.Bottom) / bounds.Height);
			_scale = scale;
			ScaleRatio = scale.ToString("G4", CultureInfo.CurrentCulture);
		}
		ReloadPreview(scale, margin, PageOrientation, CurrentPaper);
	}

	private void ReloadPreview(double scale, Thickness margin, PageOrientation pageOrientation, PaperSize paperSize)
	{
		try
		{
			Size printSize = GetPrintSize(paperSize, pageOrientation);
			var paginator = new VisualPaginator(GetScaledVisual(scale), printSize, margin);
			paginator.Initialize(IsMarkPageNumbers);
			Paginator = paginator;
			ApproaxNumberOfPages = paginator.PageCount;
			DisplayPagePreviewsAll(paginator, paginator.HorizontalPageCount);
		}
		catch (Exception)
		{
			Paginator = null;
			ApproaxNumberOfPages = 0;
			ClearPagePreviews();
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

	private async void ExecuteFitToScaleRatio()
	{
		if (!TryParseScale(ScaleRatio, CultureInfo.CurrentCulture, out double scale))
		{
			ScaleRatio = _scale.ToString("G4", CultureInfo.CurrentCulture);
			return;
		}

		await UpdatePreviewAsync(() =>
		{
			_fitToPaper = false;
			_scale = scale;
		});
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
