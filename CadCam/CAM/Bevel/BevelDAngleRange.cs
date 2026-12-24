using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Bevel
{
    internal static class BevelDAngleRange
    {
        [field: CompilerGenerated]
        public static double Min
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public static double Max
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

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
