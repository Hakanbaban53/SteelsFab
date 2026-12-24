using System.Collections.ObjectModel;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class TemporaryTrackPointData
    {
        public required IDrawObject TrackObject { get; init; }

        public UnitPoint PointOnTrackObject { get; set; }

        public Collection<ISnapPoint> TemporaryTrackPoints { get; } = [];
    }
}
