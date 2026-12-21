using System;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Media;
using Prism.Commands;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Views;
using SteelsCAM.Printing.Utils;

namespace SteelsCAM.Printing.ViewModels
{
    /// <summary>Paginates an Avalonia drawing for print preview and submission.</summary>
    public sealed class PrintControlViewModel : APrintControlViewModel
    {
        private bool _fitToPaper;
        private string _scaleRatio = "1";
        private double _scale;

        /// <summary>Gets the drawing to paginate and print.</summary>
        public required Drawing Drawing { get; init; }
        internal Rect DrawingBounds { get; init; }

        /// <summary>Gets the command that scales the drawing to fit one sheet.</summary>
        public ICommand ApplyFitToPaperCommand { get; }
        /// <summary>Gets the command that applies the entered scale ratio.</summary>
        public ICommand ApplyFitToScaleRatioCommand { get; }

        /// <summary>Gets or sets the displayed print scale as a decimal or a colon-separated ratio.</summary>
        public string ScaleRatio
        {
            get => _scaleRatio;
            set => SetProperty(ref _scaleRatio, value);
        }

        /// <summary>Initializes the scale commands for the supplied view.</summary>
        public PrintControlViewModel(PrintControlView view) : base(view)
        {
            ApplyFitToPaperCommand = new DelegateCommand(async () => await UpdatePreviewAsync(() => _fitToPaper = true).ConfigureAwait(false));
            ApplyFitToScaleRatioCommand = new DelegateCommand(ExecuteFitToScaleRatio);
        }

        /// <inheritdoc/>
        protected override void ResetScale()
        {
            _fitToPaper = false;
            _scale = 1.0;
            ScaleRatio = "1";
        }

        /// <inheritdoc/>
        protected override void ReloadPreview()
        {
            if (CurrentPaper is not { } paper)
            {
                return;
            }

            Size printSize = GetPrintSize(paper, PageOrientation);
            Thickness margin = PrinterMargins;
            Rect bounds = DrawingBounds;
            double scale = _scale;
            if (_fitToPaper)
            {
                Thickness contentMargin = VisualPaginator.GetContentMargins(margin, IsMarkPageNumbers);
                scale = Math.Min(
                    (printSize.Width - contentMargin.Left - contentMargin.Right) / bounds.Width,
                    (printSize.Height - contentMargin.Top - contentMargin.Bottom) / bounds.Height);
                _scale = scale;
                ScaleRatio = scale.ToString("G4", CultureInfo.CurrentCulture);
            }
            try
            {
                VisualPaginator paginator = new(bounds, scale, printSize, margin, IsMarkPageNumbers);
                ApproaxNumberOfPages = paginator.PageCount;
                DisplayPagePreviewsAll(paginator, Drawing);
            }
            catch (Exception error) when (error is ArgumentException or OverflowException)
            {
                ApproaxNumberOfPages = 0;
                ClearPagePreviews();
            }
        }

        /// <summary>Gets the paper size in the requested orientation.</summary>
        public static Size GetPrintSize(PrintPaper paper, PageOrientation orientation)
        {
            ArgumentNullException.ThrowIfNull(paper);

            return orientation == PageOrientation.Landscape
                ? new Size(paper.PortraitSize.Height, paper.PortraitSize.Width)
                : paper.PortraitSize;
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
            }).ConfigureAwait(false);
        }

        /// <summary>Parses a positive finite print scale using the supplied culture.</summary>
        public static bool TryParseScale(string? input, CultureInfo culture, out double scale)
        {
            scale = 0.0;
            string[]? terms = input?.Split(':');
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
}
