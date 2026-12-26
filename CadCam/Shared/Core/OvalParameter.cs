using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(PropertyTypeConverter))]
    [Description("Expand to see the Oval Parameters")]
    [ProtoContract(SkipConstructor = true)]
    internal class OvalParameter : IShapeParameter
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            mDrawingObjects ??= [];
        }

        [ProtoMember(1)]
        private UnitPoint mStartPoint = UnitPoint.Empty;

        [ProtoMember(2)]
        private double mHeight;

        [ProtoMember(3)]
        private double mWidth;

        [ProtoMember(4)]
        private double mAngle;

        [ProtoMember(5, AsReference = true, IsRequired = true)]
        private List<IDrawObject> mDrawingObjects = [];

        public double Height
        {
            get => mHeight;
            set
            {
                if (!mHeight.EqualsInPrecision4(value))
                {
                    mHeight = value;
                    mDrawingObjects.Clear();
                    SetDirty(isDirty: true);
                }
            }
        }

        public double Width
        {
            get => mWidth;
            set
            {
                if (!mWidth.EqualsInPrecision4(value))
                {
                    mWidth = value;
                    if (mHeight > Width)
                    {
                        mHeight = Width;
                    }
                    mDrawingObjects.Clear();
                    SetDirty(isDirty: true);
                }
            }
        }

        public UnitPoint StartPoint
        {
            get => mStartPoint;
            set
            {
                if (!mStartPoint.IsEqual(value))
                {
                    mStartPoint = value;
                    mDrawingObjects.Clear();
                    SetDirty(isDirty: true);
                }
            }
        }

        [Browsable(false)]
        [LocalizedDescription("Angle_of_Ellipse")]
        [LocCategory("Angle")]
        [LocalizedDisplayName("Angle")]
        public double Angle
        {
            get => mAngle;
            set
            {
                mAngle = value;
                SetDirty(isDirty: true);
            }
        }

        public List<IDrawObject> DrawingObjects
        {
            get
            {
                if (mDrawingObjects.Count == 0)
                {
                    GenerateDrawingObjects();
                }
                return mDrawingObjects;
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> unitPoints = [];
                DrawingObjects.ForEach(p =>
                {
                    unitPoints.AddRange(p.ShapeParam.Points);
                });
                return [.. unitPoints];
            }
            set
            {
            }
        }

        public OvalParameter(OvalParameter ovalParam)
            : this((ovalParam ?? throw new ArgumentNullException(nameof(ovalParam))).StartPoint, ovalParam.Width, ovalParam.Height, ovalParam.Angle)
        {
        }

        public OvalParameter(UnitPoint startPoint, double width, double height, double angle)
        {
            StartPoint = startPoint;
            Width = width;
            Height = height;
            Angle = angle;
            GenerateDrawingObjects();
        }

        public OvalParameter(UnitPoint centerPoint)
        {
            StartPoint = centerPoint;
        }

        public override void ChangeParameterOrder()
        {
            if (DrawingObjects.IsNullOrEmpty())
            {
                return;
            }

            DrawingObjects.Reverse();
            foreach (IDrawObject drawingObject in DrawingObjects)
            {
                drawingObject?.ShapeParam?.ChangeParameterOrder();
            }

            SetDirty(isDirty: true);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            GenerateDrawingObjects(StartPoint, point);
        }

        public override void AddOffset(UnitPoint offset)
        {
            StartPoint += offset;
            DrawingObjects.ForEach(drawing =>
            {
                drawing.ShapeParam.AddOffset(offset);
            });
        }

        public override IShapeParameter CloneParameter()
        {
            OvalParameter ovalParameter = new(this);
            CloneExtraPropertiesTo(ovalParameter);
            return ovalParameter;
        }

        private void GenerateDrawingObjects()
        {
            double width = Width;
            double height = Height;
            if (!(width < height))
            {
                GenerateDrawingObjects(width, height, StartPoint);
            }
        }

        private void GenerateDrawingObjects(UnitPoint startPoint, UnitPoint movingPoint)
        {
            double num = startPoint.XWhole;
            double startPointY = startPoint.YWhole;
            double xWhole = movingPoint.XWhole;
            double movingPointY = movingPoint.YWhole;
            if (num > xWhole)
            {
                (xWhole, num) = (num, xWhole);
            }
            if (startPointY > movingPointY)
            {
                (movingPointY, startPointY) = (startPointY, movingPointY);
            }
            UnitPoint otherStartPoint = new(num, startPointY);
            double width = xWhole - num;
            double height = movingPointY - startPointY;
            if (width < height)
            {
                width = height;
            }
            Width = width;
            Height = height;
            GenerateDrawingObjects(width, height, otherStartPoint);
        }

        private void GenerateDrawingObjects(double width, double height, UnitPoint startPoint)
        {
            double num = height / 2.0;
            UnitPoint c = new(startPoint.XWhole + num, startPoint.YWhole + num);
            UnitPoint c2 = new(startPoint.XWhole + (width - num), startPoint.YWhole + num);
            ArcParameter arcParameter = new(c, num, 90.0, 270.0);
            ArcParameter otherArcParameter = new(c2, num, 270.0, 450.0);
            LineParameter shapeParam = new(otherArcParameter.StartPoint, arcParameter.EndPoint);
            LineParameter otherShapeParam = new(arcParameter.StartPoint, otherArcParameter.EndPoint);
            List<IDrawObject> list =
            [
                ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherShapeParam),
                ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter),
                ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam),
                ShapeFactory.CreateShape(CommonEnums.EShape.Arc, otherArcParameter),
            ];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            UnitPoint refPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            list.ForEach(p =>
            {
                p.RotateShape(Angle, refPoint);
            });
            mStartPoint = PointHelper.GetRotatedPoint(mStartPoint, refPoint, Angle);
            mDrawingObjects.Clear();
            mDrawingObjects.AddRange(list);
        }
    }
}
