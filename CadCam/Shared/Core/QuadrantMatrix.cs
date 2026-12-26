using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantMatrix(Dictionary<string, Quadrant> quadrants)
    {
        public Dictionary<string, Quadrant> Quadrants { get; private set; } = quadrants;
    }
}
