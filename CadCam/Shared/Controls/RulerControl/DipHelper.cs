namespace SteelsFab.CadCam.Shared.Controls.RulerControl
{
    internal static class DipHelper
    {

        public static double PtToDip(double points)
        {
            return points * 96.0 / 72.0;
        }

    }
}
