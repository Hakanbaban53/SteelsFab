using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.RotatingCalipers
{
    public class OBBData
    {
        [CompilerGenerated]
        private List<UnitPoint> list_0;

        [CompilerGenerated]
        private List<UnitPoint> list_1;

        public List<UnitPoint> OBB
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public List<UnitPoint> ConvexHULL
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public OBBData()
        {
            OBB = new List<UnitPoint>();
            ConvexHULL = new List<UnitPoint>();
        }
    }
}
