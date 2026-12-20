using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.Localization;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Utils;

namespace SteelsCAM.Printing.Views
{
    public partial class PrintControlView : UserControl
    {
        private APrintControlViewModel _viewModel;
        private bool _fitPreview = true;
        private bool _changingSelection;
        private bool _settingsBelowPreview;

        internal APrintControlViewModel ViewModel
        {
            set => DataContext = _viewModel = value;
        }

        public event Action Finished;
        public bool CanDismiss => _viewModel?.IsBusy != true;

        public static string PreviewLabel => LocalizedText.Get("PrintPreview.WindowTitle");
        public static string FitPreviewLabel => LocalizedText.Get("PrintPreview.FitPreview");
        public static string PrinterLabel => LocalizedText.Get("PrintPreview.PrinterAndPaper");
        public static string PrinterChoiceLabel => LocalizedText.Get("PrintPreview.Printer");
        public static string PaperChoiceLabel => LocalizedText.Get("PrintPreview.PaperSize");
        public static string OrientationChoiceLabel => LocalizedText.Get("PrintPreview.Orientation");
        public static string PrinterErrorLabel => LocalizedText.Get("PrintPreview.PrinterSettingsError");
        public static string ScaleLabel => LocalizedText.Get("PrintPreview.PrintScale");
        public static string ActualSizeLabel => LocalizedText.Get("PrintPreview.PrintAtActualSize");
        public static string FitPaperLabel => LocalizedText.Get("PrintPreview.FitToPaper");
        public static string ApplyLabel => LocalizedText.Get("Common.Apply");
        public static string PageNumbersLabel => LocalizedText.Get("PrintPreview.PrintPageNumbers");
        public static string LoadingLabel => LocalizedText.Get("PrintPreview.Loading");
        public static string CloseLabel => LocalizedText.Get("PrintPreview.Close");
        public static string SendingToPrinterLabel => LocalizedText.Get("PrintPreview.SendingToPrinter");
        public static string PrintLabel => LocalizedText.Get("PrintPreview.Print");

        public IReadOnlyList<KeyValuePair<PageOrientation, string>> Orientations { get; } =
        [
            new(PageOrientation.Portrait, LocalizedText.Get("PrintPreview.Portrait")),
            new(PageOrientation.Landscape, LocalizedText.Get("PrintPreview.Landscape"))
        ];

        public PrintControlView()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        protected override async void OnLoaded(RoutedEventArgs e)
        {
            base.OnLoaded(e);
            if (_viewModel != null)
            {
                await _viewModel.InitializePreviewAsync().ConfigureAwait(false);
            }
        }

        protected override void OnUnloaded(RoutedEventArgs e)
        {
            _viewModel?.ClearPagePreviews();
            base.OnUnloaded(e);
        }

        internal void RequestClose()
        {
            if (CanDismiss)
            {
                Finished?.Invoke();
            }
        }

        private void PrintControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            bool compact = e.NewSize.Width < 660;
            Classes.Set("compact", compact);
            bool stackSettings = compact && (e.NewSize.Width < 560 || e.NewSize.Height >= 400);
            if (_settingsBelowPreview == stackSettings)
            {
                return;
            }

            _settingsBelowPreview = stackSettings;
            Classes.Set("stacked", stackSettings);
            PreviewBody.ColumnDefinitions[1].Width = new GridLength(stackSettings ? 0 : 280);
            PreviewBody.RowDefinitions[1].Height = stackSettings ? new GridLength(1.2, GridUnitType.Star) : new GridLength(0);
            Grid.SetColumn(PrintSettingsPanel, stackSettings ? 0 : 1);
            Grid.SetRow(PrintSettingsPanel, stackSettings ? 1 : 0);
        }

        private async void PrinterChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_changingSelection && _viewModel is { IsBusy: false }
                && PrinterChoice.SelectedItem is PrintDestination printer && printer.FullName != _viewModel.CurrentPrinter?.FullName)
            {
                await _viewModel.ApplyPrinterOptions(printer).ConfigureAwait(false);
                RestorePrinterSelection();
            }
        }

        private async void PaperChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_changingSelection && _viewModel is { IsBusy: false }
                && PaperChoice.SelectedItem is PrintPaper paper && paper != _viewModel.CurrentPaper)
            {
                await _viewModel.ApplyPrinterOptions(_viewModel.CurrentPrinter, paper: paper).ConfigureAwait(false);
                RestorePrinterSelection();
            }
        }

        private async void OrientationChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_changingSelection && _viewModel is { IsBusy: false }
                && OrientationChoice.SelectedItem is KeyValuePair<PageOrientation, string> choice
                && choice.Key != _viewModel.PageOrientation)
            {
                await _viewModel.ApplyPrinterOptions(_viewModel.CurrentPrinter, orientation: choice.Key).ConfigureAwait(false);
                RestorePrinterSelection();
            }
        }

        private void RestorePrinterSelection()
        {
            _changingSelection = true;
            PrinterChoice.SetCurrentValue(Avalonia.Controls.Primitives.SelectingItemsControl.SelectedItemProperty, _viewModel.CurrentPrinter);
            PaperChoice.SetCurrentValue(Avalonia.Controls.Primitives.SelectingItemsControl.SelectedItemProperty, _viewModel.CurrentPaper);
            OrientationChoice.SetCurrentValue(Avalonia.Controls.Primitives.SelectingItemsControl.SelectedValueProperty, _viewModel.PageOrientation);
            _changingSelection = false;
        }

        internal StackPanel GetPagePreviewContainer()
        {
            return PagePreviewContainer;
        }

        private void FitPreview_Click(object sender, RoutedEventArgs e)
        {
            SetPreviewFit(true);
        }

        private void ActualPreview_Click(object sender, RoutedEventArgs e)
        {
            SetPreviewFit(false);
        }

        private void PreviewViewport_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdatePreviewZoom();
        }

        private void SetPreviewFit(bool fit)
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
                PagePreviewContainer.Measure(Size.Infinity);
                Size desired = PagePreviewContainer.DesiredSize;
                double width = sv.Bounds.Width - sv.Padding.Left - sv.Padding.Right - 4;
                double height = sv.Bounds.Height - sv.Padding.Top - sv.Padding.Bottom - 4;
                if (width > 0 && height > 0 && desired.Width > 0 && desired.Height > 0)
                {
                    scale = Math.Min(1.0, Math.Min(width / desired.Width, height / desired.Height));
                }
            }
            PagePreviewTransform.LayoutTransform = new ScaleTransform(scale, scale);
            FitPreviewButton.Classes.Set("selected", _fitPreview);
            ActualPreviewButton.Classes.Set("selected", !_fitPreview);
        }
    }
}
