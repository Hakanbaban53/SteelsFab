using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetShape
    {
        [field: CompilerGenerated]
        [LocalizedDescription("Specify_Offset_value")]
        [LocalizedDisplayName("OffsetBy")]
        [TypeConverter(typeof(OffsetValueConverter))]
        [DefaultValue(5.0)]
        public double OffsetBy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("inside_or_outside_offset")]
        [LocalizedDisplayName("OffsetInside")]
        public bool OffsetInside
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("should_keep_original_shape_or_replace")]
        [LocalizedDisplayName("KeepOriginalShape")]
        public bool KeepOriginalShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool CanResolveLoop
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public OffsetShape()
        {
            KeepOriginalShape = true;
            OffsetInside = false;
            OffsetBy = 5.0;
            CanResolveLoop = true;
        }
    }
}
