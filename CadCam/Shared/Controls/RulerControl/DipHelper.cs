namespace SteelsCAM.CadCam.Shared.Controls.RulerControl
{
    internal static class DipHelper
    {

        public static double PtToDip(double double1)
        {
            return double1 * 96.0 / 72.0;
        }

    }
}
