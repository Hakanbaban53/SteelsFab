using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Vector2 = System.Numerics.Vector2;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CopyArrayCommandData
    {
        [field: CompilerGenerated]
        public Dictionary<Vector2, int>? BitmapOffsets
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<List<Tuple<string, UnitPoint>>>? ShapeOffsetsByGroup
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
