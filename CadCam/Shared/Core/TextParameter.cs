using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using Avalonia.Skia;
using SkiaSharp;
using Matrix = Avalonia.Matrix;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Controls.RulerControl;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    [Description("Expand to see the Text Parameters")]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    public class TextParameter : IShapeParameter
    {
        [ProtoMember(1)]
        private UnitPoint mFirstPoint;

        [ProtoMember(2)]
        private UnitPoint mThirdPoint;

        [ProtoMember(3)]
        private UnitPoint mSecondPoint;

        [ProtoMember(4)]
        private UnitPoint mFourthPoint;

        [ProtoMember(5)]
        private UnitPoint mMidPoint12;

        [ProtoMember(6)]
        private UnitPoint mMidPoint23;

        [ProtoMember(7)]
        private UnitPoint mMidPoint34;

        [ProtoMember(8)]
        private UnitPoint mMidPoint41;

        [ProtoMember(9)]
        private DrawingGeometry.PointF mScalePoint;

        [ProtoMember(10)]
        private string mText;

        [ProtoMember(11)]
        private double mAngle;

        [ProtoMember(12)]
        private double mObliqueAngle;

        [ProtoMember(13)]
        private double mFontSize = 1.0;

        [ProtoMember(14)]
        private double mTextWidth;

        [ProtoMember(15)]
        private double mXScaleFactor = 1.0;

        [ProtoMember(16)]
        [OptionalField]
        private CadFontStyle cadFontStyle;

        [ProtoMember(17)]
        [OptionalField]
        private CadFont cadFont = new(CadFont.DefaultFamily, 10f, CadFontStyle.Regular);

        [ProtoMember(18, AsReference = true)]
        public List<IDrawObject> lstShapePolyLines = new();

        [ProtoMember(20)]
        private UnitPoint PreviousPS = UnitPoint.Empty;

        [ProtoMember(21)]
        private UnitPoint PreviousPE = UnitPoint.Empty;

        [ProtoMember(22)]
        private UnitPoint PreviousPF = UnitPoint.Empty;

        [ProtoMember(23)]
        private UnitPoint PreviousPC = UnitPoint.Empty;

        [ProtoMember(24)]
        private bool isManualTextWidth;

        [Browsable(false)]
        [ProtoMember(19)]
        public bool FillText { get; set; }

        [Browsable(false)]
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
        public DrawingGeometry.PointF ScalePoint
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
                CalculatePoints();
                SetDirty(isDirty: true);
            }
        }

        [ReadOnly(true)]
        [LocalizedDisplayName("Angle")]
        [Browsable(false)]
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

        public double ObliqueAngle
        {
            get
            {
                return mObliqueAngle;
            }
            set
            {
                mObliqueAngle = value;
                SetDirty(isDirty: true);
            }
        }

        public double XScaleFactor
        {
            get
            {
                return mXScaleFactor;
            }
            set
            {
                if (value > 0.0)
                {
                    mXScaleFactor = value;
                    SetDirty(isDirty: true);
                }
            }
        }

        public double TextWidth
        {
            get
            {
                return mTextWidth;
            }
            set
            {
                mTextWidth = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("TEXT_STYLE")]
        public CadFontStyle FontStyle
        {
            get
            {
                return cadFontStyle;
            }
            set
            {
                cadFontStyle = value;
                cadFont = new CadFont(cadFont.FamilyName, (float)mFontSize, cadFontStyle);
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("TextFont")]
        public CadFont TextFont
        {
            get
            {
                return cadFont;
            }
            set
            {
                cadFont = value;
                mFontSize = cadFont.Size;
                cadFontStyle = cadFont.Style;
                CalculatePoints();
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
                if (!(value <= 0.0))
                {
                    mFontSize = value;
                    if (mFontSize == 0.0)
                    {
                        mFontSize = 1.0;
                    }
                    TextFont = new CadFont(cadFont.FamilyName, (float)mFontSize, cadFontStyle);
                }
            }
        }

        [LocalizedDisplayName("Points")]
        [Browsable(false)]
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

        public TextParameter(UnitPoint P1)
        {
            FirstPoint = P1;
        }

        public TextParameter(UnitPoint P1, string T1)
        {
            FirstPoint = P1;
            Text = T1;
        }

        public TextParameter(UnitPoint P1, string T1, double rotationAngle, double obliqueAngle, CadFont font, CadFontStyle fontStyle, double fontSize, double textWidth, double xScaleFactor)
        {
            mAngle = rotationAngle;
            mObliqueAngle = obliqueAngle;
            mFirstPoint = P1;
            cadFont = font;
            cadFontStyle = fontStyle;
            mFontSize = fontSize;
            mTextWidth = textWidth;
            isManualTextWidth = textWidth > 0.0;
            if (xScaleFactor > 0.0)
            {
                mXScaleFactor = xScaleFactor;
            }
            Text = T1;
        }

        public TextParameter(UnitPoint P1, UnitPoint P2, UnitPoint P3, UnitPoint P4, string textToDraw, double textHeight, double textWidth, double xScaleFactor, double rotationAngle, double obliqueAngle, DrawingGeometry.PointF S1, CadFont font, CadFontStyle fontStyle)
        {
            mFirstPoint = P1;
            mText = textToDraw;
            mFontSize = textHeight;
            cadFontStyle = fontStyle;
            cadFont = font;
            mAngle = rotationAngle;
            mScalePoint = S1;
            mObliqueAngle = obliqueAngle;
            mTextWidth = textWidth;
            isManualTextWidth = textWidth > 0.0;
            if (xScaleFactor > 0.0)
            {
                mXScaleFactor = xScaleFactor;
            }
            CalculatePoints();
        }

        public TextParameter(TextParameter P)
        {
            FillText = P.FillText;
            mFirstPoint = P.FirstPoint;
            mText = P.Text;
            mFontSize = P.FontSize;
            cadFontStyle = P.FontStyle;
            cadFont = P.TextFont;
            mAngle = P.Angle;
            mScalePoint = P.ScalePoint;
            mObliqueAngle = P.ObliqueAngle;
            mTextWidth = P.TextWidth;
            isManualTextWidth = P.TextWidth > 0.0;
            lstShapePolyLines = P.lstShapePolyLines.Select((IDrawObject x) => x.Clone()).ToList();
            mSecondPoint = P.SecondPoint;
            mThirdPoint = P.ThirdPoint;
            mFourthPoint = P.FourthPoint;
        }

        // These fields are read only by the old binary drawing importer.
        [OptionalField]
        private LegacyDrawingFont mFont;

        [OptionalField]
        private CadFontStyle mFontStyle;

        [ProtoAfterDeserialization]
        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (mFont is { } legacyFont)
            {
                cadFont = legacyFont.Font;
                cadFontStyle = mFontStyle;
                mFont = null;
            }
            cadFont ??= new CadFont(CadFont.DefaultFamily, (float)mFontSize, cadFontStyle);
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
                    TextFont = new CadFont(cadFont.FamilyName, (float)mFontSize, cadFontStyle);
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
            TextParameter textParameter = new(this);
            CloneExtraPropertiesTo(textParameter);
            return textParameter;
        }

        public override void ChangeParameterOrder()
        {
        }

        public void CalculatePoints()
        {
            if (string.IsNullOrEmpty(Text))
            {
                return;
            }
            lstShapePolyLines.Clear();
            if (FirstPoint.IsNaN)
            {
                return;
            }

            double emSize = DipHelper.PtToDip(1.0);
            using SKPath outline = TextHelper.GetOutline(Text, TextFont.FamilyName, emSize, FontStyle);
            if (outline.IsEmpty || outline.TightBounds.Height <= 0)
            {
                return;
            }

            double scale = FontSize / outline.TightBounds.Height;
            Matrix skew = Matrix.CreateSkew(ConversionHelper.DegressToRadians(-ObliqueAngle), 0);
            Matrix transform = skew * Matrix.CreateScale(XScaleFactor * scale, scale);
            using SKPath measured = new(outline);
            measured.Transform(transform.ToSKMatrix());
            SKRect bounds = measured.TightBounds;
            double width = ((double)bounds.Width).RoundToThreePrecision();
            if (isManualTextWidth && TextWidth > 0.0 && TextWidth != width)
            {
                using SKPath unscaledWidth = new(outline);
                unscaledWidth.Transform((skew * Matrix.CreateScale(1, scale)).ToSKMatrix());
                double baseWidth = ((double)unscaledWidth.TightBounds.Width).RoundToThreePrecision();
                if (baseWidth > 0)
                {
                    XScaleFactor = TextWidth / baseWidth;
                    transform = skew * Matrix.CreateScale(XScaleFactor, scale);
                    using SKPath adjusted = new(outline);
                    adjusted.Transform(transform.ToSKMatrix());
                    bounds = adjusted.TightBounds;
                }
            }
            else
            {
                TextWidth = width;
            }

            UnitPoint firstPoint = FirstPoint;
            transform *= Matrix.CreateTranslation(firstPoint.XWhole - bounds.Left, -firstPoint.YWhole - bounds.Top);
            SecondPoint = new UnitPoint(firstPoint.XWhole + bounds.Width, firstPoint.YWhole);
            ThirdPoint = new UnitPoint(firstPoint.XWhole + bounds.Width, firstPoint.YWhole - bounds.Height);
            FourthPoint = new UnitPoint(firstPoint.XWhole, firstPoint.YWhole - bounds.Height);
            foreach (List<Avalonia.Point> contour in TextHelper.FlattenOutline(outline, transform))
            {
                UnitPoint[] points = contour.Select(point => new UnitPoint(point.X, -point.Y)).ToArray();
                IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(points));
                if (Angle != 0.0)
                {
                    drawObject.RotateShape(Angle, firstPoint);
                }

                drawObject.ShowNodePoint = false;
                lstShapePolyLines.Add(drawObject);
            }
            if (Angle != 0.0)
            {
                FirstPoint = PointHelper.GetRotatedPoint(FirstPoint, firstPoint, Angle);
                SecondPoint = PointHelper.GetRotatedPoint(SecondPoint, firstPoint, Angle);
                ThirdPoint = PointHelper.GetRotatedPoint(ThirdPoint, firstPoint, Angle);
                FourthPoint = PointHelper.GetRotatedPoint(FourthPoint, firstPoint, Angle);
            }
        }

        public void ShiftFirstPointToFourthPoint()
        {
            LineTool line = LineTool.GetLine(new LineParameter(FirstPoint, FourthPoint));
            double num = PointHelper.Distance(line.LineParam.StartPoint, line.LineParam.EndPoint);
            FirstPoint = CircleHelper.PointOnCircleAtAngle(FirstPoint, 0.0 - num, line.LineParam.Angle);
            CalculatePoints();
        }
    }
}
