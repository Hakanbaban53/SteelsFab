using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract]
public class DimensionParameterV7 : IShapeParameter
{
	[ProtoMember(1)]
	private bool _FillDimensionText = true;

	[ProtoMember(6, AsReference = true)]
	private List<IDrawObject> dimensionObjects = new List<IDrawObject>();

	[ProtoMember(2)]
	public UnitPoint MousePoint { get; set; }

	[ProtoMember(3)]
	public string DimensionText { get; set; }

	[ProtoMember(4)]
	public CommonEnums.DimensionOwnerType DimensionOwnerType { get; set; }

	[ProtoMember(5, AsReference = true)]
	public List<DimensionOwnerDetail> DimensionOwnerDetails { get; set; }

	public override UnitPoint[] Points
	{
		get
		{
			return GetPoints();
		}
		set
		{
		}
	}

	public List<IDrawObject> DimensionObjects
	{
		get
		{
			return dimensionObjects;
		}
		set
		{
			dimensionObjects = value;
			SetDirty(isDirty: true);
		}
	}

	protected DimensionParameterV7()
	{
		DimensionOwnerType = CommonEnums.DimensionOwnerType.NoOwner;
	}

	public override void ChangeParameterOrder()
	{
	}

	public override void SetPoint(int pointToChange, UnitPoint point)
	{
	}

	public override void AddOffset(UnitPoint offset)
	{
		if (!MousePoint.IsEmpty)
		{
			MousePoint += offset;
		}
		if (!DimensionOwnerDetails.IsNullOrEmpty())
		{
			for (int i = 0; i < DimensionOwnerDetails.Count; i++)
			{
				DimensionOwnerDetail dimensionOwnerDetail = DimensionOwnerDetails[i];
				if (dimensionOwnerDetail == null || dimensionOwnerDetail.Points.IsNullOrEmpty())
				{
					continue;
				}
				for (int j = 0; j < dimensionOwnerDetail.Points.Count; j++)
				{
					UnitPoint unitPoint = dimensionOwnerDetail.Points[j];
					if (unitPoint.Point.IsEmpty)
					{
						unitPoint += offset;
					}
				}
			}
		}
		if (!DimensionObjects.IsNullOrEmpty())
		{
			for (int k = 0; k < DimensionObjects.Count; k++)
			{
				DimensionObjects[k].ShapeParam.AddOffset(offset);
			}
		}
	}

	public override IShapeParameter CloneParameter()
	{
		return null;
	}

	protected List<DimensionOwnerDetail> CloneDimensionOwnerDetails()
	{
		if (DimensionOwnerDetails.IsNullOrEmpty())
		{
			return null;
		}
		List<DimensionOwnerDetail> clonedDimensionOwnerDetails = new List<DimensionOwnerDetail>();
		DimensionOwnerDetails.ForEach((DimensionOwnerDetail x) =>
		{
			clonedDimensionOwnerDetails.Add(x.Clone());
		});
		return clonedDimensionOwnerDetails;
	}

	protected virtual List<IDrawObject> GetDimensionObjects()
	{
		return null;
	}

	protected List<UnitPoint> GetTargetPoints(IDrawObject targetParentObject, IDrawObject targetChildObject = null)
	{
		if (targetParentObject.ObjectType == CommonEnums.eShape.CAMShape)
		{
			switch (targetChildObject.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParameter = targetChildObject.ShapeParam as LineParameter;
				List<UnitPoint> list3 = new List<UnitPoint>();
				list3.Add(lineParameter.StartPoint);
				list3.Add(lineParameter.EndPoint);
				return list3;
			}
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			case CommonEnums.eShape.Polygon:
				if (targetChildObject != null && targetChildObject.ObjectType == CommonEnums.eShape.Line)
				{
					LineParameter lineParameter = targetChildObject.ShapeParam as LineParameter;
					List<UnitPoint> list2 = new List<UnitPoint>();
					list2.Add(lineParameter.StartPoint);
					list2.Add(lineParameter.EndPoint);
					return list2;
				}
				return null;
			case CommonEnums.eShape.Circle:
			case CommonEnums.eShape.Arc:
			case CommonEnums.eShape.Arc2:
			case CommonEnums.eShape.Arc3:
			case CommonEnums.eShape.Curve:
			{
				List<UnitPoint> list = new List<UnitPoint>();
				list.Add(ShapeHelper.smethod_88(targetChildObject));
				return list;
			}
			}
		}
		else
		{
			IDrawObject drawObject = ((targetChildObject == null) ? targetParentObject : targetChildObject);
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParameter2 = drawObject.ShapeParam as LineParameter;
				List<UnitPoint> list6 = new List<UnitPoint>();
				list6.Add(lineParameter2.StartPoint);
				list6.Add(lineParameter2.EndPoint);
				return list6;
			}
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			case CommonEnums.eShape.Polygon:
				if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line)
				{
					LineParameter lineParameter2 = drawObject.ShapeParam as LineParameter;
					List<UnitPoint> list5 = new List<UnitPoint>();
					list5.Add(lineParameter2.StartPoint);
					list5.Add(lineParameter2.EndPoint);
					return list5;
				}
				return null;
			case CommonEnums.eShape.Circle:
			case CommonEnums.eShape.Arc:
			case CommonEnums.eShape.Arc2:
			case CommonEnums.eShape.Arc3:
			case CommonEnums.eShape.Curve:
			{
				List<UnitPoint> list4 = new List<UnitPoint>();
				list4.Add(ShapeHelper.smethod_88(drawObject));
				return list4;
			}
			}
		}
		return null;
	}

	protected void SetDimensionOwnerType(IDrawObject ownerObject)
	{
		if (ownerObject != null && !DimensionOwnerDetails.IsNullOrEmpty())
		{
			int num = Enumerable.Count(DimensionOwnerDetails, (DimensionOwnerDetail x) => x.OwnerObject != null && x.OwnerObject != ownerObject);
			if (num == 0)
			{
				DimensionOwnerType = CommonEnums.DimensionOwnerType.SingleOwner;
			}
			else if (num > 0)
			{
				DimensionOwnerType = CommonEnums.DimensionOwnerType.MultipleOwner;
			}
		}
	}

	protected virtual string GetDimensionText(params UnitPoint[] targetPoints)
	{
		return string.Empty;
	}

	protected Rect GetDimensionTextBoundingBox(string dimensionText)
	{
		double dimensionTextSize = GetDimensionTextSize();
		FontFamily fontFamily = new FontFamily("Microsoft Sans Serif");
		FontStyle normal = FontStyles.Normal;
		FontWeight regular = FontWeights.Regular;
		FontStretch normal2 = FontStretches.Normal;
		Typeface typeface = new Typeface(fontFamily, normal, regular, normal2);
		double emSize = DipHelper.PtToDip(1.0);
		FormattedText formattedText = new FormattedText(dimensionText, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, emSize, Brushes.Yellow, 1.0);
		Geometry geometry = formattedText.BuildGeometry(new Point(0.0, 0.0));
		SkewTransform value = new SkewTransform(0.0, 0.0);
		double num = dimensionTextSize / geometry.Bounds.Height;
		ScaleTransform value2 = new ScaleTransform(1.0 * num, num);
		TransformGroup transformGroup = new TransformGroup();
		transformGroup.Children.Add(value);
		transformGroup.Children.Add(value2);
		geometry.Transform = transformGroup;
		PathGeometry flattenedPathGeometry = geometry.GetOutlinedPathGeometry().GetFlattenedPathGeometry();
		return flattenedPathGeometry.Bounds;
	}

	protected IDrawObject GetDimensionText(UnitPoint startPoint, string dimensionText)
	{
		TextParameter textParameter = new TextParameter(startPoint, dimensionText);
		textParameter.FillText = _FillDimensionText;
		textParameter.FontSize = GetDimensionTextSize();
		textParameter.TextWidth = 0.0;
		TextParameter shapeParam = textParameter;
		return ShapeFactory.CreateShape(CommonEnums.eShape.Text, shapeParam);
	}

	protected void SetDimensionTextAndFillMode()
	{
		TextParameter dimensionTextParameter = GetDimensionTextParameter(DimensionObjects);
		if (dimensionTextParameter != null)
		{
			dimensionTextParameter.FillText = _FillDimensionText;
			DimensionText = dimensionTextParameter.Text;
		}
	}

	protected void OrderPointsAccordingToYValues(ref UnitPoint targetPoint1, ref UnitPoint targetPoint2)
	{
		if (targetPoint1.YWhole > targetPoint2.YWhole)
		{
			UnitPoint unitPoint = targetPoint1;
			targetPoint1 = targetPoint2;
			targetPoint2 = unitPoint;
		}
	}

	protected double GetMinBirdgeLineLength()
	{
		return 10.0 * CommonConstants.MMScan;
	}

	protected double GetDimensionTailLineLength()
	{
		return 5.0 * CommonConstants.MMScan;
	}

	protected IDrawObject GetArrow(UnitPoint targetPoint, UnitPoint anotherPoint)
	{
		double double_ = 2.5 * CommonConstants.MMScan;
		double num = LineHelper.LineAngle(targetPoint, anotherPoint);
		UnitPoint item = HitUtil.LineEndpoint(targetPoint, ConversionHelper.DegressToRadians(num + 30.0), double_, bool_0: false);
		UnitPoint item2 = HitUtil.LineEndpoint(targetPoint, ConversionHelper.DegressToRadians(num - 30.0), double_, bool_0: false);
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(item);
		list.Add(targetPoint);
		list.Add(item2);
		list.Add(item);
		PolyLineTool polyLine = PolyLineTool.GetPolyLine(new PolyLineParameter(list));
		return CloseShapeTool.CreateCloseShapeFromDrawObject(polyLine);
	}

	public virtual void UpdateDimensionParameter(UnitPoint mousePoint)
	{
	}

	public virtual void MoveDimensionParameter(UnitPoint offset, bool moveForcefully)
	{
	}

	public virtual void MoveDimensionParameter(UnitPoint offset, List<DimensionOwnerDetail> participatedOwnerDetails)
	{
	}

	public virtual void RotateDimensionParameter(double degree, UnitPoint referencePoint)
	{
	}

	public virtual void RotateDimensionParameter(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
	{
	}

	public virtual void ScaleDimensionParameter(double xFactor, double yFactor)
	{
	}

	protected bool IsNullOrEmpty(DimensionOwnerDetail dimensionOwnerDetail)
	{
		return dimensionOwnerDetail?.Points.IsNullOrEmpty() ?? true;
	}

	private UnitPoint[] GetPoints()
	{
		if (DimensionOwnerDetails.IsNullOrEmpty())
		{
			return null;
		}
		List<UnitPoint> points = new List<UnitPoint>();
		DimensionOwnerDetails.ForEach((DimensionOwnerDetail x) =>
		{
			if (!x.Points.IsNullOrEmpty())
			{
				points.AddRange(x.Points);
			}
		});
		return points.ToArray();
	}

	private double GetDimensionTextSize()
	{
		double double_ = 10.0 * CommonConstants.MMScan;
		if (!ApplicationInfo.IsCad() && Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
		{
			double_ = 10.0 * CommonConstants.MMScan;
		}
		return DipHelper.PtToDip(double_);
	}

	private TextParameter GetDimensionTextParameter(List<IDrawObject> drawingObjects)
	{
		if (drawingObjects.IsNullOrEmpty())
		{
			return null;
		}
		IDrawObject drawObject = drawingObjects.FirstOrDefault((IDrawObject x) => x.ObjectType == CommonEnums.eShape.Text || x.ObjectType == CommonEnums.eShape.Insert);
		if (drawObject == null)
		{
			return null;
		}
		if (drawObject.ObjectType == CommonEnums.eShape.Text)
		{
			return drawObject.ShapeParam as TextParameter;
		}
		return GetDimensionTextParameter((drawObject.ShapeParam as InsertParameter).InsertObjects);
	}
}
