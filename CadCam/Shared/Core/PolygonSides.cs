using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    [Description("Expand to see the PolygonSides Degree")]
    [TypeConverter(typeof(PolygonSidesTypeConverter))]
    internal class PolygonSides
    {
        [DefaultValue(3)]
        [LocalizedDescription("Specify_sides_for_polygon")]
        [TypeConverter(typeof(SidesConverter))]
        [LocalizedDisplayName("Sides")]
        [LocCategory("Polygon")]
        public int Sides { get; set; }

        [Browsable(false)]
        public double InclinedAngle { get; set; }

        public PolygonSides()
        {
            Sides = 3;
            InclinedAngle = 0.0;
        }
    }
}
