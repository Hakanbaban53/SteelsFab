using System;
using System.Collections.Generic;
using System.ComponentModel;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    [Description("Expand to see the Oval Parameters")]
    [ProtoContract(SkipConstructor = true)]
    public class OvalParameter : IShapeParameter
    {
        [ProtoMember(1)]
        private UnitPoint mStartPoint = UnitPoint.Empty;

        [ProtoMember(2)]
        private double mHeight;

        [ProtoMember(3)]
        private double mWidth;

        [ProtoMember(4)]
        private double mAngle;

        [ProtoMember(5, AsReference = true, IsRequired = true)]
        private List<IDrawObject> mDrawingObjects = new();

        public double Height
        {
            get
            {
                return mHeight;
            }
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
            get
            {
                return mWidth;
            }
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
            get
            {
                return mStartPoint;
            }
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
                List<UnitPoint> unitPoints = new();
                DrawingObjects.ForEach((IDrawObject p) =>
                {
                    unitPoints.AddRange(p.ShapeParam.Points);
                });
                return unitPoints.ToArray();
            }
            set
            {
            }
        }

        public OvalParameter(OvalParameter ovalParam)
            : this(ovalParam.StartPoint, ovalParam.Width, ovalParam.Height, ovalParam.Angle)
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

        [ProtoAfterDeserialization]
        private void OnProtoDeserialized()
        {
            if (mDrawingObjects == null)
            {
                mDrawingObjects = new List<IDrawObject>();
            }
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
            DrawingObjects.ForEach((IDrawObject drawing) =>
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
            double num2 = startPoint.YWhole;
            double num3 = movingPoint.XWhole;
            double num4 = movingPoint.YWhole;
            if (num > num3)
            {
                double num5 = num;
                num = num3;
                num3 = num5;
            }
            if (num2 > num4)
            {
                double num6 = num2;
                num2 = num4;
                num4 = num6;
            }
            UnitPoint startPoint2 = new(num, num2);
            double num7 = num3 - num;
            double num8 = num4 - num2;
            if (num7 < num8)
            {
                num7 = num8;
            }
            Width = num7;
            Height = num8;
            GenerateDrawingObjects(num7, num8, startPoint2);
        }

        private void GenerateDrawingObjects(double width, double height, UnitPoint startPoint)
        {
            double num = height / 2.0;
            UnitPoint c = new(startPoint.XWhole + num, startPoint.YWhole + num);
            UnitPoint c2 = new(startPoint.XWhole + (width - num), startPoint.YWhole + num);
            ArcParameter arcParameter = new(c, num, 90.0, 270.0);
            ArcParameter arcParameter2 = new(c2, num, 270.0, 450.0);
            LineParameter shapeParam = new(arcParameter2.StartPoint, arcParameter.EndPoint);
            LineParameter shapeParam2 = new(arcParameter.StartPoint, arcParameter2.EndPoint);
            List<IDrawObject> list = new();
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2));
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter));
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam));
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2));
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            UnitPoint refPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            list.ForEach((IDrawObject p) =>
            {
                p.RotateShape(Angle, refPoint);
            });
            mStartPoint = PointHelper.GetRotatedPoint(mStartPoint, refPoint, Angle);
            mDrawingObjects.Clear();
            mDrawingObjects.AddRange(list);
        }
    }
}
