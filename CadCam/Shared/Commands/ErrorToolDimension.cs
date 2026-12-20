using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command
{
    public class ErrorToolDimension
    {
        public static double GetToolLength()
        {
            return 5.0 * CommonConstants.MMScan;
        }
    }
}
