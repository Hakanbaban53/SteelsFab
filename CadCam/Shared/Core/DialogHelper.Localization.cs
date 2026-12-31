using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using SteelsFab.Data;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class DialogHelper
    {
        internal static void ApplyLocalizedResources(Control control, string section)
        {
            control.SetResources(LocalizedText.GetSection("Wpf." + section, CultureInfo.CurrentUICulture)
                .Select(entry => new KeyValuePair<object, object?>(entry.Key,
                    entry.Value.Replace("%PRODUCT%", ProductIdentity.Name, System.StringComparison.Ordinal))));
        }

        internal static string? FindLocalizedResource(Control control, string key)
        {
            return control.Resources.TryGetResource(key, control.ActualThemeVariant, out object? value) ? value as string : null;
        }

        internal static void ReportInvalidNumber(TextBox input)
        {
            input.Classes.Set("invalid", true);
            ToolTip.SetTip(input, LocalizedText.Get("Messages.INVALID_PROPERTY_VALUE_MESSAGE"));
            _ = input.Focus();
            input.SelectAll();
        }

        internal static void ClearInvalidNumber(TextBox input)
        {
            input.Classes.Set("invalid", false);
            ToolTip.SetTip(input, null);
        }
    }
}
