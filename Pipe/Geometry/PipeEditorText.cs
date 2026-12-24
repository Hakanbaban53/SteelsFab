using System.Globalization;

namespace SteelsCAM.Pipe.Geometry
{
    internal static class PipeEditorText
    {
        internal static string PipeText(string key)
        {
            return Localization.LocalizedText.GetRequired("Pipe." + key);
        }

        internal static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        internal static bool TryNumber(string? text, out double value)
        {
            // The host keeps CurrentCulture invariant for the legacy calculators.
            // Dimension fields use the display language and never accept grouped numbers.
            if ((double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentUICulture.NumberFormat, out value)
                || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                || double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)) && IsFinite(value))
            {
                return true;
            }

            value = 0;
            return false;
        }

        internal static string Format(double value)
        {
            return value.ToString("0.###", CultureInfo.CurrentUICulture.NumberFormat);
        }
    }
}
