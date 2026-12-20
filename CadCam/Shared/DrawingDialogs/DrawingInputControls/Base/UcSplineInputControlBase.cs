using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcSplineInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        private DoubleProperty doubleProperty_1;

        public UnitPointProperty StartPoint
        {
            get => unitPointProperty_0;
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(StartPoint));
            }
        }

        public DoubleProperty Length
        {
            get => doubleProperty_0;
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Length));
            }
        }

        public DoubleProperty Angle
        {
            get => doubleProperty_1;
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        protected virtual bool CanMoveFocusFromStartPointX(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (unitPointProperty_0.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || unitPointProperty_0.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.X.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromStartPointY(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.Y.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromLength(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (Length.Status == CommandEnums.InputPropertyStatus.Unlocked || Length.Status == CommandEnums.InputPropertyStatus.Locked) && !Length.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromAngle(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (Angle.Status == CommandEnums.InputPropertyStatus.Unlocked || Angle.Status == CommandEnums.InputPropertyStatus.Locked) && !Angle.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual void OnStartPointXLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                StartPoint.UpdatePointX();
            }
        }

        protected virtual void OnStartPointYLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                StartPoint.UpdatePointY();
            }
        }

        protected virtual void OnLengthLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                Length.UpdateValue();
            }
        }

        protected virtual void OnAngleLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                Angle.UpdateValue();
            }
        }
    }
}
