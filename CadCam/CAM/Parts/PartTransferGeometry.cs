using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite.Index.Strtree;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using NtsEnvelope = NetTopologySuite.Geometries.Envelope;
using Region = NetTopologySuite.Geometries.Geometry;
using Operation = SteelsCAM.CadCam.CommonEnums.eOperationMode;

namespace SteelsCAM.CadCam.CAM.Parts;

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

	internal static List<IDrawObject> ExpandMarkingText(List<IDrawObject> drawing, out int excludedAnnotations)
	{
		excludedAnnotations = 0;
		List<IDrawObject> geometry = [];
		foreach (var shape in drawing)
		{
			var outlines = shape switch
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
				return null;

			var markings = outlines.Select(outline => outline.Clone()).ToList();
			foreach (var marking in markings)
				marking.AssignProductionRole(ProductionRole.Marking);
			VectorTextCommand.AssignMarkGroupToText(markings);
			geometry.AddRange(markings);
		}
		return geometry;
	}

	internal static PartTransferGeometry Check(List<IDrawObject> geometry)
	{
		double tolerance = CommonConstants.ConnectionTolerance * CommonConstants.MMScan;
		if (geometry.Count == 0 || geometry.Any(shape => shape.OperationMode.Mode is not
			(Operation.Cutting or Operation.Marking or Operation.OpenShape)))
			return null;

		var source = geometry.CloneWithSameId();
		var cutting = geometry.Where(shape => shape.OperationMode.Mode == Operation.Cutting).ToList().CloneWithSameId();
		var contours = new ContourChainBuilder().GetCloseShapes(tolerance, cutting);
		return contours is { Count: > 0 } ? new PartTransferGeometry(source, contours.Count, tolerance) : null;
	}

	internal bool Matches(IReadOnlyList<CAMShapeTool> parts, double lengthTolerance)
	{
		int outputContours = parts.Sum(part => 1 + part.CAMShapeParam.ClosedShapeInnerObjects.Count);
		if (outputContours != contourCount)
			return false;

		var output = parts.SelectMany(PartEdges).ToList();
		double expectedLength = source.Sum(Utils.CalculatePerimeter);
		double actualLength = output.Sum(item => Utils.CalculatePerimeter(item.Edge));
		if (output.Count != source.Count || !double.IsFinite(expectedLength) || !double.IsFinite(actualLength)
			|| Math.Abs(actualLength - expectedLength) > lengthTolerance)
			return false;

		var index = new STRtree<int>();
		for (int i = 0; i < source.Count; i++)
			index.Insert(SearchArea(ShapeHelper.GetMidPoint(source[i]), source[i]), i);
		var remaining = new HashSet<int>(Enumerable.Range(0, source.Count));

		// Closed contour assembly can assign different object IDs while preserving geometry.
		foreach (var (edge, operation) in output)
		{
			var area = SearchArea(ShapeHelper.GetMidPoint(edge), edge);
			int match = index.Query(area).FirstOrDefault(candidate => remaining.Contains(candidate)
				&& source[candidate].OperationMode.Mode == operation && SameEdge(source[candidate], edge), -1);
			if (match < 0)
				return false;
			remaining.Remove(match);
		}
		return HasValidContourNesting(parts);
	}

	private static IEnumerable<(IDrawObject Edge, Operation Operation)> PartEdges(CAMShapeTool part)
	{
		var geometry = part.CAMShapeParam;
		return geometry.ClosedShapeInnerObjects.Prepend(geometry.ClosedShapeOuterLayer)
			.SelectMany(contour => contour.CloseShapeParam.DrawingObjects.Select(edge => (edge, Operation.Cutting)))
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
		var contours = new List<(Region Region, Region Boundary, int ExpectedParent)>();
		var index = new STRtree<int>();
		foreach (var part in parts)
		{
			int outerIndex = contours.Count;
			if (!AddContour(part.CAMShapeParam.ClosedShapeOuterLayer, -1))
				return false;
			foreach (var hole in part.CAMShapeParam.ClosedShapeInnerObjects)
				if (!AddContour(hole, outerIndex))
					return false;
		}

		for (int i = 0; i < contours.Count; i++)
		{
			var (region, boundary, expectedParent) = contours[i];
			var search = new NtsEnvelope(region.EnvelopeInternal);
			search.ExpandBy(2 * samplingTolerance);
			int parent = -1;
			foreach (int candidate in index.Query(search))
			{
				if (candidate == i)
					continue;
				var other = contours[candidate];
				if (boundary.IsWithinDistance(other.Boundary, 2 * samplingTolerance))
					return false;
				if (other.Region.Contains(region) && (parent < 0 || other.Region.Area < contours[parent].Region.Area))
					parent = candidate;
			}
			if (expectedParent >= 0 ? expectedParent != parent : parent >= 0 && contours[parent].ExpectedParent < 0)
				return false;
		}
		return true;

		bool AddContour(CloseShapeTool contour, int expectedParent)
		{
			if (contour == null || CanvasContour.DescribeCadContours(contour).ToArray() is not [var outline])
				return false;
			var region = ShapeClippingHelper.CreateRegion(outline, samplingTolerance);
			if (region.IsEmpty || !region.IsValid || region is not NetTopologySuite.Geometries.Polygon)
				return false;
			index.Insert(region.EnvelopeInternal, contours.Count);
			contours.Add((region, region.Boundary, expectedParent));
			return true;
		}
	}

	private NtsEnvelope SearchArea(UnitPoint middle, IDrawObject shape)
	{
		var point = middle.IsEmpty ? shape.Minimum() : middle;
		return new NtsEnvelope(point.XWhole - connectionTolerance, point.XWhole + connectionTolerance,
			point.YWhole - connectionTolerance, point.YWhole + connectionTolerance);
	}

	private bool SameEdge(IDrawObject sourceEdge, IDrawObject outputEdge)
	{
		var sourceArc = CircularArc(sourceEdge);
		var outputArc = CircularArc(outputEdge);
		bool circular = sourceArc.HasValue && outputArc.HasValue;
		if (sourceEdge.ObjectType != outputEdge.ObjectType && !circular)
			return false;

		// Compare both directions because the part builder orients inner and outer contours.
		var start = ShapeHelper.GetStartPoint(sourceEdge);
		var end = ShapeHelper.GetEndPoint(sourceEdge);
		var outputStart = ShapeHelper.GetStartPoint(outputEdge);
		var outputEnd = ShapeHelper.GetEndPoint(outputEdge);
		bool matchesPath = (start.IsConnected(outputStart, connectionTolerance) && end.IsConnected(outputEnd, connectionTolerance) ||
				start.IsConnected(outputEnd, connectionTolerance) && end.IsConnected(outputStart, connectionTolerance)) &&
			SamePoint(ShapeHelper.GetMidPoint(sourceEdge), ShapeHelper.GetMidPoint(outputEdge)) &&
			Math.Abs(Utils.CalculatePerimeter(sourceEdge) - Utils.CalculatePerimeter(outputEdge)) <= connectionTolerance;
		if (!matchesPath)
			return false;
		if (circular)
			return SamePoint(sourceArc.Value.Center, outputArc.Value.Center) &&
				Math.Abs(sourceArc.Value.Radius - outputArc.Value.Radius) <= connectionTolerance;
		return SamePoint(sourceEdge.Minimum(), outputEdge.Minimum()) && SamePoint(sourceEdge.Maximum(), outputEdge.Maximum());
	}

	private static (UnitPoint Center, double Radius)? CircularArc(IDrawObject shape) => shape switch
	{
		ArcTool arc => (arc.ArcParam.CenterPoint, arc.ArcParam.Radius),
		CurveTool curve => (curve.CurveParam.CenterPoint, curve.CurveParam.Radius),
		_ => null
	};

	private bool SamePoint(UnitPoint first, UnitPoint second) =>
		first.IsEmpty && second.IsEmpty || first.IsConnected(second, connectionTolerance);
}
