using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using SnapPointType = SteelsFab.CadCam.Shared.Core.CommonEnums.SnapPointType;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class CanvasMarkerGeometry
    {
        // A geometry belongs to the thread that creates it, so every thread that draws needs its own.
        [ThreadStatic]
        private static Dictionary<SnapPointType, Geometry>? snapPoints;

        [ThreadStatic]
        private static Geometry? orientationIndicator;

        private static Dictionary<SnapPointType, Geometry> SnapPoints => snapPoints ??= CreateSnapPoints();

        internal static Geometry OrientationIndicator => orientationIndicator ??= StreamGeometry.Parse(
            "M -3,-3 H 3 V 3 H -3 Z M 3,0 H 37 M 32,-5 L 37,0 M 32,5 L 37,0 M 43,-4 L 51,4 M 43,4 L 51,-4 " +
            "M 0,-3 V -37 M -5,-32 L 0,-37 M 5,-32 L 0,-37 M -4,-51 L 0,-47 M 4,-51 L 0,-47 M 0,-47 V -42");

        internal static Geometry OriginSnapPoint => SnapPoints[SnapPointType.OriginSnapPoint];

        internal static Geometry? GetSnapPoint(SnapPointType type)
        {
            return SnapPoints.GetValueOrDefault(type);
        }

        internal static bool IsSnapPointFilled(SnapPointType type)
        {
            return type is SnapPointType.OriginSnapPoint or SnapPointType.AcquiredSnapPoint;
        }

        private static Dictionary<SnapPointType, Geometry> CreateSnapPoints()
        {
            RectangleGeometry square = new(new Rect(-4, -4, 8, 8));
            EllipseGeometry circle = new(new Rect(-4, -4, 8, 8));
            StreamGeometry cross = StreamGeometry.Parse("M -4,4 L 4,-4 M -4,-4 L 4,4");
            StreamGeometry plus = StreamGeometry.Parse("M 0,-4 L 0,4 M -4,0 L 4,0");
            return new Dictionary<SnapPointType, Geometry>
            {
                [SnapPointType.OriginSnapPoint] = square,
                [SnapPointType.CenterSnapPoint] = circle,
                [SnapPointType.NodeSnapPoint] = new GeometryGroup { Children = { circle, cross } },
                [SnapPointType.VertexSnapPoint] = square,
                [SnapPointType.MidPointSnapPoint] = StreamGeometry.Parse("M -4,4 L 0,-4 L 4,4 Z"),
                [SnapPointType.QuadrantSnapPoint] = StreamGeometry.Parse("M -4,0 L 0,-4 L 4,0 L 0,4 Z"),
                [SnapPointType.IntersectSnapPoint] = cross,
                [SnapPointType.InsertionSnapPoint] = StreamGeometry.Parse("M -4,1 L -4,-4 L 0,-4 L 0,-1 L 4,-1 L 4,4 L 0,4 L 0,1 Z"),
                [SnapPointType.PerpendicularSnapPoint] = StreamGeometry.Parse("M -4,-4 L -4,4 L 4,4 M -4,0 L 0,0 L 0,4"),
                [SnapPointType.TangentSnapPoint] = new GeometryGroup { Children = { circle, StreamGeometry.Parse("M -4,-4 L 4,-4") } },
                [SnapPointType.NearestSnapPoint] = StreamGeometry.Parse("M -4,-4 L 4,-4 L -4,4 L 4,4 Z"),
                [SnapPointType.TemporaryTrackSnapPoint] = plus,
                [SnapPointType.ExtensionSnapPoint] = plus,
                [SnapPointType.AcquiredSnapPoint] = square,
            };
        }
    }
}
