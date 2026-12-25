using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    [DefaultValue(0)]
    [TypeConverter(typeof(RotationTypeConverter))]
    [Description("Expand to see the Rotation Degree")]
    internal class RotationWithReferencePoint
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
