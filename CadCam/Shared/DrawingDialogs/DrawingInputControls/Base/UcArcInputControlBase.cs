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

        private DoubleProperty? doubleProperty_1;

        private DoubleProperty? doubleProperty_2;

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
            get => doubleProperty_1 ?? throw new UnreachableException("StartAngle has no value.");
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(StartAngle));
            }
        }

        public DoubleProperty EndAngle
        {
            get => doubleProperty_2 ?? throw new UnreachableException("EndAngle has no value.");
            protected set
            {
                doubleProperty_2 = value;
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
            if (doubleProperty_1 == null)
            {
                StartAngle = new DoubleProperty(startAngleTextBox);
            }
            else
            {
                doubleProperty_1.ResetStatus();
            }
            if (doubleProperty_2 == null)
            {
                EndAngle = new DoubleProperty(endAngleTextBox);
            }
            else
            {
                doubleProperty_2.ResetStatus();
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

        protected virtual bool CanMoveFocusFromStartAngle(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (StartAngle.Status == CommandEnums.InputPropertyStatus.Unlocked || StartAngle.Status == CommandEnums.InputPropertyStatus.Locked) && !StartAngle.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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

        protected virtual void OnStartAngleLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                StartAngle.UpdateValue();
            }
        }

        protected virtual void OnEndAngleLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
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
