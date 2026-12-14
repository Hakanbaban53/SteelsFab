using System.Globalization;
using System.Windows.Controls;

namespace SteelsCAM.CadCam.ValidationRules;

public class GreaterThanZeroValidationRule : ValidationRule
{
	public GreaterThanZeroValidationRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo ultureInfo)
	{
		double result = 0.0;
		if (value != null && double.TryParse(value.ToString(), out result))
		{
			double.TryParse(value.ToString(), out result);
			if (result <= 0.0)
			{
				return new ValidationResult(isValid: false, null);
			}
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, null);
	}
}
