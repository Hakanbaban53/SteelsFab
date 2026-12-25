using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    [DefaultValue(0)]
    [Description("Expand to see the Rotation Degree")]
    [TypeConverter(typeof(RotationTypeConverter))]
    internal class Rotation
    {
        [field: CompilerGenerated]
        [LocalizedDescription("degree_for_rotation")]
        [LocCategory("Rotation")]
        [LocalizedDisplayName("Degree")]
        [DefaultValue(0)]
        [TypeConverter(typeof(DegreeConverter))]
        public double Degree
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
