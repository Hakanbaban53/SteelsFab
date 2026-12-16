using System;
using System.Collections.Generic;
using System.Linq;
#if WINDOWS
using System.Windows.Media;
#else
using Avalonia.Media;
#endif
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam;

public class ErrorParameterV7 : IShapeParameter
{
	private Geometry _OuterDrawingObjectGeometry;

	private Avalonia.Media.Geometry overlayGeometry;

	public IDrawObject OuterDrawingObject { get; protected set; }

	public List<IDrawObject> InnerDrawingObjects { get; protected set; }

	public List<IDrawObject> ErrorDrawingObjects { get; protected set; }

	public Geometry OuterDrawingObjectGeometry
	{
		get
		{
			if (_OuterDrawingObjectGeometry == null)
			{
				_OuterDrawingObjectGeometry = GetCloseShapeGeometry();
			}
			return _OuterDrawingObjectGeometry;
		}
	}

	internal Avalonia.Media.Geometry OverlayGeometry =>
		OuterDrawingObject == null ? null : overlayGeometry ??= CanvasContour.CreateGeometry(OuterDrawingObject);

	public override UnitPoint[] Points
	{
		get
		{
			return ErrorDrawingObjects.SelectMany((IDrawObject x) => x.ShapeParam.Points).ToArray();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	protected ErrorParameterV7()
	{
	}

	protected double GetToolLength()
	{
		return 5.0 * CommonConstants.MMScan;
	}

	public override void ChangeParameterOrder()
	{
		throw new NotImplementedException();
	}

	public override void SetPoint(int pointToChange, UnitPoint point)
	{
		throw new NotImplementedException();
	}

	public override void AddOffset(UnitPoint offset)
	{
		throw new NotImplementedException();
	}

	public override IShapeParameter CloneParameter()
	{
		return null;
	}

	private Geometry GetCloseShapeGeometry()
	{
		if (OuterDrawingObject == null)
		{
			return Geometry.Empty;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		switch (OuterDrawingObject.ObjectType)
		{
		case CommonEnums.eShape.Circle:
			list.Add(OuterDrawingObject);
			break;
		case CommonEnums.eShape.Rectangle:
		case CommonEnums.eShape.Polygon:
			list.AddRange(PolyLineTool.GetLines(OuterDrawingObject.GetPolylinePoints(isAllPoints: false)));
			break;
		}
		if (list.IsNullOrEmpty())
		{
			return Geometry.Empty;
		}
		return ShapeHelper.GetShapesGeometry(list, bool_0: true);
	}

}
