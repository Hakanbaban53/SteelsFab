using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CommonResources;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.CAM.Commands;

/// <summary>Creates and places the lead points of common cut parts.</summary>
internal static class CommonCutLeadHelper
{
    private sealed class SameOriginalShapeComparer : IEqualityComparer<LeadPoint>
    {
        public bool Equals(LeadPoint? x, LeadPoint? y)
        {
            return x is null || y is null ? ReferenceEquals(x, y) : x.OriginalDrawObject == y.OriginalDrawObject;
        }

        public int GetHashCode(LeadPoint obj)
        {
            return obj.RequireOriginalDrawObject().GetHashCode();
        }
    }

    private sealed class LeadEntry(LeadPoint lead)
    {
        public LeadPoint Lead { get; } = lead;
        public bool Superseded { get; set; }
    }

    /// <summary>One open cut of a part, with the contours that are cut around the same time.</summary>
    private sealed record ContourNeighbours(CloseShapeTool Contour, List<CloseShapeTool> Inner,
        List<CloseShapeTool> Marking, List<CloseShapeTool> Open);

    /// <summary>A common cut already reached from the clicked one.</summary>
    private sealed record CommonCutLink(int Index, CAMShapeTool Shape, CommonCutType Type);

    /// <summary>The contour and point in one common cut that correspond to the clicked ones.</summary>
    private sealed record CommonCutStep(int Index, CloseShapeTool? Contour, UnitPoint Point);

    /// <summary>
    /// For a point on one of the common cuts, returns the corresponding point of each of them, or null when the point is on none.
    /// </summary>
    internal static List<UnitPoint>? FindMatchingPoints(List<CommonCutType> commonCuts, UnitPoint point, double hitWidth)
    {
        CommonCutType? hit = commonCuts.Find(commonCut => commonCut.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(point, isAllPoints: false, hitWidth));
        if (hit == null)
        {
            return null;
        }
        UnitPoint basePoint = ToBasePoint(hit, point);
        Dictionary<CommonCutType, UnitPoint> offsets = [];
        return [.. commonCuts.Select(commonCut => FromBasePoint(commonCut, basePoint, offsets))];
    }

    private static UnitPoint LocationOf(CAMShapeTool shape)
    {
        return new UnitPoint(shape.CurrentLocation.Location);
    }

    private static UnitPoint OuterCorner(CAMShapeTool shape)
    {
        return new UnitPoint(shape.CAMShapeParam.RequireClosedShapeOuterLayer().GetBoundingRectangle().Location);
    }

    private static UnitPoint FromBasePoint(CommonCutType commonCut, UnitPoint point, Dictionary<CommonCutType, UnitPoint> offsets)
    {
        if (commonCut.Parent != null && offsets.TryGetValue(commonCut.Parent, out UnitPoint parentOffset))
        {
            point = parentOffset;
        }
        if (commonCut is NormalCommonCut)
        {
            offsets[commonCut] = point;
            return LocationOf(commonCut.RequireModifiedShape()) + point;
        }
        if (commonCut is MirroredCommonCut mirrored)
        {
            CAMShapeTool shape = (CAMShapeTool)commonCut.RequireOriginalShape().Clone();
            shape.MoveShape(commonCut.RequireModifiedShape().CurrentLocation.Location);
            shape.UpdateMeasurementsAndLocation();
            CloseShapeTool outer = shape.CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint moved = new UnitPoint(outer.GetBoundingRectangle().Location) + point;
            LineMirror.Mirror(outer, mirrored.RequireRefLine());
            UnitPoint offset = offsets[mirrored] = LineMirror.Mirror(moved, mirrored.RequireRefLine()) - new UnitPoint(outer.GetBoundingRectangle().Location);
            return LocationOf(commonCut.RequireModifiedShape()) + offset;
        }
        if (commonCut is RotatedCommonCut rotated)
        {
            UnitPoint corner = OuterCorner(commonCut.RequireOriginalShape());
            UnitPoint offset = offsets[rotated] = PointHelper.GetRotatedPoint(corner + point, rotated.RefPoint, rotated.Angle) - corner;
            return LocationOf(commonCut.RequireModifiedShape()) + offset;
        }
        return UnitPoint.Empty;
    }

    /// <summary>Follows the parents of a common cut back to the point of the first part.</summary>
    private static UnitPoint ToBasePoint(CommonCutType commonCut, UnitPoint point)
    {
        if (commonCut is NormalCommonCut)
        {
            UnitPoint local = point - LocationOf(commonCut.RequireModifiedShape());
            return commonCut.Parent != null
                ? ToBasePoint(commonCut.Parent, OuterCorner(commonCut.Parent.RequireModifiedShape()) + local)
                : local;
        }
        if (commonCut is MirroredCommonCut mirrored)
        {
            UnitPoint reflected = LineMirror.Mirror(point, mirrored.RequireRefLine());
            return mirrored.Parent != null ? ToBasePoint(mirrored.Parent, reflected) : reflected;
        }
        if (commonCut is RotatedCommonCut rotated)
        {
            CloseShapeTool outer = commonCut.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint turned = PointHelper.GetRotatedPoint(point, outer.CenterOfGravityPoint, rotated.Angle);
            return rotated.Parent != null
                ? ToBasePoint(rotated.Parent, OuterCorner(rotated.Parent.RequireModifiedShape()) + (turned - OuterCorner(commonCut.RequireModifiedShape())))
                : turned;
        }
        return UnitPoint.Empty;
    }

    /// <summary>
    /// Replaces the lead points of a shape with new ones, keeping the common cut groups in order.
    /// A new lead takes the place of an older one on the same original shape.
    /// </summary>
    internal static void ReplaceLeads(ToolPath toolPath, List<LeadPoint> newLeads, CAMShapeTool shape)
    {
        SortedDictionary<int, List<LeadEntry>> groups = [];
        foreach (IGrouping<int, LeadPoint> group in toolPath.Where(lead => lead.CamShape == shape).GroupBy(lead => lead.CommonCutGroupIndex))
        {
            groups.Add(group.Key, [.. group.Select(lead => new LeadEntry(lead))]);
        }
        int insertAt = groups.Count > 0 ? toolPath.FindIndex(lead => lead.CamShape == shape) : -1;
        HashSet<LeadEntry> existing = [.. groups.Values.SelectMany(entries => entries)];

        foreach (IGrouping<int, LeadPoint> group in newLeads.Distinct(new SameOriginalShapeComparer()).GroupBy(lead => lead.CommonCutGroupIndex))
        {
            foreach (LeadPoint lead in group)
            {
                foreach (KeyValuePair<int, List<LeadEntry>> other in groups.Where(entry => entry.Key != lead.CommonCutGroupIndex))
                {
                    Supersede(other.Value, lead);
                }
            }
            if (groups.TryGetValue(group.Key, out List<LeadEntry>? entries))
            {
                foreach (LeadPoint lead in group)
                {
                    Supersede(entries, lead);
                    entries.Add(new LeadEntry(lead));
                }
            }
            else
            {
                groups.Add(group.Key, [.. group.Select(lead => new LeadEntry(lead))]);
            }
        }

        if (insertAt == -1)
        {
            insertAt = toolPath.Count;
        }
        LeadEntry[] ordered = [.. groups.Values.SelectMany(entries => entries)];
        foreach (LeadEntry entry in ordered.Where(entry => existing.Contains(entry) || entry.Superseded))
        {
            _ = toolPath.Remove(entry.Lead);
        }
        foreach (LeadEntry entry in ordered.Reverse().Where(entry => !entry.Superseded))
        {
            toolPath.Insert(insertAt, entry.Lead);
        }
    }

    /// <summary>Marks the first entry on the same original shape as replaced by <paramref name="lead"/>.</summary>
    private static void Supersede(List<LeadEntry> entries, LeadPoint lead)
    {
        if (entries.Find(entry => entry.Lead.OriginalDrawObject == lead.OriginalDrawObject) is { } replaced)
        {
            replaced.Superseded = true;
        }
    }

    internal static List<CommonCutType> CloneWithParents(List<CommonCutType> commonCuts)
    {
        List<CommonCutType> copies = [];
        for (int i = 0; i < commonCuts.Count; i++)
        {
            copies.Add((CommonCutType)commonCuts[i].Clone());
            if (commonCuts[i].Parent is { } parent)
            {
                copies[i].Parent = copies[commonCuts.IndexOf(parent)];
            }
        }
        return copies;
    }

    internal static List<LeadPoint>? CreateLeads(CAMShapeTool shape, CommonCutPartInfo part, NewLeadPointInput input)
    {
        try
        {
            List<LeadPoint> leads = [];
            void Add(LeadPoint? lead)
            {
                if (lead != null)
                {
                    leads.Add(lead);
                }
            }
            NewLeadPointInput InputFor(CloseShapeTool target)
            {
                return new(target, input.TargetCamShape, input.NestedShapesOrEmpty, input.Validity, input.WarnIntersectionAction, input.Configuration);
            }
            void AddInnerLeads(List<CloseShapeTool> contours)
            {
                foreach (CloseShapeTool contour in contours)
                {
                    input.TargetShape = contour;
                    Add(LeadPointFactory.CreateInnerCloseShapeLead(input));
                }
            }

            List<ContourNeighbours> neighbours = FindNeighbours(shape, part);
            List<CloseShapeTool> allInner = [.. shape.CAMShapeParam.ClosedShapeInnerObjects];
            shape.CAMShapeParam.ClosedShapeInnerObjects.Clear();
            if (allInner.Count != neighbours.Sum(entry => entry.Inner.Count))
            {
                // Holes that no cut claims come first.
                shape.CAMShapeParam.ClosedShapeInnerObjects.AddRange(allInner.Where(contour =>
                    !neighbours.Any(entry => entry.Inner.Any(claimed => claimed.Id == contour.Id))));
                if (shape.CAMShapeParam.ClosedShapeInnerObjects.Count > 0)
                {
                    shape.CAMShapeParam.ClosedShapeInnerObjects = CuttingOrderHelper.GetInnerCloseShapesInCuttingOrder(shape.CAMShapeParam.ClosedShapeInnerObjects, input.Configuration);
                    AddInnerLeads(shape.CAMShapeParam.ClosedShapeInnerObjects);
                }
            }
            List<IDrawObject> outlines = [shape.CAMShapeParam.RequireClosedShapeOuterLayer()];
            outlines = [.. outlines.Union(shape.CAMShapeParam.CommonCutObjects)];
            if (neighbours.Count > outlines.Count)
            {
                shape.CAMShapeParam.ClosedShapeInnerObjects = allInner;
                _ = Common.ShowMessage(CustomResourceManager.GetUIMessage("AUTO_COMMON_CUT_LEAD_GENERATION_FAILED"), CustomResourceManager.GetUIMessage("AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return null;
            }
            for (int i = 0; i < neighbours.Count; i++)
            {
                ContourNeighbours entry = neighbours[i];
                foreach (CloseShapeTool marking in entry.Marking)
                {
                    Add(LeadPointFactory.CreateMarkingShapeLead(InputFor(marking)));
                }
                if (entry.Inner.Count > 0)
                {
                    List<CloseShapeTool> ordered = CuttingOrderHelper.GetInnerCloseShapesInCuttingOrder(entry.Inner, input.Configuration);
                    shape.CAMShapeParam.ClosedShapeInnerObjects.AddRange(ordered);
                    AddInnerLeads(ordered);
                }
                foreach (CloseShapeTool open in entry.Open)
                {
                    Add(LeadPointFactory.CreateOpenShapeLead(InputFor(open)));
                }
                input.TargetShape = entry.Contour;
                Add(LeadPointFactory.CreateAutoOrderedCommonCutLead(isSliceCut: false, input, null, outlines[i]));
            }
            return leads;
        }
        catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
        {
            ExceptionHelper.LogError(exception);
            return null;
        }
    }

    /// <summary>Splits the part's edges into the cuts that each common cut position contributes.</summary>
    private static List<ContourNeighbours> FindNeighbours(CAMShapeTool shape, CommonCutPartInfo part)
    {
        List<ContourNeighbours> result = [];
        List<CloseShapeTool> innerContours = [.. shape.CAMShapeParam.ClosedShapeInnerObjects];
        Dictionary<UnitPoint, IDrawObject> outerEdges = ArrangeClockwise(shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects).ToDictionary(MiddleOf, edge => edge);
        Dictionary<UnitPoint, IDrawObject> commonEdges = ArrangeClockwise(shape.CAMShapeParam.CommonCutObjects).ToDictionary(MiddleOf, edge => edge);
        _ = AlignWithShape(shape, part);
        List<CommonCutType> commonCuts = SortByGrid([.. part.RequireCommonCutTypes()]);
        List<List<IDrawObject>> outlines = [.. commonCuts.Select(commonCut =>
            ArrangeClockwise(commonCut.RequireModifiedShape().CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects))];
        for (int i = 0; i < commonCuts.Count; i++)
        {
            // Every edge of the part is taken by the first position that has it.
            List<IDrawObject> edges = [];
            foreach (IDrawObject edge in outlines[i])
            {
                UnitPoint middle = MiddleOf(edge);
                if (!TakeEdge(outerEdges, middle, edges))
                {
                    _ = TakeEdge(commonEdges, middle, edges);
                }
            }
            if (edges.Count == 0)
            {
                continue;
            }
            CAMShapeTool placed = commonCuts[i].RequireModifiedShape();
            List<CloseShapeTool> inner = [];
            foreach (CloseShapeTool hole in placed.CAMShapeParam.ClosedShapeInnerObjects)
            {
                RectangleF area = hole.BoundingBox;
                area.Inflate(CommonConstants.MMScan, CommonConstants.MMScan);
                inner.AddRange(innerContours.Where(contour => area.ContainsIn4Precision(contour.BoundingBox)));
            }
            List<CloseShapeTool> marking = [.. placed.CAMShapeParam.MarkingShapes];
            List<CloseShapeTool> open = [.. placed.CAMShapeParam.OpenShapes];
            edges.ForEach(edge => edge.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape);
            List<CloseShapeTool> cuts = OpenShapeHelper.GetOpenShapes(edges);
            cuts.ForEach(cut => cut.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape);
            result.Add(new ContourNeighbours(cuts.First(), inner, marking, open));
            result.AddRange(cuts.Skip(1).Select(cut => new ContourNeighbours(cut, [], marking, open)));
        }
        return result;
    }

    private static bool TakeEdge(Dictionary<UnitPoint, IDrawObject> available, UnitPoint middle, List<IDrawObject> taken)
    {
        KeyValuePair<UnitPoint, IDrawObject> found = available.FirstOrDefault(edge => edge.Key.EqualsInPrecision(middle, 0.001));
        if (found.Equals(default(KeyValuePair<UnitPoint, IDrawObject>)))
        {
            return false;
        }
        taken.Add(found.Value);
        _ = available.Remove(found.Key);
        return true;
    }

    /// <summary>Orders the common cuts column by column, moving them out of <paramref name="commonCuts"/>.</summary>
    internal static List<CommonCutType> SortByGrid(List<CommonCutType> commonCuts)
    {
        RectangleF bounds = Bounds(commonCuts);
        double height = commonCuts[0].RequireModifiedShape().BoundingBox.Height;
        double width = commonCuts[0].RequireModifiedShape().BoundingBox.Width;
        double rows = bounds.Height / height;
        double columns = bounds.Width / width;
        List<CommonCutType> sorted = [];
        for (int column = 0; column < columns && commonCuts.Count > 0; column++)
        {
            for (int row = 0; row < rows && commonCuts.Count > 0; row++)
            {
                RectangleF cell = new(bounds.Left + (width * column), bounds.Top + (height * row), width, height);
                for (int i = 0; i < commonCuts.Count; i++)
                {
                    CommonCutType commonCut = commonCuts[i];
                    if (cell.Contains(new PointF(commonCut.RequireModifiedShape().BoundingBoxCenter.X, commonCut.RequireModifiedShape().BoundingBoxCenter.Y)))
                    {
                        sorted.Add(commonCut);
                        commonCuts.RemoveAt(i);
                        i--;
                    }
                }
            }
        }
        return sorted;
    }

    private static RectangleF Bounds(List<CommonCutType> commonCuts)
    {
        return RectangleHelper.GetBoundingRectangle(commonCuts.Select(commonCut => commonCut.RequireModifiedShape()).ToList());
    }

    private static UnitPoint MiddleOf(IDrawObject edge)
    {
        return edge is ArcTool arc ? arc.ArcParam.ArcCenter : edge.GetCenterPoint();
    }

    private static List<IDrawObject> ArrangeClockwise(List<IDrawObject> edges)
    {
        return ShapeHelper.ConvertCurveToArc(ShapeHelper.ArrangeShapesInContinuousOrder(edges, CommonEnums.EArc3PDirection.kCW));
    }

    /// <summary>Places a copy of the part's lead on every contour that matches the clicked one.</summary>
    internal static ToolPath PlaceMatchingLeads(CAMShapeTool shape, CamCanvas canvas, CloseShapeTool? contour, UnitPoint point, ToolPath toolPath)
    {
        if (contour == null || FindCommonCutPart(shape, canvas) is not { } part)
        {
            return toolPath;
        }

        List<CommonCutType> commonCuts = AlignWithShape(shape, (CommonCutPartInfo)part.Clone());
        foreach (CommonCutStep step in FindMatchingContours(contour, commonCuts, point).Skip(1))
        {
            if (step.Contour is not { } matched)
            {
                continue;
            }
            UnitPoint center = RectangleHelper.RectangleCenterPoint(matched.BoundingBox);
            CloseShapeTool? target = shape.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(candidate =>
                RectangleHelper.RectangleCenterPoint(candidate.BoundingBox).EqualsInPrecision(center, 0.001));
            if (target != null)
            {
                PlaceLead(target, shape, step.Point, canvas, toolPath);
            }
        }
        return toolPath;
    }

    private static CommonCutPartInfo? FindCommonCutPart(CAMShapeTool shape, CamCanvas canvas)
    {
        string? data = shape.Data?.ToString();
        return data == null
            ? null
            : canvas.PartsCollection.OfType<CommonCutPartInfo>().FirstOrDefault(part =>
                part is not ConnectedPartInfo && string.Equals(part.Data?.ToString(), data, StringComparison.Ordinal));
    }

    /// <summary>Turns and moves the part's common cuts to where <paramref name="shape"/> lies.</summary>
    private static List<CommonCutType> AlignWithShape(CAMShapeTool shape, CommonCutPartInfo part)
    {
        List<CommonCutType> commonCuts = [.. part.RequireCommonCutTypes()];
        if (commonCuts.Count > 0)
        {
            UnitPoint center = shape.CenterOfGravityPoint;
            if (shape.RotationAngle != 0.0)
            {
                commonCuts.ForEach(commonCut => commonCut.Rotate(center, shape.RotationAngle));
            }
            UnitPoint offset = LocationOf(shape) - new UnitPoint(Bounds(commonCuts).Location);
            if (!offset.IsZero)
            {
                commonCuts.ForEach(commonCut => commonCut.Move(offset));
            }
        }
        return commonCuts;
    }

    /// <summary>
    /// Walks from the common cut holding the contour to its mirrored, rotated and moved neighbors.
    /// The first result is the clicked contour itself.
    /// </summary>
    private static List<CommonCutStep> FindMatchingContours(CloseShapeTool contour, List<CommonCutType> commonCuts, UnitPoint point)
    {
        for (int start = 0; start < commonCuts.Count; start++)
        {
            CAMShapeTool placed = commonCuts[start].RequireModifiedShape();
            if (FindContourAt(contour, placed.CAMShapeParam.ClosedShapeInnerObjects) is not { } found)
            {
                continue;
            }
            List<CommonCutStep> steps = [new(start, found, point)];
            List<CommonCutLink> links = [new(start, CloneKeepingIds(placed), commonCuts[start])];
            int known;
            do
            {
                known = links.Count;
                foreach (CommonCutLink link in links.ToArray())
                {
                    FollowLink(link, commonCuts, links, steps);
                }
            }
            while (links.Count > known && links.Count < commonCuts.Count);
            return steps;
        }
        return [];
    }

    private static void FollowLink(CommonCutLink link, List<CommonCutType> commonCuts, List<CommonCutLink> links, List<CommonCutStep> steps)
    {
        CommonCutStep? source = steps.Find(step => step.Index == link.Index);
        if (source?.Contour is not { } sourceContour)
        {
            return;
        }
        for (int i = 0; i < commonCuts.Count; i++)
        {
            if (link.Index == i || links.Any(other => other.Index == i)
                || FindTransfer(link, commonCuts[i]) is not var (from, to))
            {
                continue;
            }
            CAMShapeTool placed = CloneKeepingIds(commonCuts[i].RequireModifiedShape());
            links.Add(new CommonCutLink(i, placed, commonCuts[i]));
            (CloseShapeTool? matched, UnitPoint point) = Transfer((CAMShapeTool)link.Shape.Clone(), from,
                (CAMShapeTool)placed.Clone(), to, (CloseShapeTool)sourceContour.Clone(), source.Point);
            steps.Add(new CommonCutStep(i, matched, point));
        }
    }

    /// <summary>
    /// The kinds of the source and target of a step between two neighbors, or null when they are not neighbors.
    /// When only the source's own mirror line or rotation point relates them, the two kinds change places.
    /// </summary>
    private static (CommonCutType From, CommonCutType To)? FindTransfer(CommonCutLink link, CommonCutType target)
    {
        CommonCutType source = link.Type;
        CAMShapeTool shape = link.Shape;
        if (target is MirroredCommonCut mirrored)
        {
            return Borders(shape, mirrored) ? (source, target)
                : source is MirroredCommonCut own && Borders(target.RequireModifiedShape(), own) ? (target, source)
                : null;
        }
        if (target is RotatedCommonCut rotated)
        {
            return shape.CenterOfGravityPoint.EqualsInPrecision4(rotated.RefPoint) ? (source, target)
                : source is RotatedCommonCut own && target.RequireModifiedShape().CenterOfGravityPoint.EqualsInPrecision4(own.RefPoint) ? (target, source)
                : null;
        }
        bool related = target is NormalCommonCut && source switch
        {
            MirroredCommonCut own => Borders(target.RequireModifiedShape(), own),
            RotatedCommonCut own => target.RequireModifiedShape().CenterOfGravityPoint.EqualsInPrecision4(own.RefPoint),
            _ => source is NormalCommonCut
        };
        return related ? (source, target) : null;
    }

    private static bool Borders(CAMShapeTool shape, MirroredCommonCut mirrored)
    {
        CloseShapeTool outer = shape.CAMShapeParam.RequireClosedShapeOuterLayer();
        LineParameter line = mirrored.RequireRefLine().LineParam;
        return outer.IsPointOn(line.StartPoint, isAllPoints: false) && outer.IsPointOn(line.EndPoint, isAllPoints: false);
    }

    /// <summary>Brings the source shape onto the target and returns the target's contour and point for the source's ones.</summary>
    private static (CloseShapeTool? Contour, UnitPoint Point) Transfer(CAMShapeTool source, CommonCutType from,
        CAMShapeTool target, CommonCutType to, CloseShapeTool contour, UnitPoint point)
    {
        CommonCutType change = to is NormalCommonCut ? from : to;
        if (change is MirroredCommonCut mirrored)
        {
            CommonCutCommand.GetMirroredShape(ref source, mirrored.RequireRefLine());
            _ = MoveOnto(source, target);
            point = LineMirror.Mirror(point, mirrored.RequireRefLine());
        }
        else if (change is RotatedCommonCut rotated)
        {
            double angle = target.RotationAngle - source.RotationAngle;
            source.RotateShape(angle, rotated.RefPoint);
            source.UpdateMeasurementsAndLocation();
            UnitPoint offset = MoveOnto(source, target);
            point = PointHelper.GetRotatedPoint(point, rotated.RefPoint, angle).Add(offset);
        }
        else
        {
            UnitPoint offset = MoveOnto(source, target);
            point = point.Add(offset);
        }
        CloseShapeTool? moved = source.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(candidate =>
            string.Equals(candidate.FamilyId, contour.FamilyId, StringComparison.Ordinal));
        return (moved == null ? null : FindContourAt(moved, target.CAMShapeParam.ClosedShapeInnerObjects), point);
    }

    private static UnitPoint MoveOnto(CAMShapeTool shape, CAMShapeTool target)
    {
        UnitPoint offset = LocationOf(target) - LocationOf(shape);
        shape.Move(offset);
        shape.UpdateMeasurementsAndLocation();
        return offset;
    }

    /// <summary>The first of the contours that holds the start of <paramref name="contour"/>.</summary>
    private static CloseShapeTool? FindContourAt(CloseShapeTool contour, List<CloseShapeTool> contours)
    {
        UnitPoint start = contour.PolylinePoints.First();
        return contours.FirstOrDefault(candidate => candidate.IsPointOnOrInside(start, isAllPoints: false, 0.001));
    }

    private static void PlaceLead(CloseShapeTool contour, CAMShapeTool shape, UnitPoint point, CamCanvas canvas, ToolPath toolPath)
    {
        double hitWidth = Math.Min(canvas.CoOrdinateSys.GetHitWidth(), 3.0);
        LeadPoint? lead = toolPath.FindLeadPoint(contour);
        if (lead == null)
        {
            int commonCutLead = toolPath.FindIndex(candidate => candidate.CamShape == shape && candidate is AutoCommonCutLeadPoint);
            if (!contour.IsOuterShape || commonCutLead < 0)
            {
                return;
            }
            lead = toolPath[commonCutLead];
        }
        int index = toolPath.IndexOf(lead);
        List<CAMShapeTool> others = [.. canvas.GetCurrentCamShapes().Where(other => other.UniqueID != shape.UniqueID)];
        LeadPointValidityInput validity = LeadPointValidityInput.EnableValidationConditions();
        if (index < 0)
        {
            LeadPoint? created = LeadHelper.CreateManualLeadPoint(contour, shape, point, toolPath, out int insertAt, hitWidth, true, others, canvas.ConfigurationSettings, validity);
            if (created != null)
            {
                toolPath.Insert(insertAt, created);
            }
        }
        else if (LeadHelper.CreateMovedLeadPoint(lead, shape, point, toolPath, hitWidth, true, others, validity) is { } movedLead)
        {
            toolPath[index] = movedLead;
        }
    }

    /// <summary>A copy of the shape whose contours and edges keep the original ids.</summary>
    private static CAMShapeTool CloneKeepingIds(CAMShapeTool shape)
    {
        CAMShapeTool copy = (CAMShapeTool)shape.Clone();
        copy.Id = shape.Id;
        for (int i = 0; i < shape.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
        {
            copy.CAMShapeParam.ClosedShapeInnerObjects[i].Id = shape.CAMShapeParam.ClosedShapeInnerObjects[i].Id;
        }
        List<IDrawObject> outer = shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
        for (int i = 0; i < outer.Count; i++)
        {
            copy.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[i].Id = outer[i].Id;
        }
        for (int i = 0; i < shape.CAMShapeParam.CommonCutObjects.Count; i++)
        {
            copy.CAMShapeParam.CommonCutObjects[i].Id = shape.CAMShapeParam.CommonCutObjects[i].Id;
        }
        for (int i = 0; i < shape.CAMShapeParam.MarkingShapes.Count; i++)
        {
            copy.CAMShapeParam.MarkingShapes[i].Id = shape.CAMShapeParam.MarkingShapes[i].Id;
        }
        return copy;
    }
}
