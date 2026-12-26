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
                        continue;
                    }
                    List<CloseShapeTool> orderedContours = [];
                    orderedContours = (axis != CommonEnums.FlyCutAxisOption.XAxisCuttingDirection) ? CuttingOrderHelper.SetCloseShapesAsStrategy2(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Negetive, firstContours) : CuttingOrderHelper.SetCloseShapesAsStrategy4(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, firstContours);
                    List<IDrawObject> secondPass = splitEdges[1];
                    SetCutEdgesAtMidPoints(secondPass);
                    hasEdges = true;
                    List<CloseShapeTool> secondContours = MergeCollinearLines(secondPass);
                    if (secondContours.IsNullOrEmpty())
                    {
                        continue;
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
            foreach (CloseShapeTool contour in camShape.CAMShapeParam.ClosedShapeInnerObjects)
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
                if (contourPasses != null)
                {
                    firstPass.AddRange(contourPasses[0]);
                    secondPass.AddRange(contourPasses[1]);
                    edgesByContour.Add(contour, [.. contourPasses[0].Union(contourPasses[1])]);
                }
            }
            return [firstPass, secondPass];
        }

        private void SetCutEdgesAtMidPoints(List<IDrawObject> drawObjects)
        {
            foreach (IDrawObject edge in drawObjects.ToList())
            {
                UnitPoint midPoint = ShapeHelper.GetMidPoint(edge);
                SetCutEdgeAt(midPoint);
            }
        }

        /// <summary>Returns the edges of the first and of the second cutting pass, or null if there are no lines.</summary>
        private static List<List<IDrawObject>>? SplitByDirection(CommonEnums.FlyCutAxisOption axis, List<IDrawObject> drawingObjects)
        {
            List<LineTool> lines = [.. drawingObjects.Where(drawObject => !drawObject.ShapeParam.IsGeneratedObject()).OfType<LineTool>()];
            return lines.Count == 0
                ? null
                : axis switch
                {
                    CommonEnums.FlyCutAxisOption.XAxisCuttingDirection => [[.. Rightward(lines), .. Leftward(lines)], [.. Upward(lines), .. Downward(lines)]],
                    CommonEnums.FlyCutAxisOption.YAxisCuttingDirection => [[.. Upward(lines), .. Downward(lines)], [.. Rightward(lines), .. Leftward(lines)]],
                    CommonEnums.FlyCutAxisOption.Cancel => [[], []],
                    _ => [[], []],
                };
        }

        private static IEnumerable<LineTool> Rightward(IEnumerable<LineTool> lines)
        {
            return AtAngle(lines, 0.0).OrderBy(line => line.LineParam.StartPoint.X);
        }

        private static IEnumerable<LineTool> Leftward(IEnumerable<LineTool> lines)
        {
            return AtAngle(lines, 180.0).OrderByDescending(line => line.LineParam.StartPoint.X);
        }

        private static IEnumerable<LineTool> Upward(IEnumerable<LineTool> lines)
        {
            return AtAngle(lines, 90.0).OrderBy(line => line.LineParam.StartPoint.Y);
        }

        private static IEnumerable<LineTool> Downward(IEnumerable<LineTool> lines)
        {
            return AtAngle(lines, 270.0).OrderByDescending(line => line.LineParam.StartPoint.Y);
        }

        private static IEnumerable<LineTool> AtAngle(IEnumerable<LineTool> lines, double angle)
        {
            return lines.Where(line => ShapeHelper.IsSameAngle(line.LineParam.Angle, angle));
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
                    bool isConnected = ShapeHelper.IsObjectsConnected(current, next, useFirstStart: false, useSecondStart: true);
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
                            if (!(isConnected = ShapeHelper.IsObjectsConnected(current, next, useFirstStart: false, useSecondStart: true)))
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
                        CloseShapeTool runContour = CloseShapeTool.CreateCloseShapeFromShapes(isSilent: false, run)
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
                ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.GetSegmentHit(borderHit, point, camCanvas, null, hitWidth, skipLoops: false);
                if (segmentHit == null || segmentHit.SegmentIndex < 0)
                {
                    return;
                }
                CloseShapeTool contour = segmentHit.Contour;
                if (contour == null)
                {
                    return;
                }
                if (LeadPoint.HasSideAndBevelTransition(contour))
                {
                    camCanvas.DoInvalidate();
                    return;
                }
                IDrawObject segment = contour.CloseShapeParam.DrawingObjects[segmentHit.SegmentIndex];
                if (!CutEdgeNotCutEdgeHelper.CanSetMode(segment))
                {
                    return;
                }
                List<IDrawObject> originalSegments = contour.CloseShapeParam.DrawingObjects.CloneWithSameId(includeBevels: true);
                if (!CutEdgeNotCutEdgeHelper.SetCutEdge(segment, contour))
                {
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(originalSegments);
                    contour.InvalidateContourRegion();
                    return;
                }
                borderHit.CamShape.ShapeParam.SetDirty(isDirty: true);
                CAMShapeTool camShape = segmentHit.CamShape;
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCutEdgeNotCutEdge(camShape.UniqueID, contour.Id, originalSegments));
                camShape.InvalidateOverlayGeometry();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            camCanvas.DoInvalidate();
        }

        public void PerformManualCutOnEachElligibleShapes(IReadOnlyList<CloseShapeTool> closeShapes, Dictionary<CloseShapeTool, List<IDrawObject>> edgesByContour)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(edgesByContour);
            Configuration configuration = Configuration.GetConfiguration();
            bool pipeZeroLeadInOut = configuration.PipeZeroLeadInOut;
            try
            {
                CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
                camCanvas.MCurrentShape = CommonEnums.EShape.LeadInLeadOut;
                configuration.PipeZeroLeadInOut = true;
                LeadHelper.InitializeLeadValidationParameters(camCanvas);
                bool anyLeadAdded = false;
                HashSet<CloseShapeTool> cutContours = [];
                foreach (CloseShapeTool contour in closeShapes)
                {
                    if (contour.CloseShapeParam.DrawingObjects.FirstOrDefault() is LineTool { ObjectType: CommonEnums.EShape.Line } line)
                    {
                        UnitPoint midPoint = ShapeHelper.GetMidPoint(line);
                        ShapeFinder.ShapeHit? borderHit = ShapeFinder.FindBorderHit(camCanvas, midPoint, includeBevels: false, cuttingShapesOnly: true);
                        if (borderHit == null)
                        {
                            continue;
                        }
                        CloseShapeTool hitContour = borderHit.HitObject as CloseShapeTool ?? throw new UnreachableException("HitObject has no value.");
                        if (!cutContours.Contains(borderHit.HitObject))
                        {
                            _ = cutContours.Add(hitContour);
                        }
                        bool isInside = borderHit.IsInnerContour;
                        IDrawObject hitObject = borderHit.HitObject;
                        CAMShapeTool camShape = borderHit.CamShape;
                        SetEdgeModes(hitContour, edgesByContour, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                        line.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        contour.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                        {
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        });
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
                LeadHelper.ShowLeadDistortionWarning();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            finally
            {
                configuration.PipeZeroLeadInOut = pipeZeroLeadInOut;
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
