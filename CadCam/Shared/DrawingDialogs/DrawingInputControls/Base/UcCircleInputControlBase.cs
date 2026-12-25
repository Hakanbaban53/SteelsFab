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

        private DoubleProperty? doubleProperty_1;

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
            get => doubleProperty_1 ?? throw new UnreachableException("Diameter has no value.");
            protected set
            {
                doubleProperty_1 = value;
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
            if (doubleProperty_1 == null)
            {
                Diameter = new DoubleProperty(diameterTextBox);
            }
            else
            {
                doubleProperty_1.ResetStatus();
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

        protected virtual bool CanMoveFocusFromRadius(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (Radius.Status == CommandEnums.InputPropertyStatus.Unlocked || Radius.Status == CommandEnums.InputPropertyStatus.Locked) && !Radius.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromDiameter(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (Diameter.Status == CommandEnums.InputPropertyStatus.Unlocked || Diameter.Status == CommandEnums.InputPropertyStatus.Locked) && !Diameter.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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

        protected virtual void OnRadiusLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                Radius.UpdateValue();
                if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                {
                    Diameter.SetStatus(CommandEnums.InputPropertyStatus.Unlocked);
                    Diameter.SetValue(Radius.Value * 2.0);
                    Diameter.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }

        protected virtual void OnDiameterLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                Diameter.UpdateValue();
                if (Diameter.Status == CommandEnums.InputPropertyStatus.Locked)
                {
                    Radius.SetStatus(CommandEnums.InputPropertyStatus.Unlocked);
                    Radius.SetValue(Diameter.Value / 2.0);
                    Radius.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }
    }
}
