using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class PolyBezierCurveParameter : IShapeParameter
    {
        private List<UnitPoint> mlstPolyBezierPoints = new();

        public List<UnitPoint> PolyBezierPoints
        {
            get
            {
                return mlstPolyBezierPoints;
            }
            set
            {
                mlstPolyBezierPoints = value;
                SetDirty(isDirty: true);
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                return PolyBezierPoints.ToArray();
            }
            set
            {
                PolyBezierPoints.Clear();
                PolyBezierPoints.AddRange(value);
                SetDirty(isDirty: true);
            }
        }

        public PolyBezierCurveParameter(UnitPoint[] points)
        {
            PolyBezierPoints.AddRange(points);
        }

        public PolyBezierCurveParameter(PolyBezierCurveParameter polyBezierCurveParam)
            : this(polyBezierCurveParam.PolyBezierPoints.ToArray())
        {
        }

        public override void ChangeParameterOrder()
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            if (pointToChange >= mlstPolyBezierPoints.Count)
            {
                PolyBezierPoints.Add(point);
            }
            else
            {
                PolyBezierPoints[pointToChange] = point;
            }
            SetDirty(isDirty: true);
        }

        public override void AddOffset(UnitPoint offset)
        {
            for (int i = 0; i < PolyBezierPoints.Count; i++)
            {
                PolyBezierPoints[i] += offset;
            }
        }

        public override IShapeParameter CloneParameter()
        {
            return new PolyBezierCurveParameter(this);
        }
    }
}
