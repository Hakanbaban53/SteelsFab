using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Printing;
using SteelsCAM.Printing.ViewModels;

namespace SteelsCAM.Printing.Utils;

public class PrintQueryObject : INotifyPropertyChanged
{
	private PrinterSettings _printerSettings;

	private PaperSize _defaultPaperSize;

	private PrinterSettings.PaperSizeCollection _paperSizes;

	public CacheHelper CacheHelper { get; set; }

	public APrintControlViewModel ViewModel { get; set; }

	public string CurrentPrinterName { get; set; }

	public IList<PaperSize> PaperSizes { get; set; }

	public PaperSize DefaultPaperSize { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public PrintQueryObject(string currentPrinterFullName, APrintControlViewModel viewModel, CacheHelper cacheHelper)
	{
		CurrentPrinterName = currentPrinterFullName;
		CacheHelper = cacheHelper;
		ViewModel = viewModel;
	}

	public void FetchSetting()
	{
		SetPrinterSettings();
		PaperSizes = GetPaperSizes();
		DefaultPaperSize = GetDefaultPaperSize();
	}

	private IList<PaperSize> GetPaperSizes()
	{
		List<PaperSize> list = new List<PaperSize>();
		string key = $"{CurrentPrinterName}:PaperSizes";
		if (!CacheHelper.Contains(key))
		{
			PrinterSettings.PaperSizeCollection paperSizes = _printerSettings.PaperSizes;
			foreach (object item in paperSizes)
			{
				if (((PaperSize)item).PaperName != "Custom")
				{
					list.Add((PaperSize)item);
				}
			}
			CacheHelper.Add(key, _printerSettings.PaperSizes);
		}
		return (IList<PaperSize>)CacheHelper.GetData(key);
	}

	protected void SetPrinterSettings()
	{
		string key = $"{CurrentPrinterName}:PrinterSettings";
		if (!CacheHelper.Contains(key))
		{
			CacheHelper.Add(key, new PrinterSettings
			{
				PrinterName = CurrentPrinterName
			});
		}
		_printerSettings = (PrinterSettings)CacheHelper.GetData(key);
	}

	private PaperSize GetDefaultPaperSize()
	{
		string key = $"{CurrentPrinterName}:DefaultPageSettings";
		if (!CacheHelper.Contains(key))
		{
			CacheHelper.Add(key, _printerSettings.DefaultPageSettings);
		}
		PageSettings pageSettings = (PageSettings)CacheHelper.GetData(key);
		key = $"{CurrentPrinterName}:PageSize";
		if (!CacheHelper.Contains(key))
		{
			CacheHelper.Add(key, pageSettings.PaperSize);
		}
		return (PaperSize)CacheHelper.GetData(key);
	}

	private void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
