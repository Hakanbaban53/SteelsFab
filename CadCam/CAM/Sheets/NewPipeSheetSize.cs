using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class NewPipeSheetSize
    {
        private double Height => Diameter * Math.PI;

        [LocCategory("")]
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        [LocalizedDisplayName("Length")]
        public double Width { get; set; }

        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        [LocalizedDisplayName("Diameter")]
        [LocCategory("")]
        public double Diameter { get; set; }

        public SizeF GetSize()
        {
            ArgumentOutOfRangeException.ThrowIfNegative(Width);
            ArgumentOutOfRangeException.ThrowIfNegative(Height);
            return new SizeF(Width, Height);
        }
    }
}
