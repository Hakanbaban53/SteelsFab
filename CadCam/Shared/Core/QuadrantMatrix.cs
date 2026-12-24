using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class QuadrantMatrix(int int2, int int3, Dictionary<string, Quadrant> dictionary1)
    {
        [field: CompilerGenerated]
        public int TotalRows
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = int2;

        [field: CompilerGenerated]
        public int TotalColumns
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = int3;

        [field: CompilerGenerated]
        public Dictionary<string, Quadrant> Quadrants
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = dictionary1;
    }
}
