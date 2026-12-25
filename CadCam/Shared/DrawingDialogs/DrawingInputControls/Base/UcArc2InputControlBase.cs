using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcArc2InputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty_0;

        private DoubleProperty? doubleProperty_0;

        private DoubleProperty? doubleProperty_1;

        private DoubleProperty? doubleProperty_2;

        private double double_0;

        public double MaxSides { get; set; } = double.MaxValue;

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

        public DoubleProperty Radius
        {
            get => doubleProperty_2 ?? throw new UnreachableException("Radius has no value.");
            protected set
            {
                doubleProperty_2 = value;
                OnPropertyChanged(nameof(Radius));
            }
        }

        public double MinRadius
        {
            get => double_0;
            protected set
            {
                double_0 = value;
                OnPropertyChanged(nameof(MinRadius));
            }
        }

        protected void CreateOrResetProperties(TextBox startPointXTextBox, TextBox startPointYTextBox, TextBox lengthTextBox, TextBox angleTextBox, TextBox radiusTextBox)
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
            if (doubleProperty_2 == null)
            {
                Radius = new DoubleProperty(radiusTextBox);
            }
            else
            {
                doubleProperty_2.ResetStatus();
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

        protected virtual bool CanMoveFocusFromRadius(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (Radius.Status == CommandEnums.InputPropertyStatus.Unlocked || Radius.Status == CommandEnums.InputPropertyStatus.Locked) && !Radius.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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

        protected virtual void OnRadiusLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                Radius.UpdateValue();
            }
        }

        protected bool IsValidRadius(double double1)
        {
            return !double1.LessThanInP4(MinRadius) && !double1.GreaterThanInP4(MaxSides);
        }

        protected void AdvanceArcFocus(CommandEnums.CommandStatusExtended commandStatus, Avalonia.Input.Key key, TextBox txtLength, TextBox txtAngle, TextBox txtRadius, TextBox txtStartPointX, TextBox txtStartPointY)
        {
            if (key != Avalonia.Input.Key.Enter)
            {
                return;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        Control? focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null)
                        {
                            if (focusedElement2.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, CanMoveFocusFromLength(txtLength));
                            }
                            else if (focusedElement2.Equals(txtAngle))
                            {
                                MoveFocus(txtAngle, null);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement3 = GetFocusedElement();
                        if (focusedElement3 != null && focusedElement3.Equals(txtRadius) && IsValidRadius(txtRadius.Text.ConvertToDoubleSafe()))
                        {
                            OnRadiusLostFocus(txtRadius);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement == null)
                        {
                            break;
                        }
                        if (focusedElement.Equals(txtStartPointX))
                        {
                            MoveFocus(txtStartPointX, txtStartPointY, CanMoveFocusFromStartPointX(txtStartPointX));
                            if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtStartPointY, txtLength);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtLength, CanMoveFocusFromStartPointY(txtStartPointY));
                            if (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                StartPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }
    }
}
