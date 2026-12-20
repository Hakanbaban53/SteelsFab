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

        public QuadrantMatrix(int int_2, int int_3, Dictionary<string, Quadrant> dictionary_1)
        {
            TotalRows = int_2;
            TotalColumns = int_3;
            Quadrants = dictionary_1;
        }
    }
}
