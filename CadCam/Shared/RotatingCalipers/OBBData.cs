using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.RotatingCalipers
{
    public class OBBData
    {
        [field: CompilerGenerated]
        public List<UnitPoint> OBB
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<UnitPoint>? ConvexHULL
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public OBBData()
        {
            OBB = [];
            ConvexHULL = [];
        }
    }
}
