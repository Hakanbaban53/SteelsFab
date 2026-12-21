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
    /// <summary>Hosts the print preview, printer settings, and print actions.</summary>
    public partial class PrintControlView : UserControl
    {
        private APrintControlViewModel? _viewModel;
        private bool _fitPreview = true;
        private bool _changingSelection;
        private bool _settingsBelowPreview;

        internal APrintControlViewModel ViewModel
        {
            set => DataContext = _viewModel = value;
        }

        /// <summary>Occurs when the user requests to close the preview while it is idle.</summary>
        public event EventHandler? Finished;
        /// <summary>Indicates whether the preview can close immediately.</summary>
        public bool CanDismiss => _viewModel?.IsBusy != true;

        /// <summary>Gets the localized preview title used by the window and the print job.</summary>
        public static string PreviewLabel => LocalizedText.GetRequired("PrintPreview.WindowTitle");
        /// <summary>Gets the localized caption for fitting the preview to the viewport.</summary>
        public static string FitPreviewLabel => LocalizedText.GetRequired("PrintPreview.FitPreview");
        /// <summary>Gets the localized printer settings heading.</summary>
        public static string PrinterLabel => LocalizedText.GetRequired("PrintPreview.PrinterAndPaper");
        /// <summary>Gets the localized caption for the printer selector.</summary>
        public static string PrinterChoiceLabel => LocalizedText.GetRequired("PrintPreview.Printer");
        /// <summary>Gets the localized caption for the paper selector.</summary>
        public static string PaperChoiceLabel => LocalizedText.GetRequired("PrintPreview.PaperSize");
        /// <summary>Gets the localized caption for the orientation selector.</summary>
        public static string OrientationChoiceLabel => LocalizedText.GetRequired("PrintPreview.Orientation");
        /// <summary>Gets the localized printer error message.</summary>
        public static string PrinterErrorLabel => LocalizedText.GetRequired("PrintPreview.PrinterSettingsError");
        /// <summary>Gets the localized caption for the print scale field.</summary>
        public static string ScaleLabel => LocalizedText.GetRequired("PrintPreview.PrintScale");
        /// <summary>Gets the localized caption for restoring the original scale.</summary>
        public static string ActualSizeLabel => LocalizedText.GetRequired("PrintPreview.PrintAtActualSize");
        /// <summary>Gets the localized caption for fitting the drawing to the paper.</summary>
        public static string FitPaperLabel => LocalizedText.GetRequired("PrintPreview.FitToPaper");
        /// <summary>Gets the localized caption for applying the entered scale.</summary>
        public static string ApplyLabel => LocalizedText.GetRequired("Common.Apply");
        /// <summary>Gets the localized caption for the page-number option.</summary>
        public static string PageNumbersLabel => LocalizedText.GetRequired("PrintPreview.PrintPageNumbers");
        /// <summary>Gets the localized message shown while the preview loads.</summary>
        public static string LoadingLabel => LocalizedText.GetRequired("PrintPreview.Loading");
        /// <summary>Gets the localized caption for dismissing the preview.</summary>
        public static string CloseLabel => LocalizedText.GetRequired("PrintPreview.Close");
        /// <summary>Gets the localized message shown while a job is being submitted.</summary>
        public static string SendingToPrinterLabel => LocalizedText.GetRequired("PrintPreview.SendingToPrinter");
        /// <summary>Gets the localized caption for submitting a print job.</summary>
        public static string PrintLabel => LocalizedText.GetRequired("PrintPreview.Print");

        /// <summary>Gets the localized page orientation choices.</summary>
        public IReadOnlyList<KeyValuePair<PageOrientation, string>> Orientations { get; } =
        [
            new(PageOrientation.Portrait, LocalizedText.GetRequired("PrintPreview.Portrait")),
            new(PageOrientation.Landscape, LocalizedText.GetRequired("PrintPreview.Landscape"))
        ];

        /// <summary>Initializes the print preview controls.</summary>
        public PrintControlView()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        /// <inheritdoc/>
        protected override async void OnLoaded(RoutedEventArgs e)
        {
            base.OnLoaded(e);
            if (_viewModel != null)
            {
                await _viewModel.InitializePreviewAsync().ConfigureAwait(true);
            }
        }

        /// <inheritdoc/>
        protected override void OnUnloaded(RoutedEventArgs e)
        {
            _viewModel?.ClearPagePreviews();
            base.OnUnloaded(e);
        }

        internal void RequestClose()
        {
            if (CanDismiss)
            {
                Finished?.Invoke(this, EventArgs.Empty);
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
                await _viewModel.ApplyPrinterOptions(printer).ConfigureAwait(true);
                RestorePrinterSelection();
            }
        }

        private async void PaperChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_changingSelection && _viewModel is { IsBusy: false }
                && PaperChoice.SelectedItem is PrintPaper paper && paper != _viewModel.CurrentPaper)
            {
                await _viewModel.ApplyPrinterOptions(_viewModel.CurrentPrinter, paper: paper).ConfigureAwait(true);
                RestorePrinterSelection();
            }
        }

        private async void OrientationChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_changingSelection && _viewModel is { IsBusy: false }
                && OrientationChoice.SelectedItem is KeyValuePair<PageOrientation, string> choice
                && choice.Key != _viewModel.PageOrientation)
            {
                await _viewModel.ApplyPrinterOptions(_viewModel.CurrentPrinter, orientation: choice.Key).ConfigureAwait(true);
                RestorePrinterSelection();
            }
        }

        private void RestorePrinterSelection()
        {
            if (_viewModel is not { } viewModel)
            {
                return;
            }

            _changingSelection = true;
            PrinterChoice.SetCurrentValue(Avalonia.Controls.Primitives.SelectingItemsControl.SelectedItemProperty, viewModel.CurrentPrinter);
            PaperChoice.SetCurrentValue(Avalonia.Controls.Primitives.SelectingItemsControl.SelectedItemProperty, viewModel.CurrentPaper);
            OrientationChoice.SetCurrentValue(Avalonia.Controls.Primitives.SelectingItemsControl.SelectedValueProperty, viewModel.PageOrientation);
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
