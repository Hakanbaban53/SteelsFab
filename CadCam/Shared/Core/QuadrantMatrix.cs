using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class QuadrantMatrix
    {
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private int int_1;

        [CompilerGenerated]
        private Dictionary<string, Quadrant> dictionary_0;

        public int TotalRows
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            private set
            {
                int_0 = value;
            }
        }

        public int TotalColumns
        {
            [CompilerGenerated]
            get
            {
                return int_1;
            }
            [CompilerGenerated]
            private set
            {
                int_1 = value;
            }
        }

        public Dictionary<string, Quadrant> Quadrants
        {
            [CompilerGenerated]
            get
            {
                return dictionary_0;
            }
            [CompilerGenerated]
            private set
            {
                dictionary_0 = value;
            }
        }

        public QuadrantMatrix(int int_2, int int_3, Dictionary<string, Quadrant> dictionary_1)
        {
            TotalRows = int_2;
            TotalColumns = int_3;
            Quadrants = dictionary_1;
        }
    }
}
