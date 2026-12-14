using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class SnapPointBase : ISnapPoint
{
	protected UnitPoint mSnapPoint;

	protected RectangleF mBoundingRect;

	protected IDrawObject mOwner;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private CommonEnums.SnapPointType snapPointType_0;

	[CompilerGenerated]
	private bool bool_0;

	public IDrawObject Owner => mOwner;

	public virtual UnitPoint SnapPoint => mSnapPoint;

	public virtual RectangleF BoundingRect => mBoundingRect;

	public virtual string Text
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public virtual CommonEnums.SnapPointType Type
	{
		[CompilerGenerated]
		get
		{
			return snapPointType_0;
		}
		[CompilerGenerated]
		set
		{
			snapPointType_0 = value;
		}
	}

	public virtual bool IsAcquired
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public SnapPointBase(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
	{
		double num = 14.0;
		mOwner = idrawObject_0;
		mSnapPoint = unitPoint_0;
		mBoundingRect.X = unitPoint_0.X - 7.0;
		mBoundingRect.Y = unitPoint_0.Y - 7.0;
		mBoundingRect.Width = num;
		mBoundingRect.Height = num;
	}

	public virtual void DrawGeometry(ICanvas canvas)
	{
	}

	protected void SetText(string string_1)
	{
		Text = CommonFunction.GetUIMessage(string_1);
	}

	protected void DrawSnapPointGeometry(ICanvas icanvas_0, CommonEnums.SnapPointType snapPointType_1)
	{
		DrawSnapPointGeometry(icanvas_0, snapPointType_1, bool_1: false);
	}

	protected void DrawSnapPointGeometry(ICanvas icanvas_0, CommonEnums.SnapPointType snapPointType_1, bool bool_1)
	{
		if (icanvas_0 is WPFCommonCanvas wpfcommonCanvas_)
		{
			bool bool_2 = false;
			CommonEnums.eDrawingColorType eDrawingColorType_ = CommonEnums.eDrawingColorType.SnapPointColor;
			if (IsAcquired)
			{
				bool_2 = true;
				snapPointType_1 = CommonEnums.SnapPointType.AcquiredSnapPoint;
				eDrawingColorType_ = CommonEnums.eDrawingColorType.AcquiredSnapPointColor;
			}
			method_0(snapPointType_1, eDrawingColorType_, bool_2, bool_1, wpfcommonCanvas_);
		}
	}

	protected void DrawSnapPointGeometry(CommonEnums.SnapPointType snapPointType_1, CommonEnums.eDrawingColorType eDrawingColorType_0, bool bool_1, bool bool_2, ICanvas icanvas_0)
	{
		if (icanvas_0 is WPFCommonCanvas wpfcommonCanvas_)
		{
			method_0(snapPointType_1, eDrawingColorType_0, bool_1, bool_2, wpfcommonCanvas_);
		}
	}

	private void method_0(CommonEnums.SnapPointType snapPointType_1, CommonEnums.eDrawingColorType eDrawingColorType_0, bool bool_1, bool bool_2, WPFCommonCanvas wpfcommonCanvas_0)
	{
		Geometry snapPointGeometry = wpfcommonCanvas_0.GetSnapPointGeometry(snapPointType_1);
		if (!snapPointGeometry.IsEmpty())
		{
			Point transformedPoint = Display.GetTransformedPoint(mSnapPoint.DrawingPoint);
			snapPointGeometry.Transform = new TranslateTransform(transformedPoint.X, transformedPoint.Y);
			Display.DrawGeometry(snapPointGeometry, eDrawingColorType_0, bool_2, bool_1);
		}
	}
}
