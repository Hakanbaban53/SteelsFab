using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcMoveCopyInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty_0;

        private DoubleProperty? doubleProperty_0;

        private DoubleProperty? doubleProperty_1;

        public UnitPointProperty ReferencePoint
        {
            get => unitPointProperty_0 ?? throw new UnreachableException("ReferencePoint has no value.");
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(ReferencePoint));
            }
        }

        public DoubleProperty Length
        {
            get => doubleProperty_0 ?? throw new UnreachableException("Length has no value.");
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Length));
            }
        }

        public DoubleProperty Angle
        {
            get => doubleProperty_1 ?? throw new UnreachableException("Angle has no value.");
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        protected void CreateOrResetProperties(TextBox referencePointXTextBox, TextBox referencePointYTextBox, TextBox lengthTextBox, TextBox angleTextBox)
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
                Length = new DoubleProperty(lengthTextBox);
            }
            else
            {
                doubleProperty_0.ResetStatus();
            }
            if (doubleProperty_1 == null)
            {
                Angle = new DoubleProperty(angleTextBox);
            }
            else
            {
                doubleProperty_1.ResetStatus();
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

        protected virtual bool CanMoveFocusFromLength(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (Length.Status == CommandEnums.InputPropertyStatus.Unlocked || Length.Status == CommandEnums.InputPropertyStatus.Locked) && !Length.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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

        protected virtual void OnLengthLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                Length.UpdateValue();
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
