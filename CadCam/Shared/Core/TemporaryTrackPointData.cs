using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class TemporaryTrackPointData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public IDrawObject TrackObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint PointOnTrackObject
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        public List<ISnapPoint> TemporaryTrackPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
