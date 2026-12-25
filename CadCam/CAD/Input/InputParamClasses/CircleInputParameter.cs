using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAD.Input.InputParamClasses
{
    internal class CircleInputParameter : ShapeEditInputParameters
    {
        private double _Radius;

        private double _Diameter;

        [LocalizedDisplayName("CenterPoint", "-X")]
        [LocCategory("")]
        public double Xs { get; set; }

        [LocalizedDisplayName("CenterPoint", "-Y")]
        [LocCategory("")]
        public double Ys { get; set; }

        [LocCategory("")]
        [IsUnsignedDouble(true)]
        [LocalizedDisplayName("Radius")]
        public double Radius
        {
            get => _Radius;
            set
            {
                if (!ParameterHelper.IsNegative(value))
                {
                    _Radius = value;
                    OnChange(nameof(Diameter));
                }
            }
        }

        [LocCategory("")]
        [IsUnsignedDouble(true)]
        public double Diameter
        {
            get
            {
                if (ParameterHelper.IsValidValue(Radius) && !Radius.IsNull())
                {
                    _Diameter = (Radius * 2.0).RoundToThreePrecision();
                }
                return _Diameter;
            }
            set
            {
                if (ParameterHelper.IsValidValue(value) && !value.Equals(0.0))
                {
                    _Radius = (value / 2.0).RoundToThreePrecision();
                }
                else
                {
                    _Diameter = value;
                }
                OnChange(nameof(Radius));
            }
        }

        public CircleInputParameter()
        {
        }

        public CircleInputParameter(CircleParameter circleParam)
        {
            System.ArgumentNullException.ThrowIfNull(circleParam);
            Xs = circleParam.CenterPoint.XWhole;
            Ys = circleParam.CenterPoint.YWhole;
            Radius = circleParam.Radius;
            if (double.IsInfinity(circleParam.Radius))
            {
                _Diameter = circleParam.Radius;
            }
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
            System.ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.EShape.Circle)
                {
                    CircleParameter circleParameter = (CircleParameter)item.ShapeParam;
                    double double_ = ParameterHelper.IsValidValue(Xs) ? Xs : circleParameter.CenterPoint.XWhole;
                    double double_2 = ParameterHelper.IsValidValue(Ys) ? Ys : circleParameter.CenterPoint.YWhole;
                    circleParameter.CenterPoint = new UnitPoint(double_, double_2);
                    if (ParameterHelper.IsValidValue(Radius))
                    {
                        circleParameter.Radius = Radius;
                    }
                    item.ShapeParam = circleParameter;
                    item.UpdateInRTree();
                }
            }
        }
    }
}
