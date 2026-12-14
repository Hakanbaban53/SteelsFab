using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;

namespace SteelsCAM.Appearance;

public sealed class AvaloniaCommandIcon : Control
{
	public static readonly StyledProperty<string> IconNameProperty =
		AvaloniaProperty.Register<AvaloniaCommandIcon, string>(nameof(IconName));
	public static readonly StyledProperty<IBrush> ForegroundProperty =
		AvaloniaProperty.Register<AvaloniaCommandIcon, IBrush>(nameof(Foreground), Brushes.Black);

	private string loadedName;
	private CommandIconSvg design;

	static AvaloniaCommandIcon() => AffectsRender<AvaloniaCommandIcon>(IconNameProperty, ForegroundProperty);

	public string IconName
	{
		get => GetValue(IconNameProperty);
		set => SetValue(IconNameProperty, value);
	}

	public IBrush Foreground
	{
		get => GetValue(ForegroundProperty);
		set => SetValue(ForegroundProperty, value);
	}

	public override void Render(DrawingContext context)
	{
		if (string.IsNullOrEmpty(IconName) || Bounds.Width <= 0 || Bounds.Height <= 0)
			return;
		if (loadedName != IconName)
		{
			using var stream = AssetLoader.Open(new Uri($"avares://SteelsCAM.CadCam/CommandIcons/{IconName}.svg"));
			design = CommandIconSvg.Read(stream);
			loadedName = IconName;
		}

		var box = design.ViewBox;
		double scale = Math.Min(Bounds.Width / box[2], Bounds.Height / box[3]);
		var transform = new Matrix(scale, 0, 0, scale,
			(Bounds.Width - box[2] * scale) / 2 - box[0] * scale,
			(Bounds.Height - box[3] * scale) / 2 - box[1] * scale);
		using var viewport = context.PushTransform(transform);
		using var clip = context.PushClip(new Rect(box[0], box[1], box[2], box[3]));
		foreach (var layer in design.Layers)
		{
			var pen = layer.Width <= 0 ? null : new Pen(Paint(layer.StrokeColor), layer.Width,
				layer.Dashes.Length == 0 ? null : new DashStyle(layer.Dashes, layer.DashOffset),
				layer.LineCap == "round" ? PenLineCap.Round : layer.LineCap == "square" ? PenLineCap.Square : PenLineCap.Flat,
				layer.LineJoin == "round" ? PenLineJoin.Round : layer.LineJoin == "bevel" ? PenLineJoin.Bevel : PenLineJoin.Miter);
			var matrix = layer.Transform;
			using var layerTransform = context.PushTransform(matrix == null ? Matrix.Identity
				: new Matrix(matrix[0], matrix[1], matrix[2], matrix[3], matrix[4], matrix[5]));
			using var opacity = context.PushOpacity(layer.Opacity);
			context.DrawGeometry(layer.Fill ? Paint(layer.FillColor) : null, pen, StreamGeometry.Parse(layer.Path));
		}
	}

	private IBrush Paint(string color) => color == null ? Foreground : new SolidColorBrush(Color.Parse(color));
}
