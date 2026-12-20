using System;
using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [Description("Expand to see the PolyLine Parameters")]
    [TypeConverter(typeof(PropertyTypeConvertor))]
    public partial class PolyLineParameter : IShapeParameter
    {
        [Browsable(false)]
        [LocalizedDisplayName("PolylinePoints")]
        [LocCategory("PolylinePoints")]
        public List<UnitPoint> PolylinePoints
        {
            get
            {
                return mlstPolyLinePoints;
            }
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
            get
            {
                return PolylinePoints.ToArray();
            }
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
            : this(P1.PolylinePoints.ToArray())
        {
        }

        [ProtoAfterDeserialization]
        private void OnProtoDeserialized()
        {
            if (mlstPolyLinePoints == null)
            {
                mlstPolyLinePoints = new List<UnitPoint>();
            }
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

        public override void SetPoint(int pointtochange, UnitPoint point)
        {
            if (pointtochange >= PolylinePoints.Count)
            {
                PolylinePoints.Add(point);
            }
            else
            {
                PolylinePoints[pointtochange] = point;
            }
            SetDirty(isDirty: true);
        }

        public override void ChangeParameterOrder()
        {
            mlstPolyLinePoints.Reverse();
        }
    }
}
