using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantMatrix(int rowCount, int columnCount, Dictionary<string, Quadrant> quadrants)
    {
        public int TotalRows { get; private set; } = rowCount;

        public int TotalColumns { get; private set; } = columnCount;

        public Dictionary<string, Quadrant> Quadrants { get; private set; } = quadrants;
    }
}
