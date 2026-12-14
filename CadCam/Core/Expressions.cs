using System.Text.RegularExpressions;

namespace SteelsCAM.CadCam;

public class Expressions
{
	public static Regex NumericRegex = new Regex("^\\d*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
}
