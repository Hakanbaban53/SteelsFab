using System;
using System.IO;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Wpf = System.Windows.Media;
using WpfImaging = System.Windows.Media.Imaging;

namespace SteelsCAM.Printing.Utils;

internal static class WindowsPrintDrawing
{
	internal static Wpf.Drawing Convert(Drawing source) => source switch
	{
		DrawingGroup group => ConvertGroup(group),
		GeometryDrawing geometry => new Wpf.GeometryDrawing(ConvertBrush(geometry.Brush), ConvertPen(geometry.Pen),
			ConvertGeometry(geometry.Geometry)),
		ImageDrawing { ImageSource: Bitmap bitmap } image => new Wpf.ImageDrawing(ConvertBitmap(bitmap), ConvertRect(image.Rect)),
		_ => throw new NotSupportedException($"Unsupported print drawing: {source.GetType().Name}")
	};

	private static Wpf.DrawingGroup ConvertGroup(DrawingGroup source)
	{
		var group = new Wpf.DrawingGroup
		{
			ClipGeometry = ConvertGeometry(source.ClipGeometry),
			Transform = ConvertTransform(source.Transform),
			Opacity = source.Opacity,
			OpacityMask = ConvertBrush(source.OpacityMask)
		};
		foreach (var drawing in source.Children)
			group.Children.Add(Convert(drawing));
		return group;
	}

	private static Wpf.Geometry ConvertGeometry(Geometry source)
	{
		if (source == null)
			return null;

		Wpf.Geometry geometry = source switch
		{
			PathGeometry path => path.Figures is { Count: > 0 } ? Wpf.Geometry.Parse(path.ToString()) : new Wpf.PathGeometry(),
			LineGeometry line => new Wpf.LineGeometry(ConvertPoint(line.StartPoint), ConvertPoint(line.EndPoint)),
			RectangleGeometry rectangle => new Wpf.RectangleGeometry(ConvertRect(rectangle.Rect), rectangle.RadiusX, rectangle.RadiusY),
			EllipseGeometry ellipse => new Wpf.EllipseGeometry(ConvertRect(ellipse.Rect)),
			GeometryGroup group => ConvertGeometryGroup(group),
			_ => throw new NotSupportedException($"Unsupported print geometry: {source.GetType().Name}")
		};
		if (source.Transform is { } transform && !transform.Value.IsIdentity)
		{
			if (geometry.IsFrozen)
				geometry = geometry.Clone();
			geometry.Transform = ConvertTransform(transform);
		}
		return geometry;
	}

	private static Wpf.GeometryGroup ConvertGeometryGroup(GeometryGroup source)
	{
		var group = new Wpf.GeometryGroup { FillRule = source.FillRule == FillRule.EvenOdd ? Wpf.FillRule.EvenOdd : Wpf.FillRule.Nonzero };
		foreach (var geometry in source.Children)
			group.Children.Add(ConvertGeometry(geometry));
		return group;
	}

	private static Wpf.Pen ConvertPen(IPen source)
	{
		if (source == null)
			return null;
		var cap = source.LineCap switch
		{
			PenLineCap.Round => Wpf.PenLineCap.Round,
			PenLineCap.Square => Wpf.PenLineCap.Square,
			_ => Wpf.PenLineCap.Flat
		};
		var join = source.LineJoin switch
		{
			PenLineJoin.Round => Wpf.PenLineJoin.Round,
			PenLineJoin.Bevel => Wpf.PenLineJoin.Bevel,
			_ => Wpf.PenLineJoin.Miter
		};
		return new Wpf.Pen(ConvertBrush(source.Brush), source.Thickness)
		{
			StartLineCap = cap,
			EndLineCap = cap,
			DashCap = cap,
			LineJoin = join,
			MiterLimit = source.MiterLimit,
			DashStyle = source.DashStyle is { Dashes.Count: > 0 } dash ? new Wpf.DashStyle(dash.Dashes, dash.Offset) : Wpf.DashStyles.Solid
		};
	}

	private static Wpf.Brush ConvertBrush(IBrush source) => source switch
	{
		null => null,
		ISolidColorBrush solid => new Wpf.SolidColorBrush(ConvertColor(solid.Color)) { Opacity = solid.Opacity },
		ILinearGradientBrush gradient => ConvertGradient(gradient),
		IImageBrush { Source: Bitmap bitmap } image => new Wpf.ImageBrush(ConvertBitmap(bitmap))
		{
			Opacity = image.Opacity,
			Stretch = System.Windows.Media.Stretch.Fill
		},
		_ => throw new NotSupportedException($"Unsupported print brush: {source.GetType().Name}")
	};

	private static Wpf.LinearGradientBrush ConvertGradient(ILinearGradientBrush source)
	{
		var brush = new Wpf.LinearGradientBrush
		{
			MappingMode = source.StartPoint.Unit == RelativeUnit.Relative ? Wpf.BrushMappingMode.RelativeToBoundingBox : Wpf.BrushMappingMode.Absolute,
			StartPoint = ConvertPoint(source.StartPoint.Point),
			EndPoint = ConvertPoint(source.EndPoint.Point),
			Opacity = source.Opacity
		};
		foreach (var stop in source.GradientStops)
			brush.GradientStops.Add(new Wpf.GradientStop(ConvertColor(stop.Color), stop.Offset));
		return brush;
	}

	private static WpfImaging.BitmapSource ConvertBitmap(Bitmap bitmap)
	{
		using var stream = new MemoryStream();
		bitmap.Save(stream, PngBitmapEncoderOptions.Default);
		stream.Position = 0;
		return WpfImaging.BitmapFrame.Create(stream, WpfImaging.BitmapCreateOptions.None, WpfImaging.BitmapCacheOption.OnLoad);
	}

	private static Wpf.Transform ConvertTransform(ITransform transform)
	{
		if (transform == null)
			return Wpf.Transform.Identity;
		var value = transform.Value;
		return new Wpf.MatrixTransform(value.M11, value.M12, value.M21, value.M22, value.M31, value.M32);
	}

	private static Wpf.Color ConvertColor(Color color) => Wpf.Color.FromArgb(color.A, color.R, color.G, color.B);
	private static System.Windows.Point ConvertPoint(Point point) => new(point.X, point.Y);
	private static System.Windows.Rect ConvertRect(Rect rect) => new(rect.X, rect.Y, rect.Width, rect.Height);
}
