using System.ComponentModel;
using SteelsFab.CommonResources.Properties;

namespace SteelsFab.CadCam.Shared.Core
{
    [TypeConverter(typeof(ScalingFactorTypeConverter))]
    [Description("Expand to see the Scaling Factors")]
    internal class ScalingFactor
    {
        [DefaultValue(1)]
        [LocalizedDescription("Specify_X_factor_for_scalling")]
        [LocalizedDisplayName("XScallingFactor")]
        [LocCategory("Scalling")]
        [TypeConverter(typeof(XyConverter))]
        public double X { get; set; }

        [TypeConverter(typeof(XyConverter))]
        [LocalizedDescription("Specify_Y_factor_for_scalling")]
        [DefaultValue(1)]
        [LocCategory("Scalling")]
        [LocalizedDisplayName("YScallingFactor")]
        public double Y { get; set; }

        [TypeConverter(typeof(string))]
        [LocalizedDescription("For_Arc_Circle_Polygon_minimum_value_X_Y")]
        [ReadOnly(true)]
        [LocCategory("Scalling")]
        [LocalizedDisplayName("Note:")]
        public string ScallingMessage { get; private set; }

        public ScalingFactor()
        {
            ScallingMessage = LegacyDrawingText.ScalingNote;
            Y = 1.0;
            X = 1.0;
        }
    }
}
