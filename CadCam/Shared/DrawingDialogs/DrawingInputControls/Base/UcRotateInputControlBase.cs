using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcRotateInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        public UnitPointProperty ReferencePoint
        {
            get => unitPointProperty_0;
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(ReferencePoint));
            }
        }

        public DoubleProperty Angle
        {
            get => doubleProperty_0;
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        protected virtual bool CanMoveFocusFromReferencePointX(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.X.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromReferencePointY(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.Y.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromAngle(TextBox textBox0)
        {
            if (!IsLostFocusEligible(textBox0))
            {
                return false;
            }
            return (Angle.Status == CommandEnums.InputPropertyStatus.Unlocked || Angle.Status == CommandEnums.InputPropertyStatus.Locked) && !Angle.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual void OnReferencePointXLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                ReferencePoint.UpdatePointX();
            }
        }

        protected virtual void OnReferencePointYLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                ReferencePoint.UpdatePointY();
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
