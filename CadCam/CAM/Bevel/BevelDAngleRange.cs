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

        public static double ValidateDAngle(double dAngle)
        {
            if (dAngle < Min)
            {
                dAngle = Min;
            }
            else if (dAngle > Max)
            {
                dAngle = Max;
            }
            return dAngle.RoundToThreePrecision();
        }
    }
}
