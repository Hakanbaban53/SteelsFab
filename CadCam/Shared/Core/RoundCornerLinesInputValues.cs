
namespace SteelsFab.CadCam.Shared.Core
{
    internal class RoundCornerLinesInputValues
    {
        [NonZeroPositiveDoubleIndicator]
        [LocalizedDisplayName("Radius")]
        [LocalizedDescription("Radius_RoundCorner")]
        public double Radius { get; set; }

        private RoundCornerLinesInputValues()
        {
            Radius = 5.0;
        }

        public static RoundCornerLinesInputValues DefaultSetting()
        {
            return new RoundCornerLinesInputValues();
        }
    }
}
