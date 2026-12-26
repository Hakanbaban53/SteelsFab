using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcEllipseInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        private DoubleProperty? otherDoubleProperty;

        public UnitPointProperty CenterPoint
        {
            get => unitPointProperty ?? throw new UnreachableException("CenterPoint has no value.");
            protected set
            {
                unitPointProperty = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        public DoubleProperty XRadius
        {
            get => doubleProperty ?? throw new UnreachableException("XRadius has no value.");
            protected set
            {
                doubleProperty = value;
                OnPropertyChanged(nameof(XRadius));
            }
        }

        public DoubleProperty YRadius
        {
            get => otherDoubleProperty ?? throw new UnreachableException("YRadius has no value.");
            protected set
            {
                otherDoubleProperty = value;
                OnPropertyChanged(nameof(YRadius));
            }
        }

        protected void CreateOrResetProperties(TextBox centerPointXTextBox, TextBox centerPointYTextBox, TextBox xRadiusTextBox, TextBox yRadiusTextBox)
        {
            if (unitPointProperty == null)
            {
                CenterPoint = new UnitPointProperty(centerPointXTextBox, centerPointYTextBox);
            }
            else
            {
                unitPointProperty.ResetStatus();
            }
            if (doubleProperty == null)
            {
                XRadius = new DoubleProperty(xRadiusTextBox);
            }
            else
            {
                doubleProperty.ResetStatus();
            }
            if (otherDoubleProperty == null)
            {
                YRadius = new DoubleProperty(yRadiusTextBox);
            }
            else
            {
                otherDoubleProperty.ResetStatus();
            }
        }

        protected virtual bool CanMoveFocusFromCenterPointX(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.X.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromCenterPointY(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.Y.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromYRadius(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (YRadius.Status == CommandEnums.InputPropertyStatus.Unlocked || YRadius.Status == CommandEnums.InputPropertyStatus.Locked) && !YRadius.Value.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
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

        protected virtual void OnXRadiusLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                XRadius.UpdateValue();
            }
        }

        protected virtual void OnYRadiusLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                YRadius.UpdateValue();
            }
        }

        protected static double GetRadius(double diameter)
        {
            return (diameter / 2.0).RoundToThreePrecision();
        }

        protected static double GetDiameter(double radius)
        {
            return (radius * 2.0).RoundToThreePrecision();
        }
    }
}
