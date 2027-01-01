using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Algorithm.Locate;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Prepared;
using AffineTransformation = NetTopologySuite.Geometries.Utilities.AffineTransformation;
using NetTopologySuite.Operation.Polygonize;
using SkiaSharp;
using Region = NetTopologySuite.Geometries.Geometry;
using NtsLocation = NetTopologySuite.Geometries.Location;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    internal enum ContourRelation
    {
        Disjoint,
        Contains,
        Within,
        Overlaps
    }

    internal static class ShapeClippingHelper
    {
        private static readonly GeometryFactory RegionFactory = GeometryFactory.Default;

        internal static List<List<UnitPoint>> Union(UnitPoint[] first, UnitPoint[] second)
        {
            // Skia uses single-precision vertices. Keep their origin on the drawing.
            UnitPoint origin = first[0];
            using SKPath firstPath = CreatePolygon(first, origin);
            using SKPath secondPath = CreatePolygon(second, origin);
            using SKPath result = firstPath.Op(secondPath, SKPathOp.Union);
            return result == null
                ? throw new InvalidOperationException("Could not combine the stock sheet contours.")
                : GetContours(result, Matrix.CreateTranslation(origin.XWhole, origin.YWhole));
        }

        internal static SKPath Rectangle(Rect bounds)
        {
            SKPath path = new();
            path.AddRect(new SKRect((float)bounds.Left, (float)bounds.Top, (float)bounds.Right, (float)bounds.Bottom));
            return path;
        }

        internal static SKPath CreatePath(IEnumerable<CanvasContour> contours)
        {
            SKPath path = new() { FillType = SKPathFillType.EvenOdd };
            foreach (CanvasContour contour in contours)
            {
                contour.AppendFilledPath(path);
            }

            return path;
        }

        internal static void Exclude(SKPath source, SKPath cut)
        {
            if (!source.Op(cut, SKPathOp.Difference, source))
            {
                throw new InvalidOperationException("Could not subtract the stock sheet contour.");
            }
        }

        internal static IPreparedGeometry PrepareRegion(SKPath path)
        {
            return PreparedGeometryFactory.Prepare(ToPolygonalRegion(path));
        }

        internal static Region CreateRegion(CanvasContour? contour, double tolerance)
        {
            if (contour == null)
            {
                return RegionFactory.CreatePolygon();
            }

            Avalonia.Point origin = contour.Start;
            using SKPath path = new() { FillType = SKPathFillType.EvenOdd };
            contour.AppendFilledPath(path, origin);
            Region region = ToPolygonalRegion(path, tolerance);
            return AffineTransformation.TranslationInstance(origin.X, origin.Y).Transform(region);
        }

        internal static ContourRelation Classify(Region first, Region second)
        {
            if (!first.EnvelopeInternal.Intersects(second.EnvelopeInternal))
            {
                return ContourRelation.Disjoint;
            }

            IntersectionMatrix relation = first.Relate(second);
            if (relation.Get(NtsLocation.Interior, NtsLocation.Interior) != Dimension.Surface)
            {
                return ContourRelation.Disjoint;
            }

            bool contains = relation.IsContains();
            bool within = relation.IsWithin();
            return contains == within ? ContourRelation.Overlaps : contains ? ContourRelation.Contains : ContourRelation.Within;
        }

        internal static bool ContainsPoint(Region region, Avalonia.Point point, double boundaryTolerance)
        {
            Coordinate location = new(point.X, point.Y);
            if (region.IsEmpty)
            {
                return region.IsWithinDistance(RegionFactory.CreatePoint(location), boundaryTolerance);
            }
            NetTopologySuite.Geometries.Envelope reach = new(location);
            reach.ExpandBy(boundaryTolerance * 2);
            return region.EnvelopeInternal.Intersects(reach) &&
                (SimplePointInAreaLocator.Locate(location, region) != NtsLocation.Exterior || IsNearBoundary(region, location, reach, boundaryTolerance));
        }

        private static bool IsNearBoundary(Region region, Coordinate location, NetTopologySuite.Geometries.Envelope reach, double tolerance)
        {
            for (int i = 0; i < region.NumGeometries; i++)
            {
                Polygon polygon = (Polygon)region.GetGeometryN(i);
                if (IsNearLine(polygon.ExteriorRing) || polygon.InteriorRings.Any(IsNearLine))
                {
                    return true;
                }
            }
            return false;

            bool IsNearLine(LineString line)
            {
                Coordinate[] corners = line.Coordinates;
                for (int i = 1; i < corners.Length; i++)
                {
                    if (reach.Intersects(corners[i - 1], corners[i]) && DistanceComputer.PointToSegment(location, corners[i - 1], corners[i]) <= tolerance)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <returns>Whether the region contains the point, or null when the point is within the given distance of its boundary.</returns>
        internal static ContourRelation? LocateAwayFromBoundary(Region region, Avalonia.Point point, double distance)
        {
            NetTopologySuite.Geometries.Point location = RegionFactory.CreatePoint(new Coordinate(point.X, point.Y));
            return region.IsEmpty || region.Boundary.IsWithinDistance(location, distance) ? null
                : region.Contains(location) ? ContourRelation.Contains : ContourRelation.Disjoint;
        }

        internal static Region CircleRegion(Avalonia.Point center, double radius)
        {
            if (radius <= 0)
            {
                return RegionFactory.CreatePolygon();
            }

            const int corners = 128;
            Coordinate[] ring = new Coordinate[corners + 1];
            for (int i = 0; i < corners; i++)
            {
                (double sin, double cos) = Math.SinCos(-2 * Math.PI * i / corners);
                ring[i] = new Coordinate(center.X + (radius * cos), center.Y + (radius * sin));
            }

            ring[corners] = ring[0].Copy();
            return RegionFactory.CreatePolygon(ring);
        }

        internal static bool ContainsLead(IPreparedGeometry sheet, CanvasContour contour)
        {
            if (contour.Segments is [var segment] && segment.Radius == null)
            {
                LineString line = RegionFactory.CreateLineString(
                    [new Coordinate(contour.Start.X, contour.Start.Y), new Coordinate(segment.End.X, segment.End.Y)]);
                return sheet.Contains(line);
            }

            using SKPath path = CreatePath([contour]);
            return sheet.Contains(ToPolygonalRegion(path));
        }

        private static Region ToPolygonalRegion(SKPath path, double tolerance = 0.001)
        {
            using SKPath boundary = path.Simplify() ?? throw new InvalidOperationException("Could not resolve the stock contours.");
            Polygonizer polygonizer = new();
            foreach (List<Avalonia.Point> contour in TextHelper.FlattenOutline(boundary, Matrix.Identity, tolerance))
            {
                LineString ring = RegionFactory.CreateLineString([.. contour.Select(point => new Coordinate(point.X, point.Y))]);
                // A ring that touches itself, such as a contour with corner loops, must be noded or it yields no face.
                polygonizer.Add(ring.IsSimple ? ring : ring.Union());
            }

            IEnumerable<Region> regions = polygonizer.GetPolygons().Where(polygon =>
            {
                // Polygonizer returns the bounded faces, including holes.
                Coordinate point = polygon.InteriorPoint.Coordinate;
                return point != null && boundary.Contains((float)point.X, (float)point.Y);
            });
            return RegionFactory.BuildGeometry([.. regions]);
        }

        internal static SKPath Widen(SKPath path, double width, SKStrokeJoin join = SKStrokeJoin.Miter)
        {
            using SKPaint pen = new()
            {
                Style = SKPaintStyle.Stroke,
                StrokeWidth = (float)width,
                StrokeCap = SKStrokeCap.Butt,
                StrokeJoin = join,
                StrokeMiter = 10
            };
            return pen.GetFillPath(path);
        }

        internal static bool IsInside(SKPath shape, SKPath container)
        {
            if (shape.IsEmpty || !container.TightBounds.Contains(shape.TightBounds))
            {
                return false;
            }

            using SKPath outside = shape.Op(container, SKPathOp.Difference);
            if (outside is not { IsEmpty: true })
            {
                return false;
            }

            if (shape.TightBounds != container.TightBounds)
            {
                return true;
            }

            using SKPath remainder = container.Op(shape, SKPathOp.Difference);
            return remainder is { IsEmpty: false };
        }

        internal static Avalonia.Media.Geometry ToGeometry(SKPath path)
        {
            return path.IsEmpty ? new StreamGeometry() :
                Avalonia.Media.Geometry.Parse((path.FillType == SKPathFillType.EvenOdd ? "F0 " : "F1 ") + path.ToSvgPathData());
        }

        internal static List<List<UnitPoint>> GetStockContours(SKPath path, double scale = 1)
        {
            return GetContours(path, Matrix.CreateScale(scale, -scale));
        }

        internal static double GetArea(SKPath path)
        {
            using SKPath simplified = path.Simplify();
            using SKPath winding = (simplified?.ToWinding()) ?? throw new InvalidOperationException("Could not measure the stock sheet contour.");
            double twiceArea = 0;
            foreach (List<Avalonia.Point> contour in TextHelper.FlattenOutline(winding, Matrix.Identity))
            {
                Avalonia.Point origin = contour[0];
                for (int i = 1; i < contour.Count; i++)
                {
                    Avalonia.Point start = contour[i - 1] - origin;
                    Avalonia.Point end = contour[i] - origin;
                    twiceArea += (start.X * end.Y) - (end.X * start.Y);
                }
            }
            return Math.Abs(twiceArea) / 2;
        }

        private static List<List<UnitPoint>> GetContours(SKPath path, Matrix transform)
        {
            return [.. TextHelper.FlattenOutline(path, transform).Select(contour => contour.Select(point => new UnitPoint(Math.Round(point.X, 3), Math.Round(point.Y, 3))).ToList())];
        }

        private static SKPath CreatePolygon(UnitPoint[] points, UnitPoint origin)
        {
            SKPoint[] vertices = [.. points.Select(point => new SKPoint(
                (float)(point.XWhole - origin.XWhole), (float)(point.YWhole - origin.YWhole)))];
            SKPath polygon = new() { FillType = SKPathFillType.EvenOdd };
            polygon.AddPoly(vertices, close: true);
            return polygon;
        }
    }
}
