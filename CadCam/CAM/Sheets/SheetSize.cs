using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class SheetSize
    {
        [LocCategory("Size")]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        [LocalizedDisplayName("Width")]
        public double Height { get; set; }

        [LocCategory("Size")]
        [LocalizedDisplayName("Length")]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        public double Width { get; set; }
    }
}
