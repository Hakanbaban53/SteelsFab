using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.CommonCut
{
    /// <summary>
    /// Two copies of a part that share a straight edge. They are nested as one shape and then put back on the sheet as
    /// two parts linked like those of the Common Cut command, so the toolpath cuts the shared edge once.
    /// </summary>
    internal sealed class CommonCutPair
    {
        private readonly CAMShapeTool[] parts;

        /// <summary>The outline around both parts.</summary>
        public CAMShapeTool Shape { get; }

        private CommonCutPair(CAMShapeTool first, CAMShapeTool second, int sharedEdge)
        {
            parts = [first, second];
            Shape = (CAMShapeTool)first.Clone();
            Shape.Id = IDrawObject.GenerateNewID("CAM");
            CAMShapeParameter contents = Shape.CAMShapeParam;
            CAMShapeTool other = (CAMShapeTool)second.Clone();
            contents.ClosedShapeOuterLayer = CloseShapeTool.GetClosedShape(new CloseShapeParameter
            {
                DrawingObjects = [.. EdgesAfter(contents.RequireClosedShapeOuterLayer(), sharedEdge), .. EdgesAfter(other.CAMShapeParam.RequireClosedShapeOuterLayer(), sharedEdge)]
            });
            contents.ClosedShapeInnerObjects.AddRange(other.CAMShapeParam.ClosedShapeInnerObjects);
            contents.MarkingShapes.AddRange(other.CAMShapeParam.MarkingShapes);
            contents.OpenShapes.AddRange(other.CAMShapeParam.OpenShapes);
        }

        /// <returns>The pair on the longest shared edge that fits the area, or null when the part has none.</returns>
        public static CommonCutPair? Create(CAMShapeTool part, double areaWidth, double areaHeight)
        {
            if (BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(part))
            {
                return null;
            }

            CAMShapeTool first = (CAMShapeTool)part.Clone();
            GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(first);
            first.UpdateMeasurementsAndLocation();
            CloseShapeTool outline = first.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<IDrawObject> edges = outline.CloseShapeParam.DrawingObjects;
            foreach (LineTool edge in edges.OfType<LineTool>().OrderByDescending(line => line.LineParam.Length))
            {
                if (!IsOuterEdge(outline, edge.LineParam))
                {
                    continue;
                }

                // Turned half a circle around the middle of the edge, the part is the same part on the other side of it.
                CAMShapeTool second = (CAMShapeTool)first.Clone();
                second.RotateShape(180, LineHelper.LineMidpointWhole(edge.LineParam.StartPoint, edge.LineParam.EndPoint));
                CommonCutPair pair = new(first, second, edges.IndexOf(edge));
                RectangleF size = pair.Shape.BoundingBox;
                if ((size.Width <= areaWidth && size.Height <= areaHeight) || (size.Height <= areaWidth && size.Width <= areaHeight))
                {
                    return pair;
                }
            }
            return null;
        }

        /// <summary>Puts both parts where the nested outline lies.</summary>
        public CAMShapeTool[] Split(CAMShapeTool nested)
        {
            List<IDrawObject> from = Shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            List<IDrawObject> to = nested.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            UnitPoint origin = from[0].ShapeParam.Points[0];
            UnitPoint target = to[0].ShapeParam.Points[0];
            int far = Enumerable.Range(0, from.Count).MaxBy(index => PointHelper.Distance(origin, from[index].ShapeParam.Points[0]));
            double angle = LineHelper.LineAngle(target, to[far].ShapeParam.Points[0]) - LineHelper.LineAngle(origin, from[far].ShapeParam.Points[0]);
            CAMShapeTool[] placed = [.. parts.Select(part =>
            {
                CAMShapeTool copy = (CAMShapeTool)part.Clone();
                copy.RotateShape(angle, origin);
                copy.Move(target - origin);
                copy.UpdateMeasurementsAndLocation();
                copy.DrawingFillColor = nested.DrawingFillColor;
                copy.IsSelected = false;
                return copy;
            })];
            CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead([.. placed]);
            int group = ApplicationExtensions.GetNextBaseIndex();
            foreach (CAMShapeTool part in placed)
            {
                part.CommoncutGroupId = group;
            }
            return placed;
        }

        /// <summary>Replaces the nested outlines in the sheet files with their parts.</summary>
        public static void SplitOnSheets(IReadOnlyCollection<CommonCutPair> pairs, IEnumerable<string> sheetFiles)
        {
            foreach (string file in sheetFiles)
            {
                if (!SheetHelper.LoadSheet(file, out SheetInfo? sheet) || sheet.ActiveLayer is not { } layer || !layer.Objects.Any(shape => IsPair(pairs, shape)))
                {
                    continue;
                }

                sheet.ApplyStoredContourOffsets();
                DrawingLayer split = new(CommonEnums.CanvasLayers.ActiveLayer, isSelectable: true);
                split.AddObject([.. layer.Objects.SelectMany<IDrawObject, IDrawObject>(shape => pairs.FirstOrDefault(pair => pair.Shape.Id == shape.Id) is { } pair
                    ? pair.Split((CAMShapeTool)shape)
                    : [shape])]);
                sheet.ActiveLayer = split;
                sheet.FileName = file;
                if (!SheetHelper.SaveSheet(sheet))
                {
                    throw new IOException(file);
                }
            }
        }

        public static bool IsPair(IReadOnlyCollection<CommonCutPair> pairs, IDrawObject shape)
        {
            return pairs.Any(pair => pair.Shape.Id == shape.Id);
        }

        private static IEnumerable<IDrawObject> EdgesAfter(CloseShapeTool outline, int edge)
        {
            List<IDrawObject> edges = outline.CloseShapeParam.DrawingObjects;
            return edges.Skip(edge + 1).Concat(edges.Take(edge));
        }

        /// <summary>Whether two parts take the same material. Parts that only share an edge do not.</summary>
        public static bool Overlap(CAMShapeTool part, CAMShapeTool other)
        {
            const double ignoredArea = 1.0;
            return part.BoundingBox.IntersectsWith(other.BoundingBox)
                && OutlineRegion(part).Intersection(OutlineRegion(other)).Area > ignoredArea;
        }

        private static NetTopologySuite.Geometries.Geometry OutlineRegion(CAMShapeTool part)
        {
            return part.CAMShapeParam.RequireClosedShapeOuterLayer().GetContourRegion(0.01);
        }

        /// <summary>Whether the whole outline lies on one side of the edge, so a turned copy fits on the other side.</summary>
        public static bool IsOuterEdge(CloseShapeTool outline, LineParameter edge)
        {
            const double tolerance = 0.001;
            double dx = edge.EndPoint.X - edge.StartPoint.X;
            double dy = edge.EndPoint.Y - edge.StartPoint.Y;
            double length = Math.Sqrt((dx * dx) + (dy * dy));
            if (length <= tolerance)
            {
                return false;
            }
            List<double> distances = [.. outline.PolylinePoints.Select(point => ((dx * (point.Y - edge.StartPoint.Y)) - (dy * (point.X - edge.StartPoint.X))) / length)];
            return distances.TrueForAll(distance => distance > -tolerance) || distances.TrueForAll(distance => distance < tolerance);
        }
    }
}
