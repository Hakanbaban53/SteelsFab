using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    [DefaultValue(0)]
    [TypeConverter(typeof(RotationTypeConvertor))]
    [Description("Expand to see the Rotation Degree")]
    public class RotationWithReferancePoint
    {
        [field: CompilerGenerated]
        [DefaultValue(0)]
        [LocCategory("Rotation")]
        [LocalizedDisplayName("Degree")]
        [TypeConverter(typeof(DegreeConverter))]
        [LocalizedDescription("ENTER_ROTATION_ANGLE")]
        public double Degree
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

    }
}
