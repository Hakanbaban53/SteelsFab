using System;
using System.Windows.Media;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class SelectionRectangle
{
	private UnitPoint unitPoint_0;

	private UnitPoint unitPoint_1;

	private Color color_0 = Colors.Green;

	public UnitPoint StartPoint
	{
		get
		{
			return unitPoint_0;
		}
		set
		{
			unitPoint_0 = value;
		}
	}

	public UnitPoint EndPoint
	{
		get
		{
			return unitPoint_1;
		}
		set
		{
			unitPoint_1 = value;
		}
	}

	public Color DrawingColor
	{
		get
		{
			return color_0;
		}
		set
		{
			color_0 = value;
		}
	}

	public CommonEnums.SelectionRectangleType Type
	{
		get
		{
			if (!unitPoint_0.IsNullOrEmpty() && !unitPoint_1.IsNullOrEmpty())
			{
				if (!(unitPoint_0.XWhole > unitPoint_1.XWhole))
				{
					return CommonEnums.SelectionRectangleType.LeftToRight;
				}
				return CommonEnums.SelectionRectangleType.RightToLeft;
			}
			return CommonEnums.SelectionRectangleType.LeftToRight;
		}
	}

	public SelectionRectangle(UnitPoint unitPoint_2)
	{
		unitPoint_0 = unitPoint_2;
		unitPoint_1 = unitPoint_2;
	}

	public SelectionRectangle(UnitPoint unitPoint_2, Color color_1)
	{
		unitPoint_0 = unitPoint_2;
		unitPoint_1 = unitPoint_2;
		color_0 = DrawingColor;
	}

	public void Reset()
	{
		unitPoint_1 = UnitPoint.Empty;
	}

	public void SetMousePoint(UnitPoint unitPoint_2)
	{
		unitPoint_1 = unitPoint_2;
	}

	internal Avalonia.Rect DrawingBounds
	{
		get
		{
			var start = unitPoint_0.Point;
			var end = unitPoint_1.Point;
			return new Avalonia.Rect(Math.Min(start.X, end.X), Math.Min(start.Y, end.Y),
				Math.Abs(end.X - start.X), Math.Abs(end.Y - start.Y));
		}
	}

	public void Draw()
	{
		var bounds = DrawingBounds;
		SteelsCAM.CadCam.WPFCanvas.Display.DrawRectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height,
			CommonEnums.eDrawingColorType.SelectedObjectColor);
	}

	internal void Draw(Avalonia.Media.DrawingContext context, Avalonia.Media.IBrush brush, float strokeWidth)
	{
		var dash = Type == CommonEnums.SelectionRectangleType.RightToLeft ? Avalonia.Media.DashStyle.Dash : null;
		context.DrawGeometry(null, new Avalonia.Media.Pen(brush, strokeWidth, dash),
			new Avalonia.Media.RectangleGeometry(DrawingBounds));
	}

	public RectangleF ScreenRect()
	{
		double double_ = Math.Min(unitPoint_0.X, unitPoint_1.X);
		double double_2 = Math.Min(unitPoint_0.Y, unitPoint_1.Y);
		double num = Math.Abs(unitPoint_0.X - unitPoint_1.X);
		double num2 = Math.Abs(unitPoint_0.Y - unitPoint_1.Y);
		if (unitPoint_1 == UnitPoint.Empty)
		{
			return RectangleF.Empty;
		}
		if (!(num <= 0.0) && num2 > 0.0)
		{
			return new RectangleF(double_, double_2, num, num2);
		}
		return RectangleF.Empty;
	}

	public RectangleF Selection(ICanvas icanvas_0)
	{
		return ScreenRect();
	}
}
