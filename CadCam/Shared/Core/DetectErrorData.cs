using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class DetectErrorData
    {
        [field: CompilerGenerated]
        public double Perimeter
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required List<UnitPoint> Points
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required List<UnitPoint> PolyPointsToCheck
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required QuadrantDrawingObjectConnectionData ConnectionData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
