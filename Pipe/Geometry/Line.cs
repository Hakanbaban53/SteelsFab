using System.Drawing;
#if WINDOWS
using System.Drawing.Drawing2D;
#endif

namespace SteelsCAM.Pipe;

public class Line : Shape
{
	protected double startPointX;

	protected double startPointY;

	protected double endPointX;

	protected double endPointY;

	protected int Renk;

	public override Color AccessContourColor
	{
		get
		{
			return contourColor;
		}
		set
		{
			contourColor = value;
		}
	}

	public override Color AccessFillColor
	{
		get
		{
			return fillColor;
		}
		set
		{
			fillColor = value;
		}
	}

	public override int AccessLineWidth
	{
		get
		{
			return lineWidth;
		}
		set
		{
			lineWidth = value;
		}
	}

	public override int AccessRotation
	{
		get
		{
			return rotation;
		}
		set
		{
			rotation = value;
		}
	}

	public virtual int GetRenk => Renk;

	public virtual double GetStartPointX => startPointX;

	public virtual double GetStartPointY => startPointY;

	public virtual double GetEndPointX => endPointX;

	public virtual double GetEndPointY => endPointY;

	public Line(double startX, double startY, double endX, double endY)
	{
		startPointX = startX;
		startPointY = startY;
		endPointX = endX;
		endPointY = endY;
		shapeIdentifier = 1;
		rotation = 0;
	}

	public Line(double startX, double startY, double endX, double endY, int color)
	{
		startPointX = startX;
		startPointY = startY;
		endPointX = endX;
		endPointY = endY;
		shapeIdentifier = 1;
		rotation = 0;
		Renk = color;
	}

	public Line()
	{
	}

#if WINDOWS
	public override void Draw(Pen pen, Graphics g)
	{
		if (highlighted)
		{
			pen.Color = Color.Red;
			highlighted = false;
		}
		g.DrawLine(pen, (float)startPointX, 0f - (float)startPointY, (float)endPointX, 0f - (float)endPointY);
	}

	public void Draw(Pen pen, Graphics g, double scale, double xstrpos, double ystrpos)
	{
		if (highlighted)
		{
			pen.Color = Color.Red;
			highlighted = false;
		}
		g.DrawLine(pen, (float)xstrpos + (float)startPointX * (float)scale, (float)ystrpos + (0f - (float)startPointY) * (float)scale, (float)xstrpos + (float)endPointX * (float)scale, (float)ystrpos + (0f - (float)endPointY) * (float)scale);
	}

	public override bool Highlight(Pen pen, Graphics g, Point point)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		Pen pen2 = new Pen(Color.Red, 7f);
		graphicsPath.AddLine((float)GetStartPointX, (float)GetStartPointY, (float)GetEndPointX, (float)GetEndPointY);
		graphicsPath.Widen(pen2);
		Region region = new Region(graphicsPath);
		if (region.IsVisible(point))
		{
			graphicsPath.Dispose();
			pen2.Dispose();
			region.Dispose();
			return true;
		}
		return false;
	}

	public bool Highlight(Pen pen, Graphics g, Point point, double scale)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		Pen pen2 = new Pen(Color.Red, 7f);
		graphicsPath.AddLine((float)GetStartPointX * (float)scale, (float)GetStartPointY * (float)scale, (float)GetEndPointX * (float)scale, (float)GetEndPointY * (float)scale);
		graphicsPath.Widen(pen2);
		Region region;
		try
		{
			region = new Region(graphicsPath);
		}
		catch
		{
			return false;
		}
		if (region.IsVisible(point))
		{
			graphicsPath.Dispose();
			pen2.Dispose();
			region.Dispose();
			return true;
		}
		graphicsPath.Dispose();
		pen2.Dispose();
		region.Dispose();
		return false;
	}
#endif
}
