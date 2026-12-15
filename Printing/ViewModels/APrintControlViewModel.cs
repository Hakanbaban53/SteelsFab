using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Printing;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Prism.Commands;
using Prism.Mvvm;
using SteelsCAM.Localization;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.ViewModels;

public abstract class APrintControlViewModel : BindableBase
{
	private Window _previewWindow;
	private IReadOnlyList<PrintQueue> _printers;
	private PrintQueue _currentPrinter;
	private IList<PaperSize> _paperSizes;
	private PaperSize _currentPaper;
	private PageOrientation _pageOrientation = PageOrientation.Portrait;
	private bool _isMarkPageNumbers = true;
	private bool _hasPrinterError;
	private bool _isPrinting;
	private bool _isLoadingPrinterOptions;
	private bool _isLoadingPreview;
	private int _pageCount;
	private readonly List<Bitmap> _previewBitmaps = [];

	protected DocumentPaginator Paginator;
	protected PrintControlView PrintControlView { get; }
	protected readonly PrintUtility PrintUtility = new();

	public IReadOnlyList<PrintQueue> Printers
	{
		get => _printers;
		private set => SetProperty(ref _printers, value);
	}

	public PrintQueue CurrentPrinter
	{
		get => _currentPrinter;
		private set
		{
			if (SetProperty(ref _currentPrinter, value))
				RaisePropertyChanged(nameof(CanPrint));
		}
	}

	public IList<PaperSize> PaperSizes
	{
		get => _paperSizes;
		private set => SetProperty(ref _paperSizes, value);
	}

	public PaperSize CurrentPaper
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
		CancelPrintCommand = new DelegateCommand(() => _previewWindow?.Close());
		PrintDocumentCommand = new DelegateCommand(ExecutePrint);
		MarkPageNumbersCommand = new DelegateCommand(async () => await UpdatePreviewAsync());
		ActualPageSizeCommand = new DelegateCommand(async () => await UpdatePreviewAsync(ResetScale));
	}

	private void SetBusyProperty(ref bool field, bool value, string property)
	{
		if (SetProperty(ref field, value, property))
		{
			RaisePropertyChanged(nameof(IsBusy));
			RaisePropertyChanged(nameof(CanPrint));
		}
	}

	public Window CreatePrintPreviewWindow()
	{
		PrintControlView.ViewModel = this;
		_previewWindow = new Window
		{
			Title = PrintControlView.PreviewLabel,
			Content = PrintControlView,
			Width = 1160,
			Height = 740,
			MinWidth = 700,
			MinHeight = 480,
			WindowStartupLocation = WindowStartupLocation.CenterOwner,
			ShowInTaskbar = false
		};
		_previewWindow.Opened += async (_, _) => await UpdatePreviewAsync(InitializeProperties);
		_previewWindow.Closing += (_, e) => e.Cancel = IsBusy;
		_previewWindow.Closed += (_, _) => ClearPagePreviews();
		return _previewWindow;
	}

	protected abstract void ResetScale();
	protected abstract void ReloadPreview();

	protected async Task UpdatePreviewAsync(Action update = null)
	{
		if (IsBusy)
			return;

		IsLoadingPreview = true;
		try
		{
			await Dispatcher.Yield(DispatcherPriority.Background);
			update?.Invoke();
			ReloadPreview();
		}
		finally
		{
			IsLoadingPreview = false;
		}
	}

	private void InitializeProperties()
	{
		ResetScale();
		try
		{
			var printers = PrintUtility.GetPrinters().ToList();
			PrintQueue defaultPrinter = PrintUtility.GetDefaultPrintQueue(string.Empty);
			if (defaultPrinter != null && printers.All(printer => printer.FullName != defaultPrinter.FullName))
				printers.Add(defaultPrinter);

			Printers = printers;
			PrintQueue printer = printers.FirstOrDefault(queue => queue.FullName == defaultPrinter?.FullName)
				?? printers.FirstOrDefault();
			if (printer != null)
			{
				var ticket = PrintUtility.GetUserPrintTicket(printer.FullName) ?? printer.UserPrintTicket;
				SetPrinterProperties(printer, ticket);
				HasPrinterError = false;
				return;
			}
		}
		catch (Exception)
		{
			// The preview is still available when a printer or its saved settings cannot be opened.
		}

		HasPrinterError = true;
		CurrentPaper ??= new PaperSize("A4", 827, 1169);
		PaperSizes ??= new[] { CurrentPaper };
	}

	internal async Task ApplyPrinterOptions(PrintQueue printer, PaperSize paper = null, PageOrientation? orientation = null)
	{
		if (IsBusy || printer == null)
			return;

		IsLoadingPrinterOptions = true;
		try
		{
			await Dispatcher.Yield(DispatcherPriority.Background);
			bool printerChanged = printer.FullName != CurrentPrinter?.FullName;
			var ticket = printerChanged
				? PrintUtility.GetUserPrintTicket(printer.FullName) ?? printer.UserPrintTicket
				: printer.UserPrintTicket;
			if (paper != null || orientation.HasValue)
			{
				var changes = new PrintTicket { PageOrientation = orientation };
				if (paper != null)
				{
					var size = PrintControlViewModel.GetPrintSize(paper, PageOrientation.Portrait);
					changes.PageMediaSize = printer.GetPrintCapabilities(ticket).PageMediaSizeCapability
						.FirstOrDefault(media => media.Width.HasValue && media.Height.HasValue
							&& Math.Abs(media.Width.Value - size.Width) < 1
							&& Math.Abs(media.Height.Value - size.Height) < 1)
						?? new PageMediaSize(size.Width, size.Height);
				}
				ticket = printer.MergeAndValidatePrintTicket(ticket, changes).ValidatedPrintTicket;
			}

			SetPrinterProperties(printer, ticket);
			HasPrinterError = false;
			ReloadPreview();
			PrintUtility.SaveUserPrintTicket(printer);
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

	private void SetPrinterProperties(PrintQueue printer, PrintTicket ticket)
	{
		var papers = PrintUtility.GetPaperSizes(printer.FullName);
		printer.UserPrintTicket = ticket;
		CurrentPrinter = printer;
		PaperSizes = papers;
		SetCurrentPaper(ticket.PageMediaSize);
		PageOrientation = ticket.PageOrientation is PageOrientation.Landscape or PageOrientation.ReverseLandscape
			? PageOrientation.Landscape : PageOrientation.Portrait;
	}

	private void SetCurrentPaper(PageMediaSize media)
	{
		if (media?.Width is double width && media.Height is double height && width > 0 && height > 0)
		{
			int paperWidth = (int)Math.Round(width * 100.0 / 96.0);
			int paperHeight = (int)Math.Round(height * 100.0 / 96.0);
			PaperSize paper = PaperSizes.FirstOrDefault(p => p.Width == paperWidth && p.Height == paperHeight);
			if (paper == null)
			{
				paper = new PaperSize(media.PageMediaSizeName?.ToString() ?? PrintControlView.PaperSizeLabel, paperWidth, paperHeight);
				PaperSizes = PaperSizes.Concat(new[] { paper }).ToList();
			}
			CurrentPaper = paper;
		}
		else
		{
			CurrentPaper = PaperSizes.FirstOrDefault() ?? new PaperSize("A4", 827, 1169);
		}
	}

	private async void ExecutePrint()
	{
		if (!CanPrint || Paginator is not { PageCount: > 0 } document)
			return;

		PrintQueue printer = CurrentPrinter;
		IsPrinting = true;
		HasPrinterError = false;
		try
		{
			var dialog = new System.Windows.Controls.PrintDialog
			{
				PrintQueue = printer,
				PrintTicket = printer.UserPrintTicket
			};
			await Dispatcher.Yield(DispatcherPriority.Background);
			dialog.PrintDocument(document, PrintControlView.PreviewLabel);
		}
		catch (System.Printing.PrintingCanceledException)
		{
			// The driver can cancel the job when its file dialog is dismissed.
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

	protected void ClearPagePreviews()
	{
		PrintControlView.GetPagePreviewContainer().Children.Clear();
		foreach (var bitmap in _previewBitmaps)
			bitmap.Dispose();
		_previewBitmaps.Clear();
	}

	protected void DisplayPagePreviewsAll(DocumentPaginator paginator, int columns)
	{
		ClearPagePreviews();
		StackPanel container = PrintControlView.GetPagePreviewContainer();
		var drawing = new PrintPageDrawing(_previewBitmaps);
		StackPanel row = null;
		for (int i = 0; i < paginator.PageCount; i++)
		{
			if (i % columns == 0)
			{
				row = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal };
				container.Children.Add(row);
			}

			DocumentPage page = paginator.GetPage(i);
			var size = new Size(page.Size.Width, page.Size.Height);
			var image = new Image
			{
				Width = size.Width,
				Height = size.Height,
				Source = drawing.GetImage((System.Windows.Media.DrawingVisual)page.Visual, size)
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
		PrintControlView.UpdatePreviewZoom();
	}
}
