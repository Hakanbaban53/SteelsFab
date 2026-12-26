using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcPolygonInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        private IntProperty? intProperty;

        public int MinSides { get; set; } = 3;

        public int MaxSides { get; set; } = int.MaxValue;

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

        public IntProperty Sides
        {
            get => intProperty ?? throw new UnreachableException("Sides has no value.");
            protected set
            {
                intProperty = value;
                OnPropertyChanged(nameof(Sides));
            }
        }

        protected void CreateOrResetProperties(TextBox centerPointXTextBox, TextBox centerPointYTextBox, TextBox radiusTextBox, TextBox sidesTextBox)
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
            if (intProperty == null)
            {
                Sides = new IntProperty(sidesTextBox);
                Sides.SetValue(6);
            }
            else
            {
                intProperty.ResetStatus();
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

        protected virtual void OnRadiusLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                Radius.UpdateValue();
            }
        }

        protected virtual void OnSidesLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                int num = textBox.Text.ConvertToInt32Safe();
                if (IsValidSides(num))
                {
                    Sides.SetValue(num);
                    Sides.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }

        protected bool IsValidSides(int num)
        {
            return num >= MinSides && num <= MaxSides;
        }
    }
}
