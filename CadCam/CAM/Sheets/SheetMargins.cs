using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class SheetMargins
    {
        [LocalizedDescription("ENTER_TOP_MARGIN")]
        [LocalizedDisplayName("Top")]
        [LocCategory("Margin")]
        public double Top { get; set; }

        [LocalizedDisplayName("Bottom")]
        [LocalizedDescription("ENTER_BOTTOM_MARGIN")]
        [LocCategory("Margin")]
        public double Bottom { get; set; }

        [LocalizedDescription("ENTER_LEFT_MARGIN")]
        [LocCategory("Margin")]
        [LocalizedDisplayName("Left")]
        public double Left { get; set; }

        [LocCategory("Margin")]
        [LocalizedDisplayName("Right")]
        [LocalizedDescription("ENTER_RIGHT_MARGIN")]
        public double Right { get; set; }
    }
}
