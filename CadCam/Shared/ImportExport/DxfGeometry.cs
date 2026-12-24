using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using netDxf;
using netDxf.Entities;

namespace SteelsCAM.CadCam.Shared.ImportExport
{
    internal static class DxfGeometry
    {
        internal static Line CreateLine(UnitPoint start, UnitPoint end)
        {
            return new(ToVector(start), ToVector(end));
        }

        internal static Circle CreateCircle(UnitPoint center, double radius)
        {
            return new(ToVector(center), radius);
        }

        internal static Arc CreateArc(UnitPoint center, double radius, double startAngle, double endAngle)
        {
            return new(ToVector(center), radius, startAngle, endAngle);
        }

        internal static UnitPoint ReadCenter(double x, double y, double normalX, double normalY, double normalZ)
        {
            return OCSToWCSUtil.ConvertOCSToWCS(new UnitPoint(x, y), normalX, normalY, normalZ);
        }

        internal static (UnitPoint Center, double Start, double End) ReadArc(DXFLibrary.Arc arc)
        {
            UnitPoint center = ReadCenter(arc.X, arc.Y, arc.ExtrusionX, arc.ExtrusionY, arc.ExtrusionZ);
            if (arc.ExtrusionX == 0 && arc.ExtrusionY == 0)
            {
                return arc.ExtrusionZ < 0
                    ? (center, MathHelper.NormalizeAngle(180 - arc.EndAngle), MathHelper.NormalizeAngle(180 - arc.StartAngle))
                    : (center, arc.StartAngle, arc.EndAngle);
            }

            double start = Angle(arc.StartAngle);
            double end = Angle(arc.EndAngle);
            return arc.ExtrusionZ < 0 ? (center, end, start) : (center, start, end);

            double Angle(double angle)
            {
                double radians = ConversionHelper.DegressToRadians(angle);
                UnitPoint endPoint = ReadCenter(arc.X + (arc.Radius * Math.Cos(radians)), arc.Y + (arc.Radius * Math.Sin(radians)),
                    arc.ExtrusionX, arc.ExtrusionY, arc.ExtrusionZ);
                return LineHelper.LineAngle(center, endPoint);
            }
        }

        internal static Vector2 ToVector(UnitPoint point)
        {
            return new(point.XWhole, point.YWhole);
        }

        internal static BoundingRectangle Bounds(EntityObject entity)
        {
            return entity switch
            {
                Circle circle => new(new Vector2(circle.Center.X, circle.Center.Y), circle.Radius),
                Arc arc => new(ArcBoundsPoints(arc)),
                Ellipse ellipse when ellipse.IsFullEllipse => new(new Vector2(ellipse.Center.X, ellipse.Center.Y),
                    ellipse.MajorAxis, ellipse.MinorAxis, ellipse.Rotation),
                _ => new(PathsFor(entity).SelectMany(path => path).Select(ToVector))
            };
        }

        private static IEnumerable<Vector2> ArcBoundsPoints(Arc arc)
        {
            double sweep = MathHelper.NormalizeAngle(arc.EndAngle - arc.StartAngle);
            yield return PointAtAngle(arc.StartAngle);
            yield return PointAtAngle(arc.EndAngle);
            for (int angle = 0; angle < 360; angle += 90)
            {
                if (MathHelper.NormalizeAngle(angle - arc.StartAngle) <= sweep)
                {
                    yield return PointAtAngle(angle);
                }
            }

            Vector2 PointAtAngle(double angle)
            {
                double radians = ConversionHelper.DegressToRadians(angle);
                return new Vector2(arc.Center.X + (arc.Radius * Math.Cos(radians)), arc.Center.Y + (arc.Radius * Math.Sin(radians)));
            }
        }

        internal static IEnumerable<UnitPoint[]> PathsFor(EntityObject entity)
        {
            const int curveSteps = 96;
            return entity switch
            {
                Line line => [[PointAt(line.StartPoint), PointAt(line.EndPoint)]],
                Point point => [[PointAt(point.Position)]],
                Arc arc => [Curve(arc.PolygonalVertexes(curveSteps), arc.Center, arc.Normal, false)],
                Circle circle => [Curve(circle.PolygonalVertexes(curveSteps), circle.Center, circle.Normal, true)],
                Ellipse ellipse => [Curve(ellipse.PolygonalVertexes(curveSteps), ellipse.Center, ellipse.Normal, ellipse.IsFullEllipse)],
                Polyline2D polyline => polyline.Explode().SelectMany(PathsFor),
                Polyline3D polyline => [[.. polyline.PolygonalVertexes(curveSteps).Select(PointAt)]],
                Spline spline => [[.. spline.PolygonalVertexes(curveSteps).Select(PointAt)]],
                Insert insert => insert.Explode().SelectMany(PathsFor),
                Dimension dimension when dimension.Block != null => dimension.Block.Entities.SelectMany(PathsFor),
                _ => []
            };

            static UnitPoint PointAt(Vector3 point)
            {
                return new(point.X, point.Y);
            }

            static UnitPoint[] Curve(IEnumerable<Vector2> offsets, Vector3 center, Vector3 normal, bool closed)
            {
                UnitPoint[] points = [.. offsets.Select(offset => PointAt(center + MathHelper.Transform(new Vector3(offset.X, offset.Y, 0),
                    normal, CoordinateSystem.Object, CoordinateSystem.World)))];
                return closed && points.Length > 1 ? [.. points, points[0]] : points;
            }
        }

        internal static DXFLibrary.Entity ToR12(EntityObject entity)
        {
            string layer = entity.Layer.Name;
            short color = entity.Color.Index;
            string? comment = DxfExportCompatibility.GetDxfComment(entity);
            return entity switch
            {
                Line line => new DXFLibrary.Line(layer, line.StartPoint.X, line.StartPoint.Y, line.EndPoint.X, line.EndPoint.Y, color, comment),
                Circle circle => new DXFLibrary.Circle(circle.Center.X, circle.Center.Y, circle.Radius, layer, color),
                Arc arc => new DXFLibrary.Arc(arc.Center.X, arc.Center.Y, arc.Radius, arc.StartAngle, arc.EndAngle, layer, color, comment),
                Polyline2D polyline => WritePolyline(polyline),
                _ => throw new InvalidDataException($"DXF entity {entity.Type} does not have an R12 writer.")
            };

            DXFLibrary.PolyLine WritePolyline(Polyline2D polyline)
            {
                Vector3 normal = polyline.Normal;
                DXFLibrary.PolyLine output = new(layer, color, normal.X, normal.Y, normal.Z);
                output.AddData(10, 0.0);
                output.AddData(20, 0.0);
                output.AddData(30, polyline.Elevation);
                output.AddData(70, (short)(polyline.IsClosed ? 1 : 0));
                foreach (Polyline2DVertex vertex in polyline.Vertexes)
                {
                    output.AddVertex(new DXFLibrary.Vertex(vertex.Position.X, vertex.Position.Y, layer, vertex.Bulge));
                }

                return output;
            }
        }
    }
}
