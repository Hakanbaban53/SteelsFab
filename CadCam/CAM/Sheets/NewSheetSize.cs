using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class NewSheetSize
    {
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
        public double Height { get; set; }

        public double UsedHeight { get; set; }

        [LocalizedDisplayName("Length")]
        [LocCategory("Size")]
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        public double Width { get; set; }

        public double UsedWidth { get; set; }
    }
}
