using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using SkiaSharp;
using SteelsCAM.Printing.Paginators;

namespace SteelsCAM.Printing.Utils;

public sealed record PrintDestination(string FullName, bool IsDefault);

public sealed record PrintPaper(string Id, string PaperName, Size PortraitSize);

public enum PageOrientation
{
	Portrait,
	Landscape
}

internal sealed record PrintSettings(IReadOnlyList<PrintPaper> Papers, PrintPaper Paper,
	PageOrientation Orientation, Thickness Margins);

internal sealed partial class PrintUtility
{
	internal void Close() => ClosePrinterQueues();
	partial void ClosePrinterQueues();

	internal Task<IReadOnlyList<PrintDestination>> GetPrintersAsync() =>
		OperatingSystem.IsWindows() ? Task.FromResult(GetPrinters()) : Task.Run(GetPrinters);

	internal Task<PrintSettings> GetSettingsAsync(PrintDestination printer, PrintPaper paper = null,
		PageOrientation? orientation = null, bool save = false) =>
		OperatingSystem.IsWindows() ? Task.FromResult(GetSettings(printer, paper, orientation, save))
			: Task.Run(() => GetSettings(printer, paper, orientation, save));

	private static async Task WriteAndSubmitAsync(VisualPaginator layout, Drawing drawing,
		string extension, Func<string, SKDocument> createDocument, Func<string, Task> submit)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-print-");
		string path = Path.Combine(directory.FullName, "drawing." + extension);
		try
		{
			using (var document = createDocument(path))
				await VectorPrintDocument.WriteAsync(document, layout, drawing);
			await submit(path);
		}
		finally
		{
			File.Delete(path);
			directory.Delete();
		}
	}
}
