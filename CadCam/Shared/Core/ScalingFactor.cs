using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsFab.CommonResources.Properties;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(ScalingFactorTypeConverter))]
    [Description("Expand to see the Scaling Factors")]
    internal class ScalingFactor
    {
        [field: CompilerGenerated]
        [DefaultValue(1)]
        [LocalizedDescription("Specify_X_factor_for_scalling")]
        [LocalizedDisplayName("XScallingFactor")]
        [LocCategory("Scalling")]
        [TypeConverter(typeof(XyConverter))]
        public double X
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [TypeConverter(typeof(XyConverter))]
        [LocalizedDescription("Specify_Y_factor_for_scalling")]
        [DefaultValue(1)]
        [LocCategory("Scalling")]
        [LocalizedDisplayName("YScallingFactor")]
        public double Y
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [TypeConverter(typeof(string))]
        [LocalizedDescription("For_Arc_Circle_Polygon_minimum_value_X_Y")]
        [ReadOnly(true)]
        [LocCategory("Scalling")]
        [LocalizedDisplayName("Note:")]
        public string ScallingMessage
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public ScalingFactor()
        {
            ScallingMessage = LegacyDrawingText.ScalingNote;
            Y = 1.0;
            X = 1.0;
        }
    }
}
