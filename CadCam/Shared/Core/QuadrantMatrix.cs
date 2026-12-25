using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantMatrix(int int2, int int3, Dictionary<string, Quadrant> dictionary1)
    {
        public int TotalRows { get; private set; } = int2;

        public int TotalColumns { get; private set; } = int3;

        public Dictionary<string, Quadrant> Quadrants { get; private set; } = dictionary1;
    }
}
