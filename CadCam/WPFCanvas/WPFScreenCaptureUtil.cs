using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SteelsCAM.CadCam.WPFCanvas;

public class WPFScreenCaptureUtil
{
	public enum ImageFormats
	{
		PNG,
		BMP,
		JPG
	}

	public static string SaveBitmapToFile(RenderTargetBitmap renderTargetBitmap_0, ImageFormats imageFormats_0)
	{
		string partPreviewFileName = ApplicationExtensions.GetPartPreviewFileName();
		BitmapEncoder bitmapEncoder = imageFormats_0 switch
		{
			ImageFormats.PNG => (BitmapEncoder)new PngBitmapEncoder(), 
			ImageFormats.BMP => new BmpBitmapEncoder(), 
			ImageFormats.JPG => new JpegBitmapEncoder(), 
			_ => throw new NotSupportedException("The Incorrect Logic"), 
		};
		bitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap_0));
		MemoryStream memoryStream = new MemoryStream();
		using (memoryStream)
		{
			bitmapEncoder.Save(memoryStream);
			memoryStream.Position = 0L;
			FileStream fileStream = new FileStream(partPreviewFileName, FileMode.OpenOrCreate);
			using (fileStream)
			{
				for (int i = 0; i < memoryStream.Length; i++)
				{
					fileStream.WriteByte((byte)memoryStream.ReadByte());
				}
				return partPreviewFileName;
			}
		}
	}

	private static string smethod_0(Visual visual_0, ImageFormats imageFormats_0)
	{
		string partPreviewFileName = ApplicationExtensions.GetPartPreviewFileName();
		MemoryStream memoryStream = smethod_1(visual_0, 96.0, 96.0, imageFormats_0);
		using (memoryStream)
		{
			memoryStream.Position = 0L;
			FileStream fileStream = new FileStream(partPreviewFileName, FileMode.OpenOrCreate);
			using (fileStream)
			{
				for (int i = 0; i < memoryStream.Length; i++)
				{
					fileStream.WriteByte((byte)memoryStream.ReadByte());
				}
				return partPreviewFileName;
			}
		}
	}

	private static MemoryStream smethod_1(Visual visual_0, double double_0, double double_1, ImageFormats imageFormats_0)
	{
		VisualTreeHelper.GetDescendantBounds(visual_0);
		BitmapSource source = smethod_2(visual_0, double_0, double_1);
		BitmapEncoder bitmapEncoder = imageFormats_0 switch
		{
			ImageFormats.PNG => (BitmapEncoder)new PngBitmapEncoder(), 
			ImageFormats.BMP => new BmpBitmapEncoder(), 
			ImageFormats.JPG => new JpegBitmapEncoder(), 
			_ => throw new NotSupportedException("The Incorrect Logic"), 
		};
		bitmapEncoder.Frames.Add(BitmapFrame.Create(source));
		MemoryStream memoryStream = new MemoryStream();
		bitmapEncoder.Save(memoryStream);
		return memoryStream;
	}

	private static BitmapSource smethod_2(Visual visual_0, double double_0, double double_1)
	{
		Rect descendantBounds = VisualTreeHelper.GetDescendantBounds(visual_0);
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)(descendantBounds.Width * double_0 / 96.0), (int)(descendantBounds.Height * double_1 / 96.0), double_0, double_1, PixelFormats.Pbgra32);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			VisualBrush brush = new VisualBrush(visual_0);
			drawingContext.DrawRectangle(brush, null, new Rect(default, descendantBounds.Size));
		}
		renderTargetBitmap.Render(drawingVisual);
		return renderTargetBitmap;
	}
}
