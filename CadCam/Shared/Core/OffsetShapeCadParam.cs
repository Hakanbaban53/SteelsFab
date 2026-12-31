using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetShapeCadParam
    {
        [TypeConverter(typeof(OffsetValueConverter))]
        [LocalizedDescription("Specify_Offset_value")]
        [DefaultValue(5.0)]
        [LocalizedDisplayName("OffsetBy")]
        public double OffsetBy { get; set; }

        [LocalizedDescription("should_keep_original_shape_or_replace")]
        [LocalizedDisplayName("KeepOriginalShape")]
        public bool KeepOriginalShape { get; set; }

        public OffsetShapeCadParam()
        {
            KeepOriginalShape = true;
            OffsetBy = 5.0;
        }
    }
}
