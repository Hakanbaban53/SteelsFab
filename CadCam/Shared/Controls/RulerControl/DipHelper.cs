namespace SteelsCAM.CadCam.Controls.RulerControl
{
    public static class DipHelper
    {

        public static double PtToDip(double double_1)
        {
            return double_1 * 96.0 / 72.0;
        }

    }
}
