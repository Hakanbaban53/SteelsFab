using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Printing;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using SkiaSharp;
using SteelsCAM.Printing.Paginators;
using DriverOrientation = System.Printing.PageOrientation;

namespace SteelsCAM.Printing.Utils;

internal sealed partial class PrintUtility
{
	private PrintServer _server;
	private readonly Dictionary<string, PrintQueue> _queues = new(StringComparer.OrdinalIgnoreCase);

	internal IReadOnlyList<PrintDestination> GetPrinters()
	{
		_server ??= new PrintServer();
		foreach (var queue in _server.GetPrintQueues([EnumeratedPrintQueueTypes.Connections, EnumeratedPrintQueueTypes.Local]))
		{
			if (!_queues.TryAdd(queue.FullName, queue))
				queue.Dispose();
		}
		PrintQueue defaultQueue = LocalPrintServer.GetDefaultPrintQueue();
		string defaultName = defaultQueue?.FullName;
		if (defaultQueue != null && !_queues.TryAdd(defaultName, defaultQueue))
			defaultQueue.Dispose();

		return _queues.Keys.Select(name => new PrintDestination(name,
			string.Equals(name, defaultName, StringComparison.OrdinalIgnoreCase))).ToArray();
	}

	internal PrintSettings GetSettings(PrintDestination printer, PrintPaper paper = null,
		PageOrientation? orientation = null, bool save = false)
	{
		PrintQueue queue = _queues[printer.FullName];
		string path = Path.Combine(Constants.Print.SETTINGS_FOLDER,
			printer.FullName.Replace('\\', '_') + "_printTicket.xml");
		PrintTicket ticket = queue.UserPrintTicket;
		if (File.Exists(path))
		{
			using var input = File.OpenRead(path);
			ticket = new PrintTicket(input);
		}

		if (paper != null || orientation.HasValue)
		{
			var changes = new PrintTicket
			{
				PageOrientation = orientation switch
				{
					PageOrientation.Landscape => DriverOrientation.Landscape,
					PageOrientation.Portrait => DriverOrientation.Portrait,
					_ => null
				}
			};

			if (paper != null)
			{
				var size = paper.PortraitSize;
				changes.PageMediaSize = queue.GetPrintCapabilities(ticket).PageMediaSizeCapability
					.FirstOrDefault(media => media.Width.HasValue && media.Height.HasValue
						&& Math.Abs(media.Width.Value - size.Width) < 1
						&& Math.Abs(media.Height.Value - size.Height) < 1)
					?? new PageMediaSize(size.Width, size.Height);
			}
			ticket = queue.MergeAndValidatePrintTicket(ticket, changes).ValidatedPrintTicket;
		}

		var sizes = new PrinterSettings { PrinterName = printer.FullName }.PaperSizes.Cast<PaperSize>()
			.Where(size => size.PaperName != "Custom Size" && size.Width > 0 && size.Height > 0)
			.Select(size => new PrintPaper(size.RawKind.ToString(), size.PaperName, new Size(size.Width * .96, size.Height * .96)))
			.ToList();
		var mediaSize = ticket.PageMediaSize;
		if (mediaSize?.Width is double width && mediaSize.Height is double height && width > 0 && height > 0)
		{
			paper = sizes.FirstOrDefault(size => Math.Abs(size.PortraitSize.Width - width) <= .48
				&& Math.Abs(size.PortraitSize.Height - height) <= .48);
			if (paper == null)
			{
				paper = new PrintPaper(string.Empty,
					mediaSize.PageMediaSizeName?.ToString() ?? SteelsCAM.Localization.LocalizedText.Get("PrintPreview.CustomPaper"),
					new Size(width, height));
				sizes.Add(paper);
			}
		}
		else
		{
			paper = sizes.FirstOrDefault() ?? new PrintPaper(string.Empty, "A4", new Size(827 * .96, 1169 * .96));
			if (sizes.Count == 0)
				sizes.Add(paper);
		}

		var selectedOrientation = ticket.PageOrientation is DriverOrientation.Landscape or DriverOrientation.ReverseLandscape
			? PageOrientation.Landscape : PageOrientation.Portrait;
		var page = selectedOrientation == PageOrientation.Portrait ? paper.PortraitSize
			: new Size(paper.PortraitSize.Height, paper.PortraitSize.Width);
		Thickness margins = GetMargins(queue, ticket, page);

		if (save)
		{
			using var output = File.Create(path);
			ticket.SaveTo(output);
		}
		queue.UserPrintTicket = ticket;
		return new PrintSettings(sizes, paper, selectedOrientation, margins);
	}

	private static Thickness GetMargins(PrintQueue queue, PrintTicket ticket, Size page)
	{
		try
		{
			PageImageableArea area = queue.GetPrintCapabilities(ticket).PageImageableArea;
			if (area != null)
			{
				double left = Math.Max(0, area.OriginWidth);
				double top = Math.Max(0, area.OriginHeight);
				double right = Math.Max(0, page.Width - left - area.ExtentWidth);
				double bottom = Math.Max(0, page.Height - top - area.ExtentHeight);
				if (left + right < page.Width && top + bottom < page.Height)
					return new Thickness(left, top, right, bottom);
			}
		}
		catch (PrintSystemException)
		{
		}
		return default;
	}

	internal Task SubmitDocumentAsync(PrintDestination printer, PrintPaper paper, PageOrientation orientation,
		VisualPaginator layout, Drawing drawing, string title)
	{
		PrintQueue queue = _queues[printer.FullName];
		return WriteAndSubmitAsync(layout, drawing, "xps", path => SKDocument.CreateXps(path, 300), path =>
		{
			try
			{
				using var job = queue.AddJob(title, path, false, queue.UserPrintTicket);
			}
			catch (PrintingCanceledException)
			{
			}
			return Task.CompletedTask;
		});
	}

	partial void ClosePrinterQueues()
	{
		foreach (var queue in _queues.Values)
			queue.Dispose();
		_queues.Clear();
		_server?.Dispose();
	}
}
