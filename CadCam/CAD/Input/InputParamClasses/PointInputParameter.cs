using System.Collections.Generic;

namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses
{
    public class PointInputParameter : ShapeEditInputParameters
    {
        private double _X;

        private double _Y;

        [LocCategory("")]
        public double X
        {
            get => _X;
            set
            {
                _X = value;
                NotifyAll();
            }
        }

        [LocCategory("")]
        public double Y
        {
            get => _Y;
            set
            {
                _Y = value;
                NotifyAll();
            }
        }

        public PointInputParameter(PointParameter pointParam)
        {
            System.ArgumentNullException.ThrowIfNull(pointParam);
            X = pointParam.X;
            Y = pointParam.Y;
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate)
        {
            System.ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.eShape.Point)
                {
                    PointParameter? pointParameter = item.ShapeParam as PointParameter;
                    if (ParameterHelper.IsValidValue(X))
                    {
                        pointParameter.X = X;
                    }
                    if (ParameterHelper.IsValidValue(Y))
                    {
                        pointParameter.Y = Y;
                    }
                    item.ShapeParam = pointParameter;
                    item.UpdateInRTree();
                }
            }
        }
    }
}
