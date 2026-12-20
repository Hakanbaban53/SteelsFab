using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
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
    public abstract class APrintControlViewModel : BindableBase
    {
        private IReadOnlyList<PrintDestination> _printers;
        private PrintDestination _currentPrinter;
        private IReadOnlyList<PrintPaper> _paperSizes;
        private PrintPaper _currentPaper;
        private PageOrientation _pageOrientation = PageOrientation.Portrait;
        private bool _isMarkPageNumbers = true;
        private bool _hasPrinterError;
        private bool _isPrinting;
        private bool _isLoadingPrinterOptions;
        private bool _isLoadingPreview;
        private int _pageCount;
        private VisualPaginator _printLayout;
        private Drawing _printDrawing;
        protected Thickness PrinterMargins { get; private set; }
        protected PrintControlView PrintControlView { get; }
        private readonly PrintUtility _printUtility = new();
        internal Func<Window, string, string> SelectOutputFile { get; init; }

        public IReadOnlyList<PrintDestination> Printers
        {
            get => _printers;
            private set => SetProperty(ref _printers, value);
        }

        public PrintDestination CurrentPrinter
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

        public IReadOnlyList<PrintPaper> PaperSizes
        {
            get => _paperSizes;
            private set => SetProperty(ref _paperSizes, value);
        }

        public PrintPaper CurrentPaper
        {
            get => _currentPaper;
            private set => SetProperty(ref _currentPaper, value);
        }

        public PageOrientation PageOrientation
        {
            get => _pageOrientation;
            private set => SetProperty(ref _pageOrientation, value);
        }

        public bool IsMarkPageNumbers
        {
            get => _isMarkPageNumbers;
            set => SetProperty(ref _isMarkPageNumbers, value);
        }

        public bool HasPrinterError
        {
            get => _hasPrinterError;
            private set => SetProperty(ref _hasPrinterError, value);
        }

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

        public string PageCountLabel => LocalizedText.Get(ApproaxNumberOfPages == 1 ? "PrintPreview.SinglePage" : "PrintPreview.Pages");

        public bool IsPrinting
        {
            get => _isPrinting;
            private set => SetBusyProperty(ref _isPrinting, value, nameof(IsPrinting));
        }

        public bool IsLoadingPrinterOptions
        {
            get => _isLoadingPrinterOptions;
            private set => SetBusyProperty(ref _isLoadingPrinterOptions, value, nameof(IsLoadingPrinterOptions));
        }

        public bool IsLoadingPreview
        {
            get => _isLoadingPreview;
            private set => SetBusyProperty(ref _isLoadingPreview, value, nameof(IsLoadingPreview));
        }

        public bool IsBusy => IsPrinting || IsLoadingPrinterOptions || IsLoadingPreview;
        public bool CanPrint => !IsBusy && CurrentPrinter != null && ApproaxNumberOfPages > 0;

        public ICommand PrintDocumentCommand { get; }
        public ICommand CancelPrintCommand { get; }
        public ICommand MarkPageNumbersCommand { get; }
        public ICommand ActualPageSizeCommand { get; }

        protected APrintControlViewModel(PrintControlView view)
        {
            PrintControlView = view;
            CancelPrintCommand = new DelegateCommand(view.RequestClose);
            PrintDocumentCommand = new DelegateCommand(ExecutePrint);
            MarkPageNumbersCommand = new DelegateCommand(async () => await UpdatePreviewAsync().ConfigureAwait(false));
            ActualPageSizeCommand = new DelegateCommand(async () => await UpdatePreviewAsync(ResetScale).ConfigureAwait(false));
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
            PrintControlView.Finished += window.Close;
            window.Closing += (_, e) => e.Cancel = IsBusy;
            return window;
        }

        internal Task InitializePreviewAsync()
        {
            return UpdatePreviewAsync(InitializePropertiesAsync);
        }

        protected abstract void ResetScale();
        protected abstract void ReloadPreview();

        protected Task UpdatePreviewAsync(Action update = null)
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
                await update().ConfigureAwait(false);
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
                Printers = await PrintUtility.GetPrintersAsync().ConfigureAwait(false);
                PrintDestination printer = Printers.FirstOrDefault(item => item.IsDefault) ?? Printers.FirstOrDefault();
                if (printer != null)
                {
                    SetPrinterProperties(printer, await _printUtility.GetSettingsAsync(printer).ConfigureAwait(false));
                    HasPrinterError = false;
                    return;
                }
            }
            catch (Exception)
            {
                // Show the preview even when a system printer is unavailable.
            }

            HasPrinterError = true;
            CurrentPaper ??= new PrintPaper(string.Empty, "A4", new Size(827 * .96, 1169 * .96));
            PaperSizes ??= new[] { CurrentPaper };
        }

        internal async Task ApplyPrinterOptions(PrintDestination printer, PrintPaper paper = null, PageOrientation? orientation = null)
        {
            if (IsBusy)
            {
                return;
            }

            if (printer == null)
            {
                await UpdatePreviewAsync(() => PageOrientation = orientation ?? PageOrientation).ConfigureAwait(false);
                return;
            }

            IsLoadingPrinterOptions = true;
            try
            {
                await Dispatcher.Yield(DispatcherPriority.Background);
                PrintSettings settings = await _printUtility.GetSettingsAsync(printer, paper, orientation, save: true).ConfigureAwait(false);
                SetPrinterProperties(printer, settings);
                HasPrinterError = false;
                if (PrintControlView.IsLoaded)
                {
                    ReloadPreview();
                }
            }
            catch (Exception)
            {
                HasPrinterError = true;
            }
            finally
            {
                IsLoadingPrinterOptions = false;
            }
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
            if (!CanPrint || _printLayout is not { PageCount: > 0 } layout)
            {
                return;
            }

            PrintDestination printer = CurrentPrinter;
            IsPrinting = true;
            HasPrinterError = false;
            try
            {
                await Dispatcher.Yield(DispatcherPriority.Background);
                string output = null;
                if (_printUtility.OutputExtension is { } extension)
                {
                    output = SelectOutputFile?.Invoke(TopLevel.GetTopLevel(PrintControlView) as Window, extension);
                    if (string.IsNullOrEmpty(output))
                    {
                        return;
                    }
                }
                await _printUtility.SubmitDocumentAsync(printer, CurrentPaper, PageOrientation, layout, _printDrawing,
                    PrintControlView.PreviewLabel, output).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception)
            {
                HasPrinterError = true;
            }
            finally
            {
                IsPrinting = false;
            }
        }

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
            StackPanel row = null;
            for (int i = 0; i < paginator.PageCount; i++)
            {
                if (i % paginator.HorizontalPageCount == 0)
                {
                    row = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal };
                    container.Children.Add(row);
                }

                Image image = new()
                {
                    Width = size.Width,
                    Height = size.Height,
                    Source = new DrawingImage { Drawing = paginator.CreatePageDrawing(i, drawing), Viewbox = new Rect(size) }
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
            _printLayout = paginator;
            _printDrawing = drawing;
            PrintControlView.UpdatePreviewZoom();
        }
    }
}
