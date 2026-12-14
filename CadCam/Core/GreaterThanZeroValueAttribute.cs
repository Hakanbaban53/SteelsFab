using System;
using System.ComponentModel.DataAnnotations;

namespace SteelsCAM.CadCam;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class GreaterThanZeroValueAttribute : ValidationAttribute
{
	public override bool IsValid(object value)
	{
		double result = 0.0;
		if (value != null && double.TryParse(value.ToString(), out result))
		{
			double.TryParse(value.ToString(), out result);
			if (result <= 0.0)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
