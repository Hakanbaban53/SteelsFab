using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class BevelDAngleRange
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

        public static double ValidateDAngle(double double_2)
        {
            if (double_2 < Min)
            {
                double_2 = Min;
            }
            else if (double_2 > Max)
            {
                double_2 = Max;
            }
            return double_2.RoundToThreePrecision();
        }
    }
}
