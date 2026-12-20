using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using SkiaSharp;
using SteelsCAM.Printing.Paginators;

namespace SteelsCAM.Printing.Utils
{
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
        private WindowsPrinterSettings.Selection windowsSelection;
        internal string OutputExtension => OperatingSystem.IsWindows() ? windowsSelection?.OutputExtension : null;

        internal static Task<IReadOnlyList<PrintDestination>> GetPrintersAsync()
        {
            return OperatingSystem.IsAndroid()
                ? Task.FromResult<IReadOnlyList<PrintDestination>>([])
                : Task.Run(() => OperatingSystem.IsWindows() ? WindowsPrinterSettings.GetPrinters() : GetCupsPrinters());
        }

        internal Task<PrintSettings> GetSettingsAsync(PrintDestination printer, PrintPaper paper = null,
            PageOrientation? orientation = null, bool save = false)
        {
            return Task.Run(() =>
        {
            if (!OperatingSystem.IsWindows())
            {
                return GetCupsSettings(printer, paper, orientation, save);
            }

            windowsSelection = WindowsPrinterSettings.GetSettings(printer, paper, orientation, save);
            return windowsSelection.Settings;
        });
        }

        internal Task SubmitDocumentAsync(PrintDestination printer, PrintPaper paper, PageOrientation orientation,
            VisualPaginator layout, Drawing drawing, string title, string outputPath)
        {
            return OperatingSystem.IsWindows()
                ? SubmitWindowsDocumentAsync(printer, layout, drawing, title, outputPath)
                : SubmitCupsDocumentAsync(printer, paper, orientation, layout, drawing, title);
        }

        [SupportedOSPlatform("windows")]
        private Task SubmitWindowsDocumentAsync(PrintDestination printer, VisualPaginator layout, Drawing drawing,
            string title, string outputPath)
        {
            byte[] ticket = windowsSelection.Ticket;
            return WriteAndSubmitAsync(layout, drawing, "xps", path => SKDocument.CreateXps(path, 300),
                path => Task.Run(() => WindowsXpsPrintJob.Submit(printer.FullName, title, ticket, path, outputPath)));
        }

        private static async Task WriteAndSubmitAsync(VisualPaginator layout, Drawing drawing,
            string extension, Func<string, SKDocument> createDocument, Func<string, Task> submit)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-print-");
            string path = Path.Combine(directory.FullName, "drawing." + extension);
            try
            {
                using (SKDocument document = createDocument(path))
                {
                    await VectorPrintDocument.WriteAsync(document, layout, drawing).ConfigureAwait(false);
                }

                await submit(path).ConfigureAwait(false);
            }
            finally
            {
                File.Delete(path);
                directory.Delete();
            }
        }
    }
}
