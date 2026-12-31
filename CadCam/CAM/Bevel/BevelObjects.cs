using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal class BevelObjects
    {
        public IDrawObject? TopBevelObject { get; set; }

        public List<IDrawObject> TopBevelAttachedObjects { get; set; } = [];

        public IDrawObject? BottomBevelObject { get; set; }

        public List<IDrawObject> BottomBevelAttachedObjects { get; set; } = [];
    }
}
