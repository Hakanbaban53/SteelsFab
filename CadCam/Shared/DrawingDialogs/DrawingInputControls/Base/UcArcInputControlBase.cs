using Avalonia.Controls;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcArcInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        private DoubleProperty doubleProperty_1;

        private DoubleProperty doubleProperty_2;

        public UnitPointProperty CenterPoint
        {
            get => unitPointProperty_0;
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        public DoubleProperty Radius
        {
            get => doubleProperty_0;
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Radius));
            }
        }

        public DoubleProperty StartAngle
        {
            get => doubleProperty_1;
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(StartAngle));
            }
        }

        public DoubleProperty EndAngle
        {
            get => doubleProperty_2;
            protected set
            {
                doubleProperty_2 = value;
                OnPropertyChanged(nameof(EndAngle));
            }
        }

        protected virtual bool CanMoveFocusFromCenterPointX(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.X.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromCenterPointY(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.Y.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromRadius(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (Radius.Status == CommandEnums.InputPropertyStatus.Unlocked || Radius.Status == CommandEnums.InputPropertyStatus.Locked) && !Radius.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromStartAngle(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (StartAngle.Status == CommandEnums.InputPropertyStatus.Unlocked || StartAngle.Status == CommandEnums.InputPropertyStatus.Locked) && !StartAngle.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual void OnCenterPointXLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                CenterPoint.UpdatePointX();
            }
        }

        protected virtual void OnCenterPointYLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                CenterPoint.UpdatePointY();
            }
        }

        protected virtual void OnRadiusLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                Radius.UpdateValue();
            }
        }

        protected virtual void OnStartAngleLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                StartAngle.UpdateValue();
            }
        }

        protected virtual void OnEndAngleLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                EndAngle.UpdateValue();
            }
        }

        protected UnitPoint GetStartPoint()
        {
            return HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, bool0: false);
        }

        protected UnitPoint GetEndPoint()
        {
            return HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, bool0: false);
        }
    }
}
