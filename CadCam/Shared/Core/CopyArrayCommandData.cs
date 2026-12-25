using System;
using System.Collections.Generic;
using Vector2 = System.Numerics.Vector2;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CopyArrayCommandData
    {
        public Dictionary<Vector2, int>? BitmapOffsets { get; set; }

        public List<List<Tuple<string, UnitPoint>>>? ShapeOffsetsByGroup { get; set; }
    }
}
