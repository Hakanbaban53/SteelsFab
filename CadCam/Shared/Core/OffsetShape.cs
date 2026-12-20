using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class OffsetShape
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private bool bool_2;

        [LocalizedDescription("Specify_Offset_value")]
        [LocalizedDisplayName("OffsetBy")]
        [TypeConverter(typeof(OffsetValueConverter))]
        [DefaultValue(5.0)]
        public double OffsetBy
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

        [LocalizedDescription("inside_or_outside_offset")]
        [LocalizedDisplayName("OffsetInside")]
        public bool OffsetInside
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        [LocalizedDescription("should_keep_original_shape_or_replace")]
        [LocalizedDisplayName("KeepOriginalShape")]
        public bool KeepOriginalShape
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public bool CanResolveLoop
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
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
