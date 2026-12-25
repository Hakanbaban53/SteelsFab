using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    [Description("Expand to see the PolygonSides Degree")]
    [TypeConverter(typeof(PolygonSidesTypeConverter))]
    internal class PolygonSides
    {
        [field: CompilerGenerated]
        [DefaultValue(3)]
        [LocalizedDescription("Specify_sides_for_polygon")]
        [TypeConverter(typeof(SidesConverter))]
        [LocalizedDisplayName("Sides")]
        [LocCategory("Polygon")]
        public int Sides
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [Browsable(false)]
        public double InclinedAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public PolygonSides()
        {
            Sides = 3;
            InclinedAngle = 0.0;
        }
    }
}
