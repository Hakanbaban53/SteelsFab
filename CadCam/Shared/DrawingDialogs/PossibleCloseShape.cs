using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal class PossibleCloseShape
    {
        [field: CompilerGenerated]
        public required List<IDrawObject> SheetObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required List<IDrawObject> OuterObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required List<IDrawObject> AllObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
