using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Vector2 = System.Numerics.Vector2;

namespace SteelsCAM.CadCam
{
    public class CopyArrayCommandData
    {
        [CompilerGenerated]
        private Dictionary<Vector2, int> dictionary_0;

        [CompilerGenerated]
        private List<List<Tuple<string, UnitPoint>>> list_0;

        public Dictionary<Vector2, int> BitmapOffsets
        {
            [CompilerGenerated]
            get
            {
                return dictionary_0;
            }
            [CompilerGenerated]
            set
            {
                dictionary_0 = value;
            }
        }

        public List<List<Tuple<string, UnitPoint>>> ShapeOffsetsByGroup
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }
    }
}
