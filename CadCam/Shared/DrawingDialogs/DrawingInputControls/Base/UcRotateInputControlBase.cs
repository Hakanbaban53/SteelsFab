using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcRotateInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty_0;

        private DoubleProperty? doubleProperty_0;

        public UnitPointProperty ReferencePoint
        {
            get => unitPointProperty_0 ?? throw new UnreachableException("ReferencePoint has no value.");
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(ReferencePoint));
            }
        }

        public DoubleProperty Angle
        {
            get => doubleProperty_0 ?? throw new UnreachableException("Angle has no value.");
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        protected void CreateOrResetProperties(TextBox referencePointXTextBox, TextBox referencePointYTextBox, TextBox angleTextBox)
        {
            if (unitPointProperty_0 == null)
            {
                ReferencePoint = new UnitPointProperty(referencePointXTextBox, referencePointYTextBox);
            }
            else
            {
                unitPointProperty_0.ResetStatus();
            }
            if (doubleProperty_0 == null)
            {
                Angle = new DoubleProperty(angleTextBox);
            }
            else
            {
                doubleProperty_0.ResetStatus();
            }
        }

        protected virtual bool CanMoveFocusFromReferencePointX(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.X.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromReferencePointY(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.Y.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromAngle(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (Angle.Status == CommandEnums.InputPropertyStatus.Unlocked || Angle.Status == CommandEnums.InputPropertyStatus.Locked) && !Angle.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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
