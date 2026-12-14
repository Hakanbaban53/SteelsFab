using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class TextMarkTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1354
	{
		public int int_0;

		public TextMarkTool textMarkTool_0;

		public void method_0()
		{
			int_0 = textMarkTool_0._transformGroup.Children.Count;
		}
	}

	[CompilerGenerated]
	private sealed class Class1355
	{
		public TextMarkTool textMarkTool_0;

		public Geometry geometry_0;

		public void method_0()
		{
			textMarkTool_0._markingShapesGeometry = geometry_0;
		}
	}

	private UnitPoint _drawingOffset = new UnitPoint(0.0, 0.0);

	[NonSerialized]
	private TransformGroup _transformGroup = new TransformGroup();

	private readonly object _geomSyncLock = new object();

	[NonSerialized]
	private Geometry _markingShapesGeometry;

	public TextMarkParameters TextMarkToolParam => (TextMarkParameters)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.TextMark;

	public override int MaxDrawingPoints => -1;

	public UnitPoint DrawingOffset
	{
		get
		{
			return _drawingOffset;
		}
		set
		{
			_drawingOffset = value;
		}
	}

	private TransformGroup TransformGroup
	{
		get
		{
			return _transformGroup;
		}
		set
		{
			_transformGroup = value;
		}
	}

	public Geometry MarkingShapesGeometry
	{
		get
		{
			lock (_geomSyncLock)
			{
				if (_markingShapesGeometry == null)
				{
					_markingShapesGeometry = ShapeHelper.GetTextMarkingGeometry(TextMarkToolParam.TextMarkCloseShapes, out _markingShapesGeometry);
					_transformGroup = new TransformGroup();
					TransformGroup.Children.Add(new TranslateTransform());
					_transformGroup.Children.Add(new ScaleTransform());
					if (_markingShapesGeometry != null)
					{
						_markingShapesGeometry.Transform = TransformGroup;
					}
				}
				else
				{
					int int_0 = 0;
					_transformGroup.Dispatcher.EnsureUIThread(() =>
					{
						int_0 = _transformGroup.Children.Count;
					});
					if (_transformGroup == null || int_0 != 2)
					{
						_transformGroup = new TransformGroup();
						_transformGroup.Children.Add(new TranslateTransform());
						_transformGroup.Children.Add(new ScaleTransform());
						_markingShapesGeometry.Transform = TransformGroup;
					}
					if (!DrawingOffset.IsZero)
					{
						System.Windows.Point drawingPoint = DrawingOffset.DrawingPoint;
						_transformGroup.Children[0] = new TranslateTransform(drawingPoint.X, drawingPoint.Y);
					}
				}
				return _markingShapesGeometry;
			}
		}
		set
		{
			Application.Current.Dispatcher.EnsureUIThread(() =>
			{
				_markingShapesGeometry = value;
			});
		}
	}

	private TextMarkTool(TextMarkParameters textMarkParameters_0)
	{
		ShapeParam = textMarkParameters_0;
	}

	public static TextMarkTool GetTextmarkShape(TextMarkParameters textMarkParameters_0)
	{
		return new TextMarkTool(textMarkParameters_0);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		if (TextMarkToolParam == null || TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
		{
			return;
		}
		foreach (CloseShapeTool textMarkCloseShape in TextMarkToolParam.TextMarkCloseShapes)
		{
			textMarkCloseShape.RotateShape(degree, referencePoint);
			textMarkCloseShape.UpdateMeasurementsAndLocation();
		}
	}

	public override void Move(UnitPoint offSet)
	{
		if (TextMarkToolParam == null || TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
		{
			return;
		}
		foreach (CloseShapeTool textMarkCloseShape in TextMarkToolParam.TextMarkCloseShapes)
		{
			if (!offSet.IsEmpty)
			{
				textMarkCloseShape.Move(offSet);
			}
			textMarkCloseShape.UpdateMeasurementsAndLocation();
		}
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	public override EntityObject GetNetDXFEntity()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		IShapeParameter shapeParameter = ShapeParam.CloneParameter();
		return new TextMarkTool(shapeParameter as TextMarkParameters);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (MarkingShapesGeometry != null)
		{
			Display.DrawGeometry(MarkingShapesGeometry, CommonEnums.eDrawingColorType.MarkingColor, bool_2: false);
		}
	}

	public override string GetInfoAsString()
	{
		throw new NotImplementedException();
	}

	public override RectangleF GetRectangle()
	{
		return GetBoundingRectWOThreshold();
	}

	public override RectangleF GetBoundingRectWOThreshold()
	{
		RectangleF result = default;
		if (TextMarkToolParam != null && !TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
		{
			return RectangleHelper.GetBoundingRectangle(TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
		}
		return result;
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		throw new NotImplementedException();
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint GetCenterPoint()
	{
		throw new NotImplementedException();
	}

	public override Entity GetDXFEntity()
	{
		throw new NotImplementedException();
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint Minimum()
	{
		throw new NotImplementedException();
	}

	public override UnitPoint Maximum()
	{
		throw new NotImplementedException();
	}
}
