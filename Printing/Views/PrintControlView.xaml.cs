using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using SteelsCAM.Localization;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SteelsCAM.Printing.ViewModels;

namespace SteelsCAM.Printing.Views;

public partial class PrintControlView : UserControl, IPrintControlView
{
	private APrintControlViewModel _viewModel;
	private bool _fitPreview = true;

	public IViewModel ViewModel
	{
		get => _viewModel;
		set => DataContext = _viewModel = value as APrintControlViewModel;
	}

	public string PreviewLabel => LocalizedText.Get("PrintPreview.WindowTitle");
	public string FitPreviewLabel => LocalizedText.Get("PrintPreview.FitPreview");
	public string PrinterLabel => LocalizedText.Get("PrintPreview.PrinterAndPaper");
	public string PrinterChoiceLabel => LocalizedText.Get("PrintPreview.Printer");
	public string PaperChoiceLabel => LocalizedText.Get("PrintPreview.PaperSize");
	public string OrientationChoiceLabel => LocalizedText.Get("PrintPreview.Orientation");

	public IReadOnlyList<KeyValuePair<PageOrientation, string>> Orientations { get; }

	public string PrinterErrorLabel => LocalizedText.Get("PrintPreview.PrinterSettingsError");
	public string ScaleLabel => LocalizedText.Get("PrintPreview.PrintScale");
	public string ActualSizeLabel => LocalizedText.Get("PrintPreview.PrintAtActualSize");
	public string FitPaperLabel => LocalizedText.Get("PrintPreview.FitToPaper");
	public string ApplyLabel => LocalizedText.Get("Common.Apply");
	public string PageNumbersLabel => LocalizedText.Get("PrintPreview.PrintPageNumbers");
	public string LoadingLabel => LocalizedText.Get("PrintPreview.Loading");
	public string CloseLabel => LocalizedText.Get("PrintPreview.Close");
	public string SendingToPrinterLabel => LocalizedText.Get("PrintPreview.SendingToPrinter");
	public string PrintLabel => LocalizedText.Get("PrintPreview.Print");
	public string SinglePageLabel => LocalizedText.Get("PrintPreview.SinglePage");
	public string PagesLabel => LocalizedText.Get("PrintPreview.Pages");
	public string PaperSizeLabel => LocalizedText.Get("PrintPreview.CustomPaper");

	internal string DescribeOrientation(PageOrientation orientation) =>
		orientation is PageOrientation.Landscape or PageOrientation.ReverseLandscape
			? LocalizedText.Get("PrintPreview.Landscape") : LocalizedText.Get("PrintPreview.Portrait");

	DocumentViewer IPrintControlView.DocumentViewer => null;

	public PrintControlView()
	{
		Orientations = new[]
		{
			new KeyValuePair<PageOrientation, string>(PageOrientation.Portrait, DescribeOrientation(PageOrientation.Portrait)),
			new KeyValuePair<PageOrientation, string>(PageOrientation.Landscape, DescribeOrientation(PageOrientation.Landscape))
		};
		InitializeComponent();
	}

	private void PrinterChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_viewModel != null && PrinterChoice.SelectedItem is PrintQueue printer && printer.FullName != _viewModel.CurrentPrinter?.FullName)
		{
			_viewModel.ApplyPrinterOptions(printer);
			PrinterChoice.GetBindingExpression(ComboBox.SelectedItemProperty)?.UpdateTarget();
		}
	}

	private void PaperChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_viewModel != null && PaperChoice.SelectedItem is PaperSize paper && paper != _viewModel.CurrentPaper)
		{
			_viewModel.ApplyPrinterOptions(_viewModel.CurrentPrinter, paper: paper);
			PaperChoice.GetBindingExpression(ComboBox.SelectedItemProperty)?.UpdateTarget();
		}
	}

	private void OrientationChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_viewModel != null && OrientationChoice.SelectedItem is KeyValuePair<PageOrientation, string> choice
			&& choice.Key != _viewModel.PageOrientation)
		{
			_viewModel.ApplyPrinterOptions(_viewModel.CurrentPrinter, orientation: choice.Key);
			if (choice.Key != _viewModel.PageOrientation)
			{
				OrientationChoice.GetBindingExpression(ComboBox.SelectedValueProperty)?.UpdateTarget();
			}
		}
	}

	public void SetPageNumberVisibility(Visibility visibility) => PageNumberMarker.Visibility = visibility;

	public void SetPrintingOptionsWaitCurtainVisibility(Visibility visibility) => PrintingOptionsWaitCurtain.Visibility = visibility;

	public StackPanel GetPagePreviewContainer() => PagePreviewContainer;

	public ScrollViewer GetSv() => sv;

	public void ScalePreviewPaneVisibility(bool isVisible) { }

	public void ResizeButtonVisibility(bool isVisible) { }

	public void PrintingOptionsWaitCurtainVisibility(bool isVisible) =>
		SetPrintingOptionsWaitCurtainVisibility(isVisible ? Visibility.Visible : Visibility.Collapsed);

	public void ScalePreviewNode(ScaleTransform scaleTransform) { }

	internal void EnablePrintingOptionsSet(bool isEnabled) => PageNumberMarker.IsEnabled = isEnabled;

	private void FitPreview_Click(object sender, RoutedEventArgs e) => SetPreviewFit(true);

	private void ActualPreview_Click(object sender, RoutedEventArgs e) => SetPreviewFit(false);

	private void PreviewViewport_SizeChanged(object sender, SizeChangedEventArgs e) => UpdatePreviewZoom();

	internal void SetPreviewFit(bool fit)
	{
		_fitPreview = fit;
		UpdatePreviewZoom();
	}

	internal void UpdatePreviewZoom()
	{
		if (PagePreviewContainer == null || sv == null || FitPreviewButton == null || ActualPreviewButton == null)
		{
			return;
		}
		double scale = 1.0;
		if (_fitPreview && PagePreviewContainer.Children.Count > 0)
		{
			PagePreviewContainer.LayoutTransform = Transform.Identity;
			PagePreviewContainer.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desired = PagePreviewContainer.DesiredSize;
			double width = sv.ActualWidth - sv.Padding.Left - sv.Padding.Right - 4;
			double height = sv.ActualHeight - sv.Padding.Top - sv.Padding.Bottom - 4;
			if (width > 0 && height > 0 && desired.Width > 0 && desired.Height > 0)
			{
				scale = Math.Min(1.0, Math.Min(width / desired.Width, height / desired.Height));
			}
		}
		PagePreviewContainer.LayoutTransform = new ScaleTransform(scale, scale);
		FitPreviewButton.SetResourceReference(BackgroundProperty, _fitPreview ? "ThemeSelected" : "ThemeRaised");
		ActualPreviewButton.SetResourceReference(BackgroundProperty, _fitPreview ? "ThemeRaised" : "ThemeSelected");
	}
}
