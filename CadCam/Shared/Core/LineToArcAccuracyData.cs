using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class LineToArcAccuracyData
    {
        [CompilerGenerated]
        private double double_0;

        [LocCategory("Accuracy")]
        [LocalizedDisplayName("Accuracy")]
        [LocalizedDescription("Specify_Accuracy_value")]
        [DefaultValue(25)]
        public double Accuracy
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }
    }
}
