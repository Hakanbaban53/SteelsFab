using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.RotatingCalipers
{
    internal class OBBData
    {
        public List<UnitPoint> OBB { get; set; }

        public List<UnitPoint>? ConvexHULL { get; set; }

        public OBBData()
        {
            OBB = [];
            ConvexHULL = [];
        }
    }
}
