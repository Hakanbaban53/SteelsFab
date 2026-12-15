using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Wpf = System.Windows.Media;

namespace SteelsCAM.Printing.Views;

internal sealed class PrintPageDrawing
{
	private readonly Dictionary<Wpf.Drawing, Drawing> _drawings = new(ReferenceEqualityComparer.Instance);
	private readonly List<Bitmap> _bitmaps;

	public PrintPageDrawing(List<Bitmap> bitmaps) => _bitmaps = bitmaps;

	public IImage GetImage(Wpf.DrawingVisual page, Size paper)
	{
		try
		{
			return new DrawingImage { Drawing = ConvertDrawing(page.Drawing), Viewbox = new Rect(paper) };
		}
		catch (Exception exception) when (exception is NotSupportedException or FormatException)
		{
			// Preserve WPF-only brushes or effects in preview. The printer receives the original vector page.
			var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap(
				(int)Math.Ceiling(paper.Width), (int)Math.Ceiling(paper.Height), 96, 96, Wpf.PixelFormats.Pbgra32);
			bitmap.Render(page);
			return ConvertBitmap(bitmap);
		}
	}

	private Drawing ConvertDrawing(Wpf.Drawing source)
	{
		if (_drawings.TryGetValue(source, out Drawing cached))
			return cached;

		Drawing drawing = source switch
		{
			Wpf.DrawingGroup group => ConvertGroup(group),
			Wpf.GeometryDrawing geometry => ConvertGeometryDrawing(geometry),
			Wpf.GlyphRunDrawing glyph => new GeometryDrawing
			{
				Brush = ConvertBrush(glyph.ForegroundBrush),
				Geometry = ConvertGeometry(glyph.GlyphRun.BuildGeometry())
			},
			Wpf.ImageDrawing image when image.ImageSource is System.Windows.Media.Imaging.BitmapSource bitmap =>
				new ImageDrawing { ImageSource = ConvertBitmap(bitmap), Rect = ConvertRect(image.Rect) },
			_ => throw new NotSupportedException()
		};
		_drawings.Add(source, drawing);
		return drawing;
	}

	private DrawingGroup ConvertGroup(Wpf.DrawingGroup source)
	{
		if (source.OpacityMask != null)
			throw new NotSupportedException();

		var drawing = new DrawingGroup
		{
			Transform = ConvertTransform(source.Transform),
			ClipGeometry = ConvertGeometry(source.ClipGeometry),
			Opacity = source.Opacity
		};
		foreach (Wpf.Drawing child in source.Children)
			drawing.Children.Add(ConvertDrawing(child));
		return drawing;
	}

	private static Drawing ConvertGeometryDrawing(Wpf.GeometryDrawing source)
	{
		var fill = new GeometryDrawing
		{
			Geometry = ConvertGeometry(source.Geometry),
			Brush = ConvertBrush(source.Brush)
		};
		if (source.Pen is not { Thickness: > 0 } pen)
			return fill;

		// A WPF pen can have different caps at either end and another cap for its dashes.
		if (pen.StartLineCap != pen.EndLineCap || pen.StartLineCap == Wpf.PenLineCap.Triangle
			|| (pen.DashStyle?.Dashes.Count > 0 && pen.DashCap != pen.StartLineCap))
		{
			var group = new DrawingGroup();
			group.Children.Add(fill);
			group.Children.Add(new GeometryDrawing
			{
				Geometry = ConvertGeometry(source.Geometry.GetWidenedPathGeometry(pen)),
				Brush = ConvertBrush(pen.Brush)
			});
			return group;
		}

		DashStyle dash = pen.DashStyle?.Dashes.Count > 0 ? new DashStyle(pen.DashStyle.Dashes, pen.DashStyle.Offset) : null;
		var cap = pen.StartLineCap switch
		{
			Wpf.PenLineCap.Round => PenLineCap.Round,
			Wpf.PenLineCap.Square => PenLineCap.Square,
			_ => PenLineCap.Flat
		};
		var join = pen.LineJoin switch
		{
			Wpf.PenLineJoin.Round => PenLineJoin.Round,
			Wpf.PenLineJoin.Bevel => PenLineJoin.Bevel,
			_ => PenLineJoin.Miter
		};
		fill.Pen = new Pen(ConvertBrush(pen.Brush), pen.Thickness, dash, cap, join, pen.MiterLimit);
		return fill;
	}

	private static Geometry ConvertGeometry(Wpf.Geometry source)
	{
		if (source == null || source.IsEmpty())
			return null;

		var path = Wpf.PathGeometry.CreateFromGeometry(source);
		var geometry = Geometry.Parse(path.ToString(CultureInfo.InvariantCulture));
		geometry.Transform = ConvertTransform(path.Transform);
		return geometry;
	}

	private static IBrush ConvertBrush(Wpf.Brush brush) => brush switch
	{
		null => null,
		Wpf.SolidColorBrush solid => new SolidColorBrush(
			Color.FromArgb(solid.Color.A, solid.Color.R, solid.Color.G, solid.Color.B), solid.Opacity),
		_ => throw new NotSupportedException()
	};

	private static MatrixTransform ConvertTransform(Wpf.Transform transform)
	{
		if (transform == null || transform.Value.IsIdentity)
			return null;

		var value = transform.Value;
		return new MatrixTransform(new Matrix(value.M11, value.M12, value.M21, value.M22, value.OffsetX, value.OffsetY));
	}

	private static Rect ConvertRect(System.Windows.Rect rect) => new(rect.X, rect.Y, rect.Width, rect.Height);

	private Bitmap ConvertBitmap(System.Windows.Media.Imaging.BitmapSource bitmap)
	{
		var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
		encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
		using var stream = new MemoryStream();
		encoder.Save(stream);
		stream.Position = 0;
		var result = new Bitmap(stream);
		_bitmaps.Add(result);
		return result;
	}
}
