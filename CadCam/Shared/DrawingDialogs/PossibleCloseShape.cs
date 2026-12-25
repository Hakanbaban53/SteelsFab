using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class PossibleCloseShape
    {
        public required List<IDrawObject> SheetObjects { get; set; }

        public required List<IDrawObject> OuterObjects { get; set; }

        public required List<IDrawObject> AllObjects { get; set; }
    }
}
