using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class ToleranceInput
    {
        [CompilerGenerated]
        private double double_0;

        [LocalizedDescription("ToleranceDescription")]
        [LocalizedDisplayName("Tolerance")]
        public double Tolerance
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
