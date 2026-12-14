using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace SteelsCAM.CadCam;

internal static class ThemeIcon
{
	internal static void UpdateStrategyPreview(Image image, string folder, RadioButton[] strategies, RadioButton[] directions, bool dark)
	{
		int strategy = Array.FindIndex(strategies, button => button.IsChecked == true) + 1;
		string corner = directions.FirstOrDefault(button => button.IsChecked == true)?.Tag as string;
		if (strategy == 0 || corner == null)
			return;

		using var stream = AssetLoader.Open(new Uri($"avares://SteelsCAM.CadCam/Assets/{folder}/{strategy}-strategy{strategy}-{corner}.png"));
		var original = new Bitmap(stream);
		Bitmap next = original;
		if (dark)
		{
			using (original)
				next = Recolor(original);
		}

		var previous = image.Source as Bitmap;
		image.Source = next;
		previous?.Dispose();
	}

	internal static void Release(Image image)
	{
		var previous = image.Source as Bitmap;
		image.Source = null;
		previous?.Dispose();
	}

	private static unsafe Bitmap Recolor(Bitmap original)
	{
		var result = new WriteableBitmap(original.PixelSize, original.Dpi, PixelFormat.Bgra8888, AlphaFormat.Unpremul);
		using var buffer = result.Lock();
		original.CopyPixels(buffer);
		for (int y = 0; y < buffer.Size.Height; y++)
		{
			var pixels = new Span<byte>((byte*)buffer.Address + y * buffer.RowBytes, buffer.Size.Width * 4);
			for (int pixel = 0; pixel < pixels.Length; pixel += 4)
			{
				if (pixels[pixel + 3] == 0)
					continue;

				int blue = pixels[pixel];
				int green = pixels[pixel + 1];
				int red = pixels[pixel + 2];
				int luminance = (19 * blue + 183 * green + 54 * red) / 256;
				int lift = Math.Max(0, 120 - luminance);
				// Reverse light and dark in neutral areas and keep saturated toolpath colors legible.
				int brightest = Math.Max(blue, Math.Max(green, red));
				int darkest = Math.Min(blue, Math.Min(green, red));
				int neutral = Math.Max(0, 48 - (brightest - darkest));
				int targetLuminance = 217 - 193 * luminance / 255;
				lift = ((targetLuminance - luminance) * neutral + lift * (48 - neutral)) / 48;
				for (int channel = 0; channel < 3; channel++)
					pixels[pixel + channel] = (byte)Math.Clamp(pixels[pixel + channel] + lift, 0, 255);
			}
		}
		return result;
	}
}
