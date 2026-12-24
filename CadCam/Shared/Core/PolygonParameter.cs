using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [Description("Expand to see the Polygon Parameters")]
    [ProtoContract(SkipConstructor = true)]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    internal class PolygonParameter : IShapeParameter
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            mlstPolygonPoints ??= [];
        }

        [ProtoMember(1)]
        protected double mRadius;

        [ProtoMember(2)]
        protected int mSides;

        [ProtoMember(3)]
        protected int mStatus;

        [ProtoMember(4)]
        protected UnitPoint mCenterPoint;

        [ProtoMember(5)]
        protected List<UnitPoint> mlstPolygonPoints = [];

        [ProtoMember(6)]
        private double _InclinedAngle;

        [Browsable(false)]
        [DisplayName("ANGLE")]
        public double InclinedAngle
        {
            get => _InclinedAngle % 360.0;
            set
            {
                _InclinedAngle = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDisplayName("CenterPoint")]
        [LocalizedDescription("Center_Point_of_Polygon")]
        [Browsable(false)]
        [LocCategory("CenterPoint")]
        public UnitPoint CenterPoint
        {
            get => mCenterPoint;
            set
            {
                mCenterPoint = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDescription("Radius_of_Polygon")]
        [LocalizedDisplayName("Radius")]
        [LocCategory("Radius")]
        public double Radius
        {
            get => mRadius;
            set
            {
                mRadius = value;
                SetDirty(isDirty: true);
            }
        }

        [LocCategory("PolygonSides")]
        [LocalizedDescription("Sides_of_Polygon")]
        [LocalizedDisplayName("Sides")]
        public int Sides
        {
            get => mSides;
            set
            {
                mSides = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public int Status
        {
            get => mStatus;
            set
            {
                mStatus = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public List<UnitPoint> PolygonPoints
        {
            get => mlstPolygonPoints;
            set
            {
                mlstPolygonPoints = value;
                SetDirty(isDirty: true);
            }
        }

        [Browsable(false)]
        public override UnitPoint[] Points
        {
            get => [.. PolygonPoints];
            set
            {
                PolygonPoints.Clear();
                PolygonPoints.AddRange(value);
                SetDirty(isDirty: true);
            }
        }

        public PolygonParameter(UnitPoint centerPoint, double radius, int sides, double inclinedAngle)
        {
            CenterPoint = centerPoint;
            Radius = radius;
            Sides = sides;
            InclinedAngle = inclinedAngle;
        }

        public PolygonParameter(UnitPoint[] P, UnitPoint P1, double R1, int N1, double Angle)
        {
            PolygonPoints.AddRange(P);
            CenterPoint = P1;
            Sides = N1;
            Radius = R1;
            InclinedAngle = Angle;
        }

        public PolygonParameter(UnitPoint centerPoint, double radius, int sides)
        {
            CenterPoint = centerPoint;
            Radius = radius;
            Sides = sides;
        }

        public PolygonParameter(PolygonParameter P)
            : this([.. (P ?? throw new ArgumentNullException(nameof(P))).PolygonPoints], P.CenterPoint, P.Radius, P.Sides, P.InclinedAngle)
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            if (pointToChange >= PolygonPoints.Count)
            {
                PolygonPoints.Add(point);
            }
            else
            {
                PolygonPoints[pointToChange] = point;
            }
            SetDirty(isDirty: true);
        }

        public override void AddOffset(UnitPoint offset)
        {
            CenterPoint += offset;
            UnitPoint[] array = new UnitPoint[PolygonPoints.Count];
            for (int i = 0; i < PolygonPoints.Count; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PolygonPoints[i] + offset;
            }
            Points = array;
        }

        public override IShapeParameter CloneParameter()
        {
            PolygonParameter polygonParameter = new(this);
            CloneExtraPropertiesTo(polygonParameter);
            return polygonParameter;
        }

        public override void ChangeParameterOrder()
        {
        }
    }
}
