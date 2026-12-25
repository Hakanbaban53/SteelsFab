using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcStartLengthAngleInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty_0;

        private DoubleProperty? doubleProperty_0;

        private DoubleProperty? doubleProperty_1;

        public UnitPointProperty StartPoint
        {
            get => unitPointProperty_0 ?? throw new UnreachableException("StartPoint has no value.");
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(StartPoint));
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

        protected void CreateOrResetProperties(TextBox startPointXTextBox, TextBox startPointYTextBox, TextBox lengthTextBox, TextBox angleTextBox)
        {
            if (unitPointProperty_0 == null)
            {
                StartPoint = new UnitPointProperty(startPointXTextBox, startPointYTextBox);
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

        protected virtual bool CanMoveFocusFromStartPointX(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.X.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromStartPointY(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.Y.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromLength(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (Length.Status == CommandEnums.InputPropertyStatus.Unlocked || Length.Status == CommandEnums.InputPropertyStatus.Locked) && !Length.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual bool CanMoveFocusFromAngle(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (Angle.Status == CommandEnums.InputPropertyStatus.Unlocked || Angle.Status == CommandEnums.InputPropertyStatus.Locked) && !Angle.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
        }

        protected virtual void OnStartPointXLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                StartPoint.UpdatePointX();
            }
        }

        protected virtual void OnStartPointYLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                StartPoint.UpdatePointY();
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
