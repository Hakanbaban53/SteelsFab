using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [Description("Expand to see the PolyLine Parameters")]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    internal partial class PolyLineParameter : IShapeParameter
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            mlstPolyLinePoints ??= [];
        }

        [Browsable(false)]
        [LocalizedDisplayName("PolylinePoints")]
        [LocCategory("PolylinePoints")]
        public List<UnitPoint> PolylinePoints
        {
            get => mlstPolyLinePoints;
            set
            {
                mlstPolyLinePoints = value;
                SetDirty(isDirty: true);
            }
        }

        [LocalizedDescription("Number_Of_Vertex")]
        [LocalizedDisplayName("NumberOfVertex")]
        [LocCategory("NumberOfVertex")]
        [ReadOnly(true)]
        public int Vertex => PolylinePoints.Count;

        [LocalizedDisplayName("Points")]
        [LocCategory("PolylinePoints")]
        [LocalizedDescription("Points_of_Polyline")]
        public override UnitPoint[] Points
        {
            get => [.. PolylinePoints];
            set
            {
                PolylinePoints.Clear();
                PolylinePoints.AddRange(value);
                SetDirty(isDirty: true);
            }
        }

        public PolyLineParameter(UnitPoint[] points)
        {
            PolylinePoints.AddRange(points);
        }

        public PolyLineParameter(IEnumerable<UnitPoint> points)
        {
            PolylinePoints.AddRange(points);
        }

        public PolyLineParameter(ref UnitPoint[] P1)
        {
            PolylinePoints.AddRange(P1);
        }

        public PolyLineParameter(PolyLineParameter P1)
            : this([.. (P1 ?? throw new ArgumentNullException(nameof(P1))).PolylinePoints])
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            UnitPoint[] array = new UnitPoint[PolylinePoints.Count];
            for (int i = 0; i < PolylinePoints.Count; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PolylinePoints[i] + offset;
            }
            Points = array;
        }

        public override IShapeParameter CloneParameter()
        {
            PolyLineParameter polyLineParameter = new(this);
            CloneExtraPropertiesTo(polyLineParameter);
            return polyLineParameter;
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            if (pointToChange >= PolylinePoints.Count)
            {
                PolylinePoints.Add(point);
            }
            else
            {
                PolylinePoints[pointToChange] = point;
            }
            SetDirty(isDirty: true);
        }

        public override void ChangeParameterOrder()
        {
            mlstPolyLinePoints.Reverse();
        }
    }
}
