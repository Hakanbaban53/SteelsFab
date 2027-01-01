using System.Diagnostics;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcRectangleInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty;

        private DoubleProperty? doubleProperty;

        private DoubleProperty? otherDoubleProperty;

        public UnitPointProperty StartPoint
        {
            get => unitPointProperty ?? throw new UnreachableException("StartPoint has no value.");
            protected set
            {
                unitPointProperty = value;
                OnPropertyChanged(nameof(StartPoint));
            }
        }

        public DoubleProperty RectangleWidth
        {
            get => doubleProperty ?? throw new UnreachableException("RectangleWidth has no value.");
            protected set
            {
                doubleProperty = value;
                OnPropertyChanged(nameof(RectangleWidth));
            }
        }

        public DoubleProperty RectangleHeight
        {
            get => otherDoubleProperty ?? throw new UnreachableException("RectangleHeight has no value.");
            protected set
            {
                otherDoubleProperty = value;
                OnPropertyChanged(nameof(RectangleHeight));
            }
        }

        protected void CreateOrResetProperties(TextBox startPointXTextBox, TextBox startPointYTextBox, TextBox rectangleWidthTextBox, TextBox rectangleHeightTextBox)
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
                RectangleWidth = new DoubleProperty(rectangleWidthTextBox);
            }
            else
            {
                doubleProperty.ResetStatus();
            }
            if (otherDoubleProperty == null)
            {
                RectangleHeight = new DoubleProperty(rectangleHeightTextBox);
            }
            else
            {
                otherDoubleProperty.ResetStatus();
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
                RectangleWidth.UpdateValue();
            }
        }

        protected virtual void OnWidthLostFocus(TextBox textBox)
        {
            if (IsLostFocusEligible(textBox))
            {
                RectangleHeight.UpdateValue();
            }
        }
    }
}
