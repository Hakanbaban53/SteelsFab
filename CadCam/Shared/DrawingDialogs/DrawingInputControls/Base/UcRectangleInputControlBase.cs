using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcRectangleInputControlBase : UcDrawingInputControlBase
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

        public DoubleProperty RectangleWidth
        {
            get => doubleProperty_0;
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(RectangleWidth));
            }
        }

        public DoubleProperty RectangleHeight
        {
            get => doubleProperty_1;
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(RectangleHeight));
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

        protected virtual bool CanMoveFocusFromWidth(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Unlocked || RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked) && !RectangleWidth.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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
                RectangleWidth.UpdateValue();
            }
        }

        protected virtual void OnWidthLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                RectangleHeight.UpdateValue();
            }
        }
    }
}
