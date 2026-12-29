using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite.Index.Strtree;
using NtsEnvelope = NetTopologySuite.Geometries.Envelope;
using Region = NetTopologySuite.Geometries.Geometry;
using Operation = SteelsFab.CadCam.Shared.Core.CommonEnums.EOperationMode;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal sealed class PartTransferGeometry
    {
        private readonly List<IDrawObject> source;
        private readonly int contourCount;
        private readonly double connectionTolerance;

        private PartTransferGeometry(List<IDrawObject> source, int contourCount, double connectionTolerance)
        {
            this.source = source;
            this.contourCount = contourCount;
            this.connectionTolerance = connectionTolerance;
        }

        internal static List<IDrawObject>? ExpandMarkingText(List<IDrawObject> drawing, out int excludedAnnotations)
        {
            excludedAnnotations = 0;
            List<IDrawObject> geometry = [];
            foreach (IDrawObject shape in drawing)
            {
                List<IDrawObject>? outlines = shape switch
                {
                    TextTool text => text.TextParam.lstShapePolyLines,
                    MTextTool text when !text.MTextParam.ContainsDxfFormatting => text.MTextParam.lstShapePolyLines,
                    _ => null
                };
                if (shape is not (TextTool or MTextTool))
                {
                    geometry.Add(shape);
                    continue;
                }
                if (shape.EffectiveProductionRole != ProductionRole.Marking)
                {
                    excludedAnnotations++;
                    continue;
                }
                if (outlines is not { Count: > 0 })
                {
                    return null;
                }

                List<IDrawObject> markings = [.. outlines.Select(outline => outline.Clone())];
                foreach (IDrawObject marking in markings)
                {
                    marking.AssignProductionRole(ProductionRole.Marking);
                }

                VectorTextCommand.AssignMarkGroupToText(markings);
                geometry.AddRange(markings);
            }
            return geometry;
        }

        internal static PartTransferGeometry? Check(List<IDrawObject> geometry)
        {
            double tolerance = CommonConstants.ConnectionTolerance * CommonConstants.MMScan;
            if (geometry.Count == 0 || geometry.Any(shape => shape.OperationMode.Mode is not
                (Operation.Cutting or Operation.Marking or Operation.OpenShape)))
            {
                return null;
            }

            List<IDrawObject> source = geometry.CloneWithSameId();
            List<IDrawObject> cutting = geometry.Where(shape => shape.OperationMode.Mode == Operation.Cutting).ToList().CloneWithSameId();
            List<CloseShapeTool>? contours = ContourChainBuilder.GetCloseShapes(CommonConstants.RoundingGapMillimetres * CommonConstants.MMScan, cutting);
            return contours is { Count: > 0 } ? new PartTransferGeometry(source, contours.Count, tolerance) : null;
        }

        internal bool Matches(IReadOnlyList<CAMShapeTool> parts, double lengthTolerance)
        {
            int outputContours = parts.Sum(part => 1 + part.CAMShapeParam.ClosedShapeInnerObjects.Count);
            if (outputContours != contourCount)
            {
                return false;
            }

            List<(IDrawObject Edge, Operation Operation)> output = [.. parts.SelectMany(PartEdges)];
            double expectedLength = source.Sum(Utils.CalculatePerimeter);
            double actualLength = output.Sum(item => Utils.CalculatePerimeter(item.Edge));
            if (output.Count != source.Count || !double.IsFinite(expectedLength) || !double.IsFinite(actualLength)
                || Math.Abs(actualLength - expectedLength) > lengthTolerance)
            {
                return false;
            }

            STRtree<int> index = new();
            for (int i = 0; i < source.Count; i++)
            {
                index.Insert(SearchArea(ShapeHelper.GetMidPoint(source[i]), source[i]), i);
            }

            HashSet<int> remaining = [.. Enumerable.Range(0, source.Count)];

            // Closed contour assembly can assign different object IDs while preserving geometry.
            foreach ((IDrawObject edge, Operation operation) in output)
            {
                NtsEnvelope area = SearchArea(ShapeHelper.GetMidPoint(edge), edge);
                int match = index.Query(area).FirstOrDefault(candidate => remaining.Contains(candidate)
                    && source[candidate].OperationMode.Mode == operation && SameEdge(source[candidate], edge), -1);
                if (match < 0)
                {
                    return false;
                }

                _ = remaining.Remove(match);
            }
            return HasValidContourNesting(parts);
        }

        private static IEnumerable<(IDrawObject Edge, Operation Operation)> PartEdges(CAMShapeTool part)
        {
            CAMShapeParameter geometry = part.CAMShapeParam;
            return geometry.ClosedShapeInnerObjects.Prepend(geometry.ClosedShapeOuterLayer)
                .SelectMany(contour => (contour ?? throw new UnreachableException("contour has no value.")).CloseShapeParam.DrawingObjects.Select(edge => (edge, Operation.Cutting)))
                .Concat(geometry.MarkingShapes.SelectMany(contour =>
                    contour.CloseShapeParam.DrawingObjects.Select(edge => (edge, Operation.Marking))))
                .Concat(geometry.OpenShapes.SelectMany(contour =>
                    contour.CloseShapeParam.DrawingObjects.Select(edge => (edge, Operation.OpenShape))))
                .Concat(geometry.CommonCutObjects.Select(edge => (edge, Operation.Cutting)));
        }

        private static bool HasValidContourNesting(IReadOnlyList<CAMShapeTool> parts)
        {
            // The material boundaries are sampled for topology only. The transferred edges retain their analytic geometry.
            double samplingTolerance = 0.001 * CommonConstants.MMScan;
            List<(Region Region, Region Boundary, int ExpectedParent)> contours = [];
            STRtree<int> index = new();
            foreach (CAMShapeTool part in parts)
            {
                int outerIndex = contours.Count;
                if (!AddContour(part.CAMShapeParam.RequireClosedShapeOuterLayer(), -1))
                {
                    return false;
                }

                foreach (CloseShapeTool hole in part.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (!AddContour(hole, outerIndex))
                    {
                        return false;
                    }
                }
            }

            for (int i = 0; i < contours.Count; i++)
            {
                (Region region, Region boundary, int expectedParent) = contours[i];
                NtsEnvelope search = new(region.EnvelopeInternal);
                search.ExpandBy(2 * samplingTolerance);
                int parent = -1;
                foreach (int candidate in index.Query(search))
                {
                    if (candidate == i)
                    {
                        continue;
                    }

                    (Region Region, Region Boundary, int ExpectedParent) other = contours[candidate];
                    if (boundary.IsWithinDistance(other.Boundary, 2 * samplingTolerance))
                    {
                        return false;
                    }

                    if (other.Region.Contains(region) && (parent < 0 || other.Region.Area < contours[parent].Region.Area))
                    {
                        parent = candidate;
                    }
                }
                if (expectedParent >= 0 ? expectedParent != parent : parent >= 0 && contours[parent].ExpectedParent < 0)
                {
                    return false;
                }
            }
            return true;

            bool AddContour(CloseShapeTool contour, int expectedParent)
            {
                if (contour == null || CanvasContour.DescribeCadContours(contour).ToArray() is not [var outline])
                {
                    return false;
                }

                Region region = ShapeClippingHelper.CreateRegion(outline, samplingTolerance);
                if (region.IsEmpty || !region.IsValid || region is not NetTopologySuite.Geometries.Polygon)
                {
                    return false;
                }

                index.Insert(region.EnvelopeInternal, contours.Count);
                contours.Add((region, region.Boundary, expectedParent));
                return true;
            }
        }

        private NtsEnvelope SearchArea(UnitPoint middle, IDrawObject shape)
        {
            UnitPoint point = middle.IsEmpty ? shape.Minimum() : middle;
            return new NtsEnvelope(point.XWhole - connectionTolerance, point.XWhole + connectionTolerance,
                point.YWhole - connectionTolerance, point.YWhole + connectionTolerance);
        }

        private bool SameEdge(IDrawObject sourceEdge, IDrawObject outputEdge)
        {
            (UnitPoint Center, double Radius)? sourceArc = CircularArc(sourceEdge);
            (UnitPoint Center, double Radius)? outputArc = CircularArc(outputEdge);
            bool circular = sourceArc.HasValue && outputArc.HasValue;
            if (sourceEdge.ObjectType != outputEdge.ObjectType && !circular)
            {
                return false;
            }

            // Compare both directions because the part builder orients inner and outer contours.
            UnitPoint start = ShapeHelper.GetStartPoint(sourceEdge);
            UnitPoint end = ShapeHelper.GetEndPoint(sourceEdge);
            UnitPoint outputStart = ShapeHelper.GetStartPoint(outputEdge);
            UnitPoint outputEnd = ShapeHelper.GetEndPoint(outputEdge);
            bool matchesPath = ((start.IsConnected(outputStart, connectionTolerance) && end.IsConnected(outputEnd, connectionTolerance)) ||
                    (start.IsConnected(outputEnd, connectionTolerance) && end.IsConnected(outputStart, connectionTolerance))) &&
                SamePoint(ShapeHelper.GetMidPoint(sourceEdge), ShapeHelper.GetMidPoint(outputEdge)) &&
                Math.Abs(Utils.CalculatePerimeter(sourceEdge) - Utils.CalculatePerimeter(outputEdge)) <= connectionTolerance;
            return matchesPath && (sourceArc is { } originalArc && outputArc is { } transferredArc
                ? SamePoint(originalArc.Center, transferredArc.Center) &&
                    Math.Abs(originalArc.Radius - transferredArc.Radius) <= connectionTolerance
                : SamePoint(sourceEdge.Minimum(), outputEdge.Minimum()) && SamePoint(sourceEdge.Maximum(), outputEdge.Maximum()));
        }

        private static (UnitPoint Center, double Radius)? CircularArc(IDrawObject shape)
        {
            return shape switch
            {
                ArcTool arc => (arc.ArcParam.CenterPoint, arc.ArcParam.Radius),
                CurveTool curve => (curve.CurveParam.CenterPoint, curve.CurveParam.Radius),
                _ => null
            };
        }

        private bool SamePoint(UnitPoint first, UnitPoint second)
        {
            return (first.IsEmpty && second.IsEmpty) || first.IsConnected(second, connectionTolerance);
        }
    }
}
