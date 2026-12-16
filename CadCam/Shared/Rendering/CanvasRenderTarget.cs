using RectangleF = System.Drawing.RectangleF;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AvaloniaGeometry = Avalonia.Media.Geometry;
using SnapPointType = SteelsCAM.CadCam.CommonEnums.SnapPointType;

namespace SteelsCAM.CadCam.Rendering;

public class CanvasRenderTarget
{
	private DrawingContext frame;

	internal bool UsesScreenColors { get; }
	internal PixelSize Size { get; private set; }
	internal bool IsReady => Size.Width > 0 && Size.Height > 0;
	internal float StrokeWidth => CanvasViewport.IsValidScale(Transform.M11) ? 1f / Transform.M11 : 1f;
	public Matrix3x2 Transform { get; set; } = Matrix3x2.Identity;
	public DisplayBrushes DisplayBrush { get; private set; }

	public CanvasRenderTarget(bool screen = false) => UsesScreenColors = screen;

	internal System.Numerics.Vector2 ToScreenPoint(double x, double y) =>
		CanvasViewport.ToScreenPoint(Transform, new System.Numerics.Vector2((float)x, (float)y));

	internal void Resize(PixelSize size)
	{
		Size = size;
	}

	public void InitializeDisplayBrushes(DisplayColors colors) =>
		DisplayBrush = new DisplayBrushes(colors);

	internal void RenderFrame(RenderTargetBitmap target, Action draw)
	{
		using var context = target.CreateDrawingContext();
		RenderFrame(context, draw);
	}

	internal void RenderFrame(DrawingContext context, Action draw)
	{
		var previous = frame;
		frame = context;
		try
		{
			draw();
		}
		finally
		{
			frame = previous;
		}
	}

	internal RenderTargetBitmap Capture(Action draw)
	{
		var bitmap = new RenderTargetBitmap(Size, new Vector(96, 96));
		try
		{
			RenderFrame(bitmap, draw);
			return bitmap;
		}
		catch
		{
			bitmap.Dispose();
			throw;
		}
	}

	internal void Clear(Avalonia.Media.Color color)
	{
		frame.FillRectangle(DisplayBrush.DisplayColor.GetBrush(color), new Rect(Size.ToSize(1)));
	}

	internal void DrawBitmap(Avalonia.Media.Imaging.Bitmap bitmap, RectangleF rectangle, float opacity = 1f)
	{
		if (bitmap == null || rectangle.Width <= 0 || rectangle.Height <= 0)
			return;
		var context = frame;
		using var transform = context.PushTransform(ViewTransform);
		using var blend = context.PushOpacity(opacity);
		context.DrawImage(bitmap, new Rect(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height));
	}


	internal void DrawSnapPoint(SnapPointType type, float x, float y)
	{
		var geometry = CanvasMarkerGeometry.GetSnapPoint(type);
		if (geometry == null)
			return;

		DisplayColors colors = DisplayBrush.DisplayColor;
		var color = type switch
		{
			SnapPointType.OriginSnapPoint => colors.OriginPointColor,
			SnapPointType.AcquiredSnapPoint => colors.AcquiredSnapPointColor,
			_ => colors.SnapPointColor,
		};
		DrawMarker(geometry, color, CanvasMarkerGeometry.IsSnapPointFilled(type), x, y);
	}

	internal void DrawMarker(AvaloniaGeometry geometry, Avalonia.Media.Color color, bool fill, float x, float y)
	{
		using var transform = frame.PushTransform(Matrix.CreateTranslation(x, y));
		var brush = DisplayBrush.DisplayColor.GetBrush(color);
		frame.DrawGeometry(fill ? brush : null, new Pen(brush), geometry);
	}

	internal void DrawGrid()
	{
		var colors = DisplayBrush?.DisplayColor;
		if (colors == null || !colors.UsesScreenColors)
		{
			return;
		}

		Matrix3x2 transform = Transform;
		float scale = transform.M11;
		if (!CanvasViewport.IsValidScale(scale))
		{
			return;
		}
		// Advance through 1, 2 and 5 drawing units per decade, with a minimum visible cell size.
		double minUnits = 20d / scale;
		double decade = Math.Pow(10, Math.Floor(Math.Log10(minUnits)));
		double interval = (minUnits <= decade ? 1 : minUnits <= 2 * decade ? 2 : minUnits <= 5 * decade ? 5 : 10) * decade * scale;
		var size = Size;
		var viewport = new Avalonia.Rect(0, 0, size.Width, size.Height);
		if (viewport.Width <= 0 || viewport.Height <= 0)
			return;
		DrawAvaloniaLayer(viewport, DrawLines, EdgeMode.Aliased, Matrix.Identity);

		void DrawLines(Avalonia.Media.DrawingContext context)
		{
			var origin = transform.Translation;
			var grid = new Avalonia.Media.StreamGeometry();
			using (var path = grid.Open())
			{
				for (double x = FirstGridLine(origin.X, interval); x < size.Width; x += interval)
				{
					double pixel = Math.Floor(x) + 0.5;
					path.BeginFigure(new Avalonia.Point(pixel, 0), false);
					path.LineTo(new Avalonia.Point(pixel, size.Height));
					path.EndFigure(false);
				}
				for (double y = FirstGridLine(origin.Y, interval); y < size.Height; y += interval)
				{
					double pixel = Math.Floor(y) + 0.5;
					path.BeginFigure(new Avalonia.Point(0, pixel), false);
					path.LineTo(new Avalonia.Point(size.Width, pixel));
					path.EndFigure(false);
				}
			}
			context.DrawGeometry(null, new Avalonia.Media.Pen(colors.GetBrush(colors.GridColor)), grid);
		}
	}

	internal Avalonia.Matrix ViewTransform
	{
		get
		{
			var view = Transform;
			return new Avalonia.Matrix(view.M11, view.M12, view.M21, view.M22, view.M31, view.M32);
		}
	}

	internal void DrawAvaloniaLayer(Avalonia.Media.Drawing drawing, float margin,
		Avalonia.Media.EdgeMode edgeMode = EdgeMode.Aliased)
	{
		if (drawing is Avalonia.Media.DrawingGroup { Children.Count: 0 })
			return;
		DrawAvaloniaLayer(drawing.GetBounds().Inflate(margin), drawing.Draw, edgeMode);
	}

	internal bool IntersectsViewport(Rect bounds, Matrix view)
	{
		var visible = bounds.TransformToAABB(view).Intersect(new Rect(Size.ToSize(1)));
		return visible.Width > 0 && visible.Height > 0;
	}

	internal void DrawAvaloniaLayer(Avalonia.Rect bounds, Action<Avalonia.Media.DrawingContext> draw,
		Avalonia.Media.EdgeMode edgeMode = EdgeMode.Aliased, Avalonia.Matrix? viewTransform = null, float opacity = 1f)
	{
		var view = viewTransform ?? ViewTransform;
		if (!IntersectsViewport(bounds, view))
			return;

		using var renderOptions = frame.PushRenderOptions(new RenderOptions { EdgeMode = edgeMode });
		using var blend = frame.PushOpacity(opacity);
		using var transform = frame.PushTransform(view);
		draw(frame);
	}

	private static double FirstGridLine(float origin, double interval)
	{
		double offset = origin % interval;
		return offset < 0 ? offset + interval : offset;
	}

}
