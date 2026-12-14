using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using SteelsCAM.Appearance;

namespace SteelsCAM.CadCam;

public static class SvgCommandIcons
{
	private const string ResourceRoot = "pack://application:,,,/SteelsCAM.CadCam;component/CommandIcons/";
	[ThreadStatic]
	private static DrawingCache threadCache;
	private static DrawingCache Cache => threadCache ??= new DrawingCache();

	private sealed class DrawingCache
	{
		internal readonly Dictionary<string, CommandIconSvg> Designs = new();
		internal readonly Dictionary<(string Name, int Size), DrawingImage> CommandImages = new();
		internal readonly SolidColorBrush ThemeColorSource = new(Foreground(false));
		internal readonly SolidColorBrush CommandBrush = new();

		internal DrawingCache()
		{
			// Ribbon style setters can seal freezable values. The binding keeps themed icons live.
			BindingOperations.SetBinding(CommandBrush, SolidColorBrush.ColorProperty,
				new Binding(nameof(SolidColorBrush.Color)) { Source = ThemeColorSource, Mode = BindingMode.OneWay });
		}
	}

	internal static void UpdateTheme(bool dark) => Cache.ThemeColorSource.Color = Foreground(dark);

	public static DrawingImage Get(string name, int size)
	{
		var key = (name, size);
		if (!Cache.CommandImages.TryGetValue(key, out var image))
		{
			var paths = GetDesign(name) ?? throw new InvalidOperationException($"Missing SVG command icon: {name}");
			image = Draw(paths, size, size, Cache.CommandBrush);
			Cache.CommandImages.Add(key, image);
		}
		return image;
	}

	private static CommandIconSvg GetDesign(string name)
	{
		if (!Cache.Designs.TryGetValue(name, out var paths))
		{
			paths = Load(name);
			Cache.Designs.Add(name, paths);
		}
		return paths;
	}

	private static CommandIconSvg Load(string name)
	{
		// PNG resources still used by commands without a vector drawing keep their existing renderer.
		Stream stream;
		try
		{
			stream = Application.GetResourceStream(new Uri(ResourceRoot + name + ".svg"))?.Stream;
		}
		catch (IOException)
		{
			return null;
		}
		if (stream == null)
		{
			return null;
		}
		using (stream)
		{
			return CommandIconSvg.Read(stream);
		}
	}

	private static Color Foreground(bool dark)
	{
		uint color = new ThemeColors(dark).Text;
		return Color.FromRgb((byte)(color >> 16), (byte)(color >> 8), (byte)color);
	}

	private static DrawingImage Draw(CommandIconSvg icon, double width, double height, Brush brush)
	{
		var box = icon.ViewBox;
		double scale = Math.Min(width / box[2], height / box[3]);
		var group = new DrawingGroup();
		group.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0, 0, width, height))));
		var design = new DrawingGroup
		{
			Transform = new MatrixTransform(scale, 0, 0, scale,
				(width - box[2] * scale) / 2 - box[0] * scale, (height - box[3] * scale) / 2 - box[1] * scale),
			ClipGeometry = new RectangleGeometry(new Rect(box[0], box[1], box[2], box[3]))
		};
		foreach (var path in icon.Layers)
		{
			Pen pen = null;
			if (path.Width > 0)
			{
				var cap = path.LineCap == "round" ? PenLineCap.Round : path.LineCap == "square" ? PenLineCap.Square : PenLineCap.Flat;
				pen = new Pen(Paint(brush, path.StrokeColor), path.Width)
				{
					StartLineCap = cap, EndLineCap = cap, DashCap = cap,
					LineJoin = path.LineJoin == "round" ? PenLineJoin.Round : path.LineJoin == "bevel" ? PenLineJoin.Bevel : PenLineJoin.Miter
				};
				if (path.Dashes.Length > 0)
				{
					pen.DashStyle = new DashStyle(path.Dashes, path.DashOffset);
				}
			}
			var drawing = new GeometryDrawing(path.Fill ? Paint(brush, path.FillColor) : null, pen, Geometry.Parse(path.Path));
			var layer = new DrawingGroup { Opacity = path.Opacity };
			if (path.Transform is { } matrix)
			{
				layer.Transform = new MatrixTransform(matrix[0], matrix[1], matrix[2], matrix[3], matrix[4], matrix[5]);
			}
			layer.Children.Add(drawing);
			design.Children.Add(layer);
		}
		group.Children.Add(design);
		return new DrawingImage(group);
	}

	private static Brush Paint(Brush brush, string color) =>
		color == null ? brush : new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
}

[MarkupExtensionReturnType(typeof(DrawingImage))]
public sealed class SvgCommandIconExtension(string name, int size) : MarkupExtension
{
	public override object ProvideValue(IServiceProvider serviceProvider) => SvgCommandIcons.Get(name, size);
}
