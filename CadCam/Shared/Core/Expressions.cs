using System.Text.RegularExpressions;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static partial class Expressions
    {
        public static readonly Regex NumericRegex = NumericPattern();

        [GeneratedRegex(@"^\d*$")]
        private static partial Regex NumericPattern();
    }
}
