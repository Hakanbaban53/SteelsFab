using SteelsCAM.CadCam.Controls.NumericTextBox;
namespace SteelsCAM.CadCam.Shared.Controls.NumericTextBox
{
    internal static class NumericTextValidation
    {
        internal static bool IsValid(string text, NumericTextBoxType type, bool positiveOnly, bool nonZeroPositiveOnly)
        {
            if (text.Length == 0 || ((positiveOnly || nonZeroPositiveOnly) && text[0] == '-'))
            {
                return false;
            }

            if (text.Length == 1 && !char.IsNumber(text[0]))
            {
                text += "0";
            }

            return type == NumericTextBoxType.Int
                ? int.TryParse(text, out int integer) && (!nonZeroPositiveOnly || integer > 0)
                : double.TryParse(text, out _);
        }
    }
}
