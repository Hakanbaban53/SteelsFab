using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class CloseShapeObject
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
