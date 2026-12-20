using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class BevelDAngleRange
    {
        [CompilerGenerated]
        private static double double_0;

        [CompilerGenerated]
        private static double double_1;

        public static double Min
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            private set
            {
                double_0 = value;
            }
        }

        public static double Max
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            private set
            {
                double_1 = value;
            }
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
