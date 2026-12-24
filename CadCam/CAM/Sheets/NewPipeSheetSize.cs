using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    internal class NewPipeSheetSize
    {
        private double Height => Diameter * Math.PI;

        [field: CompilerGenerated]
        [LocCategory("")]
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        [LocalizedDisplayName("Length")]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        [LocalizedDisplayName("Diameter")]
        [LocCategory("")]
        public double Diameter
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public SizeF GetSize()
        {
            ArgumentOutOfRangeException.ThrowIfNegative(Width);
            ArgumentOutOfRangeException.ThrowIfNegative(Height);
            return new SizeF(Width, Height);
        }
    }
}
