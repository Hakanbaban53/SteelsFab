using Avalonia.Controls;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcPointInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        public UnitPointProperty CenterPoint
        {
            get => unitPointProperty_0;
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        protected virtual bool CanMoveFocusFromCenterPointX(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.X.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromCenterPointY(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.Y.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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
    }
}
