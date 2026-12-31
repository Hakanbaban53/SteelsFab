using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using SkiaSharp;
using SteelsFab.Printing.Paginators;
using SteelsFab.Data;

namespace SteelsFab.Printing.Utils
{
    internal sealed partial class PrintUtility
    {
        private static List<PrintDestination> GetCupsPrinters()
        {
            int count = Cups.cupsGetDests(out IntPtr destinations);
            try
            {
                List<PrintDestination> printers = new(Math.Max(count, 0));
                for (int i = 0; i < count; i++)
                {
                    Cups.Destination destination = Marshal.PtrToStructure<Cups.Destination>(destinations + (i * Marshal.SizeOf<Cups.Destination>()));
                    if (Marshal.PtrToStringUTF8(destination.Name) is { Length: > 0 } name)
                    {
                        string? instance = Marshal.PtrToStringUTF8(destination.Instance);
                        printers.Add(new PrintDestination(instance == null ? name : name + "/" + instance, destination.IsDefault != 0));
                    }
                }
                return printers;
            }
            finally
            {
                if (destinations != IntPtr.Zero)
                {
                    Cups.cupsFreeDests(count, destinations);
                }
            }
        }

        private static PrintSettings GetCupsSettings(PrintDestination printer, PrintPaper? paper = null,
            PageOrientation? orientation = null, bool save = false)
        {
            string[] address = printer.FullName.Split('/', 2);
            IntPtr destination = Cups.cupsGetNamedDest(IntPtr.Zero, address[0], address.Length == 2 ? address[1] : null);
            if (destination == IntPtr.Zero)
            {
                throw Cups.Error();
            }

            IntPtr info = IntPtr.Zero;
            try
            {
                info = Cups.cupsCopyDestInfo(IntPtr.Zero, destination);
                if (info == IntPtr.Zero)
                {
                    throw Cups.Error();
                }

                Cups.Destination options = Marshal.PtrToStructure<Cups.Destination>(destination);
                string? defaultMedia = Marshal.PtrToStringUTF8(Cups.cupsGetOption("media", options.OptionCount, options.Options));
                Dictionary<string, (PrintPaper Paper, Thickness Margins)> media = new(StringComparer.Ordinal);
                int count = Cups.cupsGetDestMediaCount(IntPtr.Zero, destination, info, 0);
                for (int i = 0; i < count; i++)
                {
                    if (Cups.cupsGetDestMediaByIndex(IntPtr.Zero, destination, info, i, 0, out Cups.Media size) != 0)
                    {
                        _ = AddMedia(media, destination, info, ref size);
                    }
                }
                if (Cups.cupsGetDestMediaDefault(IntPtr.Zero, destination, info, 0, out Cups.Media printerDefault) != 0)
                {
                    defaultMedia ??= AddMedia(media, destination, info, ref printerDefault);
                }

                if (media.Count == 0)
                {
                    throw Cups.Error();
                }

                string settingsPath = GetSettingsPath(printer);
                CupsSettings? saved = File.Exists(settingsPath) ? JsonSerializer.Deserialize(File.ReadAllBytes(settingsPath), PrintUtilityCupsJsonContext.Default.CupsSettings) : null;
                (PrintPaper Paper, Thickness Margins) = FindMedia(media, paper?.Id) ?? FindMedia(media, saved?.Media) ?? FindMedia(media, defaultMedia)
                    ?? media.Values.First();
                string? defaultOrientation = Marshal.PtrToStringUTF8(Cups.cupsGetOption("orientation-requested",
                    options.OptionCount, options.Options));
                PageOrientation selectedOrientation = orientation ?? saved?.Orientation ?? (defaultOrientation is "4" or "5"
                    ? PageOrientation.Landscape : PageOrientation.Portrait);
                Thickness margins = Margins;
                if (selectedOrientation == PageOrientation.Landscape)
                {
                    margins = new Thickness(margins.Bottom, margins.Left, margins.Top, margins.Right);
                }

                if (save)
                {
                    SaveSettings(settingsPath, new CupsSettings(Paper.Id, selectedOrientation));
                }

                return new PrintSettings([.. media.Values.Select(item => item.Paper)], Paper, selectedOrientation, margins);
            }
            finally
            {
                if (info != IntPtr.Zero)
                {
                    Cups.cupsFreeDestInfo(info);
                }

                Cups.cupsFreeDests(1, destination);
            }
        }

        private static string? AddMedia(Dictionary<string, (PrintPaper Paper, Thickness Margins)> media,
            IntPtr destination, IntPtr info, ref Cups.Media size)
        {
            if (size.Width <= 0 || size.Length <= 0)
            {
                return null;
            }

            string id = size.GetName();
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            if (!media.ContainsKey(id))
            {
                const double dipsPerHundredthMillimeter = 96.0 / 2540.0;
                string? name = Marshal.PtrToStringUTF8(Cups.cupsLocalizeDestMedia(IntPtr.Zero, destination, info, 0, ref size));
                PrintPaper paper = new(id, string.IsNullOrEmpty(name) ? id : name,
                    new Size(size.Width * dipsPerHundredthMillimeter, size.Length * dipsPerHundredthMillimeter));
                Thickness margins = new(size.Left * dipsPerHundredthMillimeter, size.Top * dipsPerHundredthMillimeter,
                    size.Right * dipsPerHundredthMillimeter, size.Bottom * dipsPerHundredthMillimeter);
                media.Add(id, (paper, margins));
            }
            return id;
        }

        private static (PrintPaper Paper, Thickness Margins)? FindMedia(
            Dictionary<string, (PrintPaper Paper, Thickness Margins)> media, string? id)
        {
            return id != null && media.TryGetValue(id, out (PrintPaper Paper, Thickness Margins) selection) ? selection : null;
        }

        private static Task SubmitCupsDocumentAsync(PrintDestination printer, PrintPaper paper, PageOrientation orientation,
            VisualPaginator layout, Drawing drawing, string title)
        {
            return WriteAndSubmitAsync(layout, drawing, "pdf", path => SKDocument.CreatePdf(path),
                path => Task.Run(() => SendPdf(printer, paper, orientation, path, title)));
        }

        private static void SendPdf(PrintDestination printer, PrintPaper paper, PageOrientation orientation, string path, string title)
        {
            string[] address = printer.FullName.Split('/', 2);
            IntPtr destination = Cups.cupsGetNamedDest(IntPtr.Zero, address[0], address.Length == 2 ? address[1] : null);
            if (destination == IntPtr.Zero)
            {
                throw Cups.Error();
            }

            Cups.Destination selected = Marshal.PtrToStructure<Cups.Destination>(destination);
            int count = 0;
            IntPtr options = IntPtr.Zero;
            try
            {
                for (int i = 0; i < selected.OptionCount; i++)
                {
                    int offset = i * 2 * IntPtr.Size;
                    string? key = Marshal.PtrToStringUTF8(Marshal.ReadIntPtr(selected.Options, offset));
                    string? value = Marshal.PtrToStringUTF8(Marshal.ReadIntPtr(selected.Options, offset + IntPtr.Size));
                    if (key is not null && value is not null)
                    {
                        count = Cups.cupsAddOption(key, value, count, ref options);
                    }
                }
                count = Cups.cupsAddOption("media", paper.Id, count, ref options);
                count = Cups.cupsAddOption("orientation-requested", orientation == PageOrientation.Landscape ? "4" : "3", count, ref options);
                count = Cups.cupsAddOption("print-scaling", "none", count, ref options);
                count = Cups.cupsAddOption("document-format", "application/pdf", count, ref options);
                if (Cups.cupsPrintFile(address[0], path, title, count, options) == 0)
                {
                    throw Cups.Error();
                }
            }
            finally
            {
                Cups.cupsFreeOptions(count, options);
                Cups.cupsFreeDests(1, destination);
            }
        }

        private static string GetSettingsPath(PrintDestination printer)
        {
            string id = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(printer.FullName)));
            return Path.Combine(ApplicationPaths.PrintSettingsDirectory, id + "_cups.json");
        }

        private static void SaveSettings(string path, CupsSettings settings)
        {
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllBytes(temporary, JsonSerializer.SerializeToUtf8Bytes(settings, PrintUtilityCupsJsonContext.Default.CupsSettings));
                File.Move(temporary, path, overwrite: true);
            }
            finally
            {
                File.Delete(temporary);
            }
        }

        [JsonSerializable(typeof(CupsSettings))]
        private sealed partial class PrintUtilityCupsJsonContext : JsonSerializerContext;

        private sealed record CupsSettings(string Media, PageOrientation Orientation);

        private static partial class Cups
        {
            [StructLayout(LayoutKind.Sequential)]
            internal struct Destination
            {
                internal IntPtr Name;
                internal IntPtr Instance;
                internal int IsDefault;
                internal int OptionCount;
                internal IntPtr Options;
            }

            [StructLayout(LayoutKind.Sequential)]
            internal unsafe struct Media
            {
                private fixed byte _name[128];
                internal int Width, Length, Bottom, Left, Right, Top;

                internal string GetName()
                {
                    fixed (byte* name = _name)
                    {
                        ReadOnlySpan<byte> bytes = new(name, 128);
                        int end = bytes.IndexOf((byte)0);
                        return Encoding.UTF8.GetString(end < 0 ? bytes : bytes[..end]);
                    }
                }
            }

            static Cups()
            {
                NativeLibrary.SetDllImportResolver(typeof(Cups).Assembly, ResolveLibrary);
            }

            private static IntPtr ResolveLibrary(string name, Assembly assembly, DllImportSearchPath? path)
            {
                if (name != "cups")
                {
                    return IntPtr.Zero;
                }

                string file = OperatingSystem.IsMacOS() ? "/usr/lib/libcups.2.dylib" : "libcups.so.2";
                return NativeLibrary.Load(file, assembly, path);
            }

            internal static IOException Error()
            {
                return new(Marshal.PtrToStringUTF8(cupsLastErrorString()) ?? "CUPS print service error.");
            }

            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial int cupsGetDests(out IntPtr destinations);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial void cupsFreeDests(int count, IntPtr destinations);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups", StringMarshalling = StringMarshalling.Utf8)]
            internal static partial IntPtr cupsGetNamedDest(IntPtr http, string name, string? instance);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial IntPtr cupsCopyDestInfo(IntPtr http, IntPtr destination);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial void cupsFreeDestInfo(IntPtr info);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial int cupsGetDestMediaCount(IntPtr http, IntPtr destination, IntPtr info, uint flags);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial int cupsGetDestMediaByIndex(IntPtr http, IntPtr destination, IntPtr info, int index, uint flags, out Media media);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial int cupsGetDestMediaDefault(IntPtr http, IntPtr destination, IntPtr info, uint flags, out Media media);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial IntPtr cupsLocalizeDestMedia(IntPtr http, IntPtr destination, IntPtr info, uint flags, ref Media media);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups", StringMarshalling = StringMarshalling.Utf8)]
            internal static partial IntPtr cupsGetOption(string key, int count, IntPtr options);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups", StringMarshalling = StringMarshalling.Utf8)]
            internal static partial int cupsAddOption(string key, string value, int count, ref IntPtr options);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            internal static partial void cupsFreeOptions(int count, IntPtr options);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups", StringMarshalling = StringMarshalling.Utf8)]
            internal static partial int cupsPrintFile(string name, string path, string title, int count, IntPtr options);
            [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
            [LibraryImport("cups")]
            private static partial IntPtr cupsLastErrorString();
        }
    }
}
