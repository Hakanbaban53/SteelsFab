using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ZXing;
using ZXing.Rendering;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal static class BarcodeHelper
    {
        public static unsafe void GenerateBarcode(string barcodeText, string imagePath)
        {
            if (string.IsNullOrEmpty(barcodeText))
            {
                return;
            }
            try
            {
                PixelData pixels = new BarcodeWriterPixelData { Format = BarcodeFormat.CODE_128 }.Write(barcodeText);
                fixed (byte* address = pixels.Pixels)
                {
                    using Bitmap bitmap = new(PixelFormat.Bgra8888, AlphaFormat.Opaque, (nint)address,
                        new PixelSize(pixels.Width, pixels.Height), new Vector(96, 96), pixels.Width * 4);
                    bitmap.Save(imagePath, PngBitmapEncoderOptions.Default);
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }
    }
}
