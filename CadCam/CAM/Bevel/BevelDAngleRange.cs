using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal static class BevelDAngleRange
    {
        public static double Min { get; private set; }

        public static double Max { get; private set; }

        static BevelDAngleRange()
        {
            Min = Configuration.GetConfiguration().PipeMinDAxis;
            Max = Configuration.GetConfiguration().PipeMaxDAxis;
        }

        public static double ValidateDAngle(double double2)
        {
            if (double2 < Min)
            {
                double2 = Min;
            }
            else if (double2 > Max)
            {
                double2 = Max;
            }
            return double2.RoundToThreePrecision();
        }
    }
}
