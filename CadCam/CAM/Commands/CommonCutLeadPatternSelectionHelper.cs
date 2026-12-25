using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal static class CommonCutLeadPatternSelectionHelper
    {
        internal sealed class LeadObjectDetail
        {
            public Guid LeadGroupId { get; init; }

            public required IDrawObject LeadObject { get; init; }

            public GuideTool? LeadDirectionGuideArrow { get; init; }
        }

        internal sealed class CommonCutLeadDetail
        {
            public int CommonCutGroupId { get; init; }

            public List<LeadObjectDetail> LeadObjects { get; } = [];
        }

        private sealed class PatternEdge
        {
            public required IDrawObject Geometry { get; init; }

            public CommonCutLeadGuideArrowDirections Direction { get; init; }

            public bool IsGenerated { get; init; }
        }

        private sealed class PatternPath
        {
            public bool NeedsContinuation { get; set; } = true;

            public required List<PatternEdge> Edges { get; init; }
        }

        internal static List<CommonCutLeadDetail> CommonCutLeadDetailList { get; } = [];

        private static readonly List<PatternPath> candidatePaths = [];

        private static Guid leadGroupId;

        private static List<CloseShapeTool> outerContours = [];

        private static List<IDrawObject> availableEdges = [];

        private static List<List<IDrawObject>> loops = [];

        private static CommonCutLeadDetail? activePattern;

        internal static bool Initialize(IReadOnlyList<IDrawObject>? hits)
        {
            List<CloseShapeTool> contours = [];
            int groupId = CommonConstants.DefaultCommonCutGroupId;
            if (hits == null || hits.Count == 0)
            {
                return false;
            }

            foreach (IDrawObject hit in hits)
            {
                if (hit is not CAMShapeTool part || part.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
                {
                    return false;
                }

                if (contours.Count == 0)
                {
                    groupId = part.CommoncutGroupId;
                }
                contours.Add(part.CAMShapeParam.RequireClosedShapeOuterLayer());
            }

            SetNewLeadGroupId();
            candidatePaths.Clear();
            outerContours = contours;
            availableEdges = [.. contours.SelectMany(contour => contour.CloseShapeParam.DrawingObjects)
                .Where(edge => edge.ObjectType != CommonEnums.EShape.Line || edge.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)];
            loops = GroupConsecutiveLoopEdges(availableEdges);
            activePattern = CommonCutLeadDetailList.Find(pattern => pattern.CommonCutGroupId == groupId)
                ?? new CommonCutLeadDetail { CommonCutGroupId = groupId };
            return true;
        }

        internal static bool ProcessInitialObjectSelection(CommonCanvas canvas, IReadOnlyList<IDrawObject>? hits, UnitPoint point)
        {
            if (activePattern == null || !ContinueCurrentSelection(canvas, hits, point))
            {
                return false;
            }

            IDrawObject? edge = availableEdges.Find(candidate => candidate.PointInObject(canvas, point));
            if (edge == null || edge.OperationMode.Mode == CommonEnums.EOperationMode.Loop || IsInActivePattern(edge))
            {
                return false;
            }

            ClearSelectionGuides(canvas);
            AddGuide(canvas, GuideTool.GetGuide(new GuideParameter(edge, CommonEnums.GuideType.CommonCutLeadGuide,
                CommonCutLeadGuideArrowDirections.MidPointToStartPoint)));
            AddGuide(canvas, GuideTool.GetGuide(new GuideParameter(edge, CommonEnums.GuideType.CommonCutLeadGuide,
                CommonCutLeadGuideArrowDirections.MidPointToEndPoint)));
            return true;
        }

        internal static void ProcessObject(CommonCanvas canvas, IReadOnlyList<IDrawObject>? hits, UnitPoint point)
        {
            if (activePattern == null || !ContinueCurrentSelection(canvas, hits, point))
            {
                return;
            }

            GuideTool? guide = FindGuide(canvas, point);
            if (guide?.GuideParam.SelectedObject is not IDrawObject edge)
            {
                return;
            }

            CommonCutLeadGuideArrowDirections direction = guide.GuideParam.ArrowDirection;
            PatternPath? path = candidatePaths.Find(candidate => candidate.Edges.Any(item => item.Geometry.Id == edge.Id));
            if (path != null)
            {
                edge = path.Edges[^1].Geometry;
                CommitPath(canvas, path);
            }
            else
            {
                CommitEdge(canvas, edge, direction, edge.ShapeParam.IsGenerated);
                StorePattern();
            }
            ContinueFrom(canvas, edge, direction);
        }

        internal static void ModifyMouseCursor(CommonCanvas canvas, UnitPoint point)
        {
            CommonCutGuideHelper.SetArrowCursor(canvas);
            if (FindGuide(canvas, point) != null)
            {
                CommonCutGuideHelper.SetHandCursor(canvas);
            }
        }

        public static void Reset()
        {
            candidatePaths.Clear();
            outerContours.Clear();
            availableEdges.Clear();
            loops.Clear();
            activePattern = null;
            SetNewLeadGroupId();
        }

        public static void SetNewLeadGroupId()
        {
            leadGroupId = Guid.NewGuid();
        }

        public static void ClearCommonCutPattern()
        {
            CommonCutLeadDetailList.Clear();
            Reset();
        }

        public static void DeleteCommonCutPattern(CommonCanvas canvas, IReadOnlyList<CAMShapeTool> camShapes)
        {
            if (CommonCutLeadDetailList.Count == 0)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(camShapes);
            List<int> groupIds = [.. camShapes.Select(camShape => camShape.CommoncutGroupId).Distinct()];
            foreach (int groupId in groupIds)
            {
                if (groupId == CommonConstants.DefaultCommonCutGroupId)
                {
                    continue;
                }
                CommonCutLeadDetail? pattern = CommonCutLeadDetailList.FirstOrDefault(candidate => candidate.CommonCutGroupId == groupId);
                if (pattern == null)
                {
                    continue;
                }
                foreach (LeadObjectDetail leadObject in pattern.LeadObjects)
                {
                    RemoveDirectionGuide(canvas, leadObject.LeadDirectionGuideArrow);
                }
                _ = CommonCutLeadDetailList.Remove(pattern);
            }
        }

        public static bool IsPatternExist()
        {
            return false;
        }

        public static bool IsPatternExist(IReadOnlyList<CAMShapeTool> camShapes)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            return CommonCutLeadDetailList.Count != 0
                && camShapes.Any(part => part.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId
                    && CommonCutLeadDetailList.Exists(pattern => pattern.CommonCutGroupId == part.CommoncutGroupId));
        }

        private static bool ContinueCurrentSelection(CommonCanvas canvas, IReadOnlyList<IDrawObject>? hits, UnitPoint point)
        {
            if (outerContours.Exists(contour => contour.IsPointInside(point)) || hits == null || hits.Count == 0)
            {
                return true;
            }

            CommonCutGuideHelper.SetArrowCursor(canvas);
            ClearSelectionGuides(canvas);
            bool initialized = Initialize(hits);
            if (!initialized)
            {
                Reset();
            }
            (canvas.CurrentCommand as CommonCutLeadPatternSelectionCommand)?.ModifyCommandStatus(initialized
                ? CommandEnums.CommandStatusExtended.Step2
                : CommandEnums.CommandStatusExtended.Step1);
            return false;
        }

        private static void StorePattern()
        {
            if (activePattern is not { } pattern)
            {
                return;
            }

            int index = CommonCutLeadDetailList.FindIndex(existing => existing.CommonCutGroupId == pattern.CommonCutGroupId);
            if (index < 0)
            {
                CommonCutLeadDetailList.Add(pattern);
            }
            else
            {
                CommonCutLeadDetailList[index] = pattern;
            }
        }

        private static List<List<IDrawObject>> GroupConsecutiveLoopEdges(List<IDrawObject> availableEdges)
        {
            List<List<IDrawObject>> groups = [];
            List<IDrawObject> group = [];
            foreach (IDrawObject edge in availableEdges)
            {
                if (edge.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    group.Add(edge);
                }
                else if (group.Count > 0)
                {
                    groups.Add([.. group]);
                    group.Clear();
                }
            }
            if (group.Count > 0)
            {
                groups.Add([.. group]);
                group.Clear();
            }
            return groups;
        }

        internal static void ClearSelectionGuides(CommonCanvas canvas)
        {
            GuideTool.RemoveGuideFromCanvas(canvas, CommonEnums.EShape.CommonCutLeadGuide);
            ICanvasLayer layer = canvas.DataModel.InformerLayer;
            layer.DeleteObjects(layer.Objects.Where(edge => edge.ObjectType == CommonEnums.EShape.CommonCutLeadGuide));
        }

        internal static void RemoveDirectionGuide(CommonCanvas canvas, GuideTool? guide)
        {
            ICanvasLayer layer = canvas.DataModel.InformerLayer;
            if (guide != null && ReferenceEquals(guide.ShapeParam.Layer, layer))
            {
                layer.DeleteObject(guide);
            }
        }

        private static void AddGuide(CommonCanvas canvas, GuideTool? guide)
        {
            if (guide != null)
            {
                canvas.DataModel.InformerLayer.AddObject(guide);
                canvas.DoInvalidate();
            }
        }

        private static bool IsInActivePattern(IDrawObject edge)
        {
            return activePattern?.LeadObjects.Exists(lead => lead.LeadObject.Id == edge.Id) == true;
        }

        private static void ContinueFrom(CommonCanvas canvas, IDrawObject edge, CommonCutLeadGuideArrowDirections direction)
        {
            UnitPoint endpoint = LeavingPoint(edge, direction);
            if (endpoint == UnitPoint.Empty)
            {
                return;
            }

            List<PatternPath> paths = GrowPaths(StartPaths(FindConnectedEdges(endpoint)));
            if (ExtendThroughLoop(edge, direction, paths) is { } loopPath)
            {
                paths = GrowPaths([loopPath]);
            }
            candidatePaths.Clear();
            candidatePaths.AddRange(paths);

            if (paths.Count == 0)
            {
                SetNewLeadGroupId();
                (canvas.CurrentCommand as CommonCutLeadPatternSelectionCommand)?.ModifyCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                ClearSelectionGuides(canvas);
                return;
            }

            if (paths.Count == 1)
            {
                PatternPath path = paths[0];
                PatternEdge tail = path.Edges[^1];
                CommitPath(canvas, path);
                ContinueFrom(canvas, tail.Geometry, tail.Direction);
                return;
            }

            ClearSelectionGuides(canvas);
            foreach (PatternPath path in paths)
            {
                foreach (PatternEdge pathEdge in path.Edges)
                {
                    if (!pathEdge.Geometry.ShapeParam.IsGenerated && pathEdge.Geometry.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                    {
                        AddGuide(canvas, GuideTool.GetGuide(new GuideParameter(pathEdge.Geometry,
                            CommonEnums.GuideType.CommonCutLeadGuide, pathEdge.Direction)));
                    }
                }
            }
        }

        private static PatternPath? ExtendThroughLoop(IDrawObject edge, CommonCutLeadGuideArrowDirections direction, List<PatternPath> paths)
        {
            if (paths.Count < 2)
            {
                return null;
            }
            if (paths.Any(path => path.Edges.Any(pathEdge => pathEdge.Geometry.OperationMode.Mode == CommonEnums.EOperationMode.Loop)))
            {
                foreach (PatternPath path in paths)
                {
                    foreach (PatternEdge loopEdge in path.Edges)
                    {
                        if (loopEdge.Geometry.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            continue;
                        }
                        List<IDrawObject>? loop = FindLoop(loopEdge.Geometry, loopEdge.Direction);
                        if (loop == null || loop.Count == 0)
                        {
                            continue;
                        }
                        List<PatternEdge> walked = [];
                        PatternEdge? connection = null;
                        UnitPoint from = LeavingPoint(edge, direction);
                        foreach (IDrawObject member in loop)
                        {
                            if (!(member.Id == loopEdge.Geometry.Id))
                            {
                                connection = ConnectAt(from, member);
                                if (connection != null)
                                {
                                    walked.Add(connection);
                                    from = LeavingPoint(connection.Geometry, connection.Direction);
                                }
                            }
                        }
                        foreach (PatternEdge step in walked)
                        {
                            if (!IsUsedByAnyPath(step, paths) && !IsInActivePattern(step.Geometry) && !path.Edges.Any(pathEdge => pathEdge.Geometry.Id == step.Geometry.Id))
                            {
                                path.Edges.Add(step);
                            }
                        }
                        return path;
                    }
                }
            }
            return null;
        }

        private static GuideTool? FindGuide(CommonCanvas canvas, UnitPoint point)
        {
            return canvas.DataModel.InformerLayer.Objects.OfType<GuideTool>()
                .FirstOrDefault(guide => guide.ObjectType == CommonEnums.EShape.CommonCutLeadGuide
                    && CommonCutGuideHelper.IsMousePointInArrowRange(guide, point));
        }

        private static (UnitPoint Start, UnitPoint End)? GetEndpoints(IDrawObject edge)
        {
            return edge switch
            {
                LineTool { ObjectType: CommonEnums.EShape.Line } line => (line.LineParam.StartPoint, line.LineParam.EndPoint),
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => (curve.CurveParam.StartPoint, curve.CurveParam.EndPoint),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => (arc.ArcParam.StartPoint, arc.ArcParam.EndPoint),
                _ => null
            };
        }

        private static UnitPoint LeavingPoint(IDrawObject edge, CommonCutLeadGuideArrowDirections direction)
        {
            (UnitPoint Start, UnitPoint End)? endpoints = GetEndpoints(edge);
            return direction switch
            {
                CommonCutLeadGuideArrowDirections.MidPointToEndPoint or CommonCutLeadGuideArrowDirections.StartPointToMidPoint
                    => endpoints?.End ?? UnitPoint.Empty,
                CommonCutLeadGuideArrowDirections.MidPointToStartPoint or CommonCutLeadGuideArrowDirections.EndPointToMidPoint
                    => endpoints?.Start ?? UnitPoint.Empty,
                _ => UnitPoint.Empty
            };
        }

        private static List<PatternEdge> FindConnectedEdges(UnitPoint point, IDrawObject? excludedEdge = null)
        {
            List<PatternEdge> connected = [];
            foreach (IDrawObject edge in availableEdges)
            {
                if ((excludedEdge == null || excludedEdge.Id != edge.Id) && ConnectAt(point, edge) is { } connection)
                {
                    connected.Add(connection);
                }
            }
            return connected;
        }

        private static PatternEdge? ConnectAt(UnitPoint point, IDrawObject edge)
        {
            if (GetEndpoints(edge) is not { } endpoints)
            {
                return null;
            }

            double tolerance = CommonConstants.CamCorrectCountourTolerance;
            CommonCutLeadGuideArrowDirections direction;
            if (point.IsConnected(endpoints.End, tolerance))
            {
                direction = CommonCutLeadGuideArrowDirections.EndPointToMidPoint;
            }
            else if (point.IsConnected(endpoints.Start, tolerance))
            {
                direction = CommonCutLeadGuideArrowDirections.StartPointToMidPoint;
            }
            else
            {
                return null;
            }

            return new PatternEdge { Geometry = edge, Direction = direction, IsGenerated = edge.ShapeParam.IsGenerated };
        }

        private static List<PatternPath> StartPaths(List<PatternEdge> edges)
        {
            List<PatternPath> paths = [];
            foreach (PatternEdge edge in edges)
            {
                PatternPath path = new()
                {
                    Edges = [edge]
                };
                paths.Add(path);
            }
            return paths;
        }

        private static List<PatternPath> GrowPaths(List<PatternPath> paths)
        {
            do
            {
                for (int i = 0; i < paths.ToList().Count; i++)
                {
                    if (paths[i].NeedsContinuation)
                    {
                        PatternPath open = paths[i];
                        GrowPath(open, paths);
                    }
                }
                foreach (PatternPath path in paths.ToList())
                {
                    if (!path.NeedsContinuation && (path.Edges.Count == 0 || !path.Edges.Any(edge => !edge.Geometry.ShapeParam.IsGenerated)))
                    {
                        _ = paths.Remove(path);
                    }
                }
            }
            while (paths.Any(path => path.NeedsContinuation));
            return paths;
        }

        private static void GrowPath(PatternPath path, List<PatternPath> paths)
        {
            PatternEdge? tail = path.Edges.LastOrDefault();
            if (tail == null)
            {
                path.NeedsContinuation = false;
                return;
            }
            if (!tail.Geometry.ShapeParam.IsGenerated)
            {
                path.NeedsContinuation = false;
                return;
            }
            UnitPoint from = LeavingPoint(tail.Geometry, tail.Direction);
            if (from == UnitPoint.Empty)
            {
                path.NeedsContinuation = false;
                return;
            }
            List<PatternEdge> next = FindConnectedEdges(from, tail.Geometry);
            if (next != null && next.Count != 0)
            {
                if (next.Any(pathEdge => pathEdge.Geometry.OperationMode.Mode == CommonEnums.EOperationMode.Loop) && AppendLoop(path, tail, next, paths))
                {
                    GrowPath(path, paths);
                }
                bool keptOne = false;
                bool extended = false;
                foreach (PatternEdge candidate in next.ToList())
                {
                    if (!IsUsedByAnyPath(candidate, paths) && !IsInActivePattern(candidate.Geometry) && !path.Edges.Any(pathEdge => pathEdge.Geometry.Id == candidate.Geometry.Id))
                    {
                        if (candidate.Geometry.ShapeParam.IsGenerated)
                        {
                            if (next.Count != 1)
                            {
                                if (next.Count <= 1)
                                {
                                    continue;
                                }
                                PatternPath branch = new()
                                {
                                    Edges = []
                                };
                                foreach (PatternEdge pathEdge in path.Edges)
                                {
                                    if (pathEdge.IsGenerated)
                                    {
                                        branch.Edges.Add(pathEdge);
                                    }
                                }
                                branch.Edges.Add(candidate);
                                paths.Add(branch);
                                continue;
                            }
                            path.Edges.Add(candidate);
                            extended = true;
                            break;
                        }
                        if (!keptOne)
                        {
                            keptOne = true;
                            path.Edges.Add(candidate);
                            path.NeedsContinuation = false;
                            extended = true;
                            continue;
                        }
                        PatternPath fork = new()
                        {
                            Edges = [.. path.Edges, candidate],
                            NeedsContinuation = false
                        };
                        paths.Add(fork);
                    }
                    else
                    {
                        _ = next.Remove(candidate);
                    }
                }
                if (!extended)
                {
                    path.NeedsContinuation = false;
                }
            }
            else
            {
                path.NeedsContinuation = false;
            }
        }

        private static bool AppendLoop(PatternPath path, PatternEdge tail, List<PatternEdge> next, List<PatternPath> paths)
        {
            UnitPoint from = LeavingPoint(tail.Geometry, tail.Direction);
            foreach (PatternEdge loopEdge in next)
            {
                if (loopEdge.Geometry.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                {
                    continue;
                }
                List<IDrawObject>? loop = FindLoop(loopEdge.Geometry, loopEdge.Direction);
                if (loop == null || loop.Count == 0)
                {
                    continue;
                }
                List<PatternEdge> walked = [];
                PatternEdge? connection = null;
                foreach (IDrawObject member in loop)
                {
                    if (!(member.Id == tail.Geometry.Id))
                    {
                        connection = ConnectAt(from, member);
                        if (connection != null)
                        {
                            walked.Add(connection);
                            from = LeavingPoint(connection.Geometry, connection.Direction);
                        }
                    }
                }
                foreach (PatternEdge step in walked)
                {
                    if (!IsUsedByAnyPath(step, paths) && !IsInActivePattern(step.Geometry) && !path.Edges.Any(pathEdge => pathEdge.Geometry.Id == step.Geometry.Id))
                    {
                        path.Edges.Add(step);
                    }
                }
                return true;
            }
            return false;
        }

        private static List<IDrawObject>? FindLoop(IDrawObject edge, CommonCutLeadGuideArrowDirections direction)
        {
            List<IDrawObject>? loop = loops.Find(candidate => candidate.Exists(item => item.Id == edge.Id));
            if (loop != null)
            {
                return loop;
            }

            UnitPoint endpoint = LeavingPoint(edge, direction);
            double tolerance = CommonConstants.CamCorrectCountourTolerance;
            return loops.Find(candidate => candidate.Exists(item => GetEndpoints(item) is { } endpoints
                && (endpoint.IsConnected(endpoints.Start, tolerance) || endpoint.IsConnected(endpoints.End, tolerance))));
        }

        private static bool IsUsedByAnyPath(PatternEdge edge, List<PatternPath> paths)
        {
            if (edge.Geometry.ShapeParam.IsGenerated)
            {
                return false;
            }
            foreach (PatternPath path in paths)
            {
                foreach (PatternEdge pathEdge in path.Edges)
                {
                    if (pathEdge.Geometry.Id == edge.Geometry.Id)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static void CommitPath(CommonCanvas canvas, PatternPath path)
        {
            foreach (PatternEdge edge in path.Edges)
            {
                CommitEdge(canvas, edge.Geometry, edge.Direction, edge.IsGenerated);
            }
            StorePattern();
        }

        private static void CommitEdge(CommonCanvas canvas, IDrawObject edge, CommonCutLeadGuideArrowDirections direction, bool isGenerated)
        {
            if (activePattern is not { } pattern)
            {
                return;
            }

            GuideTool? guide = null;
            if (!isGenerated && edge.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
            {
                guide = GuideTool.GetGuide(new GuideParameter(edge, CommonEnums.GuideType.CommonCutLeadDirectionGuide, direction));
                AddGuide(canvas, guide);
            }
            pattern.LeadObjects.Add(new LeadObjectDetail
            {
                LeadGroupId = leadGroupId,
                LeadObject = edge,
                LeadDirectionGuideArrow = guide
            });
            _ = availableEdges.Remove(edge);
        }
    }
}
