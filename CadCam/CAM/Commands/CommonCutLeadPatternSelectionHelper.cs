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

        private static Guid guid;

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
            loops = Smethod11(availableEdges);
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
            if (edge == null || edge.OperationMode.Mode == CommonEnums.EOperationMode.Loop || Smethod13(edge))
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
            Smethod16(canvas, edge, direction);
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
            guid = Guid.NewGuid();
        }

        public static void ClearCommonCutPattern()
        {
            CommonCutLeadDetailList.Clear();
            Reset();
        }

        public static void DeleteCommonCutPattern(CommonCanvas wpfcommonCanvas1, IReadOnlyList<CAMShapeTool> camShapes)
        {
            if (CommonCutLeadDetailList.Count == 0)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas1);
            ArgumentNullException.ThrowIfNull(camShapes);
            List<int> list = [.. camShapes.Select(camShape => camShape.CommoncutGroupId).Distinct()];
            foreach (int int_0 in list)
            {
                if (int_0 == CommonConstants.DefaultCommonCutGroupId)
                {
                    continue;
                }
                CommonCutLeadDetail? commonCutLeadDetail = CommonCutLeadDetailList.FirstOrDefault(commonCutLeadDetail_0 => commonCutLeadDetail_0.CommonCutGroupId == int_0);
                if (commonCutLeadDetail == null)
                {
                    continue;
                }
                foreach (LeadObjectDetail leadObject in commonCutLeadDetail.LeadObjects)
                {
                    RemoveDirectionGuide(wpfcommonCanvas1, leadObject.LeadDirectionGuideArrow);
                }
                _ = CommonCutLeadDetailList.Remove(commonCutLeadDetail);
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

        private static List<List<IDrawObject>> Smethod11(List<IDrawObject> availableEdges)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> drawObjects = [];
            foreach (IDrawObject item in availableEdges)
            {
                if (item.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    drawObjects.Add(item);
                }
                else if (drawObjects.Count > 0)
                {
                    list.Add([.. drawObjects]);
                    drawObjects.Clear();
                }
            }
            if (drawObjects.Count > 0)
            {
                list.Add([.. drawObjects]);
                drawObjects.Clear();
            }
            return list;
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

        private static bool Smethod13(IDrawObject edge)
        {
            return activePattern?.LeadObjects.Exists(item => item.LeadObject.Id == edge.Id) == true;
        }

        private static void Smethod16(CommonCanvas canvas, IDrawObject edge, CommonCutLeadGuideArrowDirections direction)
        {
            UnitPoint endpoint = Smethod19(edge, direction);
            if (endpoint == UnitPoint.Empty)
            {
                return;
            }

            List<PatternPath> paths = Smethod24(Smethod23(Smethod20(endpoint)));
            if (Smethod17(edge, direction, paths) is { } loopPath)
            {
                paths = Smethod24([loopPath]);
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
                Smethod16(canvas, tail.Geometry, tail.Direction);
                return;
            }

            ClearSelectionGuides(canvas);
            foreach (PatternPath path in paths)
            {
                foreach (PatternEdge item in path.Edges)
                {
                    if (!item.Geometry.ShapeParam.IsGenerated && item.Geometry.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                    {
                        AddGuide(canvas, GuideTool.GetGuide(new GuideParameter(item.Geometry,
                            CommonEnums.GuideType.CommonCutLeadGuide, item.Direction)));
                    }
                }
            }
        }

        private static PatternPath? Smethod17(IDrawObject edge, CommonCutLeadGuideArrowDirections commonCutLeadGuideArrowDirections, List<PatternPath> patternPaths)
        {
            if (patternPaths.Count < 2)
            {
                return null;
            }
            if (patternPaths.Any(class781_0 => class781_0.Edges.Any(class2 => class2.Geometry.OperationMode.Mode == CommonEnums.EOperationMode.Loop)))
            {
                foreach (PatternPath item in patternPaths)
                {
                    foreach (PatternEdge patternEdge in item.Edges)
                    {
                        if (patternEdge.Geometry.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            continue;
                        }
                        List<IDrawObject>? list = Smethod28(patternEdge.Geometry, patternEdge.Direction);
                        if (list == null || list.Count == 0)
                        {
                            continue;
                        }
                        List<PatternEdge> patternEdges = [];
                        PatternEdge? @class = null;
                        UnitPoint unitPoint_ = Smethod19(edge, commonCutLeadGuideArrowDirections);
                        foreach (IDrawObject drawObject in list)
                        {
                            if (!(drawObject.Id == patternEdge.Geometry.Id))
                            {
                                @class = Smethod22(unitPoint_, drawObject);
                                if (@class != null)
                                {
                                    patternEdges.Add(@class);
                                    unitPoint_ = Smethod19(@class.Geometry, @class.Direction);
                                }
                            }
                        }
                        foreach (PatternEdge class780_0 in patternEdges)
                        {
                            if (!Smethod30(class780_0, patternPaths) && !Smethod13(class780_0.Geometry) && !item.Edges.Any(class2 => class2.Geometry.Id == class780_0.Geometry.Id))
                            {
                                item.Edges.Add(class780_0);
                            }
                        }
                        return item;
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

        private static UnitPoint Smethod19(IDrawObject edge, CommonCutLeadGuideArrowDirections direction)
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

        private static List<PatternEdge> Smethod20(UnitPoint point, IDrawObject? excludedEdge = null)
        {
            List<PatternEdge> connected = [];
            foreach (IDrawObject edge in availableEdges)
            {
                if ((excludedEdge == null || excludedEdge.Id != edge.Id) && Smethod22(point, edge) is { } connection)
                {
                    connected.Add(connection);
                }
            }
            return connected;
        }

        private static PatternEdge? Smethod22(UnitPoint point, IDrawObject edge)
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

        private static List<PatternPath> Smethod23(List<PatternEdge> patternEdges)
        {
            List<PatternPath> list = [];
            foreach (PatternEdge item in patternEdges)
            {
                PatternPath @class = new()
                {
                    Edges = [item]
                };
                list.Add(@class);
            }
            return list;
        }

        private static List<PatternPath> Smethod24(List<PatternPath> patternPaths)
        {
            do
            {
                for (int i = 0; i < patternPaths.ToList().Count; i++)
                {
                    if (patternPaths[i].NeedsContinuation)
                    {
                        PatternPath class781_ = patternPaths[i];
                        Smethod25(class781_, patternPaths);
                    }
                }
                foreach (PatternPath item in patternPaths.ToList())
                {
                    if (!item.NeedsContinuation && (item.Edges.Count == 0 || !item.Edges.Any(class780_0 => !class780_0.Geometry.ShapeParam.IsGenerated)))
                    {
                        _ = patternPaths.Remove(item);
                    }
                }
            }
            while (patternPaths.Any(@class => @class.NeedsContinuation));
            return patternPaths;
        }

        private static void Smethod25(PatternPath class781_0, List<PatternPath> patternPaths)
        {
            PatternEdge? @class = class781_0.Edges.LastOrDefault();
            if (@class == null)
            {
                class781_0.NeedsContinuation = false;
                return;
            }
            if (!@class.Geometry.ShapeParam.IsGenerated)
            {
                class781_0.NeedsContinuation = false;
                return;
            }
            UnitPoint unitPoint = Smethod19(@class.Geometry, @class.Direction);
            if (unitPoint == UnitPoint.Empty)
            {
                class781_0.NeedsContinuation = false;
                return;
            }
            List<PatternEdge> list = Smethod20(unitPoint, @class.Geometry);
            if (list != null && list.Count != 0)
            {
                if (list.Any(class4 => class4.Geometry.OperationMode.Mode == CommonEnums.EOperationMode.Loop) && Smethod27(class781_0, @class, list, patternPaths))
                {
                    Smethod25(class781_0, patternPaths);
                }
                bool flag = false;
                bool flag2 = false;
                foreach (PatternEdge class780_0 in list.ToList())
                {
                    if (!Smethod30(class780_0, patternPaths) && !Smethod13(class780_0.Geometry) && !class781_0.Edges.Any(class4 => class4.Geometry.Id == class780_0.Geometry.Id))
                    {
                        if (class780_0.Geometry.ShapeParam.IsGenerated)
                        {
                            if (list.Count != 1)
                            {
                                if (list.Count <= 1)
                                {
                                    continue;
                                }
                                PatternPath class2 = new()
                                {
                                    Edges = []
                                };
                                foreach (PatternEdge item in class781_0.Edges)
                                {
                                    if (item.IsGenerated)
                                    {
                                        class2.Edges.Add(item);
                                    }
                                }
                                class2.Edges.Add(class780_0);
                                patternPaths.Add(class2);
                                continue;
                            }
                            class781_0.Edges.Add(class780_0);
                            flag2 = true;
                            break;
                        }
                        if (!flag)
                        {
                            flag = true;
                            class781_0.Edges.Add(class780_0);
                            class781_0.NeedsContinuation = false;
                            flag2 = true;
                            continue;
                        }
                        PatternPath class3 = new()
                        {
                            Edges = [.. class781_0.Edges, class780_0],
                            NeedsContinuation = false
                        };
                        patternPaths.Add(class3);
                    }
                    else
                    {
                        _ = list.Remove(class780_0);
                    }
                }
                if (!flag2)
                {
                    class781_0.NeedsContinuation = false;
                }
            }
            else
            {
                class781_0.NeedsContinuation = false;
            }
        }

        private static bool Smethod27(PatternPath class781_0, PatternEdge class780_0, List<PatternEdge> patternEdges, List<PatternPath> patternPaths)
        {
            UnitPoint unitPoint_ = Smethod19(class780_0.Geometry, class780_0.Direction);
            foreach (PatternEdge item in patternEdges)
            {
                if (item.Geometry.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                {
                    continue;
                }
                List<IDrawObject>? list = Smethod28(item.Geometry, item.Direction);
                if (list == null || list.Count == 0)
                {
                    continue;
                }
                List<PatternEdge> otherPatternEdges = [];
                PatternEdge? @class = null;
                foreach (IDrawObject drawObject in list)
                {
                    if (!(drawObject.Id == class780_0.Geometry.Id))
                    {
                        @class = Smethod22(unitPoint_, drawObject);
                        if (@class != null)
                        {
                            otherPatternEdges.Add(@class);
                            unitPoint_ = Smethod19(@class.Geometry, @class.Direction);
                        }
                    }
                }
                foreach (PatternEdge class780_1 in otherPatternEdges)
                {
                    if (!Smethod30(class780_1, patternPaths) && !Smethod13(class780_1.Geometry) && !class781_0.Edges.Any(class2 => class2.Geometry.Id == class780_1.Geometry.Id))
                    {
                        class781_0.Edges.Add(class780_1);
                    }
                }
                return true;
            }
            return false;
        }

        private static List<IDrawObject>? Smethod28(IDrawObject edge, CommonCutLeadGuideArrowDirections direction)
        {
            List<IDrawObject>? loop = loops.Find(candidate => candidate.Exists(item => item.Id == edge.Id));
            if (loop != null)
            {
                return loop;
            }

            UnitPoint endpoint = Smethod19(edge, direction);
            double tolerance = CommonConstants.CamCorrectCountourTolerance;
            return loops.Find(candidate => candidate.Exists(item => GetEndpoints(item) is { } endpoints
                && (endpoint.IsConnected(endpoints.Start, tolerance) || endpoint.IsConnected(endpoints.End, tolerance))));
        }

        private static bool Smethod30(PatternEdge class780_0, List<PatternPath> patternPaths)
        {
            if (class780_0.Geometry.ShapeParam.IsGenerated)
            {
                return false;
            }
            foreach (PatternPath item in patternPaths)
            {
                foreach (PatternEdge patternEdge in item.Edges)
                {
                    if (patternEdge.Geometry.Id == class780_0.Geometry.Id)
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
                LeadGroupId = guid,
                LeadObject = edge,
                LeadDirectionGuideArrow = guide
            });
            _ = availableEdges.Remove(edge);
        }
    }
}
