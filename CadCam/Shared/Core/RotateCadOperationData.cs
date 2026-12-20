using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class RotateCadOperationData
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [LocalizedDisplayName("RotationAngle")]
        public double RotationAngle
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

        [LocalizedDisplayName("ReferencePoint")]
        public UnitPoint ReferencePoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }
    }
}
