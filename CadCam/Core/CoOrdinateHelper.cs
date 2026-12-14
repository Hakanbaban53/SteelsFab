using System;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class CoOrdinateHelper
{
	private double double_0 = 1.0;

	private PointF pointF_0;

	private RectangleF rectangleF_0;

	private PointF pointF_1;

	private RectangleF rectangleF_1;

	private double double_1 = 1.0;

	private int int_0 = 100;

	private ZoomControl zoomControl_0;

	[CompilerGenerated]
	private WPFCommonCanvas wpfcommonCanvas_0;

	public WPFCommonCanvas CurrentCanvas
	{
		[CompilerGenerated]
		get
		{
			return wpfcommonCanvas_0;
		}
		[CompilerGenerated]
		set
		{
			wpfcommonCanvas_0 = value;
		}
	}

	public double CurrentHitWidth => GetHitWidth(4.0);

	public double CurrentSnapHitWidth => GetHitWidth(7.0);

	private double GetHitWidth(double pixels)
	{
		var canvas = CurrentCanvas;
		if (canvas == null)
		{
			return pixels;
		}
		// DirectXCanvas is a WPF dependency property. Read the view scale on its owner thread.
		double scale = 1.0;
		canvas.Dispatcher.EnsureUIThreadSync(() => scale = canvas.DirectXCanvas?.CanvasD2D.ViewScale ?? 1f);
		return pixels / scale;
	}

	public double UnitPerPixel => double_1;

	public PointF CurrentDragOffset
	{
		get
		{
			return pointF_1;
		}
		set
		{
			pointF_1 = value;
		}
	}

	public PointF CurrentPanOffset
	{
		get
		{
			return pointF_0;
		}
		set
		{
			pointF_0 = value;
		}
	}

	public double CurrentZoomFactor => double_0;

	public int ZoomingFactorInPercentage
	{
		get
		{
			return int_0;
		}
		set
		{
			int_0 = value;
		}
	}

	public double RulerUnitPixel => double_1;

	public CoOrdinateHelper()
	{
	}

	public CoOrdinateHelper(WPFCommonCanvas wpfcommonCanvas_1)
	{
		CurrentCanvas = wpfcommonCanvas_1;
	}

	public void ZoomIn()
	{
		if (ZoomingFactorInPercentage <= 50)
		{
			ZoomingFactorInPercentage += 10;
		}
		else
		{
			ZoomingFactorInPercentage += 50;
		}
		ZoomPercentage(ZoomingFactorInPercentage);
	}

	public void ZoomWindow()
	{
		RectangleF viewRectangle = GetViewRectangle();
		if (!(double_0 - 0.4000000059604645 < 0.4000000059604645))
		{
			double_0 -= 0.4000000059604645;
			method_0(viewRectangle, -0.4000000059604645);
		}
	}

	public void ZoomOut()
	{
		if (ZoomingFactorInPercentage >= 20)
		{
			if (ZoomingFactorInPercentage - 50 < 50)
			{
				ZoomingFactorInPercentage -= 10;
			}
			else
			{
				ZoomingFactorInPercentage -= 50;
			}
			ZoomPercentage(ZoomingFactorInPercentage);
		}
	}

	public void ZoomPercentage(int int_1)
	{
		RectangleF viewRectangle = GetViewRectangle();
		double double_ = 100.0 / (double)int_1 - double_0;
		double_0 = 100.0 / (double)int_1;
		method_0(viewRectangle, double_);
	}

	public void ZoomBy(double double_2)
	{
		double_0 += double_2;
		if (double_0 <= 0.20000000298023224)
		{
			double_0 = 0.20000000298023224;
		}
		if (double_0 >= 15.0)
		{
			double_0 = 15.0;
		}
	}

	private void method_0(RectangleF rectangleF_2, double double_2)
	{
	}

	public void ZoomNormal()
	{
		double_0 = 1.0;
		ZoomingFactorInPercentage = 100;
		pointF_0 = new PointF(0.0, 0.0);
		pointF_1 = new PointF(0.0, 0.0);
	}

	public void AddDragToPanOffset()
	{
		pointF_0.X += pointF_1.X;
		pointF_0.Y += pointF_1.Y;
		pointF_1.X = 0.0;
		pointF_1.Y = 0.0;
	}

	public void SetDragOffset(PointF pointF_2)
	{
		pointF_1.X = pointF_2.X;
		pointF_1.Y = pointF_2.Y;
	}

	public PointF ToScreenPoint(UnitPoint unitPoint_0)
	{
		double num = (unitPoint_0.X - rectangleF_1.Location.X * double_0) / double_0;
		double num2 = (unitPoint_0.Y - rectangleF_1.Location.Y * double_0) / double_0;
		return new PointF
		{
			X = num / double_1,
			Y = (0.0 - num2) / double_1
		};
	}

	public PointF ToScreenPointForRuler(UnitPoint unitPoint_0)
	{
		double num = pointF_0.X + pointF_1.X;
		double num2 = pointF_0.Y + pointF_1.Y;
		double num3 = num * double_1;
		double num4 = 0.0 - num2 * double_1;
		double num5 = (unitPoint_0.X - rectangleF_1.Location.X * double_0) / double_0 + num3;
		double num6 = (unitPoint_0.Y - rectangleF_1.Location.Y * double_0) / double_0 + num4;
		PointF result = new PointF
		{
			X = num5 / double_1,
			Y = num6 / double_1
		};
		result.X -= 200.0;
		result.Y += 80.0;
		return result;
	}

	public double ToScreenX(double double_2)
	{
		double num = pointF_0.X + pointF_1.X;
		double num2 = num * double_1;
		double num3 = (double_2 - rectangleF_1.Location.X * double_0) / double_0 + num2;
		return Math.Abs(num3 / double_1);
	}

	public double ToScreenY(double double_2)
	{
		double num = pointF_0.Y + pointF_1.Y;
		double num2 = 0.0 - num * double_1;
		double num3 = (double_2 - rectangleF_1.Location.Y * double_0) / double_0 + num2;
		return Math.Abs(num3 / double_1);
	}

	public double ToUnitX(double double_2)
	{
		return double_2 * double_0;
	}

	public double ToUnitY(double double_2)
	{
		return double_2 * double_0;
	}

	public double ToUnit(double double_2)
	{
		return double_2 / (96.0 * double_0);
	}

	public UnitPoint ToUnit(PointF pointF_2)
	{
		double x = pointF_2.X;
		double num = 0.0 - pointF_2.Y;
		return new UnitPoint(x, num);
	}

	public UnitPoint ToUnit(UnitPoint unitPoint_0)
	{
		double num = unitPoint_0.XWhole * double_1;
		double num2 = 0.0 - unitPoint_0.YWhole * double_1;
		return new UnitPoint(num, num2);
	}

	public RectangleF GetViewRectangle()
	{
		return new RectangleF(ToUnit(rectangleF_0.Location).Point, new SizeF(ToUnitX(rectangleF_0.Size.Width), 0.0 - ToUnitY(rectangleF_0.Size.Height)));
	}

	public void SetInitialRectangle(RectangleF rectangleF_2)
	{
		rectangleF_0 = rectangleF_2;
	}

	public void SetUnitRectangle(RectangleF rectangleF_2)
	{
		if (rectangleF_2.IsEmpty)
		{
			rectangleF_2 = rectangleF_0;
		}
		PointF pointF = default;
		SizeF sizeF_ = default;
		if (rectangleF_2.Left > rectangleF_2.Right)
		{
			pointF.X = rectangleF_2.Right;
			sizeF_.Width = rectangleF_2.Left - rectangleF_2.Right;
		}
		else
		{
			pointF.X = rectangleF_2.Left;
			sizeF_.Width = rectangleF_2.Right - rectangleF_2.Left;
		}
		if (rectangleF_2.Top > rectangleF_2.Bottom)
		{
			pointF.Y = rectangleF_2.Top;
			sizeF_.Height = rectangleF_2.Top - rectangleF_2.Bottom;
		}
		else
		{
			pointF.Y = rectangleF_2.Bottom;
			sizeF_.Height = rectangleF_2.Top - rectangleF_2.Bottom;
		}
		rectangleF_1 = new RectangleF(pointF, sizeF_);
		double_1 = 0.0;
		double num = Math.Abs(rectangleF_1.Width / rectangleF_0.Width);
		double num2 = Math.Abs(rectangleF_1.Height / rectangleF_0.Height);
		if (num > num2)
		{
			double_1 = num;
			rectangleF_1.Height = rectangleF_0.Height * double_1;
		}
		else
		{
			double_1 = num2;
			rectangleF_1.Width = rectangleF_0.Width * double_1;
		}
	}

	public void SetUnitRectangle(RectangleF rectangleF_2, int int_1, int int_2)
	{
		if (rectangleF_2.IsEmpty)
		{
			rectangleF_2 = rectangleF_0;
		}
		PointF pointF = default;
		SizeF sizeF_ = default;
		if (rectangleF_2.Left > rectangleF_2.Right)
		{
			pointF.X = rectangleF_2.Right;
			sizeF_.Width = rectangleF_2.Left - rectangleF_2.Right;
		}
		else
		{
			pointF.X = rectangleF_2.Left;
			sizeF_.Width = rectangleF_2.Right - rectangleF_2.Left;
		}
		if (rectangleF_2.Top > rectangleF_2.Bottom)
		{
			pointF.Y = rectangleF_2.Top;
			sizeF_.Height = rectangleF_2.Top - rectangleF_2.Bottom;
		}
		else
		{
			pointF.Y = rectangleF_2.Bottom;
			sizeF_.Height = rectangleF_2.Top - rectangleF_2.Bottom;
		}
		rectangleF_1 = new RectangleF(pointF, sizeF_);
		double_1 = 0.0;
		double num = Math.Abs(rectangleF_1.Width / (double)int_2);
		double num2 = Math.Abs(rectangleF_1.Height / (double)int_1);
		if (num > num2)
		{
			double_1 = num;
			rectangleF_1.Height = rectangleF_0.Height * double_1;
		}
		else
		{
			double_1 = num2;
			rectangleF_1.Width = rectangleF_0.Width * double_1;
		}
		rectangleF_1 = new RectangleF(rectangleF_1.X, rectangleF_1.Y, rectangleF_1.Width, 0.0 - rectangleF_1.Height);
	}

	internal RectangleF method_1()
	{
		return rectangleF_0;
	}

	public void Reset()
	{
		ZoomNormal();
		RectangleF rectangleF = method_1();
		SetUnitRectangle(new RectangleF((0.0 - rectangleF.Width) / 2.0, (0.0 - rectangleF.Height) / 2.0, rectangleF.Width, rectangleF.Height));
	}

	public double GetHitWidth()
	{
		return CurrentHitWidth;
	}
}
