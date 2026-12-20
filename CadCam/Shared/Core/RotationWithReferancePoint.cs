using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    [DefaultValue(0)]
    [TypeConverter(typeof(RotationTypeConvertor))]
    [Description("Expand to see the Rotation Degree")]
    public class RotationWithReferancePoint
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [DefaultValue(0)]
        [LocCategory("Rotation")]
        [LocalizedDisplayName("Degree")]
        [TypeConverter(typeof(DegreeConverter))]
        [LocalizedDescription("ENTER_ROTATION_ANGLE")]
        public double Degree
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
