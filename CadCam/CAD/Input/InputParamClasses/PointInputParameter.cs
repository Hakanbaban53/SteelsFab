using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAD.Input.InputParamClasses
{
    internal class PointInputParameter : ShapeEditInputParameters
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

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
            System.ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.EShape.Point && item.ShapeParam is PointParameter pointParameter)
                {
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
