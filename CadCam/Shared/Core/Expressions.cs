using System.Text.RegularExpressions;

namespace SteelsCAM.CadCam
{
    public static class Expressions
    {
        public static Regex NumericRegex = new("^\\d*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    }
}
