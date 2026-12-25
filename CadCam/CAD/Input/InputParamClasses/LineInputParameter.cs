using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAD.Input.InputParamClasses
{
    internal class LineInputParameter : ShapeEditInputParameters
    {
        private double _length;

        private double _angle;

        private double _Xs;

        private double _Ys;

        private double _Xe;

        private double _Ye;

        [LocCategory("")]
        [LocalizedDisplayName("Length")]
        public double Length
        {
            get
            {
                if (ParameterHelper.IsValidStartEndPoint(Xs, Ys, Xe, Ye))
                {
                    _length = PointHelper.Distance(new UnitPoint(Xs, Ys), new UnitPoint(Xe, Ye), bool0: true).RoundToSmallPrecision();
                }
                return _length;
            }
            set
            {
                _length = value;
                if (ParameterHelper.IsValidStartPoint(Xs, Ys) && ParameterHelper.IsValidValue(_angle))
                {
                    UnitPoint unitPoint = HitUtil.LineEndpointFloating(new UnitPoint(Xs, Ys), ConversionHelper.DegressToRadians(_angle), value, roundToWhole: false);
                    Xe = unitPoint.XWhole;
                    Ye = unitPoint.YWhole;
                }
                OnChange(nameof(Length));
            }
        }

        [LocCategory("")]
        [LocalizedDisplayName("Angle")]
        public double Angle
        {
            get
            {
                if (ParameterHelper.IsValidStartEndPoint(Xs, Ys, Xe, Ye))
                {
                    _angle = LineHelper.LineAngle(new UnitPoint(Xs, Ys), new UnitPoint(Xe, Ye)).RoundToSmallPrecision();
                }
                return _angle;
            }
            set
            {
                _angle = value;
                if (ParameterHelper.IsValidStartPoint(Xs, Ys) && ParameterHelper.IsValidValue(value) && ParameterHelper.IsValidValue(_length))
                {
                    UnitPoint unitPoint = HitUtil.LineEndpointFloating(new UnitPoint(Xs, Ys), ConversionHelper.DegressToRadians(value), _length, roundToWhole: false);
                    Xe = unitPoint.XWhole;
                    Ye = unitPoint.YWhole;
                }
                OnChange(nameof(Angle));
            }
        }

        [LocalizedDisplayName("StartPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xs
        {
            get => _Xs;
            set
            {
                _Xs = value;
                OnChange(nameof(Xs));
            }
        }

        [LocCategory("COORDINATES")]
        [LocalizedDisplayName("StartPoint", "-Y")]
        public double Ys
        {
            get => _Ys;
            set
            {
                _Ys = value;
                OnChange(nameof(Ys));
            }
        }

        [LocalizedDisplayName("EndPoint", "-X")]
        [LocCategory("COORDINATES")]
        public double Xe
        {
            get => _Xe;
            set
            {
                _Xe = value;
                OnChange(nameof(Xe));
                OnChange(nameof(Angle));
                OnChange(nameof(Length));
            }
        }

        [LocalizedDisplayName("EndPoint", "-Y")]
        [LocCategory("COORDINATES")]
        public double Ye
        {
            get => _Ye;
            set
            {
                _Ye = value;
                OnChange(nameof(Ye));
                OnChange(nameof(Angle));
                OnChange(nameof(Length));
            }
        }

        public LineInputParameter(LineParameter lineParam)
        {
            System.ArgumentNullException.ThrowIfNull(lineParam);
            Angle = lineParam.Angle;
            Length = lineParam.Length;
            Xs = lineParam.StartPoint.XWhole;
            Ys = lineParam.StartPoint.YWhole;
            Ye = lineParam.EndPoint.YWhole;
            Xe = lineParam.EndPoint.XWhole;
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
            System.ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                if (item.ObjectType == CommonEnums.EShape.Line)
                {
                    LineParameter lineParameter = (LineParameter)item.ShapeParam;
                    double double_ = ParameterHelper.IsValidValue(Xs) ? Xs : lineParameter.StartPoint.XWhole;
                    double double_2 = ParameterHelper.IsValidValue(Ys) ? Ys : lineParameter.StartPoint.YWhole;
                    double double_3 = ParameterHelper.IsValidValue(Xe) ? Xe : lineParameter.EndPoint.XWhole;
                    double double_4 = ParameterHelper.IsValidValue(Ye) ? Ye : lineParameter.EndPoint.YWhole;
                    lineParameter.StartPoint = new UnitPoint(double_, double_2);
                    lineParameter.EndPoint = new UnitPoint(double_3, double_4);
                    if (ParameterHelper.IsValidValue(Angle))
                    {
                        lineParameter.Angle = Angle;
                    }
                    if (ParameterHelper.IsValidValue(Length))
                    {
                        lineParameter.Length = Length;
                    }
                    item.ShapeParam = lineParameter;
                    item.UpdateInRTree();
                }
            }
        }
    }
}
