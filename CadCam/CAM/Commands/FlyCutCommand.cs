using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class FlyCutCommand(CommonEnums.FlyCutAxisOption axisOption) : BaseCommand
    {
        private readonly CommonEnums.FlyCutAxisOption axis = axisOption;

        public override void Execute()
        {
            if (CanExecute())
            {
                ApplyFlyCut();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.ActiveDrawingObjects.Count > 0;
        }

        private void ApplyFlyCut()
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            bool hasEdges = false;
            List<IDrawObject> activeDrawingObjects = camCanvas.DataModel.ActiveDrawingObjects;
            foreach (CAMShapeTool camShape in activeDrawingObjects.Cast<CAMShapeTool>())
            {
                List<List<IDrawObject>>? splitEdges = CollectRectangleEdges(camShape, out Dictionary<CloseShapeTool, List<IDrawObject>> edgesByContour);
                if (!splitEdges.IsNullOrEmpty() && (!splitEdges[0].IsNullOrEmpty() || !splitEdges[1].IsNullOrEmpty()))
                {
                    List<IDrawObject> firstPass = splitEdges[0];
                    SetCutEdgesAtMidPoints(firstPass);
                    hasEdges = true;
                    List<CloseShapeTool> firstContours = MergeCollinearLines(firstPass);
                    if (firstContours.IsNullOrEmpty())
                    {
                        return;
                    }
                    List<CloseShapeTool> orderedContours = [];
                    orderedContours = (axis != CommonEnums.FlyCutAxisOption.XAxisCuttingDirection) ? CuttingOrderHelper.SetCloseShapesAsStrategy2(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Negetive, firstContours) : CuttingOrderHelper.SetCloseShapesAsStrategy4(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, firstContours);
                    List<IDrawObject> secondPass = splitEdges[1];
                    SetCutEdgesAtMidPoints(secondPass);
                    hasEdges = true;
                    List<CloseShapeTool> secondContours = MergeCollinearLines(secondPass);
                    if (secondContours.IsNullOrEmpty())
                    {
                        return;
                    }
                    if (axis != CommonEnums.FlyCutAxisOption.XAxisCuttingDirection)
                    {
                        List<CloseShapeTool> secondOrdered = CuttingOrderHelper.SetCloseShapesAsStrategy4(CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Negetive, secondContours);
                        orderedContours.AddRange(secondOrdered);
                    }
                    else
                    {
                        List<CloseShapeTool> secondOrdered = CuttingOrderHelper.SetCloseShapesAsStrategy2(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Negetive, secondContours);
                        orderedContours.AddRange(secondOrdered);
                    }
                    PerformManualCutOnEachElligibleShapes(orderedContours, edgesByContour);
                }
            }
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.DoInvalidate();
            if (!hasEdges)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NO_SHAPE_FOUND_FLYCUT"), CommonFunction.GetUIMessage("NO_SHAPE_FOUND"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
        }

        private List<List<IDrawObject>>? CollectRectangleEdges(CAMShapeTool camShape, out Dictionary<CloseShapeTool, List<IDrawObject>> edgesByContour)
        {
            edgesByContour = [];
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            if (camShape.CAMShapeParam.ClosedShapeInnerObjects.Count == 0)
            {
                return null;
            }
            List<IDrawObject> firstPass = [];
            List<IDrawObject> secondPass = [];
            List<List<IDrawObject>> passes = [firstPass, secondPass];
            List<List<IDrawObject>> passList = passes;
            List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool contour in closedShapeInnerObjects)
            {
                if (contour.IsCircle)
                {
                    continue;
                }
                LeadPoint? leadPoint = (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).ToolPath.FindLeadPoint(contour);
                if (leadPoint != null || !contour.CloseShapeParam.DrawingObjects.TrueForAll(drawObject => drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.None) || !ShapeHelper.IsRectangleOfLines(contour.CloseShapeParam.DrawingObjects))
                {
                    continue;
                }
                List<List<IDrawObject>>? contourPasses = SplitByDirection(axis, contour.CloseShapeParam.DrawingObjects);
                if (!contourPasses.IsNullOrEmpty())
                {
                    List<IDrawObject>? contourFirstPass = contourPasses.FirstOrDefault();
                    if (contourFirstPass != null)
                    {
                        firstPass.AddRange(contourFirstPass);
                    }
                    List<IDrawObject>? contourSecondPass = (contourPasses.Count > 1) ? contourPasses[1] : null;
                    if (contourSecondPass != null)
                    {
                        secondPass.AddRange(contourSecondPass);
                    }
                    edgesByContour.Add(contour, [.. (contourFirstPass ?? throw new UnreachableException("list5 has no value.")).Union(contourSecondPass ?? throw new UnreachableException("contourSecondPass has no value."))]);
                }
            }
            return passList;
        }

        private void SetCutEdgesAtMidPoints(List<IDrawObject> drawObjects)
        {
            foreach (IDrawObject edge in drawObjects.ToList())
            {
                UnitPoint midPoint = ShapeHelper.GetMidPoint(edge);
                SetCutEdgeAt(midPoint);
            }
        }

        private static List<List<IDrawObject>>? SplitByDirection(CommonEnums.FlyCutAxisOption axis, List<IDrawObject> drawingObjects)
        {
            IEnumerable<LineTool> lines = drawingObjects.Where(drawObject => !drawObject.ShapeParam.IsGeneratedObject()).OfType<LineTool>();
            if (lines.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> firstPass = [];
            List<IDrawObject> secondPass = [];
            List<List<IDrawObject>> passes = [firstPass, secondPass];
            List<List<IDrawObject>> passList = passes;
            switch (axis)
            {
                case CommonEnums.FlyCutAxisOption.XAxisCuttingDirection:
                    {
                        IOrderedEnumerable<LineTool> rightward = from line in lines
                                                                 where ShapeHelper.IsSameAngle(line.LineParam.Angle, 0.0)
                                                                 orderby line.LineParam.StartPoint.X
                                                                 select line;
                        firstPass.AddRange(rightward);
                        IOrderedEnumerable<LineTool> leftward = from line in lines
                                                                where !rightward.Contains(line) && ShapeHelper.IsSameAngle(line.LineParam.Angle, 180.0)
                                                                orderby line.LineParam.StartPoint.X descending
                                                                select line;
                        firstPass.AddRange(leftward);
                        IOrderedEnumerable<LineTool> upward = from line in lines
                                                              where ShapeHelper.IsSameAngle(line.LineParam.Angle, 90.0)
                                                              orderby line.LineParam.StartPoint.Y
                                                              select line;
                        secondPass.AddRange(upward);
                        IOrderedEnumerable<LineTool> downward = from line in lines
                                                                where !upward.Contains(line) && ShapeHelper.IsSameAngle(line.LineParam.Angle, 270.0)
                                                                orderby line.LineParam.StartPoint.Y descending
                                                                select line;
                        secondPass.AddRange(downward);
                        break;
                    }
                case CommonEnums.FlyCutAxisOption.YAxisCuttingDirection:
                    {
                        IOrderedEnumerable<LineTool> upward = from line in lines
                                                              where ShapeHelper.IsSameAngle(line.LineParam.Angle, 90.0)
                                                              orderby line.LineParam.StartPoint.Y
                                                              select line;
                        firstPass.AddRange(upward);
                        IOrderedEnumerable<LineTool> downward = from line in lines
                                                                where !upward.Contains(line) && ShapeHelper.IsSameAngle(line.LineParam.Angle, 270.0)
                                                                orderby line.LineParam.StartPoint.Y descending
                                                                select line;
                        firstPass.AddRange(downward);
                        IOrderedEnumerable<LineTool> rightward = from line in lines
                                                                 where ShapeHelper.IsSameAngle(line.LineParam.Angle, 0.0)
                                                                 orderby line.LineParam.StartPoint.X
                                                                 select line;
                        secondPass.AddRange(rightward);
                        IOrderedEnumerable<LineTool> leftward = from line in lines
                                                                where !rightward.Contains(line) && ShapeHelper.IsSameAngle(line.LineParam.Angle, 180.0)
                                                                orderby line.LineParam.StartPoint.X descending
                                                                select line;
                        secondPass.AddRange(leftward);
                        break;
                    }
                case CommonEnums.FlyCutAxisOption.Cancel:
                default:
                    break;
            }
            return passList;
        }

        private static List<CloseShapeTool> MergeCollinearLines(List<IDrawObject> edges)
        {
            List<CloseShapeTool> contours = [];
            try
            {
                for (int i = 0; i < edges.Count; i++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(i, edges.Count);
                    LineTool current = (LineTool)edges[i];
                    LineTool next = (LineTool)edges[nextIndex];
                    bool isConnected = ShapeHelper.IsObjectsConnected(current, next, bool0: false, bool1: true);
                    int following = i + 1;
                    List<IDrawObject> run = [];
                    while (isConnected && current.LineParam.Angle.EqualsInPrecision(next.LineParam.Angle, 0.1))
                    {
                        run.Add(current);
                        current = next;
                        following++;
                        if (following < edges.Count)
                        {
                            next = (LineTool)edges[following];
                            if (!(isConnected = ShapeHelper.IsObjectsConnected(current, next, bool0: false, bool1: true)))
                            {
                                run.Add(current);
                                i = following - 1;
                                break;
                            }
                            continue;
                        }
                        run.Add(current);
                        i = following - 1;
                        break;
                    }
                    if (!run.IsNullOrEmpty())
                    {
                        CloseShapeTool runContour = CloseShapeTool.CreateCloseShapeFromShapes(bool0: false, run)
                            ?? throw new InvalidOperationException("A fly-cut contour must contain drawing objects.");
                        runContour.UpdateLocation();
                        runContour.UpdateMeasurementsAndLocation();
                        contours.Add(runContour);
                    }
                    else
                    {
                        CloseShapeTool singleContour = CloseShapeTool.CreateCloseShapeFromDrawObject(current);
                        singleContour.UpdateLocation();
                        singleContour.UpdateMeasurementsAndLocation();
                        contours.Add(singleContour);
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return contours;
        }

        private void SetCutEdgeAt(UnitPoint point)
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return;
            }

            try
            {
                ShapeFinder.ShapeHit? borderHit = ShapeFinder.FindBorderHit(camCanvas, point);
                if (borderHit == null)
                {
                    return;
                }
                double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
                if (hitWidth > 3.0)
                {
                    hitWidth = 3.0;
                }
                ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.GetSegmentHit(borderHit, point, camCanvas, null, hitWidth, bool_0: false);
                if (segmentHit == null || segmentHit.Int32_0 < 0)
                {
                    return;
                }
                CloseShapeTool contour = segmentHit.CloseShapeTool_0;
                if (contour == null)
                {
                    return;
                }
                if (HasTransition(contour))
                {
                    camCanvas.DoInvalidate();
                    return;
                }
                IDrawObject segment = contour.CloseShapeParam.DrawingObjects[segmentHit.Int32_0];
                if (!CutEdgeNotCutEdgeHelper.CanSetMode(segment))
                {
                    return;
                }
                List<IDrawObject> originalSegments = contour.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0: true);
                if (!CutEdgeNotCutEdgeHelper.SetCutEdge(segment, contour))
                {
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(originalSegments);
                    contour.InvalidateContourRegion();
                    return;
                }
                borderHit.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
                CAMShapeTool camShape = segmentHit.CAMShapeTool_0;
                List<IUndoRedoBase> undoRedoBases = [new UndoRedoCutEdgeNotCutEdge(camShape.UniqueID, contour.Id, originalSegments)];
                List<IUndoRedoBase> otherUndoRedoBases = undoRedoBases;
                if (otherUndoRedoBases != null)
                {
                    if (otherUndoRedoBases.Count == 1)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCutEdgeNotCutEdge(camShape.UniqueID, contour.Id, originalSegments));
                    }
                    else if (otherUndoRedoBases.Count > 1)
                    {
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        for (int i = 0; i < otherUndoRedoBases.Count; i++)
                        {
                            IUndoRedoBase undoRedoBase = otherUndoRedoBases[i];
                            if (undoRedoBase != null)
                            {
                                camCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBase);
                            }
                        }
                        CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    }
                }
                camShape.InvalidateOverlayGeometry();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            camCanvas.DoInvalidate();
        }

        private static bool HasTransition(CloseShapeTool closeShape)
        {
            return LeadPoint.HasSideAndBevelTransition(closeShape);
        }

        public void PerformManualCutOnEachElligibleShapes(IReadOnlyList<CloseShapeTool> closeShapes, Dictionary<CloseShapeTool, List<IDrawObject>> edgesByContour)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(edgesByContour);
            try
            {
                CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
                camCanvas.MCurrentShape = CommonEnums.EShape.LeadInLeadOut;
                Configuration configuration = Configuration.GetConfiguration();
                bool pipeZeroLeadInOut = configuration.PipeZeroLeadInOut;
                configuration.PipeZeroLeadInOut = true;
                LeadHelper.InitializeLeadValidationParameters(camCanvas);
                bool anyLeadAdded = false;
                HashSet<CloseShapeTool> cutContours = [];
                foreach (CloseShapeTool contour in closeShapes)
                {
                    if (contour.CloseShapeParam.DrawingObjects.FirstOrDefault() is LineTool { ObjectType: CommonEnums.EShape.Line } line)
                    {
                        UnitPoint midPoint = ShapeHelper.GetMidPoint(line);
                        ShapeFinder.ShapeHit? borderHit = ShapeFinder.FindBorderHit(camCanvas, midPoint, bool_0: false, bool_1: true);
                        if (borderHit == null)
                        {
                            return;
                        }
                        CloseShapeTool hitContour = borderHit.IDrawObject_0 as CloseShapeTool ?? throw new UnreachableException("IDrawObject_0 has no value.");
                        if (!cutContours.Contains(borderHit.IDrawObject_0))
                        {
                            _ = cutContours.Add(hitContour);
                        }
                        bool isInside = borderHit.Boolean_0;
                        IDrawObject hitObject = borderHit.IDrawObject_0;
                        CAMShapeTool camShape = borderHit.CAMShapeTool_0;
                        SetEdgeModes(hitContour, edgesByContour, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                        line.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        contour.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                        {
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        });
                        _ = camCanvas.ToolPath.FindLeadPointIndex(hitObject, midPoint);
                        LeadHelper.SetLeadValidationParameters();
                        anyLeadAdded = LeadHelper.TryAddLeadPointAt(hitObject, camShape, midPoint, camCanvas, isInside);
                    }
                }
                foreach (CloseShapeTool closeShape in cutContours)
                {
                    SetEdgeModes(closeShape, edgesByContour, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                }
                if (!anyLeadAdded && !CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
                }
                configuration.PipeZeroLeadInOut = pipeZeroLeadInOut;
                LeadHelper.ShowLeadDistortionWarning();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private static void SetEdgeModes(CloseShapeTool closeShape, Dictionary<CloseShapeTool, List<IDrawObject>> edgesByContour, CommonEnums.CutEdgeNotCutEdgeMode mode)
        {
            List<IDrawObject> edges = edgesByContour[closeShape];
            foreach (IDrawObject edge in edges)
            {
                edge.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, mode);
            }
        }

        public static void CleaupAndReset(LeadPoint? leadPoint)
        {
            if (leadPoint == null || leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint || leadPoint.FlyCutData == null || leadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode is CommonEnums.CutEdgeNotCutEdgeMode.CutEdge or CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
                {
                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                }
            });
            leadPoint.RequireCamShape().ShapeParam.SetDirty(isDirty: true);
        }

    }
}
