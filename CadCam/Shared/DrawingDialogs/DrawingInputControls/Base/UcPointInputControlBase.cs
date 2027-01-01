using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcPointInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        public UnitPointProperty CenterPoint
        {
            get => unitPointProperty ?? throw new UnreachableException("CenterPoint has no value.");
            protected set
            {
                unitPointProperty = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        protected void CreateOrResetProperties(TextBox centerPointXTextBox, TextBox centerPointYTextBox)
        {
            if (unitPointProperty == null)
            {
                CenterPoint = new UnitPointProperty(centerPointXTextBox, centerPointYTextBox);
            }
            else
            {
                unitPointProperty.ResetStatus();
            }
        }

        protected virtual void OnCenterPointXLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                CenterPoint.UpdatePointX();
            }
        }

        protected virtual void OnCenterPointYLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                CenterPoint.UpdatePointY();
            }
        }

        protected void AdvancePointFocus(CommandEnums.CommandStatusExtended commandStatus, Avalonia.Input.Key key, TextBox txtCenterPointX, TextBox txtCenterPointY)
        {
            if (key != Avalonia.Input.Key.Enter || (commandStatus != CommandEnums.CommandStatusExtended.None && commandStatus != CommandEnums.CommandStatusExtended.Step1))
            {
                return;
            }
            Control? focusedElement = GetFocusedElement();
            if (focusedElement == null)
            {
                return;
            }
            if (focusedElement.Equals(txtCenterPointX))
            {
                MoveFocus(txtCenterPointX, txtCenterPointY, HasNewValue(txtCenterPointX, CenterPoint.Point.X));
                if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                {
                    MoveFocus(txtCenterPointY, null);
                    CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
            else if (focusedElement.Equals(txtCenterPointY))
            {
                MoveFocus(txtCenterPointY, null);
                if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                {
                    CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }
    }
}
