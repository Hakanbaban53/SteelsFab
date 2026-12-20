using Avalonia.Controls;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcMoveCopyInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        private DoubleProperty doubleProperty_1;

        public UnitPointProperty ReferencePoint
        {
            get
            {
                return unitPointProperty_0;
            }
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged("ReferencePoint");
            }
        }

        public DoubleProperty Length
        {
            get
            {
                return doubleProperty_0;
            }
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged("Length");
            }
        }

        public DoubleProperty Angle
        {
            get
            {
                return doubleProperty_1;
            }
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged("Angle");
            }
        }

        protected virtual bool CanMoveFocusFromReferencePointX(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.X.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromReferencePointY(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.Y.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromLength(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((Length.Status == CommandEnums.InputPropertyStatus.Unlocked || Length.Status == CommandEnums.InputPropertyStatus.Locked) && !Length.Value.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromAngle(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((Angle.Status == CommandEnums.InputPropertyStatus.Unlocked || Angle.Status == CommandEnums.InputPropertyStatus.Locked) && !Angle.Value.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual void OnReferencePointXLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                ReferencePoint.UpdatePointX();
            }
        }

        protected virtual void OnReferencePointYLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                ReferencePoint.UpdatePointY();
            }
        }

        protected virtual void OnLengthLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                Length.UpdateValue();
            }
        }

        protected virtual void OnAngleLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                Angle.UpdateValue();
            }
        }
    }
}
