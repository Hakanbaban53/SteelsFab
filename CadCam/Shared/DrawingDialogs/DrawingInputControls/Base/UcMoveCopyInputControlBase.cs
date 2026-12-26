using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcMoveCopyInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        private DoubleProperty? otherDoubleProperty;

        public UnitPointProperty ReferencePoint
        {
            get => unitPointProperty ?? throw new UnreachableException("ReferencePoint has no value.");
            protected set
            {
                unitPointProperty = value;
                OnPropertyChanged(nameof(ReferencePoint));
            }
        }

        public DoubleProperty Length
        {
            get => doubleProperty ?? throw new UnreachableException("Length has no value.");
            protected set
            {
                doubleProperty = value;
                OnPropertyChanged(nameof(Length));
            }
        }

        public DoubleProperty Angle
        {
            get => otherDoubleProperty ?? throw new UnreachableException("Angle has no value.");
            protected set
            {
                otherDoubleProperty = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        protected void CreateOrResetProperties(TextBox referencePointXTextBox, TextBox referencePointYTextBox, TextBox lengthTextBox, TextBox angleTextBox)
        {
            if (unitPointProperty == null)
            {
                ReferencePoint = new UnitPointProperty(referencePointXTextBox, referencePointYTextBox);
            }
            else
            {
                unitPointProperty.ResetStatus();
            }
            if (doubleProperty == null)
            {
                Length = new DoubleProperty(lengthTextBox);
            }
            else
            {
                doubleProperty.ResetStatus();
            }
            if (otherDoubleProperty == null)
            {
                Angle = new DoubleProperty(angleTextBox);
            }
            else
            {
                otherDoubleProperty.ResetStatus();
            }
        }

        protected virtual bool CanMoveFocusFromReferencePointX(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.X.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromReferencePointY(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !ReferencePoint.Point.Y.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromLength(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (Length.Status == CommandEnums.InputPropertyStatus.Unlocked || Length.Status == CommandEnums.InputPropertyStatus.Locked) && !Length.Value.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromAngle(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (Angle.Status == CommandEnums.InputPropertyStatus.Unlocked || Angle.Status == CommandEnums.InputPropertyStatus.Locked) && !Angle.Value.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
        }

        protected virtual void OnReferencePointXLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                ReferencePoint.UpdatePointX();
            }
        }

        protected virtual void OnReferencePointYLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                ReferencePoint.UpdatePointY();
            }
        }

        protected virtual void OnLengthLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                Length.UpdateValue();
            }
        }

        protected virtual void OnAngleLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                Angle.UpdateValue();
            }
        }
    }
}
