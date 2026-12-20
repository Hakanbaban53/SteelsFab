using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    [Description("Expand to see the PolygonSides Degree")]
    [TypeConverter(typeof(PolygonSidesTypeConvertor))]
    public class PolygonSides
    {
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private double double_0;

        [DefaultValue(3)]
        [LocalizedDescription("Specify_sides_for_polygon")]
        [TypeConverter(typeof(SidesConvertor))]
        [LocalizedDisplayName("Sides")]
        [LocCategory("Polygon")]
        public int Sides
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        [Browsable(false)]
        public double InclinedAngle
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

        public PolygonSides()
        {
            Sides = 3;
            InclinedAngle = 0.0;
        }
    }
}
