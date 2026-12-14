using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsCAM.CadCam.Directx2D;
using Vector2 = System.Numerics.Vector2;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;

internal sealed class RulerControl(CanvasDirect2D canvas, enumOrientation orientation, FontFamily fontFamily) : Control
{
	private readonly record struct Layout(Size Size, double Origin, double Scale, int Major, Color Background, Color Foreground, double FontSize);
	private static readonly CultureInfo LabelCulture = CultureInfo.GetCultureInfo("en-US");
	private Layout previousLayout;
	private DrawingGroup ticks;
	private Geometry outline;
	private Color background;
	private Color foreground;
	private Color trackColor;
	private Color negativeTrackColor;
	private double fontSize = 12;

	internal void SetPalette(Color background, Color foreground, Color trackColor, Color negativeTrackColor)
	{
		this.background = background;
		this.foreground = foreground;
		this.trackColor = trackColor;
		this.negativeTrackColor = negativeTrackColor;
		InvalidateVisual();
	}

	internal void SetFontSize(CommonEnums.RulerStyle style)
	{
		fontSize = style == CommonEnums.RulerStyle.Thick ? 12 : 11;
		InvalidateVisual();
	}

	public override void Render(DrawingContext context)
	{
		base.Render(context);
		var size = Bounds.Size;
		double scale = canvas.ViewScale;
		if (!canvas.RenderTargetD2D.IsReady || size.Width < 1 || size.Height < 1)
			return;

		var translation = canvas.GetScreenPointFromCanvasPoint(Vector2.Zero);
		double dpi = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
		bool horizontal = orientation == enumOrientation.orHorizontal;
		double origin = horizontal ? translation.X / dpi + size.Height : translation.Y / dpi;
		int major = scale == .01f ? 10000 : SheetRulerDrawing.MajorIntervalAtZoom(scale);
		var layout = new Layout(size, origin, scale / dpi, major, background, foreground, fontSize);
		if (ticks == null || previousLayout != layout)
		{
			outline = CreateOutline(size, horizontal);
			ticks = new DrawingGroup();
			using var drawing = ticks.Open();
			DrawRuler(drawing, layout, horizontal);
			previousLayout = layout;
		}
		ticks.Draw(context);

		double pointer = horizontal ? canvas.MousePoint.X : canvas.MousePoint.Y;
		double position = origin + (horizontal ? pointer : -pointer) * layout.Scale;
		var band = RulerTracking.GetBand(outline.Bounds, orientation, origin, position);
		if (band.Width <= 0 || band.Height <= 0)
			return;

		var ink = pointer < 0 ? negativeTrackColor : trackColor;
		using var clip = context.PushGeometryClip(outline);
		context.DrawRectangle(new SolidColorBrush(ink, .1), new Pen(new SolidColorBrush(ink)), band);
	}

	private static Geometry CreateOutline(Size size, bool horizontal)
	{
		var geometry = new StreamGeometry();
		using var path = geometry.Open();
		path.BeginFigure(new Point(horizontal ? size.Height : 0, 0), isFilled: true);
		path.LineTo(new Point(size.Width, 0));
		path.LineTo(new Point(size.Width, horizontal ? size.Height : size.Height - size.Width));
		path.LineTo(new Point(0, size.Height));
		path.EndFigure(isClosed: true);
		return geometry;
	}

	private void DrawRuler(DrawingContext context, Layout layout, bool horizontal)
	{
		var brush = new SolidColorBrush(layout.Foreground);
		context.DrawGeometry(new SolidColorBrush(layout.Background), new Pen(brush), outline);
		using var clip = context.PushGeometryClip(outline);
		var minorMark = new Pen(brush, .6);
		var majorMark = new Pen(Brushes.Gray, .6);
		var typeface = new Typeface(fontFamily, weight: FontWeight.Thin);
		double extent = horizontal ? layout.Size.Width : layout.Size.Height;
		int divisions = layout.Major == 1 ? 1 : 10;
		double step = (double)layout.Major / divisions;
		double start = (horizontal ? -layout.Origin : layout.Origin - extent) / layout.Scale;
		double end = (horizontal ? extent - layout.Origin : layout.Origin) / layout.Scale;
		long first = (long)Math.Floor(start / step);
		long last = (long)Math.Ceiling(end / step);
		Rect? previousLabel = null;
		for (long index = first; index <= last; index++)
		{
			double value = index * step;
			double position = layout.Origin + (horizontal ? value : -value) * layout.Scale;
			if (index % divisions != 0)
			{
				double thickness = horizontal ? layout.Size.Height : layout.Size.Width;
				double markSize = thickness / (index % 5 == 0 ? 3 : 5);
				if (horizontal)
					context.DrawLine(minorMark, new Point(position, 0), new Point(position, markSize));
				else
					context.DrawLine(minorMark, new Point(thickness - markSize, position), new Point(thickness, position));
				continue;
			}

			var text = new FormattedText(value.ToString("0", LabelCulture), LabelCulture, FlowDirection.LeftToRight,
				typeface, layout.FontSize, brush);
			var label = horizontal
				? new Point(position - text.Width / 2, layout.Size.Height - text.Height)
				: new Point(2, position - text.Height / 2);
			var labelBounds = new Rect(label, new Size(text.Width, text.Height));
			bool fits = outline.FillContains(labelBounds.TopLeft) && outline.FillContains(labelBounds.BottomRight);
			if (fits && (!horizontal || previousLabel?.Intersects(labelBounds) != true))
			{
				context.DrawText(text, label);
				previousLabel = labelBounds.Inflate(4);
			}
			if (horizontal)
				context.DrawLine(majorMark, new Point(position, 0), new Point(position, label.Y));
			else
				context.DrawLine(majorMark, new Point(layout.Size.Width, position),
					new Point(fits ? text.Width + 6 : text.Height, position));
		}
	}
}
