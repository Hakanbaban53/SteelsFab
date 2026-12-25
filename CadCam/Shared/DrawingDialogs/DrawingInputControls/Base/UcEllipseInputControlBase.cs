using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcEllipseInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty_0;

        private DoubleProperty? doubleProperty_0;

        private DoubleProperty? doubleProperty_1;

        public UnitPointProperty CenterPoint
        {
            get => unitPointProperty_0 ?? throw new UnreachableException("CenterPoint has no value.");
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        public DoubleProperty XRadius
        {
            get => doubleProperty_0 ?? throw new UnreachableException("XRadius has no value.");
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(XRadius));
            }
        }

        public DoubleProperty YRadius
        {
            get => doubleProperty_1 ?? throw new UnreachableException("YRadius has no value.");
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(YRadius));
            }
        }

        protected void CreateOrResetProperties(TextBox centerPointXTextBox, TextBox centerPointYTextBox, TextBox xRadiusTextBox, TextBox yRadiusTextBox)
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
                XRadius = new DoubleProperty(xRadiusTextBox);
            }
            else
            {
                doubleProperty_0.ResetStatus();
            }
            if (doubleProperty_1 == null)
            {
                YRadius = new DoubleProperty(yRadiusTextBox);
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

        protected virtual bool CanMoveFocusFromYRadius(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (YRadius.Status == CommandEnums.InputPropertyStatus.Unlocked || YRadius.Status == CommandEnums.InputPropertyStatus.Locked) && !YRadius.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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

        protected virtual void OnXRadiusLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                XRadius.UpdateValue();
            }
        }

        protected virtual void OnYRadiusLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                YRadius.UpdateValue();
            }
        }

        protected static double GetRadius(double double0)
        {
            return (double0 / 2.0).RoundToThreePrecision();
        }

        protected static double GetDiameter(double double0)
        {
            return (double0 * 2.0).RoundToThreePrecision();
        }
    }
}
