using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Xml.Linq;
using Avalonia;
using SteelsFab.Localization;
using SteelsFab.Data;

namespace SteelsFab.Printing.Utils
{
    [SupportedOSPlatform("windows")]
    internal static unsafe partial class WindowsPrinterSettings
    {
        private const uint LocalAndConnectedPrinters = 6;
        private const uint ReadDevMode = 2;
        private const int JobTicketScope = 2;
        private const int InsufficientBuffer = 122;
        private const int NoDefaultPrinter = 2;
        private const double DipsPerMicron = 96.0 / 25_400.0;
        private static readonly XNamespace Framework = "http://schemas.microsoft.com/windows/2003/08/printing/printschemaframework";
        private static readonly XNamespace Keywords = "http://schemas.microsoft.com/windows/2003/08/printing/printschemakeywords";

        internal sealed record Selection(PrintSettings Settings, byte[] Ticket, string? OutputExtension);

        internal static IReadOnlyList<PrintDestination> GetPrinters()
        {
            if (EnumPrinters(LocalAndConnectedPrinters, null, 4, null, 0, out uint required, out _))
            {
                return [];
            }

            CheckBufferError();
            byte[] buffer = new byte[required];
            fixed (byte* data = buffer)
            {
                if (!EnumPrinters(LocalAndConnectedPrinters, null, 4, data, (uint)buffer.Length, out _, out uint returned))
                {
                    throw new Win32Exception();
                }

                string? defaultName = GetDefaultPrinterName();
                List<PrintDestination> printers = new((int)returned);
                for (int index = 0; index < returned; index++)
                {
                    if (Marshal.PtrToStringUni(((PrinterInfo4*)data)[index].Name) is { Length: > 0 } name)
                    {
                        printers.Add(new PrintDestination(name, string.Equals(name, defaultName, StringComparison.OrdinalIgnoreCase)));
                    }
                }
                if (defaultName != null && !printers.Any(printer => printer.IsDefault))
                {
                    printers.Add(new PrintDestination(defaultName, true));
                }

                return printers;
            }
        }

        internal static Selection GetSettings(PrintDestination printer, PrintPaper? requestedPaper, PageOrientation? requestedOrientation, bool save)
        {
            string path = Path.Combine(ApplicationPaths.PrintSettingsDirectory, printer.FullName.Replace('\\', '_') + "_printTicket.xml");
            Marshal.ThrowExceptionForHR(PTOpenProvider(printer.FullName, 1, out IntPtr provider));
            try
            {
                byte[] ticket = File.Exists(path) ? File.ReadAllBytes(path) : GetDefaultTicket(printer.FullName, provider);
                if (requestedPaper != null || requestedOrientation.HasValue)
                {
                    ticket = MergeTicket(provider, ticket, CreateDeltaTicket(requestedPaper, requestedOrientation));
                }

                using WindowsPrintStream ticketStream = new(ticket);
                using WindowsPrintStream capabilitiesStream = new();
                Marshal.ThrowExceptionForHR(PTGetPrintCapabilities(provider, ticketStream.Pointer, capabilitiesStream.Pointer, IntPtr.Zero));

                XElement selected = ParseXml(ticket);
                XElement capabilities = ParseXml(capabilitiesStream.ToArray());
                List<PrintPaper> papers = GetPaperSizes(capabilities);
                PrintPaper paper = GetSelectedPaper(selected, papers);
                PageOrientation orientation = GetOrientation(selected);
                Size printerSize = orientation == PageOrientation.Portrait ? paper.PortraitSize
                    : new Size(paper.PortraitSize.Height, paper.PortraitSize.Width);
                Thickness margins = GetMargins(capabilities, printerSize);
                if (save)
                {
                    WriteTicket(path, ticket);
                }

                return new Selection(new PrintSettings(papers, paper, orientation, margins), ticket, GetOutputExtension(printer.FullName));
            }
            finally
            {
                _ = PTCloseProvider(provider);
            }
        }

        private static byte[] MergeTicket(IntPtr provider, byte[] ticket, XElement delta)
        {
            using WindowsPrintStream baseTicket = new(ticket);
            using WindowsPrintStream deltaTicket = new(Encoding.UTF8.GetBytes(delta.ToString(SaveOptions.DisableFormatting)));
            using WindowsPrintStream result = new();
            Marshal.ThrowExceptionForHR(PTMergeAndValidatePrintTicket(provider, baseTicket.Pointer, deltaTicket.Pointer,
                JobTicketScope, result.Pointer, IntPtr.Zero));
            return result.ToArray();
        }

        private static XElement CreateDeltaTicket(PrintPaper? paper, PageOrientation? orientation)
        {
            XElement delta = new(Framework + "PrintTicket", new XAttribute("version", "1"),
                new XAttribute(XNamespace.Xmlns + "psf", Framework), new XAttribute(XNamespace.Xmlns + "psk", Keywords),
                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"));
            if (orientation.HasValue)
            {
                delta.Add(new XElement(Framework + "Feature", new XAttribute("name", "psk:PageOrientation"),
                    new XElement(Framework + "Option", new XAttribute("name", orientation == PageOrientation.Landscape
                        ? "psk:Landscape" : "psk:Portrait"))));
            }
            if (paper != null && !string.IsNullOrEmpty(paper.Id))
            {
                XName id = XName.Get(paper.Id);
                string name = "psk:" + id.LocalName;
                if (id.Namespace != Keywords)
                {
                    delta.Add(new XAttribute(XNamespace.Xmlns + "media", id.NamespaceName));
                    name = "media:" + id.LocalName;
                }
                delta.Add(new XElement(Framework + "Feature", new XAttribute("name", "psk:PageMediaSize"),
                    new XElement(Framework + "Option", new XAttribute("name", name))));
            }
            return delta;
        }

        private static List<PrintPaper> GetPaperSizes(XElement capabilities)
        {
            XElement? media = FindNamed(capabilities, "Feature", "PageMediaSize");
            List<PrintPaper> papers = [];
            if (media == null)
            {
                return papers;
            }

            foreach (XElement option in media.Elements(Framework + "Option"))
            {
                XName? id = ReadName(option);
                Size size = GetPaperSize(option, capabilities);
                if (id == null || id.Namespace == XNamespace.None || size.Width <= 0 || size.Height <= 0)
                {
                    continue;
                }

                string? label = FindNamed(option, "Property", "DisplayName")?.Element(Framework + "Value")?.Value;
                papers.Add(new PrintPaper(id.ToString(), string.IsNullOrWhiteSpace(label) ? id.LocalName : label, size));
            }
            return papers;
        }

        private static PrintPaper GetSelectedPaper(XElement ticket, List<PrintPaper> papers)
        {
            XElement? option = FindNamed(ticket, "Feature", "PageMediaSize")?.Element(Framework + "Option");
            XName? id = ReadName(option);
            Size size = GetPaperSize(option, ticket);
            PrintPaper? paper = papers.FirstOrDefault(candidate => candidate.Id == id?.ToString()
                && (size.Width <= 0 || size == candidate.PortraitSize));
            if (paper == null && size.Width > 0 && size.Height > 0)
            {
                paper = new PrintPaper(string.Empty, id?.LocalName ?? LocalizedText.GetRequired("PrintPreview.CustomPaper"), size);
                papers.Add(paper);
            }
            if (paper != null)
            {
                return paper;
            }

            if (papers.Count == 0)
            {
                papers.Add(new PrintPaper(string.Empty, "A4", new Size(210_000 * DipsPerMicron, 297_000 * DipsPerMicron)));
            }

            return papers[0];
        }

        private static Size GetPaperSize(XElement? option, XElement root)
        {
            return new(
            ReadLength(FindNamed(option, "ScoredProperty", "MediaSizeWidth"), root),
            ReadLength(FindNamed(option, "ScoredProperty", "MediaSizeHeight"), root));
        }

        private static PageOrientation GetOrientation(XElement ticket)
        {
            XElement? option = FindNamed(ticket, "Feature", "PageOrientation")?.Element(Framework + "Option");
            return ReadName(option)?.LocalName is "Landscape" or "ReverseLandscape"
                ? PageOrientation.Landscape : PageOrientation.Portrait;
        }

        private static Thickness GetMargins(XElement capabilities, Size page)
        {
            XElement? imageableSize = FindNamed(capabilities, "Property", "PageImageableSize");
            XElement? area = FindNamed(imageableSize, "Property", "ImageableArea");
            double width = ReadLength(FindNamed(area, "Property", "ExtentWidth"), capabilities);
            double height = ReadLength(FindNamed(area, "Property", "ExtentHeight"), capabilities);
            if (width <= 0 || height <= 0)
            {
                return default;
            }

            double left = Math.Max(0, ReadLength(FindNamed(area, "Property", "OriginWidth"), capabilities));
            double top = Math.Max(0, ReadLength(FindNamed(area, "Property", "OriginHeight"), capabilities));
            double right = Math.Max(0, page.Width - left - width);
            double bottom = Math.Max(0, page.Height - top - height);
            return left + right < page.Width && top + bottom < page.Height
                ? new Thickness(left, top, right, bottom) : default;
        }

        private static double ReadLength(XElement? element, XElement root)
        {
            string? value = element?.Element(Framework + "Value")?.Value;
            XName? parameter = ReadName(element?.Element(Framework + "ParameterRef"));
            if (parameter != null)
            {
                value = root.Elements(Framework + "ParameterInit").FirstOrDefault(item => ReadName(item) == parameter)
                    ?.Element(Framework + "Value")?.Value;
            }

            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int microns)
                ? microns * DipsPerMicron : 0;
        }

        private static XElement? FindNamed(XElement? parent, string kind, string name)
        {
            return parent?.Elements(Framework + kind).FirstOrDefault(item => ReadName(item)?.LocalName == name);
        }

        private static XName? ReadName(XElement? element)
        {
            string? value = (string?)element?.Attribute("name");
            if (element is null || string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            int separator = value.IndexOf(':', StringComparison.Ordinal);
            return separator < 0 ? XName.Get(value) : XName.Get(value[(separator + 1)..],
                element.GetNamespaceOfPrefix(value[..separator])?.NamespaceName ?? string.Empty);
        }

        private static XElement ParseXml(byte[] payload)
        {
            using MemoryStream stream = new(payload, writable: false);
            return XElement.Load(stream);
        }

        private static void WriteTicket(string path, byte[] ticket)
        {
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllBytes(temporary, ticket);
                File.Move(temporary, path, overwrite: true);
            }
            finally
            {
                File.Delete(temporary);
            }
        }

        private static byte[] GetDefaultTicket(string name, IntPtr provider)
        {
            if (!OpenPrinter(name, out IntPtr printer, IntPtr.Zero))
            {
                throw new Win32Exception();
            }

            try
            {
                int devModeSize = DocumentProperties(IntPtr.Zero, printer, name, null, IntPtr.Zero, 0);
                if (devModeSize <= 0)
                {
                    throw new Win32Exception();
                }

                byte[] devMode = new byte[devModeSize];
                fixed (byte* data = devMode)
                {
                    if (DocumentProperties(IntPtr.Zero, printer, name, data, IntPtr.Zero, ReadDevMode) != 1)
                    {
                        throw new Win32Exception();
                    }

                    using WindowsPrintStream stream = new();
                    Marshal.ThrowExceptionForHR(PTConvertDevModeToPrintTicket(provider, (uint)devModeSize, data, JobTicketScope, stream.Pointer));
                    return stream.ToArray();
                }
            }
            finally
            {
                _ = ClosePrinter(printer);
            }
        }

        private static string? GetOutputExtension(string name)
        {
            if (!OpenPrinter(name, out IntPtr printer, IntPtr.Zero))
            {
                throw new Win32Exception();
            }

            try
            {
                if (!GetPrinter(printer, 2, null, 0, out uint required))
                {
                    CheckBufferError();
                }

                byte[] buffer = new byte[required];
                fixed (byte* data = buffer)
                {
                    if (!GetPrinter(printer, 2, data, required, out _))
                    {
                        throw new Win32Exception();
                    }

                    PrinterInfo2 info = *(PrinterInfo2*)data;
                    string? port = Marshal.PtrToStringUni(info.Port);
                    if (port is not ("FILE:" or "PORTPROMPT:"))
                    {
                        return null;
                    }

                    string? driver = Marshal.PtrToStringUni(info.Driver);
                    return string.Equals(driver, "Microsoft Print To PDF", StringComparison.OrdinalIgnoreCase) ? "pdf"
                        : driver?.Contains("XPS", StringComparison.OrdinalIgnoreCase) == true ? "xps" : "prn";
                }
            }
            finally
            {
                _ = ClosePrinter(printer);
            }
        }

        private static string? GetDefaultPrinterName()
        {
            uint required = 0;
            if (!GetDefaultPrinter(null, ref required))
            {
                int error = Marshal.GetLastPInvokeError();
                if (error == NoDefaultPrinter)
                {
                    return null;
                }

                if (error != InsufficientBuffer)
                {
                    throw new Win32Exception(error);
                }
            }
            char[] name = new char[required];
            fixed (char* text = name)
            {
                return !GetDefaultPrinter(text, ref required) ? throw new Win32Exception() : new string(text);
            }
        }

        private static void CheckBufferError()
        {
            int error = Marshal.GetLastPInvokeError();
            if (error != InsufficientBuffer)
            {
                throw new Win32Exception(error);
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PrinterInfo4
        {
            public IntPtr Name;
            public IntPtr Server;
            public uint Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PrinterInfo2
        {
            public IntPtr Server;
            public IntPtr Name;
            public IntPtr Share;
            public IntPtr Port;
            public IntPtr Driver;
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("winspool.drv", EntryPoint = "EnumPrintersW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool EnumPrinters(uint flags, string? name, uint level, byte* buffer, uint size, out uint required, out uint returned);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("winspool.drv", EntryPoint = "GetDefaultPrinterW", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool GetDefaultPrinter(char* name, ref uint length);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("winspool.drv", EntryPoint = "OpenPrinterW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool OpenPrinter(string name, out IntPtr printer, IntPtr defaults);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("winspool.drv", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool ClosePrinter(IntPtr printer);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("winspool.drv", EntryPoint = "GetPrinterW", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool GetPrinter(IntPtr printer, uint level, byte* buffer, uint size, out uint required);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("winspool.drv", EntryPoint = "DocumentPropertiesW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
        private static partial int DocumentProperties(IntPtr window, IntPtr printer, string name, byte* output, IntPtr input, uint mode);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("prntvpt.dll", StringMarshalling = StringMarshalling.Utf16)]
        private static partial int PTOpenProvider(string name, uint version, out IntPtr provider);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("prntvpt.dll")]
        private static partial int PTCloseProvider(IntPtr provider);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("prntvpt.dll")]
        private static partial int PTConvertDevModeToPrintTicket(IntPtr provider, uint size, byte* devMode, int scope, nint ticket);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("prntvpt.dll")]
        private static partial int PTGetPrintCapabilities(IntPtr provider, nint ticket, nint capabilities, IntPtr error);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [LibraryImport("prntvpt.dll")]
        private static partial int PTMergeAndValidatePrintTicket(IntPtr provider, nint ticket, nint delta, int scope, nint result, IntPtr error);
    }
}
