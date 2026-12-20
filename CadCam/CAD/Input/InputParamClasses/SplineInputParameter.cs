using System.Collections.Generic;

namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses
{
    public class SplineInputParameter : ShapeEditInputParameters
    {
        private int selectIndex = -1;

        private double x;

        private double y;

        public SplineParameter SplineInputParamActual { get; set; }

        [LocCategory("")]
        [LocalizedDisplayName("Points")]
        public int Select
        {
            get
            {
                return selectIndex;
            }
            set
            {
                if (!value.Equals(selectIndex))
                {
                    selectIndex = value;
                    double num = SplineInputParamActual.ControlPoints[selectIndex].X;
                    double num2 = SplineInputParamActual.ControlPoints[selectIndex].Y;
                    X = num;
                    Y = num2;
                }
            }
        }

        [LocCategory("")]
        public double X
        {
            get
            {
                return x;
            }
            set
            {
                x = value;
                SplineInputParamActual.ControlPoints[selectIndex] = new UnitPoint(x, y);
                OnChange("X");
            }
        }

        [LocCategory("")]
        public double Y
        {
            get
            {
                return y;
            }
            set
            {
                y = value;
                SplineInputParamActual.ControlPoints[selectIndex] = new UnitPoint(x, y);
                OnChange("Y");
            }
        }

        public SplineInputParameter(SplineParameter splineParam)
        {
            SplineInputParamActual = splineParam;
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate)
        {
            if (shapesToUpdate.Count > 1)
            {
                return;
            }
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.eShape.Spline)
                {
                    SplineParameter splineParameter = item.ShapeParam as SplineParameter;
                    splineParameter.Points = SplineInputParamActual.Points;
                    item.ShapeParam = splineParameter;
                    item.UpdateInRTree();
                }
            }
        }
    }
}
