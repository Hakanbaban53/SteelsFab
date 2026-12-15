using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Linq;
using System.Printing;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using SteelsCAM.Printing.Controls.WaitScreen;
using SteelsCAM.Printing.Extensions;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.Views;
using Prism.Commands;
using Unity;

namespace SteelsCAM.Printing.ViewModels;

public abstract class APrintControlViewModel : AViewModel, IViewModel
{
	internal IntPtr PreviewOwnerHandle { get; set; }

	private const bool IsShown = false;

	protected DocumentPaginator Paginator;

	protected bool ScaleCanceling;

	public static readonly DependencyProperty IsPotraitProperty = DependencyProperty.Register("IsPotrait", typeof(bool), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(false, OnDependencyPropertyChanged));

	public static readonly DependencyProperty IsLandscapeProperty = DependencyProperty.Register("IsLandscape", typeof(bool), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(false, OnDependencyPropertyChanged));

	public static readonly DependencyProperty IsAdvancedPrintingOptionOpenProperty = DependencyProperty.Register("IsAdvancedPrintingOptionOpen", typeof(bool), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(false, OnDependencyPropertyChanged));

	public static readonly DependencyProperty IsMarkPageNumbersProperty = DependencyProperty.Register("IsMarkPageNumbers", typeof(bool), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty PageOrientationProperty = DependencyProperty.Register("PageOrientation", typeof(PageOrientation), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(PageOrientation.Portrait, OnDependencyPropertyChanged));

	public static readonly DependencyProperty PageOrientationStringProperty = DependencyProperty.Register("PageOrientationString", typeof(string), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty ApproaxNumberOfPagesProperty = DependencyProperty.Register("ApproaxNumberOfPages", typeof(int), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty PrintCopyCountProperty = DependencyProperty.Register("PrintCopyCount", typeof(int), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(1, OnDependencyPropertyChanged));

	public static readonly DependencyProperty PaperSizesProperty = DependencyProperty.Register("PaperSizes", typeof(IList<PaperSize>), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty CurrentPaperProperty = DependencyProperty.Register("CurrentPaper", typeof(PaperSize), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty DefaultPaperSizeProperty = DependencyProperty.Register("DefaultPaperSize", typeof(PaperSize), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty CurrentPrinterNameProperty = DependencyProperty.Register("CurrentPrinterName", typeof(string), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty CurrentPrinterProperty = DependencyProperty.Register("CurrentPrinter", typeof(PrintQueue), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty PrintersProperty = DependencyProperty.Register("Printers", typeof(PrintQueueCollection), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty PagesAcrossProperty = DependencyProperty.Register("PagesAcross", typeof(int), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty NumberOfPagesProperty = DependencyProperty.Register("NumberOfPages", typeof(int), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(OnDependencyPropertyChanged));

	public static readonly DependencyProperty IsPrintingOptionsOpenProperty = DependencyProperty.Register("IsPrintingOptionsOpen", typeof(bool), typeof(APrintControlViewModel));

	public static readonly DependencyProperty IsCancelPrintingOptionsEnabledProperty = DependencyProperty.Register("IsCancelPrintingOptionsEnabled", typeof(bool), typeof(APrintControlViewModel));

	public static readonly DependencyProperty IsSetPrintingOptionsEnabledProperty = DependencyProperty.Register("IsSetPrintingOptionsEnabled", typeof(bool), typeof(APrintControlViewModel));

	public static readonly DependencyProperty CanScaleProperty = DependencyProperty.Register("CanScale", typeof(bool), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(true));

	private static readonly DependencyPropertyKey IsPrintingPropertyKey =
		DependencyProperty.RegisterReadOnly(nameof(IsPrinting), typeof(bool), typeof(APrintControlViewModel), new PropertyMetadata(false));

	public static readonly DependencyProperty IsPrintingProperty = IsPrintingPropertyKey.DependencyProperty;

	public static readonly DependencyProperty PrinterErrorVisibilityProperty = DependencyProperty.Register("PrinterErrorVisibility", typeof(Visibility), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(Visibility.Collapsed));

	public static readonly DependencyProperty PageMarginProperty = DependencyProperty.Register("PageMargin", typeof(Thickness), typeof(APrintControlViewModel), new FrameworkPropertyMetadata(new Thickness(0.0, 0.0, 0.0, 0.0), OnDependencyPropertyChanged));

	public int MaxCopies;

	private bool _applyingPrinterOptions;

	private bool IsMarkPageNumbersChanged;

	private bool IsPageOrientationChanged;

	private bool IsPrintCopyCountChanged;

	private bool IsCurrentPaperChanged;

	private bool IsCurrentPrinterChanged;

	private bool IsCurrentPrinterNameChanged;

	private bool IsPageMarginChanged;

	public PrintQueue LocalPrinter;

	public Window FullScreenPrintWindow;

	private PrintingOptions _oldPrintingOptions;

	private PrintingOptions _newPrintingOptions;

	private bool _settingOptions;

	public bool Loading;

	public bool ReloadingPreview;

	private Dispatcher _dispatcher;

	private System.Timers.Timer _hideTimer;

	public IDocumentPaginatorSource PaginatorSource;

	public double Pageaccrosswith;

	protected PrintControlView PrintControlView;

	protected bool ShowAllPages = true;

	private readonly PrinterPreferences _printerPreferences;

	protected PrintUtility PrintUtility;

	protected IUnityContainer UnityContainer { get; set; }

	protected IWaitScreenViewModel WaitScreen { get; set; }

	public double OldScale { get; set; }

	public bool IsPrinting
	{
		get => (bool)GetValue(IsPrintingProperty);
		private set => SetValue(IsPrintingPropertyKey, value);
	}

	public Visibility PrinterErrorVisibility
	{
		get
		{
			return (Visibility)GetValue(PrinterErrorVisibilityProperty);
		}
		set
		{
			SetValue(PrinterErrorVisibilityProperty, value);
		}
	}

	public bool CanScale
	{
		get
		{
			return (bool)GetValue(CanScaleProperty);
		}
		set
		{
			SetValue(CanScaleProperty, value);
		}
	}

	public bool IsPotrait
	{
		get
		{
			return (bool)GetValue(IsPotraitProperty);
		}
		set
		{
			SetValue(IsPotraitProperty, value);
		}
	}

	public bool IsLandscape
	{
		get
		{
			return (bool)GetValue(IsLandscapeProperty);
		}
		set
		{
			SetValue(IsLandscapeProperty, value);
		}
	}

	public bool IsAdvancedPrintingOptionOpen
	{
		get
		{
			return (bool)GetValue(IsAdvancedPrintingOptionOpenProperty);
		}
		set
		{
			SetValue(IsAdvancedPrintingOptionOpenProperty, value);
		}
	}

	public bool IsMarkPageNumbers
	{
		get
		{
			return (bool)GetValue(IsMarkPageNumbersProperty);
		}
		set
		{
			SetValue(IsMarkPageNumbersProperty, value);
		}
	}

	public bool IsPrintingOptionsOpen
	{
		get
		{
			return (bool)GetValue(IsPrintingOptionsOpenProperty);
		}
		set
		{
			SetValue(IsPrintingOptionsOpenProperty, value);
		}
	}

	public bool IsCancelPrintingOptionsEnabled
	{
		get
		{
			return (bool)GetValue(IsCancelPrintingOptionsEnabledProperty);
		}
		set
		{
			SetValue(IsCancelPrintingOptionsEnabledProperty, value);
		}
	}

	public bool IsSetPrintingOptionsEnabled
	{
		get
		{
			return (bool)GetValue(IsSetPrintingOptionsEnabledProperty);
		}
		set
		{
			SetValue(IsSetPrintingOptionsEnabledProperty, value);
		}
	}

	public string PageOrientationString
	{
		get
		{
			return (string)GetValue(PageOrientationStringProperty);
		}
		set
		{
			SetValue(PageOrientationStringProperty, value);
		}
	}

	public PageOrientation PageOrientation
	{
		get
		{
			return (PageOrientation)GetValue(PageOrientationProperty);
		}
		set
		{
			SetValue(PageOrientationProperty, value);
			PageOrientationString = ViewAsPrintControl.DescribeOrientation(PageOrientation);
		}
	}

	public int ApproaxNumberOfPages
	{
		get
		{
			return (int)GetValue(ApproaxNumberOfPagesProperty);
		}
		set
		{
			SetValue(ApproaxNumberOfPagesProperty, value);
		}
	}

	public int PrintCopyCount
	{
		get
		{
			return (int)GetValue(PrintCopyCountProperty);
		}
		set
		{
			SetValue(PrintCopyCountProperty, value);
		}
	}

	public IList<PaperSize> PaperSizes
	{
		get
		{
			return (IList<PaperSize>)GetValue(PaperSizesProperty);
		}
		set
		{
			SetValue(PaperSizesProperty, value);
		}
	}

	public PaperSize CurrentPaper
	{
		get
		{
			return (PaperSize)GetValue(CurrentPaperProperty);
		}
		set
		{
			SetValue(CurrentPaperProperty, value);
		}
	}

	public PaperSize DefaultPaperSize
	{
		get
		{
			return (PaperSize)GetValue(DefaultPaperSizeProperty);
		}
		set
		{
			SetValue(DefaultPaperSizeProperty, value);
		}
	}

	public string CurrentPrinterName
	{
		get
		{
			return (string)GetValue(CurrentPrinterNameProperty);
		}
		set
		{
			SetValue(CurrentPrinterNameProperty, value);
		}
	}

	public PrintQueue CurrentPrinter
	{
		get
		{
			return (PrintQueue)GetValue(CurrentPrinterProperty);
		}
		set
		{
			SetValue(CurrentPrinterProperty, value);
		}
	}

	public PrintQueueCollection Printers
	{
		get
		{
			return (PrintQueueCollection)GetValue(PrintersProperty);
		}
		set
		{
			SetValue(PrintersProperty, value);
		}
	}

	public int PagesAcross
	{
		get
		{
			return (int)GetValue(PagesAcrossProperty);
		}
		set
		{
			SetValue(PagesAcrossProperty, value);
		}
	}

	public int NumberOfPages
	{
		get
		{
			return (int)GetValue(NumberOfPagesProperty);
		}
		set
		{
			SetValue(NumberOfPagesProperty, value);
		}
	}

	public Thickness PageMargin
	{
		get
		{
			return (Thickness)GetValue(PageMarginProperty);
		}
		set
		{
			SetValue(PageMarginProperty, value);
		}
	}

	public ICommand PrintDocumentCommand { get; set; }

	public ICommand PrintSetupCommand { get; set; }

	public ICommand CancelPrintCommand { get; set; }

	public ICommand PageOrientationCommand { get; set; }

	public ICommand SetPrintingOptionsCommand { get; set; }

	public ICommand CancelPrintingOptionsCommand { get; set; }

	public ICommand MarkPageNumbersCommand { get; set; }

	public ICommand AllPagesCommand { get; set; }

	public ICommand ActualPageSizeCommand { get; set; }

	private static void OnDependencyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		APrintControlViewModel aPrintControlViewModel = (APrintControlViewModel)d;
		if (aPrintControlViewModel._applyingPrinterOptions)
		{
			return;
		}
		if (!aPrintControlViewModel._settingOptions)
		{
			switch (e.Property.Name)
			{
			case "IsMarkPageNumbers":
				aPrintControlViewModel.PrintOptionsSetterIsEnable(isEnabled: true);
				if (e.OldValue != null && !aPrintControlViewModel.IsMarkPageNumbersChanged)
				{
					aPrintControlViewModel.IsMarkPageNumbersChanged = true;
					aPrintControlViewModel._oldPrintingOptions.IsMarkPageNumbers = (bool)e.OldValue;
				}
				aPrintControlViewModel._newPrintingOptions.IsMarkPageNumbers = (bool)e.NewValue;
				break;
			case "PageOrientation":
				aPrintControlViewModel.PrintOptionsSetterIsEnable(isEnabled: true);
				if (e.OldValue != null && !aPrintControlViewModel.IsPageOrientationChanged)
				{
					aPrintControlViewModel.IsPageOrientationChanged = true;
					aPrintControlViewModel._oldPrintingOptions.PageOrientation = (PageOrientation)e.OldValue;
				}
				aPrintControlViewModel._newPrintingOptions.PageOrientation = (PageOrientation)e.NewValue;
				break;
			case "CurrentPaper":
				aPrintControlViewModel.PrintOptionsSetterIsEnable(isEnabled: true);
				if (e.OldValue != null && !aPrintControlViewModel.IsCurrentPaperChanged)
				{
					aPrintControlViewModel.IsCurrentPaperChanged = true;
					aPrintControlViewModel._oldPrintingOptions.CurrentPaper = (PaperSize)e.OldValue;
				}
				aPrintControlViewModel._newPrintingOptions.CurrentPaper = (PaperSize)e.NewValue;
				break;
			case "PrintCopyCount":
				aPrintControlViewModel.PrintOptionsSetterIsEnable(isEnabled: true);
				if (e.OldValue != null && !aPrintControlViewModel.IsPrintCopyCountChanged)
				{
					aPrintControlViewModel.IsPrintCopyCountChanged = true;
					aPrintControlViewModel._oldPrintingOptions.PrintCopyCount = (int)e.OldValue;
				}
				aPrintControlViewModel._newPrintingOptions.PrintCopyCount = (int)e.NewValue;
				break;
			case "CurrentPrinter":
				if (e.NewValue == null)
				{
					break;
				}
				aPrintControlViewModel.PrintOptionsSetterIsEnable(isEnabled: true);
				try
				{
					if (e.OldValue != null && !aPrintControlViewModel.IsCurrentPrinterChanged)
					{
						aPrintControlViewModel.IsCurrentPrinterChanged = true;
						aPrintControlViewModel._oldPrintingOptions.CurrentPrinter = (PrintQueue)e.OldValue;
					}
					aPrintControlViewModel.FetchSetting();
					aPrintControlViewModel._newPrintingOptions.CurrentPrinter = (PrintQueue)e.NewValue;
					aPrintControlViewModel.SetPrintError(isError: false);
					break;
				}
				catch (Exception)
				{
					aPrintControlViewModel.SetPrintError(isError: true);
					break;
				}
			case "CurrentPrinterName":
				aPrintControlViewModel.PrintOptionsSetterIsEnable(isEnabled: true);
				if (e.OldValue != null && !aPrintControlViewModel.IsCurrentPrinterNameChanged)
				{
					aPrintControlViewModel.IsCurrentPrinterNameChanged = true;
					aPrintControlViewModel._oldPrintingOptions.CurrentPrinterName = (string)e.OldValue;
				}
				aPrintControlViewModel._newPrintingOptions.CurrentPrinterName = (string)e.NewValue;
				break;
			case "PageMargin":
				aPrintControlViewModel.PrintOptionsSetterIsEnable(isEnabled: true);
				if (e.OldValue != null && !aPrintControlViewModel.IsPageMarginChanged)
				{
					aPrintControlViewModel.IsPageMarginChanged = true;
					aPrintControlViewModel._oldPrintingOptions.CurrentPageMargin = (Thickness)e.OldValue;
				}
				aPrintControlViewModel._newPrintingOptions.CurrentPageMargin = (Thickness)e.NewValue;
				aPrintControlViewModel.PrintUtility.SetPageMargin(aPrintControlViewModel.CurrentPrinterName, aPrintControlViewModel.PageMargin);
				break;
			}
		}
		else if (e.Property.Name == "CurrentPrinter" && e.NewValue is PrintQueue)
		{
			try
			{
				aPrintControlViewModel.FetchSetting();
				aPrintControlViewModel.SetPrintError(isError: false);
			}
			catch (Exception)
			{
				aPrintControlViewModel.SetPrintError(isError: true);
			}
		}
	}

	private void SetPrintError(bool isError)
	{
		if (isError)
		{
			PrinterErrorVisibility = Visibility.Visible;
			((PrintControlView)View).EnablePrintingOptionsSet(isEnabled: false);
			((PrintControlView)View).PrintingOptionsWaitCurtainVisibility(isVisible: false);
		}
		else
		{
			PrinterErrorVisibility = Visibility.Hidden;
			((PrintControlView)View).EnablePrintingOptionsSet(isEnabled: true);
		}
	}

	public virtual void HandlePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	protected APrintControlViewModel(PrintControlView view, IUnityContainer unityContainer)
		: base(view)
	{
		PrintControlView = view;
		PrintControlView.Loaded += PrintControlViewLoaded;
		_oldPrintingOptions = new PrintingOptions();
		_newPrintingOptions = new PrintingOptions();
		UnityContainer = unityContainer;
		WaitScreen = UnityContainer.Resolve<IWaitScreenViewModel>();
		PrintUtility = unityContainer.Resolve<PrintUtility>();
		CancelPrintCommand = new DelegateCommand<object>(ExecuteCancelPrint);
		PrintDocumentCommand = new DelegateCommand<object>(ExecutePrint);
		PageOrientationCommand = new DelegateCommand<object>(ExecutePageOrientation);
		SetPrintingOptionsCommand = new DelegateCommand<object>(ExecuteSetPrintingOptions);
		CancelPrintingOptionsCommand = new DelegateCommand<object>(ExecuteCancelPrintingOptions);
		MarkPageNumbersCommand = new DelegateCommand<object>(ExecuteMarkPageNumbers);
		AllPagesCommand = new DelegateCommand<object>(ExecuteAllPages);
		ActualPageSizeCommand = new DelegateCommand<object>(ExecuteActualPageSizeCommand);
	}

	internal void ApplyPrinterOptions(PrintQueue printer, PaperSize paper = null, PageOrientation? orientation = null)
	{
		if (_applyingPrinterOptions || printer == null)
		{
			return;
		}

		_applyingPrinterOptions = true;
		try
		{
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

			var papers = PrintUtility.GetPaperSizes(printer.FullName);
			printer.UserPrintTicket = ticket;
			CurrentPrinter = printer;
			CurrentPrinterName = printer.FullName;
			PaperSizes = papers;
			SetCurrentPaper(ticket.PageMediaSize);
			SetPageOrientation(ticket.PageOrientation);
			PrintCopyCount = ticket.CopyCount ?? 1;
			ResetPrintingOptions();
			SetPrintError(false);
			ReloadPreview();
			PrintUtility.SaveUserPrintTicket(printer);
		}
		catch (Exception)
		{
			SetPrintError(true);
		}
		finally
		{
			_applyingPrinterOptions = false;
		}
	}

	public void ExecutePageOrientation(object parameter)
	{
		PageOrientation = ((!(parameter.ToString() == "Portrait")) ? PageOrientation.Landscape : PageOrientation.Portrait);
	}

	protected virtual void ExecuteActualPageSizeCommand(object obj)
	{
		if (this is PrintControlViewModel)
		{
			(this as PrintControlViewModel).ResetScale();
		}
		ShowAllPages = false;
		ReloadPreview();
	}

	public abstract void ReloadPreview();

	public virtual void InitializeProperties()
	{
		try
		{
			Printers = PrintUtility.GetPrinters();
			SetLocalPrinter();
			PrintQueue defaultPrintQueue = PrintUtility.GetDefaultPrintQueue(string.Empty);
			IsMarkPageNumbers = true;
			string defaultPrinterFullName = defaultPrintQueue.FullName;
			bool flag = false;
			foreach (PrintQueue printer in Printers)
			{
				if (printer.Name == defaultPrintQueue.Name)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Printers.Add(defaultPrintQueue);
				PrintQueueCollection printers = Printers;
				Printers = null;
				Printers = printers;
			}
			CurrentPrinterName = defaultPrinterFullName;
			CurrentPrinter = Printers.First((PrintQueue e) => e.FullName == defaultPrinterFullName);
			PageMargin = PrintUtility.GetPageMargin(CurrentPrinterName);
			PrintOptionsSetterIsEnable(isEnabled: false);
			SetPrintError(isError: false);
			PrintTicket userPrintTicket = PrintUtility.GetUserPrintTicket(CurrentPrinter.FullName);
			if (userPrintTicket != null)
			{
				CurrentPrinter.UserPrintTicket = userPrintTicket;
			}
			SetCurrentPaper(CurrentPrinter.UserPrintTicket.PageMediaSize);
			SetPageOrientation(CurrentPrinter.UserPrintTicket.PageOrientation);
			ExecuteSetPrintingOptions(false);
		}
		catch (Exception)
		{
			SetPrintError(isError: true);
			CurrentPaper ??= new PaperSize("A4", 827, 1169);
		}
	}

	private void SetLocalPrinter()
	{
		foreach (PrintQueue printer in Printers)
		{
			if (printer.HostingPrintServer.Name.Contains(SystemInformation.ComputerName))
			{
				LocalPrinter = printer;
				break;
			}
		}
	}

	public virtual void ExecuteAllPages(object parameter)
	{
		ShowAllPages = true;
		ViewAsPrintControl.SetPreviewFit(true);
	}

	private void SetPageOrientation(PageOrientation? orientation)
	{
		PageOrientation = orientation is PageOrientation.Landscape or PageOrientation.ReverseLandscape
			? PageOrientation.Landscape : PageOrientation.Portrait;
	}

	private void SetCurrentPaper(PageMediaSize media)
	{
		if (media?.Width is double width && media.Height is double height && width > 0 && height > 0)
		{
			int paperWidth = (int)Math.Round(width * 100.0 / 96.0);
			int paperHeight = (int)Math.Round(height * 100.0 / 96.0);
			PaperSize paper = PaperSizes?.FirstOrDefault(p => p.Width == paperWidth && p.Height == paperHeight);
			if (paper == null)
			{
				paper = new PaperSize(media.PageMediaSizeName?.ToString() ?? ViewAsPrintControl.PaperSizeLabel, paperWidth, paperHeight);
				PaperSizes = (PaperSizes ?? Array.Empty<PaperSize>()).Concat(new[] { paper }).ToList();
			}
			CurrentPaper = paper;
		}
		else
		{
			CurrentPaper = PaperSizes?.FirstOrDefault();
		}
	}

	private PrintControlView ViewAsPrintControl => (PrintControlView)View;

	public void ExecuteSetPrintingOptions(object parameter)
	{
		_settingOptions = true;
		if (IsPrintCopyCountChanged)
		{
			PrintCopyCount = _newPrintingOptions.PrintCopyCount;
			CurrentPrinter.UserPrintTicket.CopyCount = PrintCopyCount;
		}
		if (IsMarkPageNumbersChanged)
		{
			IsMarkPageNumbers = _newPrintingOptions.IsMarkPageNumbers;
		}
		if (IsPageOrientationChanged)
		{
			PageOrientation = _newPrintingOptions.PageOrientation;
			SetupPrintOrientation(PageOrientation);
		}
		if (IsCurrentPaperChanged)
		{
			CurrentPaper = _newPrintingOptions.CurrentPaper;
		}
		if (IsPageMarginChanged)
		{
		}
		if (CurrentPrinter != null && parameter is not bool)
		{
			PrintUtility.SaveUserPrintTicket(CurrentPrinter);
		}
		ResetPrintingOptions();
		ReloadPreview();
	}

	public void ExecuteCancelPrintingOptions(object parameter)
	{
		_settingOptions = true;
		if (IsPrintCopyCountChanged)
		{
			PrintCopyCount = _oldPrintingOptions.PrintCopyCount;
		}
		if (IsMarkPageNumbersChanged)
		{
			IsMarkPageNumbers = _oldPrintingOptions.IsMarkPageNumbers;
		}
		if (IsPageOrientationChanged)
		{
			PageOrientation = _oldPrintingOptions.PageOrientation;
		}
		if (IsCurrentPrinterChanged)
		{
			PaperSizes = _oldPrintingOptions.PaperSizes;
			CurrentPrinter = _oldPrintingOptions.CurrentPrinter;
			CurrentPrinterName = _oldPrintingOptions.CurrentPrinterName;
			CurrentPaper = _oldPrintingOptions.CurrentPaper;
		}
		if (IsPageMarginChanged)
		{
		}
		if (IsMarkPageNumbersChanged)
		{
			ResetPrintingOptions();
		}
		_settingOptions = false;
	}

	public void ResetPrintingOptions()
	{
		_settingOptions = true;
		IsSetPrintingOptionsEnabled = false;
		IsCancelPrintingOptionsEnabled = false;
		IsAdvancedPrintingOptionOpen = false;
		_oldPrintingOptions = new PrintingOptions();
		_newPrintingOptions = new PrintingOptions();
		IsMarkPageNumbersChanged = false;
		IsPageOrientationChanged = false;
		IsPrintCopyCountChanged = false;
		IsCurrentPaperChanged = false;
		IsCurrentPrinterChanged = false;
		IsCurrentPrinterNameChanged = false;
		_settingOptions = false;
		PrintOptionsSetterIsEnable(isEnabled: false);
		IsPageMarginChanged = false;
		((PrintControlView)View).EnablePrintingOptionsSet(isEnabled: true);
	}

	private void PrintOptionsSetterIsEnable(bool isEnabled)
	{
		IsSetPrintingOptionsEnabled = isEnabled;
		IsCancelPrintingOptionsEnabled = isEnabled;
	}

	public virtual void ExecuteMarkPageNumbers(object parameter)
	{
		ReloadPreview();
	}

	public void ExecuteCancelPrint(object parameter)
	{
		if (!IsPrinting)
		{
			FullScreenPrintWindow?.Close();
		}
	}

	public virtual async void ExecutePrint(object parameter)
	{
		if (IsPrinting)
		{
			return;
		}

		PrintQueue printer = CurrentPrinter;
		DocumentPaginator document = Paginator;
		if (printer == null || document == null || document.PageCount == 0)
		{
			PrinterErrorVisibility = Visibility.Visible;
			return;
		}

		IsPrinting = true;
		PrinterErrorVisibility = Visibility.Collapsed;
		try
		{
			var dialog = new System.Windows.Controls.PrintDialog
			{
				PrintQueue = printer,
				PrintTicket = printer.UserPrintTicket
			};
			await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.Background);
			dialog.PrintDocument(document, PrintControlView.PreviewLabel);
		}
		catch (PrintingCanceledException)
		{
			// The driver can cancel the job when its file dialog is dismissed.
		}
		catch (Exception)
		{
			PrinterErrorVisibility = Visibility.Visible;
		}
		finally
		{
			IsPrinting = false;
		}
	}

	private void SetupPrintOrientation(PageOrientation orientation)
	{
		if (orientation == PageOrientation.Portrait)
		{
			CurrentPrinter.UserPrintTicket.PageOrientation = PageOrientation.Portrait;
		}
		else
		{
			CurrentPrinter.UserPrintTicket.PageOrientation = PageOrientation.Landscape;
		}
	}

	public void CreatePrintPreviewWindow()
	{
		var owner = System.Windows.Application.Current.MainWindow;
		FullScreenPrintWindow = new Window();
		FullScreenPrintWindow.Activated += FullScreenPrintWindowActivated;
		FullScreenPrintWindow.Closing += FullScreenPrintWindowClosing;
		FullScreenPrintWindow.Title = ViewAsPrintControl.PreviewLabel;
		FullScreenPrintWindow.MinWidth = 700.0;
		FullScreenPrintWindow.MinHeight = 480.0;
		FullScreenPrintWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		FullScreenPrintWindow.ShowInTaskbar = false;
		FullScreenPrintWindow.WindowStyle = WindowStyle.SingleBorderWindow;
		FullScreenPrintWindow.Width = 1160;
		FullScreenPrintWindow.Height = 740;
		if (PreviewOwnerHandle != IntPtr.Zero)
			new WindowInteropHelper(FullScreenPrintWindow).Owner = PreviewOwnerHandle;
		else if (owner?.IsVisible == true)
			FullScreenPrintWindow.Owner = owner;
		FullScreenPrintWindow.Content = View;
		ApplicationExtention.MainWindow = FullScreenPrintWindow;
	}

	public virtual void FullScreenPrintWindowClosing(object sender, CancelEventArgs e)
	{
		if (IsPrinting)
		{
			e.Cancel = true;
		}
		else if (!ReloadingPreview)
		{
			IsAdvancedPrintingOptionOpen = false;
		}
	}

	private void FullScreenPrintWindowActivated(object sender, EventArgs e)
	{
		if (Loading)
		{
			ApplicationExtention.MainWindow = FullScreenPrintWindow;
		}
	}

	private void LoadDocument()
	{
		_settingOptions = true;
		ReloadPreview();
		Loading = false;
		IsSetPrintingOptionsEnabled = false;
		IsCancelPrintingOptionsEnabled = false;
		_settingOptions = false;
	}

	public void ShowPrintOptionCurtain()
	{
		if (_dispatcher == null)
		{
			_dispatcher = System.Windows.Application.Current.Dispatcher;
			_hideTimer = new System.Timers.Timer();
			_hideTimer.Elapsed += HideTimerElapsed;
			_hideTimer.Interval = 300.0;
			_hideTimer.Enabled = false;
		}
		if (_dispatcher != null)
		{
			_dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(ShowUpdatingPaneHandler));
			Block();
		}
	}

	private static void Block()
	{
		if (System.Windows.Application.Current != null)
		{
			bool flag = true;
			System.Windows.Application.Current.DoEvents();
			Thread.Sleep(5);
		}
	}

	private void ShowUpdatingPaneHandler()
	{
		try
		{
			bool flag = true;
			((IPrintControlView)View).PrintingOptionsWaitCurtainVisibility(b: true);
		}
		catch
		{
		}
	}

	public void HidePrintOptionCurtain()
	{
		_hideTimer.Start();
	}

	private void HideTimerElapsed(object sender, ElapsedEventArgs e)
	{
		_hideTimer.Stop();
		if (_dispatcher != null)
		{
			_dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(HideUpdatingPaneHandler));
		}
	}

	private void HideUpdatingPaneHandler()
	{
		((IPrintControlView)View).PrintingOptionsWaitCurtainVisibility(b: false);
	}

	public void FetchSetting()
	{
		ShowPrintOptionCurtain();
		CurrentPrinterName = CurrentPrinter.FullName;
		PaperSizes = PrintUtility.GetPaperSizes(CurrentPrinterName);
		PrintTicket userPrintTicket = PrintUtility.GetUserPrintTicket(CurrentPrinter.FullName);
		if (userPrintTicket != null)
		{
			CurrentPrinter.UserPrintTicket = userPrintTicket;
		}
		SetCurrentPaper(CurrentPrinter.UserPrintTicket.PageMediaSize);
		SetPageOrientation(CurrentPrinter.UserPrintTicket.PageOrientation);
		PrintCopyCount = (CurrentPrinter.UserPrintTicket.CopyCount.HasValue ? CurrentPrinter.UserPrintTicket.CopyCount.Value : PrintCopyCount);
		ExecuteSetPrintingOptions(false);
		HidePrintOptionCurtain();
	}

	protected void PrintControlViewLoaded(object sender, RoutedEventArgs e)
	{
		PrintControlView.SetPrintingOptionsWaitCurtainVisibility(Visibility.Collapsed);
		InitializeProperties();
		ResetPrintingOptions();
		LoadDocument();
	}

	protected void DisplayPagePreviewsAll(DocumentPaginator paginator)
	{
		StackPanel container = ViewAsPrintControl.GetPagePreviewContainer();
		container.Children.Clear();
		int columns = Math.Max(1, PagesAcross);
		StackPanel row = null;
		for (int i = 0; i < paginator.PageCount; i++)
		{
			if (i % columns == 0)
			{
				row = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
				container.Children.Add(row);
			}
			row.Children.Add(CreatePagePreview(paginator.GetPage(i)));
		}
		ViewAsPrintControl.UpdatePreviewZoom();
	}

	private static Border CreatePagePreview(DocumentPage page)
	{
		return new Border
		{
			Background = Brushes.White,
			BorderBrush = Brushes.SlateGray,
			BorderThickness = new Thickness(1),
			Margin = new Thickness(8),
			Child = new Rectangle
			{
				Width = page.Size.Width,
				Height = page.Size.Height,
				Fill = CreatePageBrush(page)
			}
		};
	}

	private static Brush CreatePageBrush(DocumentPage page)
	{
		var viewbox = new Rect(page.Size);
		if (page.Visual is DrawingVisual visual)
		{
			return new DrawingBrush(visual.Drawing) { ViewboxUnits = BrushMappingMode.Absolute, Viewbox = viewbox };
		}
		return new VisualBrush(page.Visual) { ViewboxUnits = BrushMappingMode.Absolute, Viewbox = viewbox, Stretch = Stretch.Fill };
	}

	public void PrintControlLoaded()
	{
		LoadDocument();
	}
}
