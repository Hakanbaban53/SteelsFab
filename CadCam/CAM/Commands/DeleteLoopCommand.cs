using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteLoopCommand : BaseCommand
    {
        private readonly bool confirmDelete = true;

        private List<IDrawObject>? CurrentLoop { get; set; }

        public DeleteLoopCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            ShowCommandStatus();
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            MousePoint = mousePoint;
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                if (confirmDelete)
                {
                    DeleteLoopAtClick();
                }
                else
                {
                    DeleteContourLoop();
                }
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_THE_CORNER_TO_BE_DELETED"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void DeleteContourLoop()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, MousePoint);
            if (@class == null || @class.IsInnerContour)
            {
                return;
            }
            if (!confirmDelete)
            {
                List<CAMShapeTool> list = [@class.CamShape];
                if (LoopHelper.IsToolPathExist(list, wPFCamCanvas.ToolPath))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CurrentCanvas.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CurrentCanvas.GetUIMessage("INVALID_OPERATION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    wPFCamCanvas.DataModel.RemoveSelectedObjects();
                    wPFCamCanvas.DoInvalidate();
                    return;
                }
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num);
            if (class2 == null || class2.IsInnerContour)
            {
                return;
            }
            CloseShapeTool contour = class2.Contour;
            if (!LoopHelper.CanDeleteLoopsFromCloseShape(contour))
            {
                return;
            }
            CloseShapeTool? closeShapeTool = @class.BevelType != BevelCuttingType.Side ? ShapeHelper.CloneCloseShapeWithSameId(@class.ParentContour as CloseShapeTool, includeBevels: true) : ShapeHelper.CloneCloseShapeWithSameId(contour, includeBevels: true);
            List<IDrawObject> drawingObjects = (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            ArrangeContour(contour);
            _ = class2.SegmentIndex;
            CAMShapeTool camShape = class2.CamShape;
            MousePoint = class2.Point;
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(contour);
            List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(wPFCamCanvas, loops, MousePoint);
            if (clickedLoop != null && clickedLoop.Count != 0)
            {
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                bool flag;
                if ((flag = LoopHelper.DeleteLoopsManually(@class.BevelType, contour, clickedLoop, @class.ParentContour as CloseShapeTool)) && BevelShapeHelper.HasBevelParameters(contour))
                {
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(contour);
                    BevelShapeHelper.ConvertToNormal(contour);
                }
                camShape.UpdateMeasurementsAndLocation();
                ShapeHelper.ConvertCurveToArc(contour.CloseShapeParam.DrawingObjects, keepIds: true);
                if (flag)
                {
                    if (@class.BevelType == BevelCuttingType.Side)
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, contour.Id, drawingObjects));
                    }
                    else
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                    }
                    camShape.InvalidateOverlayGeometry();
                }
                wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                wPFCamCanvas.DoInvalidate();
            }
            else
            {
                ShapeHelper.ConvertCurveToArc(contour.CloseShapeParam.DrawingObjects, keepIds: true);
            }
        }

        private void DeleteLoopAtClick()
        {
            CurrentLoop = null;
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            ToolPath toolPath = wPFCamCanvas.ToolPath;
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }

            bool canDeleteLoopsFromCloseShape = false;
            SelectedLeadPoint? leadPointBasedOnLeadDrawingObjects = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, MousePoint);
            if (leadPointBasedOnLeadDrawingObjects == null)
            {
                DeleteContourLoop();
            }
            else
            {
                bool flag;
                if (!(flag = LoopHelper.CanDeleteLoopsFromLeadPoint(leadPointBasedOnLeadDrawingObjects)))
                {
                    return;
                }
                ShapeFinder.ShapeHit? @class = LeadSelectionHelper.GetSelectedContour(leadPointBasedOnLeadDrawingObjects, MousePoint);
                if (@class == null || @class.IsInnerContour)
                {
                    return;
                }
                CloseShapeTool? closeShapeTool = null;
                ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num);
                if (class2 == null)
                {
                    if (leadPointBasedOnLeadDrawingObjects.LeadPoint is OuterCloseShapeLeadPoint)
                    {
                        CloseShapeTool? contour = leadPointBasedOnLeadDrawingObjects.LeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (LeadPoint.HasSideAndBevelTransition(contour))
                        {
                            return;
                        }
                    }
                }
                else
                {
                    if (class2.IsInnerContour)
                    {
                        return;
                    }
                    closeShapeTool = class2.Contour;
                    canDeleteLoopsFromCloseShape = LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool);
                }
                if (flag && canDeleteLoopsFromCloseShape)
                {
                    bool leadLoopDeleted;
                    if (!(leadLoopDeleted = TryDeleteLeadLoop(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint)))
                    {
                        return;
                    }
                    if (!(_ = CanDeleteLoop(leadPointBasedOnLeadDrawingObjects.LeadPoint)))
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        if (leadLoopDeleted)
                        {
                            LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                            LoopHelper.DeleteLoopCollectionFromParentLeadPoint(leadPointBasedOnLeadDrawingObjects.LeadPoint);
                        }
                        wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        wPFCamCanvas.DoInvalidate();
                        return;
                    }
                    bool contourLoopDeleted = false;
                    CloseShapeTool? closeShape = (@class.BevelType != BevelCuttingType.Side) ? ShapeHelper.CloneCloseShapeWithSameId(@class.ParentContour as CloseShapeTool, includeBevels: true) : ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, includeBevels: true);
                    List<IDrawObject> drawingObjects = (closeShape ?? throw new UnreachableException("closeShapeTool2 has no value.")).CloseShapeParam.DrawingObjects;
                    CloseShapeTool? topBevelCloseShape = closeShape.TopBevelCloseShape;
                    CloseShapeTool? bottomBevelCloseShape = closeShape.BottomBevelCloseShape;
                    ArrangeContour(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value."));
                    _ = (class2 ?? throw new UnreachableException("class2 has no value.")).SegmentIndex;
                    CAMShapeTool otherCamShape = class2.CamShape;
                    List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                    if (loops != null && loops.Count > 0)
                    {
                        List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(wPFCamCanvas, loops, MousePoint);
                        if (clickedLoop != null)
                        {
                            if ((contourLoopDeleted = (@class.BevelType == BevelCuttingType.Bottom) ? LoopHelper.DeleteLoopsManually(@class.BevelType, closeShapeTool, clickedLoop, @class.ParentContour as CloseShapeTool) : LoopHelper.DeleteLoopsManually(@class.BevelType, closeShapeTool, clickedLoop)) && BevelShapeHelper.HasBevelParameters(closeShapeTool))
                            {
                                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                                BevelShapeHelper.ConvertToNormal(closeShapeTool);
                            }
                            otherCamShape.UpdateMeasurementsAndLocation();
                        }
                    }
                    ShapeHelper.ConvertCurveToArc(closeShapeTool.CloseShapeParam.DrawingObjects, keepIds: true);
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (contourLoopDeleted)
                    {
                        if (@class.BevelType == BevelCuttingType.Side)
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(otherCamShape.UniqueID, closeShapeTool.Id, drawingObjects));
                        }
                        else
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(otherCamShape.UniqueID, otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects, leadPointBasedOnLeadDrawingObjects.LeadPoint));
                        }
                        otherCamShape.InvalidateOverlayGeometry();
                    }
                    if (leadLoopDeleted)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                        LoopHelper.DeleteLoopCollectionFromParentLeadPoint(leadPointBasedOnLeadDrawingObjects.LeadPoint);
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                else if (flag)
                {
                    bool removedLeadLoop;
                    if (!(removedLeadLoop = TryDeleteLeadLoop(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint, out List<IDrawObject>? drawObjects)))
                    {
                        return;
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (!drawObjects.IsNullOrEmpty())
                    {
                        CAMShapeTool? camShape = leadPointBasedOnLeadDrawingObjects.LeadPoint.CamShape;
                        CloseShapeTool closedShapeOuterLayer = (camShape ?? throw new UnreachableException("camShape has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer();
                        CloseShapeTool otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(closedShapeOuterLayer, includeBevels: true);
                        List<IDrawObject> otherDrawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
                        string uniqueID = camShape.UniqueID;
                        string id = closedShapeOuterLayer.Id;
                        foreach (IDrawObject item in drawObjects)
                        {
                            _ = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Remove(item);
                        }
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(uniqueID, id, otherDrawingObjects));
                    }
                    if (removedLeadLoop)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                wPFCamCanvas.DoInvalidate();
            }
        }

        private bool TryDeleteLeadLoop(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, UnitPoint unitPoint)
        {
            return TryDeleteLeadLoop(camCanvas, selectedLeadPoint, unitPoint, out _);
        }

        private bool TryDeleteLeadLoop(CamCanvas camCanvas, SelectedLeadPoint? selectedLeadPoint, UnitPoint unitPoint, out List<IDrawObject>? drawObjects)
        {
            drawObjects = null;
            if (selectedLeadPoint == null)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(selectedLeadPoint.LeadPoint.OriginalDrawObject as CloseShapeTool);
            if (closeShapeTool == null)
            {
                return false;
            }
            BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
            if (selectedLeadPoint.LeadPoint is not BevelCloseShapeLeadPoint and not LastCutCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                bevelCuttingType = selectedLeadPoint.LeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint.LeadPoint.DrawObjects);
            }
            else
            {
                bevelCuttingType = (selectedLeadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint.ChildLeadPoint.DrawObjects);
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
            if (loops != null && loops.Count != 0)
            {
                List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(camCanvas, loops, unitPoint);
                if (clickedLoop != null && clickedLoop.Count >= 3)
                {
                    CurrentLoop = clickedLoop;
                    if (selectedLeadPoint.IsOuterCloseShapeLead && LeadPoint.HasSideAndBevelTransition(closeShapeTool))
                    {
                        IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(clickedLoop[0], closeShapeTool.CloseShapeParam.DrawingObjects, skipLoops: false);
                        IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(clickedLoop.Last(), closeShapeTool.CloseShapeParam.DrawingObjects, skipLoops: false);
                        bool flag = (previousNonLoopShape ?? throw new UnreachableException("previousNonLoopShape has no value.")).ShapeParam.HasBevel() || (previousNonLoopShape.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).SideHeight == 0.0;
                        bool nextIsLoop = (nextNonLoopShape ?? throw new UnreachableException("nextNonLoopShape has no value.")).ShapeParam.HasBevel() || (nextNonLoopShape.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).SideHeight == 0.0;
                        if (flag || nextIsLoop)
                        {
                            CloseShapeTool closedShapeOuterLayer = selectedLeadPoint.LeadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                            _ = selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID;
                            _ = closedShapeOuterLayer.Id;
                            CloseShapeTool closeShape = ShapeHelper.CloneCloseShapeWithSameId(closedShapeOuterLayer, includeBevels: true);
                            _ = closeShape.CloseShapeParam.DrawingObjects;
                            List<IDrawObject> list = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects];
                            IDrawObject? otherDrawObject = list.FirstOrDefault(secondDrawObject => secondDrawObject.FamilyId == previousNonLoopShape.FamilyId);
                            IDrawObject? drawObject = list.FirstOrDefault(secondDrawObject => secondDrawObject.FamilyId == nextNonLoopShape.FamilyId);
                            drawObjects = [];
                            if (otherDrawObject != null)
                            {
                                IDrawObject? otherNextNonLoopShape = ShapeHelper.GetNextNonLoopShape(otherDrawObject, list, skipLoops: false);
                                while (drawObject != otherNextNonLoopShape && otherNextNonLoopShape != null)
                                {
                                    drawObjects.Add(otherNextNonLoopShape);
                                    _ = list.Remove(otherNextNonLoopShape);
                                    otherNextNonLoopShape = ShapeHelper.GetNextNonLoopShape(otherDrawObject, list, skipLoops: false);
                                }
                            }
                        }
                    }
                    bool result;
                    if (result = (bevelCuttingType == BevelCuttingType.Bottom) ? LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, clickedLoop, ((BevelCloseShapeLeadPoint)selectedLeadPoint.OriginalLeadPoint).OriginalSideCloseShape) : LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, clickedLoop))
                    {
                        if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                        {
                            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                            BevelShapeHelper.ConvertToNormal(closeShapeTool);
                        }
                        LoopHelper.UpdateSelectedLeadDrawing(selectedLeadPoint, closeShapeTool);
                    }
                    return result;
                }
                return false;
            }
            return false;
        }

        private bool CanDeleteLoop(LeadPoint leadPoint)
        {
            return leadPoint == null || leadPoint is not OuterCloseShapeLeadPoint || (CurrentLoop != null && !CurrentLoop.Any(drawObject => drawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel));
        }

        internal static void ArrangeContour(CloseShapeTool closeShape)
        {
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(collection);
        }
    }
}
