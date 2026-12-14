using System.Drawing;

namespace SteelsCAM.Pipe;

public abstract class Shape
{
	protected Color contourColor;

	protected Color fillColor;

	protected int lineWidth;

	public int shapeIdentifier;

	public int rotation;

	public bool highlighted;

	public abstract Color AccessContourColor { get; set; }

	public abstract Color AccessFillColor { get; set; }

	public abstract int AccessLineWidth { get; set; }

	public abstract int AccessRotation { get; set; }

#if WINDOWS
	public abstract void Draw(Pen pen, Graphics g);

	public abstract bool Highlight(Pen pen, Graphics g, Point point);
#endif
}
