using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetShape
    {
        [LocalizedDescription("Specify_Offset_value")]
        [LocalizedDisplayName("OffsetBy")]
        [TypeConverter(typeof(OffsetValueConverter))]
        [DefaultValue(5.0)]
        public double OffsetBy { get; set; }

        [LocalizedDescription("inside_or_outside_offset")]
        [LocalizedDisplayName("OffsetInside")]
        public bool OffsetInside { get; set; }

        [LocalizedDescription("should_keep_original_shape_or_replace")]
        [LocalizedDisplayName("KeepOriginalShape")]
        public bool KeepOriginalShape { get; set; }

        public bool CanResolveLoop { get; set; }

        public OffsetShape()
        {
            KeepOriginalShape = true;
            OffsetInside = false;
            OffsetBy = 5.0;
            CanResolveLoop = true;
        }
    }
}
