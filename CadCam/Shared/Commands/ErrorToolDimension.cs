
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal static class ErrorToolDimension
    {
        public static double GetToolLength()
        {
            return 5.0 * CommonConstants.MMScan;
        }
    }
}
