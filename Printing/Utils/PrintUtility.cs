using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Printing;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using SteelsCAM.Printing.Paginators;

namespace SteelsCAM.Printing.Utils;

public class PrintUtility
{
	private sealed class WindowsPrintDocument(VisualPaginator layout, Drawing source) : DocumentPaginator
	{
		public override bool IsPageCountValid => true;
		public override int PageCount => layout.PageCount;
		public override IDocumentPaginatorSource Source => null;
		public override Size PageSize
		{
			get => new Size(layout.PageSize.Width, layout.PageSize.Height);
			set { }
		}

		public override DocumentPage GetPage(int pageNumber)
		{
			if (pageNumber < 0 || pageNumber >= PageCount)
				return DocumentPage.Missing;

			var frame = layout.ContentFrame;
			var printFrame = new Rect(frame.X, frame.Y, frame.Width, frame.Height);
			var view = layout.GetSourceTransform(pageNumber);
			var page = new DrawingVisual();
			using (var context = page.RenderOpen())
			{
				context.PushClip(new RectangleGeometry(printFrame));
				context.PushTransform(new MatrixTransform(view.M11, view.M12, view.M21, view.M22, view.M31, view.M32));
				context.DrawDrawing(source);
				context.Pop();
				context.Pop();

				if (layout.ShowPageNumbers)
				{
					var label = new FormattedText($"{pageNumber + 1}/{PageCount}", CultureInfo.CurrentCulture,
						FlowDirection.LeftToRight, new Typeface("Verdana"), 15, Brushes.Black, 1.0);
					var origin = layout.GetPageNumberOrigin(new Avalonia.Size(label.Width, label.Height));
					context.DrawText(label, new Point(origin.X, origin.Y));
				}
			}
			return new DocumentPage(page, PageSize, printFrame, printFrame);
		}
	}

	internal static void SubmitDocument(PrintQueue printer, VisualPaginator layout, Avalonia.Media.Drawing drawing, string title)
	{
		var dialog = new System.Windows.Controls.PrintDialog
		{
			PrintQueue = printer,
			PrintTicket = printer.UserPrintTicket
		};
		dialog.PrintDocument(new WindowsPrintDocument(layout, WindowsPrintDrawing.Convert(drawing)), title);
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
