using SteelsFab.CadCam.Shared.Core;
using System;
using System.IO;
using Avalonia;
using Avalonia.Media.Imaging;
using PdfSharp.Drawing;

internal class ImageFileHelper
{
    public static bool Smethod_0(string string_0)
    {
        string_0 = string_0.ToUpperInvariant();
        return string_0 switch
        {
            ".JPG" or ".PNG" or ".BMP" => true,
            _ => string_0 == ".GIF",
        };
    }

    public static bool Smethod1(string string_0)
    {
        return !string.IsNullOrEmpty(string_0.Trim()) && Path.GetExtension(string_0).ToUpperInvariant() switch
        {
            ".JPG" or ".GIF" or ".PNG" or ".BMP" => true,
            _ => false,
        };
    }

    internal static Size GetCadImageSize(string path)
    {
        (PixelSize pixels, Vector dpi) = ReadImageMetrics(path);
        return pixels.ToSizeWithDpi(dpi);
    }

    internal static (PixelSize Pixels, Vector Dpi) ReadImageMetrics(string path)
    {
        using FileStream stream = File.OpenRead(path);
        bool jpeg = JpegDensity.ReadStartMarker(stream);
        stream.Position = 0;
        if (!jpeg && !string.Equals(Path.GetExtension(path), ".gif", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                // Avalonia's Skia decoder assigns 96 DPI to file-backed bitmaps.
                using XImage source = XImage.FromStream(stream);
                return (new PixelSize(source.PixelWidth, source.PixelHeight),
                    new Vector(source.HorizontalResolution, source.VerticalResolution));
            }
            catch (InvalidOperationException)
            {
                stream.Position = 0;
            }
        }

        (double X, double Y)? jpegDpi = jpeg ? JpegDensity.Read(stream) : null;
        stream.Position = 0;
        using Bitmap bitmap = new(stream);
        return (bitmap.PixelSize, jpegDpi is { } density ? new Vector(density.X, density.Y) : bitmap.Dpi);
    }
}
