using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;

namespace SteelsFab.CadCam.Shared.Controls.NumericTextBox
{
    internal sealed partial class MarkingCustomTextBox : TextBox
    {
        [GeneratedRegex(@"^[0-9]*(\.[0-9]{0,4})?$", RegexOptions.CultureInvariant)]
        private static partial Regex NumberPattern();

        public static readonly StyledProperty<string> UnitTypeProperty =
            AvaloniaProperty.Register<MarkingCustomTextBox, string>(nameof(UnitType), "MM");

        protected override Type StyleKeyOverride => typeof(TextBox);

        public string UnitType
        {
            get => GetValue(UnitTypeProperty);
            set => SetValue(UnitTypeProperty, value);
        }

        public MarkingCustomTextBox()
        {
            TextChanged += (_, _) => DialogHelper.ClearInvalidNumber(this);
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
            if (!IsValidTyping(proposed, UnitType))
            {
                e.Handled = true;
                return;
            }
            base.OnTextInput(e);
        }

        protected override void OnGotFocus(FocusChangedEventArgs e)
        {
            base.OnGotFocus(e);
            SelectAll();
        }

        protected override void OnLostFocus(FocusChangedEventArgs e)
        {
            if (IsValidValue(Text, UnitType))
            {
                SetCurrentValue(TextProperty, $"{StripUnit(Text, UnitType)} {UnitType}");
            }

            base.OnLostFocus(e);
        }

        internal static bool IsValidTyping(string text, string unitType)
        {
            return NumberPattern().IsMatch(StripUnit(text, unitType));
        }

        internal static bool IsValidValue(string? text, string unitType)
        {
            string number = StripUnit(text, unitType);
            return number == "." ||
                (double.TryParse(number, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double value) && double.IsFinite(value));
        }

        private static string StripUnit(string? text, string unitType)
        {
            text = text?.Trim() ?? string.Empty;
            string suffix = " " + unitType;
            return text.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) ? text[..^suffix.Length].TrimEnd() : text;
        }
    }
}
