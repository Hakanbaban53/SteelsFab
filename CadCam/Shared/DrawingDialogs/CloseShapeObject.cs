using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class CloseShapeObject
    {
        [field: CompilerGenerated]
        public string? Id
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required IDrawObject OuterObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required IDrawObject SheetObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool ConnectedAtSp
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
