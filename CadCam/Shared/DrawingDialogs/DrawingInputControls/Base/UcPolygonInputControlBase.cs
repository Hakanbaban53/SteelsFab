using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcPolygonInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty_0;

        private DoubleProperty? doubleProperty_0;

        private IntProperty? intProperty_0;

        public int MinSides { get; set; } = 3;

        public int MaxSides { get; set; } = int.MaxValue;

        public UnitPointProperty CenterPoint
        {
            get => unitPointProperty_0 ?? throw new UnreachableException("CenterPoint has no value.");
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        public DoubleProperty Radius
        {
            get => doubleProperty_0 ?? throw new UnreachableException("Radius has no value.");
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Radius));
            }
        }

        public IntProperty Sides
        {
            get => intProperty_0 ?? throw new UnreachableException("Sides has no value.");
            protected set
            {
                intProperty_0 = value;
                OnPropertyChanged(nameof(Sides));
            }
        }

        protected void CreateOrResetProperties(TextBox centerPointXTextBox, TextBox centerPointYTextBox, TextBox radiusTextBox, TextBox sidesTextBox)
        {
            if (unitPointProperty_0 == null)
            {
                CenterPoint = new UnitPointProperty(centerPointXTextBox, centerPointYTextBox);
            }
            else
            {
                unitPointProperty_0.ResetStatus();
            }
            if (doubleProperty_0 == null)
            {
                Radius = new DoubleProperty(radiusTextBox);
            }
            else
            {
                doubleProperty_0.ResetStatus();
            }
            if (intProperty_0 == null)
            {
                Sides = new IntProperty(sidesTextBox);
                Sides.SetValue(6);
            }
            else
            {
                intProperty_0.ResetStatus();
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
            }
        }

        protected virtual void OnSidesLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                int num = textBox0.Text.ConvertToInt32Safe();
                if (IsValidSides(num))
                {
                    Sides.SetValue(num);
                    Sides.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }

        protected bool IsValidSides(int int0)
        {
            return int0 >= MinSides && int0 <= MaxSides;
        }
    }
}
