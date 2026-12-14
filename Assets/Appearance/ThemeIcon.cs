using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SteelsCAM.CadCam;

// Cutting diagrams use a separate dark-mode contrast adjustment.
internal sealed class ThemeIcon
{
	private static readonly DependencyPropertyDescriptor SourceProperty =
		DependencyPropertyDescriptor.FromProperty(Image.SourceProperty, typeof(Image));
	private static readonly ConditionalWeakTable<Image, ThemeIcon> Views = new();
	private static readonly ConditionalWeakTable<BitmapSource, BitmapSource> DarkImages = new();

	private readonly Image view;
	private ImageSource original;
	private bool applying;

	private ThemeIcon(Image view)
	{
		this.view = view;
		original = view.Source;
		SourceProperty.AddValueChanged(view, SourceChanged);
		AppTheme.Changed += ThemeChanged;
		Update();
	}

	internal static void Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is Image image && CanRecolor(image.Source))
		{
			Views.GetValue(image, view => new ThemeIcon(view));
		}
	}

	internal static void Unloaded(object sender, RoutedEventArgs e)
	{
		if (sender is Image image && Views.TryGetValue(image, out ThemeIcon icon))
		{
			AppTheme.Changed -= icon.ThemeChanged;
			SourceProperty.RemoveValueChanged(image, icon.SourceChanged);
			image.SetCurrentValue(Image.SourceProperty, icon.original);
			Views.Remove(image);
		}
	}

	private void SourceChanged(object sender, EventArgs e)
	{
		if (!applying)
		{
			original = view.Source;
			Update();
		}
	}

	private void ThemeChanged(object sender, EventArgs e)
	{
		if (view.Dispatcher.CheckAccess())
		{
			Update();
		}
		else
		{
			view.Dispatcher.BeginInvoke(new Action(Update));
		}
	}

	private void Update()
	{
		ImageSource next = AppTheme.IsDark && CanRecolor(original)
			? DarkImages.GetValue((BitmapSource)original, Recolor) : original;
		if (ReferenceEquals(view.Source, next))
		{
			return;
		}

		applying = true;
		try
		{
			view.SetCurrentValue(Image.SourceProperty, next);
		}
		finally
		{
			applying = false;
		}
	}

	private static bool CanRecolor(ImageSource source)
	{
		if (source is not BitmapSource bitmap || bitmap.IsDownloading)
		{
			return false;
		}

		string uri = bitmap.ToString().ToLowerInvariant();
		if (Uri.TryCreate(uri, UriKind.Absolute, out Uri absolute) && absolute.Scheme != "pack")
		{
			return false;
		}

		return IsStrategyDiagram(uri);
	}

	private static bool IsStrategyDiagram(string uri) =>
		uri.Contains("wpfdrawinghelperforms/images/cutting-strategy/")
		|| uri.Contains("wpfdrawinghelperforms/images/inner-cutting-strategy/")
		|| uri.EndsWith("wpfdrawinghelperforms/images/samplesheet.jpg", StringComparison.Ordinal);

	private static BitmapSource Recolor(BitmapSource bitmap)
	{
		bool diagram = IsStrategyDiagram(bitmap.ToString().ToLowerInvariant());
		var converted = new FormatConvertedBitmap(bitmap, PixelFormats.Bgra32, null, 0);
		int stride = converted.PixelWidth * 4;
		var pixels = new byte[stride * converted.PixelHeight];
		converted.CopyPixels(pixels, stride, 0);
		for (int pixel = 0; pixel < pixels.Length; pixel += 4)
		{
			if (pixels[pixel + 3] == 0)
			{
				continue;
			}
			int luminance = (19 * pixels[pixel] + 183 * pixels[pixel + 1] + 54 * pixels[pixel + 2]) / 256;
			int lift = Math.Max(0, 120 - luminance);
			if (diagram)
			{
				// Reverse light and dark in neutral paper, holes and outlines, while keeping saturated toolpath colors legible.
				int brightest = Math.Max(pixels[pixel], Math.Max(pixels[pixel + 1], pixels[pixel + 2]));
				int darkest = Math.Min(pixels[pixel], Math.Min(pixels[pixel + 1], pixels[pixel + 2]));
				int neutral = Math.Max(0, 48 - (brightest - darkest));
				int targetLuminance = 217 - 193 * luminance / 255;
				lift = ((targetLuminance - luminance) * neutral + lift * (48 - neutral)) / 48;
			}
			for (int channel = 0; channel < 3; channel++)
			{
				pixels[pixel + channel] = (byte)Math.Max(0, Math.Min(255, pixels[pixel + channel] + lift));
			}
		}

		var result = BitmapSource.Create(converted.PixelWidth, converted.PixelHeight, bitmap.DpiX, bitmap.DpiY,
			PixelFormats.Bgra32, null, pixels, stride);
		result.Freeze();
		return result;
	}
}
