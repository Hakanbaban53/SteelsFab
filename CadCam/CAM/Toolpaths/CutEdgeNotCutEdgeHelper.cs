using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    /// <summary>
    /// Keeps the cut edge / not cut edge mode of contour edges. A cut edge is shared with a neighbour and is
    /// cut separately from the rest of its contour.
    /// </summary>
    internal static class CutEdgeNotCutEdgeHelper
    {
        public enum RemoveCutEdgeNotCutEdgeMode
        {
            NotCutEdge,
            Both
        }

        /// <summary>Whether the user can give the edge a mode.</summary>
        internal static bool CanSetMode(IDrawObject edge)
        {
            return edge is { ObjectType: CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve or CommonEnums.EShape.Circle }
                && IsCuttingEdge(edge) && !edge.ShapeParam.IsGenerated;
        }

        private static bool IsCuttingEdge(IDrawObject edge)
        {
            return edge.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore;
        }

        private static CommonEnums.CutEdgeNotCutEdgeMode ModeOf(IDrawObject edge)
        {
            return edge.ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
        }

        /// <summary>Whether every cutting edge the contour was drawn with is a cut edge.</summary>
        internal static bool IsEntirelyCutEdge(CloseShapeTool? contour)
        {
            List<IDrawObject> edges = contour == null
                ? []
                : [.. contour.CloseShapeParam.DrawingObjects.Where(edge => IsCuttingEdge(edge) && !edge.ShapeParam.IsGenerated)];
            return edges.Count > 0 && edges.TrueForAll(edge => ModeOf(edge) == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
        }

        internal static bool HasModes(CloseShapeTool? contour)
        {
            return contour != null && HasModes(contour.CloseShapeParam.DrawingObjects);
        }

        private static bool HasModes(List<IDrawObject> edges)
        {
            return edges.Exists(edge => ModeOf(edge) is CommonEnums.CutEdgeNotCutEdgeMode.CutEdge or CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
        }

        internal static bool HasCutEdge(CloseShapeTool contour)
        {
            return HasCutEdge(contour.CloseShapeParam.DrawingObjects);
        }

        private static bool HasCutEdge(List<IDrawObject> edges)
        {
            return edges.Exists(edge => ModeOf(edge) == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
        }

        internal static bool HaveSameMode(params IDrawObject[] edges)
        {
            return edges.Length > 0 && edges.All(edge => ModeOf(edge) == ModeOf(edges[0]));
        }

        internal static bool MarkAllCutEdge(CloseShapeTool contour)
        {
            return MarkAll(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, contour);
        }

        internal static bool MarkAllNotCutEdge(CloseShapeTool contour)
        {
            return MarkAll(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, contour);
        }

        private static bool MarkAll(CommonEnums.CutEdgeNotCutEdgeMode mode, CloseShapeTool? contour)
        {
            contour?.CloseShapeParam.DrawingObjects.ForEach(edge => edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: false, mode));
            return contour != null;
        }

        /// <summary>Marks one edge; returns false when it is not on the contour.</summary>
        internal static bool SetCutEdge(IDrawObject edge, CloseShapeTool contour)
        {
            return SetEdge(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, edge, contour);
        }

        /// <inheritdoc cref="SetCutEdge"/>
        internal static bool SetNotCutEdge(IDrawObject edge, CloseShapeTool contour)
        {
            return SetEdge(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, edge, contour);
        }

        private static bool SetEdge(CommonEnums.CutEdgeNotCutEdgeMode mode, CommonEnums.CutEdgeNotCutEdgeMode opposite, IDrawObject edge, CloseShapeTool contour)
        {
            List<IDrawObject> edges = [.. contour.CloseShapeParam.DrawingObjects];
            if (edges.Find(candidate => candidate.Id == edge.Id) is not { } chosen)
            {
                return false;
            }
            chosen.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: false, mode);
            List<IDrawObject> others = [.. edges.Where(candidate => candidate.Id != edge.Id)];
            if (others.Count > 0)
            {
                // A contour with an edge of one mode has at least one of the other.
                if (!others.Exists(other => ModeOf(other) == opposite))
                {
                    ApplyMode(isAutomatic: true, opposite, others);
                }
                // The chosen edge keeps its mode even if it is a generated one.
                UpdateDerivedEdges(edges, others);
            }
            return true;
        }

        /// <summary>Gives the edges whose mode was not chosen by the user the given one.</summary>
        internal static bool SetContourMode(bool isAutomatic, CommonEnums.CutEdgeNotCutEdgeMode mode, CloseShapeTool? contour)
        {
            if (contour == null || contour.CloseShapeParam.DrawingObjects.Count == 0)
            {
                return false;
            }
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            ApplyMode(isAutomatic, mode, edges);
            UpdateDerivedEdges(edges, edges);
            return true;
        }

        private static void ApplyMode(bool isAutomatic, CommonEnums.CutEdgeNotCutEdgeMode mode, List<IDrawObject> edges)
        {
            foreach (IDrawObject edge in edges.Where(edge => !edge.ShapeParam.IsGenerated && edge.OperationMode.Mode != CommonEnums.EOperationMode.Loop))
            {
                if (edge.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                {
                    edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                }
                else if (edge.ShapeParam.CutEdgeNotCutEdgeInfo.IsAppliedAutomatically)
                {
                    edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAutomatic, mode);
                }
            }
        }

        /// <summary>Loops and generated edges take their mode from the edges around them.</summary>
        private static void UpdateDerivedEdges(List<IDrawObject> edges, List<IDrawObject> changeable)
        {
            foreach (List<IDrawObject> loop in LoopHelper.HasLoops(edges) ? LoopHelper.GetLoops(edges) : [])
            {
                if (loop.Count < 3)
                {
                    continue;
                }
                int first = edges.IndexOf(loop[0]);
                int last = edges.IndexOf(loop[^1]);
                if (first >= 0 && last >= 0)
                {
                    InheritMode(edges[ShapeHelper.GetPreviousIndex(first, edges.Count)], edges[ShapeHelper.GetNextIndex(last, edges.Count)], loop);
                }
            }
            InheritGeneratedModes([.. changeable.Where(edge => edge.ShapeParam.IsGenerated)], edges);
        }

        private static void InheritGeneratedModes(List<IDrawObject> generated, List<IDrawObject> edges)
        {
            foreach (IDrawObject edge in generated)
            {
                int index = edges.IndexOf(edge);
                if (index >= 0)
                {
                    InheritMode(edges[ShapeHelper.GetPreviousIndex(index, edges.Count)], edges[ShapeHelper.GetNextIndex(index, edges.Count)], edge);
                }
            }
        }

        /// <summary>Gives a loop the mode of the edges before and after it: not cut edge wins, then none.</summary>
        internal static void InheritMode(IDrawObject previous, IDrawObject next, List<IDrawObject> loop)
        {
            CommonEnums.CutEdgeNotCutEdgeMode mode = ModeOf(previous) == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge || ModeOf(next) == CommonEnums.CutEdgeNotCutEdgeMode.None
                ? ModeOf(next)
                : ModeOf(previous);
            loop.ForEach(edge => edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, mode));
        }

        /// <summary>Gives a generated edge the mode of the edges before and after it; cut edge only when both are.</summary>
        internal static void InheritMode(IDrawObject previous, IDrawObject next, IDrawObject generated)
        {
            CommonEnums.CutEdgeNotCutEdgeMode mode = ModeOf(previous) == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge ? ModeOf(next) : ModeOf(previous);
            generated.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, mode);
        }

        internal static void UpdateGeneratedEdges(CloseShapeTool? contour)
        {
            if (contour != null && HasModes(contour))
            {
                List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
                InheritGeneratedModes([.. edges.Where(edge => edge.ShapeParam.IsGenerated)], edges);
            }
        }

        /// <summary>Makes edges without a mode, and ignored common cuts, not cut edges.</summary>
        internal static List<IDrawObject> FillMissingModes(List<IDrawObject> edges)
        {
            foreach (IDrawObject edge in edges)
            {
                if (ModeOf(edge) == CommonEnums.CutEdgeNotCutEdgeMode.None)
                {
                    edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                }
                else if (edge.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)
                {
                    edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                }
            }
            return edges;
        }

        /// <summary>Splits the edges into connected chains of cut edges and of other edges.</summary>
        internal static (List<List<IDrawObject>> CutEdges, List<List<IDrawObject>> Others)? SplitByMode(List<IDrawObject> edges, bool hasMicroJoints)
        {
            if (edges.Count == 0)
            {
                return null;
            }
            List<List<IDrawObject>> cutEdges = [];
            List<List<IDrawObject>> others = [];
            List<List<IDrawObject>> parts = [[.. edges]];
            if (hasMicroJoints)
            {
                List<List<IDrawObject>> joints = [.. edges.Where(edge => edge.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                    .Select(edge => new List<IDrawObject> { edge })];
                if (joints.Count > 0)
                {
                    others.AddRange(MergeConnected(joints) ?? []);
                }
                parts = MicroJointHelper.Smethod13([.. edges]) ?? [];
            }
            foreach (List<IDrawObject> part in parts.Where(part => part.Count > 0))
            {
                // Runs of neighbouring edges that are alike.
                List<List<IDrawObject>> cutRuns = [];
                List<List<IDrawObject>> otherRuns = [];
                bool? inCutRun = null;
                foreach (IDrawObject edge in part)
                {
                    bool isCutEdge = ModeOf(edge) == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge;
                    List<List<IDrawObject>> runs = isCutEdge ? cutRuns : otherRuns;
                    if (inCutRun != isCutEdge)
                    {
                        runs.Add([]);
                        inCutRun = isCutEdge;
                    }
                    runs[^1].Add(edge);
                }
                List<List<IDrawObject>>? merged = cutRuns.Count > 0 ? MergeConnected(cutRuns) : null;
                if (merged == null || merged.Count == 0)
                {
                    if (!HasCutEdge(part))
                    {
                        others.Add(part);
                    }
                    continue;
                }
                cutEdges.AddRange(merged);
                if (otherRuns.Count > 0)
                {
                    others.AddRange(MergeConnected(otherRuns) ?? []);
                }
            }
            return (cutEdges, others);
        }

        private static List<List<IDrawObject>>? MergeConnected(List<List<IDrawObject>> chains)
        {
            return ShapeHelper.MergeShapesAccordingToConnection(chains, bool0: false, bool1: true, CommonConstants.MeetTolerance);
        }

        internal static CloseShapeTool? ToCloseShape(CutEdgeNotCutEdgeCloseShapeLeadPoint? leadPoint)
        {
            if (leadPoint == null
                || CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side)) is not { } contour)
            {
                return null;
            }
            contour.IsOuterShape = leadPoint.RequireOriginalSideCloseShape().IsOuterShape;
            return contour;
        }

        internal static void RemoveAll(CAMShapeTool shape)
        {
            RemoveCutEdgeNotCutEdge(RemoveCutEdgeNotCutEdgeMode.Both, shape.CAMShapeParam.ClosedShapeOuterLayer);
            shape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(contour => RemoveCutEdgeNotCutEdge(RemoveCutEdgeNotCutEdgeMode.Both, contour));
        }

        public static void RemoveCutEdgeNotCutEdge(RemoveCutEdgeNotCutEdgeMode removeCutEdgeNotCutEdgeMode0, CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null || !HasModes(closeShapeTool0))
            {
                return;
            }
            foreach (IDrawObject edge in closeShapeTool0.CloseShapeParam.DrawingObjects)
            {
                if (removeCutEdgeNotCutEdgeMode0 == RemoveCutEdgeNotCutEdgeMode.Both || ModeOf(edge) == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
                {
                    edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                }
            }
        }
    }
}
