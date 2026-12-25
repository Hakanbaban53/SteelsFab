using System;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class UpdateSheetPreviewEventArgs : EventArgs
    {
        public SheetInfo? SheetInfo { get; set; }

        public int SheetIndexInPanel { get; set; }
    }
}
