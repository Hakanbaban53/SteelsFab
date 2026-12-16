using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace SteelsCAM.CadCam.DrawingDialogs;

public sealed class BevelPiercingPreview : Control
{
	private static readonly Geometry MultipleApproaches = StreamGeometry.Parse(
		"M 0,27 H 23 M 244,0 V 11 M 266,107 H 244 M 23,136 V 120");
	private static readonly Geometry MultipleTravel = StreamGeometry.Parse(
		"M 23,136 L 244,120 M 266,107 V 27 M 0,107 L 244,0");
	private static readonly Geometry SingleApproach = StreamGeometry.Parse("M 254,105 H 230 V 126");
	private static readonly Geometry SingleTravel = StreamGeometry.Parse("M 190,131 L 254,105 L 267,80");

	public bool Multiple { get; set; }

	public BevelPiercingPreview()
	{
		IsHitTestVisible = false;
		ActualThemeVariantChanged += (_, _) => InvalidateVisual();
	}

	public override void Render(DrawingContext context)
	{
		base.Render(context);
		bool dark = ActualThemeVariant == ThemeVariant.Dark;
		var surface = Brush(dark ? 0xFF192A38 : 0xFFF0F5FA);
		var sheet = Brush(dark ? 0xFF51685E : 0xFFC5D4CA);
		var bevelTop = Brush(dark ? 0xFF718D7F : 0xFFE3EBE5);
		var bevelBottom = Brush(dark ? 0xFF3B5249 : 0xFFA6BCAD);
		var outline = new Pen(Brush(dark ? 0xFF9EB9B0 : 0xFF507263), 1);
		var bevel = new Pen(Brush(dark ? 0xFFFFE098 : 0xFF806017), 1.3);
		var lead = new Pen(Brush(dark ? 0xFFFFA79C : 0xFFAD3029), 1.6);
		var travel = new Pen(Brush(dark ? 0xFFFFD195 : 0xFF94621D), 1.15, DashStyle.Dash);
		var clearance = Brush(dark ? 0xFF674A2C : 0xFFF6DBAD);

		context.DrawRectangle(surface, outline, new Rect(0.5, 0.5, Bounds.Width - 1, Bounds.Height - 1), 5, 5);
		double scale = Math.Min((Bounds.Width - 12) / 272, (Bounds.Height - 12) / 138);
		using var fit = context.PushTransform(Matrix.CreateScale(scale, scale) *
			Matrix.CreateTranslation((Bounds.Width - 272 * scale) / 2, (Bounds.Height - 138 * scale) / 2));
		var stock = Multiple ? new Rect(23, 11, 221, 109) : new Rect(9, 12, 221, 109);
		if (Multiple)
		{
			context.FillRectangle(clearance, new Rect(1, 0, 243, 11));
			context.FillRectangle(clearance, new Rect(1, 11, 22, 96));
			context.FillRectangle(clearance, new Rect(23, 120, 221, 16));
			context.FillRectangle(clearance, new Rect(264, 27, 4, 80));
		}
		else
		{
			context.FillRectangle(clearance, new Rect(230, 75, 34, 56));
			context.FillRectangle(clearance, new Rect(190, 121, 40, 10));
		}
		context.DrawRectangle(sheet, outline, stock);
		context.FillRectangle(bevelTop, new Rect(stock.X + .5, stock.Top + .5, stock.Width - 1, 16));
		context.FillRectangle(bevelBottom, new Rect(stock.X + .5, stock.Bottom - 16.5, stock.Width - 1, 16));
		context.DrawLine(bevel, new Point(stock.Left, stock.Top + 16), new Point(stock.Right, stock.Top + 16));
		context.DrawLine(bevel, new Point(stock.Left, stock.Bottom - 16), new Point(stock.Right, stock.Bottom - 16));
		context.DrawGeometry(null, travel, Multiple ? MultipleTravel : SingleTravel);
		context.DrawGeometry(null, lead, Multiple ? MultipleApproaches : SingleApproach);
		foreach (var point in Multiple ? new Point[] { new(1, 27), new(244, 1), new(266, 107), new(23, 136) } : [new(254, 105)])
			context.DrawEllipse(lead.Brush, null, point, 2.9, 2.9);
	}

	private static SolidColorBrush Brush(uint color) => new(Color.FromUInt32(color));
}
