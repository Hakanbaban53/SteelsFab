using System;
using System.IO;
using Avalonia;
using Avalonia.Media.Imaging;
using PdfSharp.Drawing;
using SteelsCAM.CadCam;

internal class Class1276
{
    public static bool smethod_0(string string_0)
    {
        string_0 = string_0.ToLowerInvariant();
        switch (string_0)
        {
            default:
                return string_0 == ".gif";
            case ".jpg":
            case ".png":
            case ".bmp":
                return true;
        }
    }

    public static bool smethod_1(string string_0)
    {
        if (string.IsNullOrEmpty(string_0.Trim()))
        {
            return false;
        }
        switch (Path.GetExtension(string_0).ToLowerInvariant())
        {
            case ".jpg":
            case ".gif":
            case ".png":
            case ".bmp":
                return true;
            default:
                return false;
        }
    }

    internal static Size GetCadImageSize(string path)
    {
        (PixelSize pixels, Vector dpi) = ReadImageMetrics(path);
        return pixels.ToSizeWithDpi(dpi);
    }

    internal static (PixelSize Pixels, Vector Dpi) ReadImageMetrics(string path)
    {
        using FileStream stream = File.OpenRead(path);
        bool jpeg = stream.ReadByte() == 0xff && stream.ReadByte() == 0xd8;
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
