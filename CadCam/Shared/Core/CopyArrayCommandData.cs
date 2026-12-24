using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Vector2 = System.Numerics.Vector2;

namespace SteelsCAM.CadCam
{
    public class CopyArrayCommandData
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
