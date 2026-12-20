using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class TemporaryTrackPointData
    {
        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private List<ISnapPoint> list_0;

        public IDrawObject TrackObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        public UnitPoint PointOnTrackObject
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public List<ISnapPoint> TemporaryTrackPoints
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
    }
}
