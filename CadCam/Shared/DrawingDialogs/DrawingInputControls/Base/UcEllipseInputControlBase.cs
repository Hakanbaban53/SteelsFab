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
            get
            {
                return unitPointProperty_0;
            }
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged("CenterPoint");
            }
        }

        public DoubleProperty XRadius
        {
            get
            {
                return doubleProperty_0;
            }
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged("XRadius");
            }
        }

        public DoubleProperty YRadius
        {
            get
            {
                return doubleProperty_1;
            }
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged("YRadius");
            }
        }

        protected virtual bool CanMoveFocusFromCenterPointX(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.X.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromCenterPointY(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.Y.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromYRadius(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((YRadius.Status == CommandEnums.InputPropertyStatus.Unlocked || YRadius.Status == CommandEnums.InputPropertyStatus.Locked) && !YRadius.Value.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual void OnCenterPointXLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                CenterPoint.UpdatePointX();
            }
        }

        protected virtual void OnCenterPointYLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                CenterPoint.UpdatePointY();
            }
        }

        protected virtual void OnXRadiusLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                XRadius.UpdateValue();
            }
        }

        protected virtual void OnYRadiusLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                YRadius.UpdateValue();
            }
        }

        protected double GetRadius(double double_0)
        {
            return (double_0 / 2.0).RoundToThreePrecision();
        }

        protected double GetDiameter(double double_0)
        {
            return (double_0 * 2.0).RoundToThreePrecision();
        }
    }
}
