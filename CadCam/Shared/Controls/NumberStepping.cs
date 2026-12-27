using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;

namespace SteelsFab.CadCam.Shared.Controls
{
    /// <summary>
    /// Arrow keys and the mouse wheel step the value of the focused number box, by 1 or by 10 with Shift.
    /// A number box is a text box whose input content type is <see cref="TextInputContentType.Number"/>.
    /// </summary>
    internal static class NumberStepping
    {
        /// <summary>Raised after a step, for a box that applies its value only when the user leaves it.</summary>
        public static readonly RoutedEvent<RoutedEventArgs> SteppedEvent =
            RoutedEvent.Register<TextBox, RoutedEventArgs>("Stepped", RoutingStrategies.Bubble);

        private static bool registered;

        internal static void Register()
        {
            if (registered)
            {
                return;
            }

            registered = true;
            // Tunnelling runs before the text box moves its caret and before a surrounding list scrolls.
            _ = InputElement.KeyDownEvent.AddClassHandler<TextBox>((box, e) =>
            {
                if (e.Key is Key.Up or Key.Down && (e.KeyModifiers & ~KeyModifiers.Shift) == KeyModifiers.None)
                {
                    e.Handled = Step(box, e.Key == Key.Up ? 1 : -1, e.KeyModifiers);
                }
            }, RoutingStrategies.Tunnel);
            _ = InputElement.PointerWheelChangedEvent.AddClassHandler<TextBox>((box, e) =>
            {
                // Only the focused box, so scrolling a form never changes the values that pass under the pointer.
                // Some systems report a wheel turned with Shift held as sideways.
                double turn = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X;
                if (turn != 0 && box.IsFocused)
                {
                    e.Handled = Step(box, Math.Sign(turn), e.KeyModifiers);
                }
            }, RoutingStrategies.Tunnel);
        }

        private static bool Step(TextBox box, int direction, KeyModifiers modifiers)
        {
            if (TextInputOptions.GetContentType(box) != TextInputContentType.Number || box.IsReadOnly)
            {
                return false;
            }

            // Some fields show the unit after the number, as in "5 MM".
            string text = box.Text?.Trim() ?? string.Empty;
            int space = text.IndexOf(' ', StringComparison.Ordinal);
            string number = space < 0 ? text : text[..space];
            CultureInfo culture = CultureInfo.CurrentCulture;
            if (!decimal.TryParse(number, NumberStyles.Float, culture, out decimal value))
            {
                culture = CultureInfo.InvariantCulture;
                if (!decimal.TryParse(number, NumberStyles.Float, culture, out value))
                {
                    return false;
                }
            }

            decimal next = value + (direction * (modifiers.HasFlag(KeyModifiers.Shift) ? 10 : 1));
            // A value that starts positive stays at zero or above; a coordinate that is already negative is free.
            if (value >= 0 && next < 0)
            {
                next = 0;
            }

            string result = next.ToString(culture) + (space < 0 ? string.Empty : text[space..]);
            if (box is DrawingNumericTextBox drawing)
            {
                if (!drawing.Accepts(next.ToString(culture)))
                {
                    return true;
                }

                drawing.Text = result;
                drawing.RaiseEvent(new RoutedEventArgs(DrawingNumericTextBox.UserEditedEvent));
            }
            else
            {
                box.Text = result;
            }

            box.CaretIndex = result.Length;
            box.RaiseEvent(new RoutedEventArgs(SteppedEvent));
            return true;
        }
    }
}
