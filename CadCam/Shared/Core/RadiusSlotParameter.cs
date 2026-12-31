using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(PropertyTypeConverter))]
    [Description("Expand to see the Oval Parameters")]
    internal class RadiusSlotParameter : IShapeParameter
    {
        // Empty lists are not stored, and loading skips the field initializers.
        internal void RestoreEmptyLists()
        {
            mDrawingObjects ??= [];
        }

        private List<IDrawObject> mDrawingObjects = [];

        public UnitPoint CenterPoint { get; set; }

        public double OuterRadius { get; set; }

        public double InnerRadius { get; set; }

        public double StartAngle { get; set; }

        public double EndAngle { get; set; }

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

        public RadiusSlotParameter(RadiusSlotParameter ovalParam)
            : this((ovalParam ?? throw new ArgumentNullException(nameof(ovalParam))).CenterPoint, ovalParam.OuterRadius, ovalParam.InnerRadius, ovalParam.StartAngle, ovalParam.EndAngle)
        {
        }

        public RadiusSlotParameter(UnitPoint centerPoint, double outerRadius, double innerRadius, double startAngle, double endAngle)
        {
            CenterPoint = centerPoint;
            OuterRadius = outerRadius;
            InnerRadius = innerRadius;
            StartAngle = startAngle % 360.0;
            EndAngle = endAngle % 360.0;
        }

        public RadiusSlotParameter(UnitPoint centerPoint)
        {
            CenterPoint = centerPoint;
        }

        public override void ChangeParameterOrder()
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            CenterPoint += offset;
            DrawingObjects.ForEach(drawing =>
            {
                drawing.ShapeParam.AddOffset(offset);
            });
        }

        public override IShapeParameter CloneParameter()
        {
            RadiusSlotParameter radiusSlotParameter = new(this);
            CloneExtraPropertiesTo(radiusSlotParameter);
            return radiusSlotParameter;
        }

        private void GenerateDrawingObjects()
        {
            double num = (OuterRadius - InnerRadius) / 2.0;
            double x = InnerRadius + num;
            double cornerAngle = ConversionHelper.RadiansToDegrees(Math.Atan2(num, x));
            double sAngle = StartAngle + cornerAngle;
            double eAngle = EndAngle - cornerAngle;
            ArcTool arc = ArcTool.GetArc(new ArcParameter(CenterPoint, OuterRadius, sAngle, eAngle));
            ArcTool otherArc = ArcTool.GetArc(new ArcParameter(CenterPoint, InnerRadius, sAngle, eAngle));
            UnitPoint unitPoint = LineHelper.LineMidpoint(arc.ArcParam.StartPoint, otherArc.ArcParam.StartPoint);
            ArcTool secondArc = ArcTool.GetArc(new ArcParameter(unitPoint, num, LineHelper.LineAngle(unitPoint, otherArc.ArcParam.StartPoint), LineHelper.LineAngle(unitPoint, arc.ArcParam.StartPoint)));
            UnitPoint firstUnitPoint = LineHelper.LineMidpoint(arc.ArcParam.EndPoint, otherArc.ArcParam.EndPoint);
            ArcTool thirdArc = ArcTool.GetArc(new ArcParameter(firstUnitPoint, num, LineHelper.LineAngle(firstUnitPoint, arc.ArcParam.EndPoint), LineHelper.LineAngle(firstUnitPoint, otherArc.ArcParam.EndPoint)));
            mDrawingObjects.Clear();
            mDrawingObjects.Add(arc);
            mDrawingObjects.Add(otherArc);
            mDrawingObjects.Add(secondArc);
            mDrawingObjects.Add(thirdArc);
        }
    }
}
