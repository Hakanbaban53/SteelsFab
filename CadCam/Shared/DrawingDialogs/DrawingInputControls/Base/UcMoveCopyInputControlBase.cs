using System.Diagnostics;
using Avalonia.Controls;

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
