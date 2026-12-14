using System;
using System.Globalization;
using System.Windows.Controls;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.ValidationRules;

public class MaximumValueValidationRule : ValidationRule
{
	public MaximumValueValidationRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo ultureInfo)
	{
		double result = 0.0;
		if (value != null && double.TryParse(value.ToString(), out result))
		{
			double.TryParse(value.ToString(), out result);
			double num = Math.Ceiling(CommonConstants.GetMaximumSheetLength());
			if (!(result > num) && result > 0.0)
			{
				return ValidationResult.ValidResult;
			}
			return new ValidationResult(isValid: false, "Maximum value allowed is " + num);
		}
		return new ValidationResult(isValid: false, null);
	}
}
