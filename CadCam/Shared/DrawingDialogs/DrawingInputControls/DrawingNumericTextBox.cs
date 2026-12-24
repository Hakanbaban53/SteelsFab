using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using SteelsCAM.CadCam.Controls.NumericTextBox;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public sealed class DrawingNumericTextBox : TextBox
    {
        private static readonly Geometry LockGeometry = Geometry.Parse("F0 M2,5 H8 V10 H2 Z M3,6 H7 V9 H3 Z M3,5 V3 A2,2 0 0 1 7,3 V5 H6 V3 A1,1 0 0 0 4,3 V5 Z");
        public static readonly StyledProperty<bool> IsLockedProperty =
            AvaloniaProperty.Register<DrawingNumericTextBox, bool>(nameof(IsLocked));

        protected override Type StyleKeyOverride => typeof(TextBox);

        public bool IsLocked
        {
            get => GetValue(IsLockedProperty);
            set => SetValue(IsLockedProperty, value);
        }

        public bool IsInputNonZeroPositiveOnly { get; set; }
        public bool IsInputPositiveOnly { get; set; }
        public bool RestoreInvalidOnBlur { get; set; }
        public double MinValue { get; set; } = double.NaN;
        public double MaxValue { get; set; } = double.NaN;
        public NumericTextBoxType TextBoxType { get; set; }
        private string? previousText;

        public DrawingNumericTextBox()
        {
            Classes.Add("drawing-input-number");
            PathIcon lockIcon = new() { Data = LockGeometry, Width = 10, Height = 10, Margin = new Thickness(1, 0, 2, 0) };
            _ = lockIcon.Bind(IsVisibleProperty, new Binding(nameof(IsLocked)) { Source = this });
            InnerRightContent = lockIcon;
        }

        protected override void OnTextInput(TextInputEventArgs e)
        {
            string text = Text ?? string.Empty;
            int start = Math.Min(SelectionStart, SelectionEnd);
            int length = Math.Abs(SelectionEnd - SelectionStart);
            int insertAt = length == 0 ? CaretIndex : start;
            ArgumentNullException.ThrowIfNull(e);
            string proposed = text.Remove(start, length).Insert(insertAt, e.Text ?? string.Empty);
            if (!Shared.Controls.NumericTextBox.NumericTextValidation.IsValid(proposed, TextBoxType, IsInputPositiveOnly, IsInputNonZeroPositiveOnly)
                || !IsWithinRange(proposed))
            {
                e.Handled = true;
                return;
            }
            base.OnTextInput(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
            else
            {
                base.OnKeyDown(e);
            }
        }

        protected override void OnLostFocus(FocusChangedEventArgs e)
        {
            if (RestoreInvalidOnBlur)
            {
                if (!double.TryParse(Text, out double number) || !double.IsFinite(number)
                    || !Shared.Controls.NumericTextBox.NumericTextValidation.IsValid(Text, TextBoxType, IsInputPositiveOnly, IsInputNonZeroPositiveOnly)
                    || !IsWithinRange(Text))
                {
                    SetCurrentValue(TextProperty, previousText);
                }
            }
            else if (string.IsNullOrEmpty(Text))
            {
                SetCurrentValue(TextProperty, IsInputNonZeroPositiveOnly ? "1" : "0");
            }

            base.OnLostFocus(e);
        }

        protected override void OnGotFocus(FocusChangedEventArgs e)
        {
            base.OnGotFocus(e);
            previousText = Text;
            SelectAll();
        }

        private bool IsWithinRange(string text)
        {
            if (double.IsNaN(MinValue) || double.IsNaN(MaxValue))
            {
                return true;
            }

            if (TextBoxType == NumericTextBoxType.Int)
            {
                int value = text.ConvertToInt32Safe();
                return value >= MinValue && value <= MaxValue;
            }
            double number = text.ConvertToDoubleSafe();
            return !number.LessThanInP4(MinValue) && !number.GreaterThanInP4(MaxValue);
        }
    }
}
