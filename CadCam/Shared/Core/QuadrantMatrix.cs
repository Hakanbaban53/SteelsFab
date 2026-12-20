using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class QuadrantMatrix
    {
        [field: CompilerGenerated]
        public int TotalRows
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public int TotalColumns
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public Dictionary<string, Quadrant> Quadrants
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public QuadrantMatrix(int int2, int int3, Dictionary<string, Quadrant> dictionary1)
        {
            TotalRows = int2;
            TotalColumns = int3;
            Quadrants = dictionary1;
        }
    }
}
