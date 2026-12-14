using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract]
// This parameter is part of the original CCA dimension contract.
public class DimensionParameter : IShapeParameter
{
	[ProtoMember(1)]
	private double ArrowLength;

	[ProtoMember(2)]
	private double HalfArrowLength;

	[ProtoMember(3)]
	private double TextFontSize;

	[ProtoMember(4)]
	private double ArrowAngle;

	[ProtoMember(5)]
	private double ConnectingLineMinLength;

	[ProtoMember(17, AsReference = true)]
	public List<string> AssociatedIDrawObjects;

	[ProtoMember(6)]
	public UnitPoint DimensionReferencePoint1 { get; set; }

	[ProtoMember(7)]
	public UnitPoint DimensionReferencePoint2 { get; set; }

	[ProtoMember(8, AsReference = true)]
	public List<IDrawObject> DimensionObjects { get; set; }

	[ProtoMember(9)]
	public CommonEnums.DimensionType DimensionType { get; set; }

	[ProtoMember(10)]
	public UnitPoint DimensionLocationPoint { get; set; }

	[ProtoMember(11)]
	public string DimensionText { get; set; }

	[ProtoMember(12, AsReference = true)]
	public IDrawObject Object1 { get; set; }

	[ProtoMember(13, AsReference = true)]
	public IDrawObject Object2 { get; set; }

	[ProtoMember(14, AsReference = true)]
	public LineTool ReferencedLine1 { get; set; }

	[ProtoMember(15, AsReference = true)]
	public LineTool ReferencedLine2 { get; set; }

	[ProtoMember(16)]
	public UnitPoint ArcCenterPoint { get; set; }

	public override UnitPoint[] Points
	{
		get
		{
			return new UnitPoint[3] { DimensionReferencePoint1, DimensionLocationPoint, DimensionReferencePoint2 };
		}
		set
		{
		}
	}

	public override bool HasEmptyPoint => false;

	public DimensionParameter()
	{
		ArrowLength = 2.5;
		HalfArrowLength = 2.5;
		TextFontSize = 10.0;
		ArrowAngle = 30.0;
		ConnectingLineMinLength = 10.0;
		AssociatedIDrawObjects = new List<string>();
		ArrowLength = 2.5 * CommonConstants.MMScan;
		HalfArrowLength = ArrowLength / 2.0;
		TextFontSize = 10.0 * CommonConstants.MMScan;
	}

	public DimensionParameter(UnitPoint dimensionReferencePoint1, UnitPoint dimensionReferencePoint2, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType, List<IDrawObject> dimensionObjects, string dimensionText)
		: this()
	{
		Action<IDrawObject> action = null;
		DimensionReferencePoint1 = dimensionReferencePoint1;
		DimensionReferencePoint2 = dimensionReferencePoint2;
		DimensionLocationPoint = dimensionLocationPoint;
		DimensionObjects = new List<IDrawObject>();
		action = (IDrawObject s) =>
		{
			DimensionObjects.Add(s.Clone());
		};
		dimensionObjects.ForEach(action);
		DimensionType = dimensionType;
		DimensionText = dimensionText;
		if (DimensionObjects.Count == 0)
		{
			DimensionObjects = GetDimensionObjects();
		}
	}

	public DimensionParameter(UnitPoint dimensionReferencePoint1, UnitPoint dimensionReferencePoint2, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
		: this()
	{
		DimensionReferencePoint1 = dimensionReferencePoint1;
		DimensionReferencePoint2 = dimensionReferencePoint2;
		DimensionLocationPoint = dimensionLocationPoint;
		DimensionType = dimensionType;
		DimensionObjects = GetDimensionObjects();
		DimensionText = GetDimensionValue(dimensionReferencePoint1, dimensionReferencePoint2, dimensionType);
	}

	[Obsolete("Not in use now", true)]
	public DimensionParameter(DimensionParameter dimensionParameter, bool AngularDimension = true)
		: this(dimensionParameter.Object1, dimensionParameter.Object2, dimensionParameter.DimensionLocationPoint, dimensionParameter.DimensionType, dimensionParameter.DimensionObjects, dimensionParameter.DimensionText)
	{
	}

	public DimensionParameter(IDrawObject object1, IDrawObject object2, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
		: this()
	{
		Object1 = object1;
		Object2 = object2;
		DimensionLocationPoint = dimensionLocationPoint;
		DimensionType = dimensionType;
		DimensionObjects = GetDimensionObjects();
		DimensionText = string.Empty;
	}

	public DimensionParameter(IDrawObject object1, IDrawObject object2, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType, List<IDrawObject> dimensionObjects, string dimensionText)
		: this()
	{
		Action<IDrawObject> action = null;
		Object1 = object1;
		Object2 = object2;
		DimensionLocationPoint = dimensionLocationPoint;
		DimensionObjects = new List<IDrawObject>();
		action = (IDrawObject s) =>
		{
			DimensionObjects.Add(s.Clone());
		};
		dimensionObjects.ForEach(action);
		DimensionType = dimensionType;
		DimensionText = dimensionText;
		if (DimensionObjects.Count == 0)
		{
			DimensionObjects = GetDimensionObjects();
		}
	}

	public DimensionParameter(IDrawObject object1, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType)
		: this()
	{
		Object1 = object1;
		DimensionLocationPoint = dimensionLocationPoint;
		DimensionType = dimensionType;
		DimensionObjects = GetDimensionObjects();
		DimensionText = string.Empty;
	}

	public DimensionParameter(IDrawObject object1, UnitPoint dimensionLocationPoint, CommonEnums.DimensionType dimensionType, List<IDrawObject> dimensionObjects, string dimensionText)
		: this()
	{
		Object1 = object1;
		DimensionLocationPoint = dimensionLocationPoint;
		DimensionObjects = new List<IDrawObject>();
		if (dimensionObjects.Count > 0 && dimensionObjects[0] == null)
		{
			dimensionObjects.Clear();
		}
		dimensionObjects.ForEach((IDrawObject s) =>
		{
			DimensionObjects.Add(s.Clone());
		});
		DimensionType = dimensionType;
		DimensionText = dimensionText;
		if (DimensionObjects.Count == 0)
		{
			DimensionObjects = GetDimensionObjects();
		}
		if (DimensionObjects.Count > 0 && DimensionObjects[0] == null)
		{
			DimensionObjects.Clear();
		}
	}

	public DimensionParameter(DimensionParameter dimensionParameter)
		: this(dimensionParameter.DimensionReferencePoint1, dimensionParameter.DimensionReferencePoint2, dimensionParameter.DimensionLocationPoint, dimensionParameter.DimensionType, dimensionParameter.DimensionObjects, dimensionParameter.DimensionText)
	{
	}

	public override void ChangeParameterOrder()
	{
		throw new NotImplementedException();
	}

	public override void SetPoint(int pointToChange, UnitPoint point)
	{
	}

	public override void AddOffset(UnitPoint offset)
	{
		DimensionReferencePoint1 += offset;
		DimensionReferencePoint2 += offset;
		DimensionLocationPoint += offset;
		DimensionObjects.ForEach((IDrawObject drawing) =>
		{
			drawing.ShapeParam.AddOffset(offset);
		});
	}

	public override IShapeParameter CloneParameter()
	{
		DimensionParameter dimensionParameter = new DimensionParameter(DimensionReferencePoint1, DimensionReferencePoint2, DimensionLocationPoint, DimensionType, DimensionObjects, DimensionText);
		CloneExtraPropertiesTo(dimensionParameter);
		return dimensionParameter;
	}

	private static string GetDimensionValue(UnitPoint p1, UnitPoint p2, CommonEnums.DimensionType dimensionType)
	{
		double num = 0.0;
		switch (dimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
			num = Math.Round(Math.Abs(p1.XWhole - p2.XWhole), 4);
			break;
		case CommonEnums.DimensionType.Vertical:
			num = Math.Round(Math.Abs(p1.YWhole - p2.YWhole), 4);
			break;
		case CommonEnums.DimensionType.Align:
			num = Math.Round(Math.Abs(PointHelper.Distance(p1, p2)), 4);
			break;
		}
		return num.ToString();
	}

	private List<IDrawObject> GetDimensionObjects()
	{
		List<IDrawObject> result = new List<IDrawObject>();
		UnitPoint dimensionReferencePoint = DimensionReferencePoint1;
		UnitPoint dimensionReferencePoint2 = DimensionReferencePoint2;
		IDrawObject @object = Object1;
		IDrawObject object2 = Object2;
		UnitPoint dimensionLocationPoint = DimensionLocationPoint;
		switch (DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
			result = HorizontalDimensionHelper.GetDimensionObjects(dimensionReferencePoint, dimensionReferencePoint2, dimensionLocationPoint, DimensionType);
			break;
		case CommonEnums.DimensionType.Vertical:
			result = VerticalDimensionHelper.GetDimensionObjects(dimensionReferencePoint, dimensionReferencePoint2, dimensionLocationPoint, DimensionType);
			break;
		case CommonEnums.DimensionType.Align:
			result = PolarDimensionHelper.GetDimensionObjects(dimensionReferencePoint, dimensionReferencePoint2, dimensionLocationPoint, DimensionType);
			break;
		case CommonEnums.DimensionType.Angular:
			result = AngularDimensionHelper.GetDimensionObjects(@object, object2, dimensionLocationPoint, DimensionType, this);
			break;
		case CommonEnums.DimensionType.Diameter:
			result = DiameterDimensionHelper.GetDimensionObjects(@object, dimensionLocationPoint, DimensionType);
			break;
		}
		return result;
	}

	private UnitPoint GetDimensionLineEP(UnitPoint referencePoint, UnitPoint mousePoint, double angleR, double dimensionLineDistance)
	{
		UnitPoint result = UnitPoint.Null;
		switch (DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
			result = new UnitPoint(referencePoint.X, mousePoint.Y);
			break;
		case CommonEnums.DimensionType.Vertical:
			result = new UnitPoint(mousePoint.X, referencePoint.Y);
			break;
		case CommonEnums.DimensionType.Align:
			result = HitUtil.LineEndpoint(referencePoint, angleR, dimensionLineDistance, bool_0: false);
			break;
		}
		return result;
	}

	private bool method_0(LineTool lineTool_0, UnitPoint unitPoint_0)
	{
		double num = ((lineTool_0.LineParam.Angle > 90.0) ? (0.0 - (lineTool_0.LineParam.Angle - 90.0)) : (90.0 - lineTool_0.LineParam.Angle));
		UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
		lineTool_0.RotateShape(num, startPoint);
		unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, startPoint, num);
		if (!(unitPoint_0.XWhole > startPoint.XWhole))
		{
			return false;
		}
		return true;
	}

	private double GetDimensionLineDistance(UnitPoint mousePoint, UnitPoint referencePoint, double referenceLineAngle)
	{
		LineTool line = LineTool.GetLine(new LineParameter(referencePoint, mousePoint));
		double double_ = referenceLineAngle - line.LineParam.Angle;
		double value = line.LineParam.Length * Math.Sin(ConversionHelper.DegressToRadians(double_));
		return Math.Abs(value);
	}

	public Rect GetTextBoundingBox(string text, double fontSize)
	{
		FontFamily fontFamily = new FontFamily("Microsoft Sans Serif");
		FontStyle normal = FontStyles.Normal;
		FontWeight regular = FontWeights.Regular;
		FontStretch normal2 = FontStretches.Normal;
		Typeface typeface = new Typeface(fontFamily, normal, regular, normal2);
		// Measure the drawing text at the system DPI, as the legacy constructor did.
		double pixelsPerDip = (float)VisualTreeHelper.GetDpi(new DrawingVisual()).PixelsPerDip;
		FormattedText formattedText = new FormattedText(text, CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, typeface, 1.0, Brushes.Yellow, pixelsPerDip);
		fontSize /= formattedText.Extent;
		FormattedText formattedText2 = new FormattedText(text, CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, typeface, fontSize, Brushes.Yellow, pixelsPerDip);
		Geometry geometry = formattedText2.BuildGeometry(new Point(0.0, 0.0));
		PathGeometry flattenedPathGeometry = geometry.GetOutlinedPathGeometry().GetFlattenedPathGeometry();
		return flattenedPathGeometry.Bounds;
	}
}
