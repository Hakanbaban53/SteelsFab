using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcArc2InputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        private DoubleProperty? otherDoubleProperty;

        private DoubleProperty? secondDoubleProperty;

        private double currentRadius;

        public double MaxSides { get; set; } = double.MaxValue;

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

        public DoubleProperty Radius
        {
            get => secondDoubleProperty ?? throw new UnreachableException("Radius has no value.");
            protected set
            {
                secondDoubleProperty = value;
                OnPropertyChanged(nameof(Radius));
            }
        }

        public double MinRadius
        {
            get => currentRadius;
            protected set
            {
                currentRadius = value;
                OnPropertyChanged(nameof(MinRadius));
            }
        }

        protected void CreateOrResetProperties(TextBox startPointXTextBox, TextBox startPointYTextBox, TextBox lengthTextBox, TextBox angleTextBox, TextBox radiusTextBox)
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
            if (secondDoubleProperty == null)
            {
                Radius = new DoubleProperty(radiusTextBox);
            }
            else
            {
                secondDoubleProperty.ResetStatus();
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

        protected virtual void OnRadiusLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                Radius.UpdateValue();
            }
        }

        protected bool IsValidRadius(double radius)
        {
            return !radius.LessThanInP4(MinRadius) && !radius.GreaterThanInP4(MaxSides);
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
                        Control? otherFocusedElement = GetFocusedElement();
                        if (otherFocusedElement != null)
                        {
                            if (otherFocusedElement.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, HasNewValue(txtLength, Length.Value));
                            }
                            else if (otherFocusedElement.Equals(txtAngle))
                            {
                                MoveFocus(txtAngle, null);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? secondFocusedElement = GetFocusedElement();
                        if (secondFocusedElement != null && secondFocusedElement.Equals(txtRadius) && IsValidRadius(txtRadius.Text.ConvertToDoubleSafe()))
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
                            MoveFocus(txtStartPointX, txtStartPointY, HasNewValue(txtStartPointX, StartPoint.Point.X));
                            if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtStartPointY, txtLength);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtLength, HasNewValue(txtStartPointY, StartPoint.Point.Y));
                            if (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                StartPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
        }
    }
}
