using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using Avalonia;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;
using SkiaSharp;

namespace SteelsCAM.CadCam
{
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
        protected DrawingGeometry.PointF mScalePoint;

        [ProtoMember(10)]
        protected string mText;

        [ProtoMember(11)]
        protected double mAngle;

        [ProtoMember(12)]
        protected double mFontSize = 1.0;

        [ProtoMember(13)]
        [OptionalField]
        protected CadFontStyle cadFontStyle;

        [ProtoMember(14)]
        [OptionalField]
        protected CadFont cadFont = new(CadFont.DefaultFamily, 10f, CadFontStyle.Regular);

        [ProtoMember(15, AsReference = true)]
        public List<IDrawObject> lstShapePolyLines = new();

        [ProtoMember(16)]
        private UnitPoint PreviousPS = UnitPoint.Empty;

        [ProtoMember(17)]
        private UnitPoint PreviousPE = UnitPoint.Empty;

        [ProtoMember(18)]
        private UnitPoint PreviousPF = UnitPoint.Empty;

        [ProtoMember(19)]
        private UnitPoint PreviousPC = UnitPoint.Empty;

        [field: OptionalField]
        [ProtoMember(20)]
        internal bool ContainsDxfFormatting { get; set; }

        [LocalizedDisplayName("FontStyle")]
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
                TextFont = new CadFont(TextFont.FamilyName, (float)mFontSize, cadFontStyle);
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

        public MTextParameter(UnitPoint P1, UnitPoint P2, UnitPoint P3, UnitPoint P4, string T1, double F1, double A1, DrawingGeometry.PointF S1)
        {
            FourthPoint = P1;
            Text = T1;
            FontSize = F1;
            using SKPath outline = TextHelper.GetOutline(Text, TextFont.FamilyName, FontSize, CadFontStyle.Regular);
            SKRect bounds = outline.TightBounds;
            SecondPoint = new UnitPoint(FourthPoint.XWhole + bounds.Right, FourthPoint.YWhole + bounds.Bottom);
            ThirdPoint = new UnitPoint(FourthPoint.XWhole + bounds.Right, FourthPoint.YWhole + bounds.Top);
            FirstPoint = new UnitPoint(FourthPoint.XWhole + bounds.Left, FourthPoint.YWhole + bounds.Bottom);
            Angle = A1;
            ScalePoint = S1;
            CalculatePoints();
        }

        public MTextParameter(MTextParameter source)
        {
            Points = source.Points;
            MidPoint12 = source.MidPoint12;
            MidPoint23 = source.MidPoint23;
            MidPoint34 = source.MidPoint34;
            MidPoint41 = source.MidPoint41;
            mText = source.mText;
            mAngle = source.mAngle;
            mFontSize = source.mFontSize;
            cadFont = source.cadFont;
            cadFontStyle = source.cadFontStyle;
            mScalePoint = source.mScalePoint;
            ContainsDxfFormatting = source.ContainsDxfFormatting;
            lstShapePolyLines = source.lstShapePolyLines.Select(outline => outline.Clone()).ToList();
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
                    TextFont = new CadFont(TextFont.FamilyName, (float)FontSize);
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
            MTextParameter mTextParameter = new(this);
            CloneExtraPropertiesTo(mTextParameter);
            return mTextParameter;
        }

        public override void ChangeParameterOrder()
        {
        }

        public void CalculatePoints()
        {
            lstShapePolyLines.Clear();
            if (FirstPoint.IsNaN)
            {
                return;
            }

            using SKPath outline = TextHelper.GetOutline(Text, TextFont.FamilyName, FontSize, CadFontStyle.Regular);
            if (outline.IsEmpty)
            {
                return;
            }

            SKRect bounds = outline.TightBounds;
            double left = FirstPoint.XWhole;
            double top = FirstPoint.YWhole;
            Matrix transform = Matrix.CreateTranslation(left - bounds.Left, -top - bounds.Top);
            UnitPoint referencePoint = FirstPoint;
            SecondPoint = PointHelper.GetRotatedPoint(new UnitPoint(left + bounds.Width, top), referencePoint, Angle);
            ThirdPoint = PointHelper.GetRotatedPoint(new UnitPoint(left + bounds.Width, top - bounds.Height), referencePoint, Angle);
            FourthPoint = PointHelper.GetRotatedPoint(new UnitPoint(left, top - bounds.Height), referencePoint, Angle);
            foreach (List<Point> contour in TextHelper.FlattenOutline(outline, transform))
            {
                UnitPoint[] points = contour.Select(point => new UnitPoint(point.X, -point.Y)).ToArray();
                IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(points));
                if (Angle != 0.0)
                {
                    drawObject.RotateShape(Angle, referencePoint);
                }

                drawObject.ShowNodePoint = false;
                lstShapePolyLines.Add(drawObject);
            }
        }
    }
}
