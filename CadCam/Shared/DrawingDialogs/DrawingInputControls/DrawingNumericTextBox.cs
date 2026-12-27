using SteelsFab.CadCam.Shared.Controls.NumericTextBox;
using SteelsFab.CadCam.Shared.Core;
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal sealed class DrawingNumericTextBox : TextBox
    {
        private const string LockPath = "F0 M2,5 H8 V10 H2 Z M3,6 H7 V9 H3 Z M3,5 V3 A2,2 0 0 1 7,3 V5 H6 V3 A1,1 0 0 0 4,3 V5 Z";
        public static readonly StyledProperty<bool> IsLockedProperty =
            AvaloniaProperty.Register<DrawingNumericTextBox, bool>(nameof(IsLocked));

        /// <summary>Raised after the user changes the text; updates from bindings do not raise it.</summary>
        public static readonly RoutedEvent<RoutedEventArgs> UserEditedEvent =
            RoutedEvent.Register<DrawingNumericTextBox, RoutedEventArgs>("UserEdited", RoutingStrategies.Bubble);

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
            // A geometry belongs to the thread that made it, so it is not shared statically.
            PathIcon lockIcon = new() { Data = Geometry.Parse(LockPath), Width = 10, Height = 10, Margin = new Thickness(1, 0, 2, 0) };
            _ = lockIcon.Bind(IsVisibleProperty, new Binding(nameof(IsLocked)) { Source = this });
            InnerRightContent = lockIcon;
            TextInputOptions.SetContentType(this, TextInputContentType.Number);
        }

        protected override void OnTextInput(TextInputEventArgs e)
        {
            string text = Text ?? string.Empty;
            int start = Math.Min(SelectionStart, SelectionEnd);
            int length = Math.Abs(SelectionEnd - SelectionStart);
            int insertAt = length == 0 ? CaretIndex : start;
            ArgumentNullException.ThrowIfNull(e);
            string proposed = text.Remove(start, length).Insert(insertAt, e.Text ?? string.Empty);
            if (!Accepts(proposed))
            {
                e.Handled = true;
                return;
            }
            base.OnTextInput(e);
            RaiseEvent(new RoutedEventArgs(UserEditedEvent));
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
                string? before = Text;
                base.OnKeyDown(e);
                if (e.Key is Key.Back or Key.Delete && before != Text)
                {
                    RaiseEvent(new RoutedEventArgs(UserEditedEvent));
                }
            }
        }

        protected override void OnLostFocus(FocusChangedEventArgs e)
        {
            if (RestoreInvalidOnBlur)
            {
                if (!double.TryParse(Text, out double number) || !double.IsFinite(number)
                    || !NumericTextValidation.IsValid(Text, TextBoxType, IsInputPositiveOnly, IsInputNonZeroPositiveOnly)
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

        internal bool Accepts(string text)
        {
            return NumericTextValidation.IsValid(text, TextBoxType, IsInputPositiveOnly, IsInputNonZeroPositiveOnly) && IsWithinRange(text);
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
