using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcArcInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        private DoubleProperty? otherDoubleProperty;

        private DoubleProperty? secondDoubleProperty;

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

        public DoubleProperty StartAngle
        {
            get => otherDoubleProperty ?? throw new UnreachableException("StartAngle has no value.");
            protected set
            {
                otherDoubleProperty = value;
                OnPropertyChanged(nameof(StartAngle));
            }
        }

        public DoubleProperty EndAngle
        {
            get => secondDoubleProperty ?? throw new UnreachableException("EndAngle has no value.");
            protected set
            {
                secondDoubleProperty = value;
                OnPropertyChanged(nameof(EndAngle));
            }
        }

        protected void CreateOrResetProperties(TextBox centerPointXTextBox, TextBox centerPointYTextBox, TextBox radiusTextBox, TextBox startAngleTextBox, TextBox endAngleTextBox)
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
                StartAngle = new DoubleProperty(startAngleTextBox);
            }
            else
            {
                otherDoubleProperty.ResetStatus();
            }
            if (secondDoubleProperty == null)
            {
                EndAngle = new DoubleProperty(endAngleTextBox);
            }
            else
            {
                secondDoubleProperty.ResetStatus();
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

        protected virtual bool CanMoveFocusFromStartAngle(TextBox textBox)
        {
            return IsLostFocusEligible(textBox) && (StartAngle.Status == CommandEnums.InputPropertyStatus.Unlocked || StartAngle.Status == CommandEnums.InputPropertyStatus.Locked) && !StartAngle.Value.EqualsInPrecision4(textBox.Text.ConvertToDoubleSafe());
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

        protected virtual void OnStartAngleLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                StartAngle.UpdateValue();
            }
        }

        protected virtual void OnEndAngleLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                EndAngle.UpdateValue();
            }
        }

        protected UnitPoint GetStartPoint()
        {
            return HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, roundToWhole: false);
        }

        protected UnitPoint GetEndPoint()
        {
            return HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, roundToWhole: false);
        }
    }
}
