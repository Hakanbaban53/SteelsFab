using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace SteelsCAM.CadCam.ValidationRules;

public class MarkingEmptyStringValidationRule : ValidationRule
{
	private const string string_0 = "[^0-9.]";

	public MarkingEmptyStringValidationRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo ultureInfo)
	{
		string text = Regex.Replace(value.ToString(), "[^0-9.]", string.Empty);
		if (value != null && !string.IsNullOrEmpty(text.Trim()))
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, null);
	}
}
