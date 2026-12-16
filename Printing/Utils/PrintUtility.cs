using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Printing;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using SkiaSharp;
using SteelsCAM.Printing.Paginators;

namespace SteelsCAM.Printing.Utils;

public class PrintUtility
{
	internal static async Task SubmitDocumentAsync(PrintQueue printer, VisualPaginator layout, Drawing drawing, string title)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-print-");
		string path = Path.Combine(directory.FullName, "drawing.xps");
		try
		{
			using (var document = SKDocument.CreateXps(path, 300))
				await VectorPrintDocument.WriteAsync(document, layout, drawing);

			using var job = printer.AddJob(title, path, false, printer.UserPrintTicket);
		}
		finally
		{
			File.Delete(path);
			directory.Delete();
		}
	}

	private readonly CacheHelper _cacheHelper;

	public PrintUtility()
	{
		_cacheHelper = new CacheHelper();
	}

	public string GetSaveLocation(string printerFullName)
	{
		return string.Format("{0}//{1}_printTicket.xml", Constants.Print.SETTINGS_FOLDER, printerFullName.Replace("\\", "_"));
	}

	private PrinterSettings GetPrinterSettings(string currentPrinterName)
	{
		string key = $"{currentPrinterName}:PrinterSettings";
		if (!_cacheHelper.Contains(key))
		{
			_cacheHelper.Add(key, new PrinterSettings
			{
				PrinterName = currentPrinterName
			});
		}
		return (PrinterSettings)_cacheHelper.GetData(key);
	}

	public Thickness GetPageMargin(string currentPrinterName)
	{
		string key = $"{currentPrinterName}:PageMargin";
		if (!_cacheHelper.Contains(key))
		{
			PrinterSettings printerSettings = GetPrinterSettings(currentPrinterName);
			float num;
			float num2;
			try
			{
				num = printerSettings.DefaultPageSettings.HardMarginX;
				num2 = printerSettings.DefaultPageSettings.HardMarginY;
			}
			catch (Exception)
			{
				num = 0f;
				num2 = 0f;
			}
			_cacheHelper.Add(key, new Thickness(num + 5f, num2 + 5f, printerSettings.DefaultPageSettings.Margins.Right, printerSettings.DefaultPageSettings.Margins.Bottom + 50));
		}
		return (Thickness)_cacheHelper.GetData(key);
	}

	public void SetPageMargin(string currentPrinterName, Thickness margin)
	{
		string key = $"{currentPrinterName}:PageMargin";
		if (_cacheHelper.Contains(key))
		{
			_cacheHelper.Remove(key);
		}
		_cacheHelper.Add(key, margin);
	}

	public IList<PaperSize> GetPaperSizes(string currentPrinterName)
	{
		List<PaperSize> list = new List<PaperSize>();
		string key = $"{currentPrinterName}:PaperSizes";
		if (!_cacheHelper.Contains(key))
		{
			PrinterSettings.PaperSizeCollection paperSizes = GetPrinterSettings(currentPrinterName).PaperSizes;
			foreach (object item in paperSizes)
			{
				if (((PaperSize)item).PaperName != "Custom Size")
				{
					list.Add((PaperSize)item);
				}
			}
			_cacheHelper.Add(key, list);
		}
		return (IList<PaperSize>)_cacheHelper.GetData(key);
	}

	public PrintQueueCollection GetPrinters()
	{
		try
		{
			if (!_cacheHelper.Contains("Printers"))
			{
				PrintServer printServer = new PrintServer();
				_cacheHelper.Add("Printers", printServer.GetPrintQueues(new EnumeratedPrintQueueTypes[2]
				{
					EnumeratedPrintQueueTypes.Connections,
					EnumeratedPrintQueueTypes.Local
				}));
			}
			return (PrintQueueCollection)_cacheHelper.GetData("Printers");
		}
		catch (Exception)
		{
			throw;
		}
	}

	public PrintQueue GetDefaultPrintQueue(string printerName)
	{
		return LocalPrintServer.GetDefaultPrintQueue();
	}

	public PrintTicket GetUserPrintTicket(string printerFullName)
	{
		if (File.Exists(GetSaveLocation(printerFullName)))
		{
			FileStream fileStream = new FileStream(GetSaveLocation(printerFullName), FileMode.Open);
			PrintTicket result = new PrintTicket(fileStream);
			fileStream.Close();
			return result;
		}
		return null;
	}

	public void SaveUserPrintTicket(PrintQueue currentPrinter)
	{
		Stream stream = new FileStream(GetSaveLocation(currentPrinter.FullName), FileMode.Create);
		currentPrinter.UserPrintTicket.SaveTo(stream);
		stream.Close();
	}
}
