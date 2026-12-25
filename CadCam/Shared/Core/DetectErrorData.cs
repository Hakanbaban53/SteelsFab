using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class DetectErrorData
    {
        public double Perimeter { get; set; }

        public required List<UnitPoint> Points { get; set; }

        public required List<UnitPoint> PolyPointsToCheck { get; set; }

        public required QuadrantDrawingObjectConnectionData ConnectionData { get; set; }
    }
}
