using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Prism.Commands;
using Prism.Mvvm;
using SteelsCAM.Localization;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.ViewModels
{
    /// <summary>Coordinates print preview, printer options, and print submission.</summary>
    public abstract class APrintControlViewModel : BindableBase
    {
        private IReadOnlyList<PrintDestination> _printers = [];
        private PrintDestination? _currentPrinter;
        private IReadOnlyList<PrintPaper> _paperSizes = [];
        private PrintPaper? _currentPaper;
        private PageOrientation _pageOrientation = PageOrientation.Portrait;
        private bool _isMarkPageNumbers = true;
        private bool _hasPrinterError;
        private bool _isPrinting;
        private bool _isLoadingPrinterOptions;
        private bool _isLoadingPreview;
        private int _pageCount;
        private VisualPaginator? _printLayout;
        private Drawing? _printDrawing;
        /// <summary>Gets the selected printer’s nonprintable margins.</summary>
        protected Thickness PrinterMargins { get; private set; }
        /// <summary>Gets the view that owns this print preview.</summary>
        protected PrintControlView PrintControlView { get; }
        private readonly PrintUtility _printUtility = new();
        internal Func<Window, string, string?>? SelectOutputFile { get; init; }

        /// <summary>Gets the printing destinations reported by the operating system.</summary>
        public IReadOnlyList<PrintDestination> Printers
        {
            get => _printers;
            private set => SetProperty(ref _printers, value);
        }

        /// <summary>Gets the selected print destination, if one is available.</summary>
        public PrintDestination? CurrentPrinter
        {
            get => _currentPrinter;
            private set
            {
                if (SetProperty(ref _currentPrinter, value))
                {
                    RaisePropertyChanged(nameof(CanPrint));
                }
            }
        }

        /// <summary>Gets the paper sizes offered by the selected printer.</summary>
        public IReadOnlyList<PrintPaper> PaperSizes
        {
            get => _paperSizes;
            private set => SetProperty(ref _paperSizes, value);
        }

        /// <summary>Gets the paper selected for the preview, if one is available.</summary>
        public PrintPaper? CurrentPaper
        {
            get => _currentPaper;
            private set => SetProperty(ref _currentPaper, value);
        }

        /// <summary>Gets the selected page orientation.</summary>
        public PageOrientation PageOrientation
        {
            get => _pageOrientation;
            private set => SetProperty(ref _pageOrientation, value);
        }

        /// <summary>Gets or sets whether the printed pages display page numbers.</summary>
        public bool IsMarkPageNumbers
        {
            get => _isMarkPageNumbers;
            set => SetProperty(ref _isMarkPageNumbers, value);
        }

        /// <summary>Indicates whether printer discovery or the most recent printer operation failed.</summary>
        public bool HasPrinterError
        {
            get => _hasPrinterError;
            private set => SetProperty(ref _hasPrinterError, value);
        }

        /// <summary>Gets or sets the number of pages in the current preview.</summary>
        public int ApproaxNumberOfPages
        {
            get => _pageCount;
            protected set
            {
                if (SetProperty(ref _pageCount, value))
                {
                    RaisePropertyChanged(nameof(PageCountLabel));
                    RaisePropertyChanged(nameof(CanPrint));
                }
            }
        }

        /// <summary>Gets the localized caption for the number of preview pages.</summary>
        public string PageCountLabel => LocalizedText.GetRequired(ApproaxNumberOfPages == 1 ? "PrintPreview.SinglePage" : "PrintPreview.Pages");

        /// <summary>Indicates whether the document is being submitted.</summary>
        public bool IsPrinting
        {
            get => _isPrinting;
            private set => SetBusyProperty(ref _isPrinting, value, nameof(IsPrinting));
        }

        /// <summary>Indicates whether the selected printer’s options are being loaded.</summary>
        public bool IsLoadingPrinterOptions
        {
            get => _isLoadingPrinterOptions;
            private set => SetBusyProperty(ref _isLoadingPrinterOptions, value, nameof(IsLoadingPrinterOptions));
        }

        /// <summary>Indicates whether preview pages are being prepared.</summary>
        public bool IsLoadingPreview
        {
            get => _isLoadingPreview;
            private set => SetBusyProperty(ref _isLoadingPreview, value, nameof(IsLoadingPreview));
        }

        /// <summary>Indicates whether a printing or preview operation is in progress.</summary>
        public bool IsBusy => IsPrinting || IsLoadingPrinterOptions || IsLoadingPreview;
        /// <summary>Indicates whether a destination and printable pages are available for submission.</summary>
        public bool CanPrint => !IsBusy && CurrentPrinter != null && ApproaxNumberOfPages > 0;

        /// <summary>Gets the command that submits the prepared document.</summary>
        public ICommand PrintDocumentCommand { get; }
        /// <summary>Gets the command that closes the print preview.</summary>
        public ICommand CancelPrintCommand { get; }
        /// <summary>Gets the command that refreshes page previews after the page-number option changes.</summary>
        public ICommand MarkPageNumbersCommand { get; }
        /// <summary>Gets the command that restores the drawing’s original scale.</summary>
        public ICommand ActualPageSizeCommand { get; }

        /// <summary>Initializes the printing commands for the supplied view.</summary>
        protected APrintControlViewModel(PrintControlView view)
        {
            ArgumentNullException.ThrowIfNull(view);
            PrintControlView = view;
            CancelPrintCommand = new DelegateCommand(view.RequestClose);
            PrintDocumentCommand = new DelegateCommand(ExecutePrint);
            MarkPageNumbersCommand = new DelegateCommand(async () => await UpdatePreviewAsync().ConfigureAwait(true));
            ActualPageSizeCommand = new DelegateCommand(async () => await UpdatePreviewAsync(ResetScale).ConfigureAwait(true));
        }

        private void SetBusyProperty(ref bool field, bool value, string property)
        {
            if (SetProperty(ref field, value, property))
            {
                RaisePropertyChanged(nameof(IsBusy));
                RaisePropertyChanged(nameof(CanPrint));
            }
        }

        internal PrintControlView CreatePreview()
        {
            PrintControlView.ViewModel = this;
            return PrintControlView;
        }

        /// <summary>Creates a window that closes when the preview view requests dismissal.</summary>
        public Window CreatePrintPreviewWindow()
        {
            Window window = new()
            {
                Title = PrintControlView.PreviewLabel,
                Content = CreatePreview(),
                Width = 1160,
                Height = 740,
                MinWidth = 344,
                MinHeight = 280,
                Classes = { "fit-work-area" },
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false
            };
            PrintControlView.Finished += (_, _) => window.Close();
            window.Closing += (_, e) => e.Cancel = IsBusy;
            return window;
        }

        internal Task InitializePreviewAsync()
        {
            return UpdatePreviewAsync(InitializePropertiesAsync);
        }

        /// <summary>Resets the drawing to its original print scale.</summary>
        protected abstract void ResetScale();
        /// <summary>Recalculates the page layout and redraws the preview.</summary>
        protected abstract void ReloadPreview();

        /// <summary>Applies an optional change and redraws the preview when idle.</summary>
        protected Task UpdatePreviewAsync(Action? update = null)
        {
            return UpdatePreviewAsync(() =>
        {
            update?.Invoke();
            return Task.CompletedTask;
        });
        }

        private async Task UpdatePreviewAsync(Func<Task> update)
        {
            if (IsBusy)
            {
                return;
            }

            IsLoadingPreview = true;
            try
            {
                await Dispatcher.Yield(DispatcherPriority.Background);
                await update().ConfigureAwait(true);
                if (PrintControlView.IsLoaded)
                {
                    ReloadPreview();
                }
            }
            finally
            {
                IsLoadingPreview = false;
            }
        }

        private async Task InitializePropertiesAsync()
        {
            ResetScale();
            try
            {
                Printers = await PrintUtility.GetPrintersAsync().ConfigureAwait(true);
                PrintDestination? printer = Printers.FirstOrDefault(item => item.IsDefault) ?? (Printers.Count > 0 ? Printers[0] : null);
                if (printer != null)
                {
                    SetPrinterProperties(printer, await _printUtility.GetSettingsAsync(printer).ConfigureAwait(true));
                    HasPrinterError = false;
                    return;
                }
            }
            catch (Exception error) when (IsPrintServiceError(error))
            {
                // Show the preview even when a system printer is unavailable.
            }

            HasPrinterError = true;
            CurrentPaper ??= new PrintPaper(string.Empty, "A4", new Size(827 * .96, 1169 * .96));
            if (PaperSizes.Count == 0)
            {
                PaperSizes = [CurrentPaper];
            }
        }

        internal async Task ApplyPrinterOptions(PrintDestination? printer, PrintPaper? paper = null, PageOrientation? orientation = null)
        {
            if (IsBusy)
            {
                return;
            }

            if (printer == null)
            {
                await UpdatePreviewAsync(() => PageOrientation = orientation ?? PageOrientation).ConfigureAwait(true);
                return;
            }

            IsLoadingPrinterOptions = true;
            try
            {
                await Dispatcher.Yield(DispatcherPriority.Background);
                PrintSettings settings = await _printUtility.GetSettingsAsync(printer, paper, orientation, save: true).ConfigureAwait(true);
                SetPrinterProperties(printer, settings);
                HasPrinterError = false;
                if (PrintControlView.IsLoaded)
                {
                    ReloadPreview();
                }
            }
            catch (Exception error) when (IsPrintServiceError(error))
            {
                HasPrinterError = true;
            }
            finally
            {
                IsLoadingPrinterOptions = false;
            }
        }

        private static bool IsPrintServiceError(Exception error)
        {
            return error is IOException or UnauthorizedAccessException or COMException or Win32Exception or JsonException or XmlException or
                DllNotFoundException or EntryPointNotFoundException or TypeInitializationException or
                ArgumentException or NotSupportedException or TimeoutException;
        }

        private void SetPrinterProperties(PrintDestination printer, PrintSettings settings)
        {
            PrinterMargins = settings.Margins;
            CurrentPrinter = printer;
            PaperSizes = settings.Papers;
            CurrentPaper = settings.Paper;
            PageOrientation = settings.Orientation;
        }

        private async void ExecutePrint()
        {
            if (!CanPrint || _printLayout is not { PageCount: > 0 } layout || _printDrawing is not { } drawing ||
                CurrentPrinter is not { } printer || CurrentPaper is not { } paper)
            {
                return;
            }

            IsPrinting = true;
            HasPrinterError = false;
            try
            {
                await Dispatcher.Yield(DispatcherPriority.Background);
                string? output = null;
                if (_printUtility.OutputExtension is { } extension)
                {
                    output = TopLevel.GetTopLevel(PrintControlView) is Window owner ? SelectOutputFile?.Invoke(owner, extension) : null;
                    if (string.IsNullOrEmpty(output))
                    {
                        return;
                    }
                }
                await _printUtility.SubmitDocumentAsync(printer, paper, PageOrientation, layout, drawing,
                    PrintControlView.PreviewLabel, output).ConfigureAwait(true);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception error) when (IsPrintServiceError(error))
            {
                HasPrinterError = true;
            }
            finally
            {
                IsPrinting = false;
            }
        }

        /// <summary>Removes the prepared pages and clears their visual preview.</summary>
        protected internal void ClearPagePreviews()
        {
            _printLayout = null;
            _printDrawing = null;
            PrintControlView.GetPagePreviewContainer().Children.Clear();
        }

        private protected void DisplayPagePreviewsAll(VisualPaginator paginator, Drawing drawing)
        {
            ClearPagePreviews();
            StackPanel container = PrintControlView.GetPagePreviewContainer();
            Size size = paginator.PageSize;
            for (int firstPage = 0; firstPage < paginator.PageCount; firstPage += paginator.HorizontalPageCount)
            {
                StackPanel row = new() { Orientation = Avalonia.Layout.Orientation.Horizontal };
                container.Children.Add(row);
                int pagesInRow = Math.Min(paginator.HorizontalPageCount, paginator.PageCount - firstPage);
                for (int offset = 0; offset < pagesInRow; offset++)
                {
                    Image image = new()
                    {
                        Width = size.Width,
                        Height = size.Height,
                        Source = new DrawingImage { Drawing = paginator.CreatePageDrawing(firstPage + offset, drawing), Viewbox = new Rect(size) }
                    };
                    row.Children.Add(new Border
                    {
                        Background = Brushes.White,
                        BorderBrush = Brushes.SlateGray,
                        BorderThickness = new Thickness(1),
                        Margin = new Thickness(8),
                        Child = image
                    });
                }
            }
            _printLayout = paginator;
            _printDrawing = drawing;
            PrintControlView.UpdatePreviewZoom();
        }
    }
}
