using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[TypeConverter(typeof(PropertyTypeConvertor))]
[ProtoContract(SkipConstructor = true)]
[Description("Expand to see the Text Parameters")]
public class MTextParameter : IShapeParameter
{
	[ProtoMember(1)]
	protected UnitPoint mFirstPoint;

	[ProtoMember(2)]
	protected UnitPoint mThirdPoint;

	[ProtoMember(3)]
	protected UnitPoint mSecondPoint;

	[ProtoMember(4)]
	protected UnitPoint mFourthPoint;

	[ProtoMember(5)]
	protected UnitPoint mMidPoint12;

	[ProtoMember(6)]
	protected UnitPoint mMidPoint23;

	[ProtoMember(7)]
	protected UnitPoint mMidPoint34;

	[ProtoMember(8)]
	protected UnitPoint mMidPoint41;

	[ProtoMember(9)]
	protected SteelsCAM.DrawingGeometry.PointF mScalePoint;

	[ProtoMember(10)]
	protected string mText;

	[ProtoMember(11)]
	protected double mAngle;

	[ProtoMember(12)]
	protected double mFontSize = 1.0;

	[ProtoMember(13)]
	protected System.Drawing.FontStyle mFontStyle;

	[ProtoMember(14)]
	protected Font mFont = new Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular);

	[ProtoMember(15, AsReference = true)]
	public List<IDrawObject> lstShapePolyLines = new List<IDrawObject>();

	[ProtoMember(16)]
	private UnitPoint PreviousPS = UnitPoint.Empty;

	[ProtoMember(17)]
	private UnitPoint PreviousPE = UnitPoint.Empty;

	[ProtoMember(18)]
	private UnitPoint PreviousPF = UnitPoint.Empty;

	[ProtoMember(19)]
	private UnitPoint PreviousPC = UnitPoint.Empty;

	[LocalizedDisplayName("FontStyle")]
	public System.Drawing.FontStyle FontStyle
	{
		get
		{
			return mFontStyle;
		}
		set
		{
			mFontStyle = value;
			mFont = new Font(mFont.FontFamily, (float)mFontSize, mFontStyle);
			SetDirty(isDirty: true);
		}
	}

	[LocalizedDisplayName("TextFont")]
	public Font TextFont
	{
		get
		{
			return mFont;
		}
		set
		{
			mFont = value;
			mFontSize = mFont.Size;
			mFontStyle = mFont.Style;
			CalculatePoints();
			SetDirty(isDirty: true);
		}
	}

	public UnitPoint FirstPoint
	{
		get
		{
			return mFirstPoint;
		}
		set
		{
			mFirstPoint = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public UnitPoint ThirdPoint
	{
		get
		{
			return mThirdPoint;
		}
		set
		{
			mThirdPoint = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public UnitPoint SecondPoint
	{
		get
		{
			return mSecondPoint;
		}
		set
		{
			mSecondPoint = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public UnitPoint FourthPoint
	{
		get
		{
			return mFourthPoint;
		}
		set
		{
			mFourthPoint = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public UnitPoint MidPoint12
	{
		get
		{
			return mMidPoint12;
		}
		set
		{
			mMidPoint12 = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public UnitPoint MidPoint23
	{
		get
		{
			return mMidPoint23;
		}
		set
		{
			mMidPoint23 = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public UnitPoint MidPoint34
	{
		get
		{
			return mMidPoint34;
		}
		set
		{
			mMidPoint34 = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public UnitPoint MidPoint41
	{
		get
		{
			return mMidPoint41;
		}
		set
		{
			mMidPoint41 = value;
			SetDirty(isDirty: true);
		}
	}

	[Browsable(false)]
	public SteelsCAM.DrawingGeometry.PointF ScalePoint
	{
		get
		{
			return mScalePoint;
		}
		set
		{
			mScalePoint = value;
			SetDirty(isDirty: true);
		}
	}

	[LocalizedDisplayName("Text")]
	public string Text
	{
		get
		{
			return mText;
		}
		set
		{
			mText = value;
			SetDirty(isDirty: true);
		}
	}

	[LocalizedDisplayName("Angle")]
	[ReadOnly(true)]
	public double Angle
	{
		get
		{
			return mAngle;
		}
		set
		{
			mAngle = value;
			SetDirty(isDirty: true);
		}
	}

	[LocalizedDisplayName("FontSize")]
	public double FontSize
	{
		get
		{
			return mFontSize;
		}
		set
		{
			mFontSize = value;
			if (mFontSize == 0.0)
			{
				mFontSize = 1.0;
			}
			TextFont = new Font(TextFont.FontFamily, (float)mFontSize, mFontStyle);
		}
	}

	[LocalizedDisplayName("Points")]
	public override UnitPoint[] Points
	{
		get
		{
			return new UnitPoint[4] { FirstPoint, SecondPoint, ThirdPoint, FourthPoint };
		}
		set
		{
			FirstPoint = value[0];
			SecondPoint = value[1];
			ThirdPoint = value[2];
			FourthPoint = value[3];
		}
	}

	public MTextParameter(UnitPoint P1)
	{
		FirstPoint = P1;
	}

	public MTextParameter(UnitPoint P1, string T1)
	{
		FirstPoint = P1;
		Text = T1;
	}

	public MTextParameter(UnitPoint P1, UnitPoint P2, UnitPoint P3, UnitPoint P4, string T1, double F1, double A1, SteelsCAM.DrawingGeometry.PointF S1)
	{
		FourthPoint = P1;
		Text = T1;
		FontSize = F1;
		double fontSize = FontSize;
		FormattedText formattedText = new FormattedText(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(TextFont.FontFamily.Name), fontSize, System.Windows.Media.Brushes.Yellow, 1.0);
		UnitPoint unitPoint = new UnitPoint(FourthPoint);
		Geometry geometry = formattedText.BuildGeometry(new System.Windows.Point(unitPoint.X, unitPoint.Y));
		PathGeometry flattenedPathGeometry = geometry.GetFlattenedPathGeometry();
		Rect bounds = flattenedPathGeometry.Bounds;
		SecondPoint = new UnitPoint(bounds.Right, bounds.Top + bounds.Height);
		ThirdPoint = new UnitPoint(bounds.Right, bounds.Top);
		FirstPoint = new UnitPoint(bounds.Left, bounds.Top + bounds.Height);
		Angle = A1;
		ScalePoint = S1;
		CalculatePoints();
	}

	public MTextParameter(MTextParameter P)
		: this(P.FirstPoint, P.SecondPoint, P.ThirdPoint, P.FourthPoint, P.Text, P.FontSize, P.Angle, P.ScalePoint)
	{
	}

	[ProtoAfterDeserialization]
	private void OnProtoDeserialized()
	{
		if (lstShapePolyLines == null)
		{
			lstShapePolyLines = new List<IDrawObject>();
		}
	}

	private void SetPointInternal(ref UnitPoint PointToChange, ref UnitPoint LineReferencePoint, ref UnitPoint Point1, ref UnitPoint Point2, ref UnitPoint PreviousP1, ref UnitPoint PreviousP2, UnitPoint NewPointToAssign)
	{
		if (LineReferencePoint == Point2 && PreviousP2 != UnitPoint.Empty)
		{
			Point2 = new UnitPoint(PreviousP2.Point);
		}
		if (LineReferencePoint == Point1 && PreviousP1 != UnitPoint.Empty)
		{
			Point1 = new UnitPoint(PreviousP1.Point);
		}
		Point1 = LineHelper.NearestPointOnLine(LineReferencePoint, Point1, NewPointToAssign, bool_0: true);
		Point2 = LineHelper.NearestPointOnLine(LineReferencePoint, Point2, NewPointToAssign, bool_0: true);
		PointToChange = NewPointToAssign;
		if (LineReferencePoint != Point2)
		{
			PreviousP2 = new UnitPoint(Point2.Point);
		}
		if (LineReferencePoint != Point1)
		{
			PreviousP1 = new UnitPoint(Point1.Point);
		}
		CalculatePoints();
	}

	public override void SetPoint(int pointtochange, UnitPoint point)
	{
		if (pointtochange == 0)
		{
			SetPointInternal(ref mFirstPoint, ref mThirdPoint, ref mSecondPoint, ref mFourthPoint, ref PreviousPF, ref PreviousPC, point);
		}
		switch (pointtochange)
		{
		case 1:
			ThirdPoint = new UnitPoint(point.X, point.Y);
			SecondPoint = new UnitPoint(ThirdPoint.X, FirstPoint.Y);
			FourthPoint = new UnitPoint(FirstPoint.X, ThirdPoint.Y);
			FontSize = PointHelper.Distance(ThirdPoint, FirstPoint);
			if (FontSize == 0.0)
			{
				FontSize = 1.0;
			}
			TextFont = new Font(TextFont.FontFamily, (float)FontSize);
			PreviousPS = FirstPoint;
			PreviousPF = SecondPoint;
			PreviousPE = ThirdPoint;
			PreviousPC = FourthPoint;
			break;
		case 2:
			SetPointInternal(ref mThirdPoint, ref mFirstPoint, ref mSecondPoint, ref mFourthPoint, ref PreviousPF, ref PreviousPC, point);
			break;
		case 3:
			SetPointInternal(ref mFourthPoint, ref mSecondPoint, ref mThirdPoint, ref mFirstPoint, ref PreviousPE, ref PreviousPS, point);
			break;
		case 4:
			SetPointInternal(ref mSecondPoint, ref mFourthPoint, ref mThirdPoint, ref mFirstPoint, ref PreviousPE, ref PreviousPS, point);
			break;
		}
		SetDirty(isDirty: true);
	}

	public override void AddOffset(UnitPoint offset)
	{
		FirstPoint += offset;
		ThirdPoint += offset;
		SecondPoint += offset;
		FourthPoint += offset;
		MidPoint12 += offset;
		MidPoint23 += offset;
		MidPoint34 += offset;
		MidPoint41 += offset;
		lstShapePolyLines.ForEach((IDrawObject polyLine) =>
		{
			polyLine.Move(offset);
		});
	}

	public override IShapeParameter CloneParameter()
	{
		MTextParameter mTextParameter = new MTextParameter(this);
		CloneExtraPropertiesTo(mTextParameter);
		return mTextParameter;
	}

	public override void ChangeParameterOrder()
	{
	}

	public void CalculatePoints()
	{
		lstShapePolyLines.Clear();
		double fontSize = FontSize;
		FormattedText formattedText = new FormattedText(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(TextFont.FontFamily.Name), fontSize, System.Windows.Media.Brushes.Yellow, 1.0);
		UnitPoint unitPoint = new UnitPoint(FirstPoint.Point);
		Geometry geometry = formattedText.BuildGeometry(new System.Windows.Point(unitPoint.X, unitPoint.Y));
		PathGeometry flattenedPathGeometry = geometry.GetOutlinedPathGeometry().GetFlattenedPathGeometry();
		Rect bounds = flattenedPathGeometry.Bounds;
		UnitPoint unitPoint2 = FirstPoint - new UnitPoint(bounds.X, 0.0 - bounds.Y);
		flattenedPathGeometry.Transform = new TranslateTransform(unitPoint2.XWhole, 0.0 - unitPoint2.YWhole);
		flattenedPathGeometry = flattenedPathGeometry.GetFlattenedPathGeometry();
		bounds = flattenedPathGeometry.Bounds;
		UnitPoint referencePoint = new UnitPoint(bounds.Left + bounds.Width / 2.0, bounds.Top + bounds.Height / 2.0);
		SecondPoint = new UnitPoint(bounds.Right, 0.0 - bounds.Top);
		ThirdPoint = new UnitPoint(bounds.Right, 0.0 - bounds.Bottom);
		FourthPoint = new UnitPoint(bounds.Left, 0.0 - bounds.Bottom);
		UnitPoint item = UnitPoint.Empty;
		foreach (PathFigure figure in flattenedPathGeometry.Figures)
		{
			PathSegmentCollection segments = figure.Segments;
			if (item.IsEmpty)
			{
				item = new UnitPoint(figure.StartPoint.X, 0.0 - figure.StartPoint.Y);
			}
			foreach (PathSegment item3 in segments)
			{
				if (item3 is PolyLineSegment)
				{
					PointCollection points = ((PolyLineSegment)item3).Points;
					List<UnitPoint> list = new List<UnitPoint>();
					list.Add(item);
					for (int i = 0; i < points.Count; i++)
					{
						UnitPoint item2 = new UnitPoint(points[i].X, 0.0 - points[i].Y);
						list.Add(item2);
					}
					IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list.ToArray()));
					if (Angle > 0.0)
					{
						drawObject.RotateShape(Angle, referencePoint);
					}
					drawObject.ShowNodePoint = false;
					lstShapePolyLines.Add(drawObject);
					item = list[list.Count - 1];
				}
				else
				{
					Common.ShowMessage(string.Concat("Segment: ", item3, " is not implemented please contact Software Vender"));
				}
			}
			item = UnitPoint.Empty;
		}
	}

	protected override void DisposeInternal(bool disposing)
	{
		if (mFont != null)
		{
			mFont.Dispose();
		}
		base.DisposeInternal(disposing);
	}
}
