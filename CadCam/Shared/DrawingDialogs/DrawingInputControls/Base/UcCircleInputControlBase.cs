using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcCircleInputControlBase : UcDrawingInputControlBase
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

        public DoubleProperty Radius
        {
            get => doubleProperty ?? throw new UnreachableException("Radius has no value.");
            protected set
            {
                doubleProperty = value;
                OnPropertyChanged(nameof(Radius));
            }
        }

        public DoubleProperty Diameter
        {
            get => otherDoubleProperty ?? throw new UnreachableException("Diameter has no value.");
            protected set
            {
                otherDoubleProperty = value;
                OnPropertyChanged(nameof(Diameter));
            }
        }

        protected void CreateOrResetProperties(TextBox centerPointXTextBox, TextBox centerPointYTextBox, TextBox radiusTextBox, TextBox diameterTextBox)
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
                Radius = new DoubleProperty(radiusTextBox);
            }
            else
            {
                doubleProperty.ResetStatus();
            }
            if (otherDoubleProperty == null)
            {
                Diameter = new DoubleProperty(diameterTextBox);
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

        protected virtual bool CanMoveFocusFromRadius(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (Radius.Status == CommandEnums.InputPropertyStatus.Unlocked || Radius.Status == CommandEnums.InputPropertyStatus.Locked) && !Radius.Value.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromDiameter(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (Diameter.Status == CommandEnums.InputPropertyStatus.Unlocked || Diameter.Status == CommandEnums.InputPropertyStatus.Locked) && !Diameter.Value.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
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

        protected override void OnValueTyped(TextBox field)
        {
            if (field == Radius.TextBox)
            {
                Follow(Radius, Diameter, 2.0);
            }
            else if (field == Diameter.TextBox)
            {
                Follow(Diameter, Radius, 0.5);
            }
        }

        /// <summary>Radius and diameter are one measurement: typing either locks both.</summary>
        private static void Follow(DoubleProperty typed, DoubleProperty other, double factor)
        {
            other.ResetStatus();
            if (typed.Status == CommandEnums.InputPropertyStatus.Locked)
            {
                other.SetValue(typed.Value * factor);
                other.SetStatus(CommandEnums.InputPropertyStatus.Locked);
            }
        }

        protected virtual void OnRadiusLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                Radius.UpdateValue();
                if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                {
                    Follow(Radius, Diameter, 2.0);
                }
            }
        }

        protected virtual void OnDiameterLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                Diameter.UpdateValue();
                if (Diameter.Status == CommandEnums.InputPropertyStatus.Locked)
                {
                    Follow(Diameter, Radius, 0.5);
                }
            }
        }
    }
}
