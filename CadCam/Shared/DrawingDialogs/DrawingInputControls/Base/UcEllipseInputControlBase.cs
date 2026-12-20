using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcEllipseInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        private DoubleProperty doubleProperty_1;

        public UnitPointProperty CenterPoint
        {
            get => unitPointProperty_0;
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        public DoubleProperty XRadius
        {
            get => doubleProperty_0;
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(XRadius));
            }
        }

        public DoubleProperty YRadius
        {
            get => doubleProperty_1;
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(YRadius));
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

        protected virtual bool CanMoveFocusFromYRadius(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (YRadius.Status == CommandEnums.InputPropertyStatus.Unlocked || YRadius.Status == CommandEnums.InputPropertyStatus.Locked) && !YRadius.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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

        protected virtual void OnXRadiusLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                XRadius.UpdateValue();
            }
        }

        protected virtual void OnYRadiusLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                YRadius.UpdateValue();
            }
        }

        protected static double GetRadius(double double0)
        {
            return (double0 / 2.0).RoundToThreePrecision();
        }

        protected static double GetDiameter(double double0)
        {
            return (double0 * 2.0).RoundToThreePrecision();
        }
    }
}
