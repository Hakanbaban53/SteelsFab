using System;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class OffsetShapeCadParam
    {
        [TypeConverter(typeof(OffsetValueConverter))]
        [ProtoMember(1)]
        [LocalizedDescription("Specify_Offset_value")]
        [DefaultValue(5.0)]
        [LocalizedDisplayName("OffsetBy")]
        public double OffsetBy { get; set; }

        [LocalizedDescription("should_keep_original_shape_or_replace")]
        [LocalizedDisplayName("KeepOriginalShape")]
        [ProtoMember(2)]
        public bool KeepOriginalShape { get; set; }

        public OffsetShapeCadParam()
        {
            KeepOriginalShape = true;
            OffsetBy = 5.0;
        }
    }
}
