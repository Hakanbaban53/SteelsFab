using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcCircleInputControlBase : UcDrawingInputControlBase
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

        public DoubleProperty Radius
        {
            get
            {
                return doubleProperty_0;
            }
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged("Radius");
            }
        }

        public DoubleProperty Diameter
        {
            get
            {
                return doubleProperty_1;
            }
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged("Diameter");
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

        protected virtual bool CanMoveFocusFromRadius(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((Radius.Status == CommandEnums.InputPropertyStatus.Unlocked || Radius.Status == CommandEnums.InputPropertyStatus.Locked) && !Radius.Value.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromDiameter(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((Diameter.Status == CommandEnums.InputPropertyStatus.Unlocked || Diameter.Status == CommandEnums.InputPropertyStatus.Locked) && !Diameter.Value.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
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

        protected virtual void OnRadiusLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                Radius.UpdateValue();
                if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                {
                    Diameter.SetStatus(CommandEnums.InputPropertyStatus.Unlocked);
                    Diameter.SetValue(Radius.Value * 2.0);
                    Diameter.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }

        protected virtual void OnDiameterLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                Diameter.UpdateValue();
                if (Diameter.Status == CommandEnums.InputPropertyStatus.Locked)
                {
                    Radius.SetStatus(CommandEnums.InputPropertyStatus.Unlocked);
                    Radius.SetValue(Diameter.Value / 2.0);
                    Radius.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }
    }
}
