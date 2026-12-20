using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    [DefaultValue(0)]
    [Description("Expand to see the Rotation Degree")]
    [TypeConverter(typeof(RotationTypeConvertor))]
    public class Rotation
    {
        [CompilerGenerated]
        private double double_0;

        [LocalizedDescription("degree_for_rotation")]
        [LocCategory("Rotation")]
        [LocalizedDisplayName("Degree")]
        [DefaultValue(0)]
        [TypeConverter(typeof(DegreeConverter))]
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
