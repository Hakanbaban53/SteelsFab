using System.Diagnostics;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcStartLengthAngleInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        private DoubleProperty? otherDoubleProperty;

        public UnitPointProperty StartPoint
        {
            get => unitPointProperty ?? throw new UnreachableException("StartPoint has no value.");
            protected set
            {
                unitPointProperty = value;
                OnPropertyChanged(nameof(StartPoint));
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

        protected void CreateOrResetProperties(TextBox startPointXTextBox, TextBox startPointYTextBox, TextBox lengthTextBox, TextBox angleTextBox)
        {
            if (unitPointProperty == null)
            {
                StartPoint = new UnitPointProperty(startPointXTextBox, startPointYTextBox);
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

        protected virtual void OnStartPointXLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                StartPoint.UpdatePointX();
            }
        }

        protected virtual void OnStartPointYLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                StartPoint.UpdatePointY();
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
