using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace SteelsCAM.CadCam.DrawingDialogs;

internal static class CuttingStrategyPreview
{
	internal static void Update(Image image, bool inner, RadioButton[] strategies, RadioButton[] directions, bool dark)
	{
		int strategy = Array.FindIndex(strategies, button => button.IsChecked == true) + 1;
		string corner = directions.FirstOrDefault(button => button.IsChecked == true)?.Tag as string;
		if (strategy == 0 || corner == null)
			return;

		const double width = 264;
		const double height = 134;
		var drawing = new DrawingGroup();
		using (var context = drawing.Open())
		{
			var surface = Brush(dark ? 0xFF192A38 : 0xFFF0F5FA);
			var material = Brush(inner ? (dark ? 0xFF5C4585 : 0xFFD1BDE9) : (dark ? 0xFF496987 : 0xFFAFC6DC));
			var outline = new Pen(Brush(dark ? 0xFF8FACC4 : 0xFF496B88), 0.95);
			var path = Brush(dark ? 0xFFFFA49C : 0xFFAA2526);
			var route = new Pen(path, 1.55);
			context.FillRectangle(surface, new Rect(0, 0, width, height));
			context.DrawRectangle(outline, new Rect(1, 1, width - 2, height - 2));

			bool right = corner.StartsWith("right", StringComparison.Ordinal);
			bool bottom = corner.EndsWith("top", StringComparison.Ordinal);
			using var orientation = context.PushTransform(new Matrix(right ? -1 : 1, 0, 0, bottom ? -1 : 1,
				right ? width : 0, bottom ? height : 0));
			var holes = new List<Point>();
			var center = new Point(72, 67);
			if (inner)
			{
				context.DrawEllipse(material, outline, center, 59, 59);
				if (strategy == 5)
				{
					DrawRings(context, center, surface, outline, path, route);
				}
				else
				{
					for (int row = -5; row <= 5; row++)
					for (int column = -5; column <= 5; column++)
					{
						if (row * row + column * column > 29)
							continue;
						var hole = new Point(center.X + column * 10, center.Y + row * 10);
						holes.Add(hole);
						context.DrawEllipse(surface, outline, hole, 2.05, 2.05);
					}
				}
			}
			else
			{
				for (int row = 0; row < 12; row++)
				for (int column = 0; column < (row < 3 ? 10 : 9); column++)
				{
					var hole = new Point(14 + column * 17, 10.5 + row * 9.7);
					holes.Add(hole);
					context.DrawRectangle(material, outline, new Rect(hole.X - 8, hole.Y - 4.5, 16, 9));
					context.DrawEllipse(surface, outline, hole, 2.15, 2.15);
				}
			}

			if (strategy != 5)
				DrawLanes(context, holes, strategy, inner ? 4 : 5, path, route);
		}
		image.Source = new DrawingImage(drawing);
	}

	private static void DrawLanes(DrawingContext context, List<Point> holes, int strategy, int count, IBrush path, Pen route)
	{
		bool vertical = strategy <= 2;
		bool alternating = strategy % 2 == 0;
		var lanes = holes.GroupBy(point => vertical ? point.X : point.Y)
			.OrderBy(group => group.Key).Take(count)
			.Select(group => (Start: group.First(), End: group.Last())).ToArray();
		Point? last = null;
		for (int index = 0; index < lanes.Length; index++)
		{
			var (start, end) = lanes[index];
			bool reverse = alternating && index % 2 != 0;
			if (reverse)
				(start, end) = (end, start);
			if (alternating && last is { } previous)
			{
				var offset = vertical ? new Vector(0, reverse ? 7 : -7) : new Vector(reverse ? 8 : -8, 0);
				var turn = new StreamGeometry();
				using (var segment = turn.Open())
				{
					segment.BeginFigure(previous, false);
					segment.CubicBezierTo(previous + offset, start + offset, start);
					segment.EndFigure(false);
				}
				context.DrawGeometry(null, route, turn);
			}
			else
			{
				context.DrawEllipse(path, null, start, 2.65, 2.65);
			}
			context.DrawLine(route, start, end);
			DrawArrow(context, path, end, end - start);
			last = end;
		}
	}

	private static void DrawRings(DrawingContext context, Point center, IBrush surface, Pen outline, IBrush path, Pen route)
	{
		foreach (int radius in new[] { 50, 40, 32, 24 })
		{
			int holeCount = radius / 2;
			for (int index = 0; index < holeCount; index++)
			{
				double angle = index * 2 * Math.PI / holeCount;
				var point = center + new Vector(radius * Math.Cos(angle), radius * Math.Sin(angle));
				context.DrawEllipse(surface, outline, point, 2.4, 2.4);
			}
			context.DrawEllipse(null, route, center, radius, radius);
			DrawArrow(context, path, center + new Vector(0, -radius), new Vector(1, 0));
			DrawArrow(context, path, center + new Vector(0, radius), new Vector(-1, 0));
		}
	}

	private static void DrawArrow(DrawingContext context, IBrush brush, Point tip, Vector direction)
	{
		double length = direction.Length;
		if (length < 1)
			return;
		var axis = direction / length;
		var across = new Vector(-axis.Y, axis.X) * 3.2;
		var root = tip - axis * 6.2;
		var head = new StreamGeometry();
		using (var shape = head.Open())
		{
			shape.BeginFigure(tip, true);
			shape.LineTo(root + across);
			shape.LineTo(root - across);
			shape.EndFigure(true);
		}
		context.DrawGeometry(brush, null, head);
	}

	private static SolidColorBrush Brush(uint color) => new(Color.FromUInt32(color));
}
