using System.Globalization;
using System.Windows.Controls;

namespace SteelsCAM.CadCam.ValidationRules;

public class EmptyStringValidationRule : ValidationRule
{
	public EmptyStringValidationRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo ultureInfo)
	{
		if (value != null && !string.IsNullOrEmpty(value.ToString().Trim()))
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, null);
	}
}
