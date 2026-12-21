using System.Text.RegularExpressions;

namespace SteelsCAM.CadCam
{
    public static partial class Expressions
    {
        public static readonly Regex NumericRegex = NumericPattern();

        [GeneratedRegex(@"^\d*$")]
        private static partial Regex NumericPattern();
    }
}
