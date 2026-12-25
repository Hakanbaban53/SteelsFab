using System.Collections.ObjectModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class TemporaryTrackPointData
    {
        public required IDrawObject TrackObject { get; init; }

        public UnitPoint PointOnTrackObject { get; set; }

        public Collection<ISnapPoint> TemporaryTrackPoints { get; } = [];
    }
}
