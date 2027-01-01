using System.Diagnostics;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcRotateInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        public UnitPointProperty ReferencePoint
        {
            get => unitPointProperty ?? throw new UnreachableException("ReferencePoint has no value.");
            protected set
            {
                unitPointProperty = value;
                OnPropertyChanged(nameof(ReferencePoint));
            }
        }

        public DoubleProperty Angle
        {
            get => doubleProperty ?? throw new UnreachableException("Angle has no value.");
            protected set
            {
                doubleProperty = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        protected void CreateOrResetProperties(TextBox referencePointXTextBox, TextBox referencePointYTextBox, TextBox angleTextBox)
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
                Angle = new DoubleProperty(angleTextBox);
            }
            else
            {
                doubleProperty.ResetStatus();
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

        protected virtual void OnAngleLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                Angle.UpdateValue();
            }
        }
    }
}
