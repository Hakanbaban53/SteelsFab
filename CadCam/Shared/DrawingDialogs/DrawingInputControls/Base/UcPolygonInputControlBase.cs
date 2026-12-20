using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcPolygonInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        private IntProperty intProperty_0;

        public int MinSides = 3;

        public int MaxSides = int.MaxValue;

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

        public IntProperty Sides
        {
            get
            {
                return intProperty_0;
            }
            protected set
            {
                intProperty_0 = value;
                OnPropertyChanged("Sides");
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
            }
        }

        protected virtual void OnSidesLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                int num = textBox_0.Text.ConvertToInt32Safe();
                if (IsValidSides(num))
                {
                    Sides.SetValue(num);
                    Sides.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }

        protected bool IsValidSides(int int_0)
        {
            if (int_0 >= MinSides && int_0 <= MaxSides)
            {
                return true;
            }
            return false;
        }
    }
}
