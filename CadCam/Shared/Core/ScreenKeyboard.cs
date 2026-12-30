using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>The keyboard that covers half of a phone's screen as soon as a text field has the focus.</summary>
    internal static class ScreenKeyboard
    {
        /// <summary>Whether focusing a text field opens a keyboard on the screen, so only a tap on the field should do it.</summary>
        internal static bool OpensOnFocus { get; set; } = Application.Current?.ApplicationLifetime is IActivityApplicationLifetime;

        /// <summary>
        /// Puts the focus in a field that the program chose. With a screen keyboard this only moves on from a field in
        /// <paramref name="form"/> that is being typed in; it never opens the keyboard.
        /// </summary>
        internal static void FocusField(Control form, Control? field)
        {
            if (!OpensOnFocus || form.IsKeyboardFocusWithin)
            {
                _ = field?.Focus();
            }
        }
    }
}
