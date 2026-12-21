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
    /// <summary>Describes a print destination exposed by the operating system.</summary>
    /// <param name="FullName">The name used to identify the destination.</param>
    /// <param name="IsDefault">Whether the system has selected this destination by default.</param>
    public sealed record PrintDestination(string FullName, bool IsDefault);

    /// <summary>Describes a paper size available on a print destination.</summary>
    /// <param name="Id">The printer’s identifier for the paper.</param>
    /// <param name="PaperName">The display name of the paper.</param>
    /// <param name="PortraitSize">The dimensions in device-independent pixels in portrait orientation.</param>
    public sealed record PrintPaper(string Id, string PaperName, Size PortraitSize);

    /// <summary>Specifies the orientation of a printed page.</summary>
    public enum PageOrientation
    {
        /// <summary>Places the shorter edge horizontally.</summary>
        Portrait,
        /// <summary>Places the longer edge horizontally.</summary>
        Landscape
    }

    internal sealed record PrintSettings(IReadOnlyList<PrintPaper> Papers, PrintPaper Paper,
        PageOrientation Orientation, Thickness Margins);

    internal sealed partial class PrintUtility
    {
        private WindowsPrinterSettings.Selection? windowsSelection;
        internal string? OutputExtension => OperatingSystem.IsWindows() ? windowsSelection?.OutputExtension : null;

        internal static Task<IReadOnlyList<PrintDestination>> GetPrintersAsync()
        {
            return OperatingSystem.IsAndroid()
                ? Task.FromResult<IReadOnlyList<PrintDestination>>([])
                : Task.Run(() => OperatingSystem.IsWindows() ? WindowsPrinterSettings.GetPrinters() : GetCupsPrinters());
        }

        internal Task<PrintSettings> GetSettingsAsync(PrintDestination printer, PrintPaper? paper = null,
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
            VisualPaginator layout, Drawing drawing, string title, string? outputPath)
        {
            return OperatingSystem.IsWindows()
                ? SubmitWindowsDocumentAsync(printer, layout, drawing, title, outputPath)
                : SubmitCupsDocumentAsync(printer, paper, orientation, layout, drawing, title);
        }

        [SupportedOSPlatform("windows")]
        private Task SubmitWindowsDocumentAsync(PrintDestination printer, VisualPaginator layout, Drawing drawing,
            string title, string? outputPath)
        {
            byte[] ticket = windowsSelection?.Ticket ?? throw new InvalidOperationException("Windows print settings are unavailable.");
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
