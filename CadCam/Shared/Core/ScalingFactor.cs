using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsCAM.CommonResources.Properties;

namespace SteelsCAM.CadCam
{
    [TypeConverter(typeof(ScalingFactorTypeConvertor))]
    [Description("Expand to see the Scaling Factors")]
    public class ScalingFactor
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private string string_0;

        [DefaultValue(1)]
        [LocalizedDescription("Specify_X_factor_for_scalling")]
        [LocalizedDisplayName("XScallingFactor")]
        [LocCategory("Scalling")]
        [TypeConverter(typeof(XyConverter))]
        public double X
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

        [TypeConverter(typeof(XyConverter))]
        [LocalizedDescription("Specify_Y_factor_for_scalling")]
        [DefaultValue(1)]
        [LocCategory("Scalling")]
        [LocalizedDisplayName("YScallingFactor")]
        public double Y
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        [TypeConverter(typeof(string))]
        [LocalizedDescription("For_Arc_Circle_Polygon_minimum_value_X_Y")]
        [ReadOnly(true)]
        [LocCategory("Scalling")]
        [LocalizedDisplayName("Note:")]
        public string ScallingMessage
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            private set
            {
                string_0 = value;
            }
        }

        public ScalingFactor()
        {
            ScallingMessage = Resources.SCALLING_NOTE;
            Y = 1.0;
            X = 1.0;
        }
    }
}
