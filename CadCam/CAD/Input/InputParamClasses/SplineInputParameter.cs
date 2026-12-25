using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAD.Input.InputParamClasses
{
    internal class SplineInputParameter(SplineParameter splineParam) : ShapeEditInputParameters
    {
        private int selectIndex = -1;

        private double x;

        private double y;

        public SplineParameter SplineInputParamActual { get; set; } = splineParam;

        [LocCategory("")]
        [LocalizedDisplayName("Points")]
        public int Select
        {
            get => selectIndex;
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
            get => x;
            set
            {
                x = value;
                SplineInputParamActual.ControlPoints[selectIndex] = new UnitPoint(x, y);
                OnChange(nameof(X));
            }
        }

        [LocCategory("")]
        public double Y
        {
            get => y;
            set
            {
                y = value;
                SplineInputParamActual.ControlPoints[selectIndex] = new UnitPoint(x, y);
                OnChange(nameof(Y));
            }
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
            System.ArgumentNullException.ThrowIfNull(shapesToUpdate);
            if (shapesToUpdate.Count > 1)
            {
                return;
            }
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.EShape.Spline && item.ShapeParam is SplineParameter splineParameter)
                {
                    splineParameter.Points = SplineInputParamActual.Points;
                    item.ShapeParam = splineParameter;
                    item.UpdateInRTree();
                }
            }
        }
    }
}
