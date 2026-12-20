using System;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ZXing;
using ZXing.Rendering;

namespace SteelsCAM.CadCam
{
    public class BarcodeHelper
    {
        public static unsafe void GenerateBarcode(string string_0, string string_1)
        {
            if (string.IsNullOrEmpty(string_0))
            {
                return;
            }
            try
            {
                PixelData pixels = new BarcodeWriterPixelData { Format = BarcodeFormat.CODE_128 }.Write(string_0);
                fixed (byte* address = pixels.Pixels)
                {
                    using Bitmap bitmap = new(PixelFormat.Bgra8888, AlphaFormat.Opaque, (nint)address,
                        new PixelSize(pixels.Width, pixels.Height), new Vector(96, 96), pixels.Width * 4);
                    bitmap.Save(string_1, PngBitmapEncoderOptions.Default);
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
