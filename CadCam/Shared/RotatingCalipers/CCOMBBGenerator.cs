using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace SteelsFab.CadCam.Shared.RotatingCalipers
{
    internal static partial class CCOMBBGenerator
    {
        public static OBBData? CreateOrientedBoundingBox(IReadOnlyList<UnitPoint> unitPoints)
        {
            try
            {
                return ComputeOrientedBox(unitPoints);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
            return null;
        }

        private static OBBData ComputeOrientedBox(IReadOnlyList<UnitPoint> unitPoints)
        {
            OBBData oBBData = new();
            Coordinate[] coordinates = [.. unitPoints.Select(point => new Coordinate(point.XWhole, point.YWhole))];
            Geometry hull = NtsGeometryServices.Instance.CreateGeometryFactory().CreateMultiPointFromCoords(coordinates).ConvexHull();
            Coordinate[] vertices = hull.Coordinates;
            if (hull is Polygon)
            {
                Array.Resize(ref vertices, vertices.Length - 1);
                Array.Reverse(vertices);
            }
            // CCOMBB walks the hull counterclockwise. Begin at the upper right extremum.
            int start = 0;
            for (int i = 1; i < vertices.Length; i++)
            {
                if (vertices[i].X > vertices[start].X || (vertices[i].X == vertices[start].X && vertices[i].Y > vertices[start].Y))
                {
                    start = i;
                }
            }
            List<UnitPoint> hullPoints = [.. vertices.Skip(start).Concat(vertices.Take(start)).Select(point => new UnitPoint(point.X, point.Y))];
            oBBData.OBB = new CCOMBB().CalcOmbb(hullPoints);
            oBBData.ConvexHULL = null;
            return oBBData;
        }

    }
}
