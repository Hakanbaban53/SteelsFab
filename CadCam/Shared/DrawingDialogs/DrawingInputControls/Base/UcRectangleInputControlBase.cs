using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using Avalonia.Controls;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcRectangleInputControlBase : UcDrawingInputControlBase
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

        public DoubleProperty RectangleWidth
        {
            get => doubleProperty_0 ?? throw new UnreachableException("RectangleWidth has no value.");
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(RectangleWidth));
            }
        }

        public DoubleProperty RectangleHeight
        {
            get => doubleProperty_1 ?? throw new UnreachableException("RectangleHeight has no value.");
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(RectangleHeight));
            }
        }

        protected void CreateOrResetProperties(TextBox startPointXTextBox, TextBox startPointYTextBox, TextBox rectangleWidthTextBox, TextBox rectangleHeightTextBox)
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
                RectangleWidth = new DoubleProperty(rectangleWidthTextBox);
            }
            else
            {
                doubleProperty_0.ResetStatus();
            }
            if (doubleProperty_1 == null)
            {
                RectangleHeight = new DoubleProperty(rectangleHeightTextBox);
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

        protected virtual bool CanMoveFocusFromWidth(TextBox textBox0)
        {
            return IsLostFocusEligible(textBox0) && (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Unlocked || RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked) && !RectangleWidth.Value.EqualsInPrecision4(textBox0.Text.ConvertToDoubleSafe());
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
                RectangleWidth.UpdateValue();
            }
        }

        protected virtual void OnWidthLostFocus(TextBox textBox0)
        {
            if (IsLostFocusEligible(textBox0))
            {
                RectangleHeight.UpdateValue();
            }
        }
    }
}
