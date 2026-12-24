
using SteelsCAM.CadCam.Shared.ShapeHelpers;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal static class ErrorToolDimension
    {
        public static double GetToolLength()
        {
            return 5.0 * CommonConstants.MMScan;
        }
    }
}
