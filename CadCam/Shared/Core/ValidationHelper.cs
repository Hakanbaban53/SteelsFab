using System.Text.RegularExpressions;

namespace SteelsCAM.CadCam;

public class ValidationHelper
{
	public static bool IsNumeric(string string_0)
	{
		return Regex.IsMatch(string_0.Trim(), "^(([0-9]+)|([0-9]*[.][0-9]+))$");
	}

	public static bool IsInteger(string string_0)
	{
		return Regex.IsMatch(string_0.Trim(), "^([0-9]+)$");
	}

	public static bool IsNaturalNumber(string string_0)
	{
		return Regex.IsMatch(string_0.Trim(), "^([1-9][0-9]*)$");
	}

	public static bool IsRealNumber(string string_0)
	{
		return Regex.IsMatch(string_0.Trim(), "^(-?)(([0-9]+)|([0-9]*[.][0-9]+))$");
	}

	public static bool IsNumberInRange(double double_0, double double_1, double double_2)
	{
		if (double_0 >= double_1)
		{
			return double_0 <= double_2;
		}
		return false;
	}

	public static bool IsAlphabets(string string_0)
	{
		return Regex.IsMatch(string_0, "^[a-zA-z ]{1,}$");
	}

	public static bool IsAlphaNumeric(string string_0)
	{
		return Regex.IsMatch(string_0, "^[a-zA-z 0-9]{1,}$");
	}
}
