using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ModifyLoopCommand : BaseCommand
    {
        private List<IDrawObject>? CloseShapeLoop { get; set; }

        private List<IDrawObject>? LeadPointLoop { get; set; }

        private BevelCuttingType BevelType { get; set; }

        private CAMShapeTool? TargetCamShape { get; set; }

        private CloseShapeTool? TargetCloseShape { get; set; }

        private List<IDrawObject>? OldSideDrawingObjects { get; set; }

        private CloseShapeTool? OldTopBevelCloseShape { get; set; }

        private CloseShapeTool? OldBottomBevelCloseShape { get; set; }

        public SelectedLeadPoint? FoundLeadPoint { get; set; }

        public ModifyLoopCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute()
        {
            ShowCommandStatus();
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        HandleClick();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        PreviewLoopSize();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseUp:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                ShowCommandStatus(CurrentCommandStatusExtended);
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            RevertChange();
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_LOOP_THAT_YOU_WANT_TO_MODIFY"),
                (CommandEnums.CommandStatusExtended.Step2, "DRAG_MOUSE_TO_MODIFY_RADIUS_OR_LENGHT_OF_LOOP"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void HandleClick()
        {
            CamCanvas canvas = (CamCanvas)CurrentCanvas;
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                ResetSelection();
                LeadPointLoop = FindLeadLoop(canvas);
                CloseShapeLoop = FindContourLoop(canvas);
                if (LeadPointLoop != null || CloseShapeLoop != null)
                {
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                }
            }
            else
            {
                if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
                {
                    return;
                }
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                // In step 2 at least one of the two loops was found; each one that was has to stay valid.
                bool isValid = (LeadPointLoop == null || LoopHelper.IsValidLoop(canvas, TargetCamShape, FoundLeadPoint, LeadPointLoop))
                    && (CloseShapeLoop == null || LoopHelper.IsValidLoop(canvas, TargetCamShape, TargetCloseShape, CloseShapeLoop));
                if (isValid)
                {
                    CommitChange(canvas);
                }
                else
                {
                    RevertChange();
                }
                ResetSelection();
            }
        }

        private void PreviewLoopSize()
        {
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                return;
            }
            bool changed = false;
            if (LeadPointLoop != null)
            {
                changed = LoopHelper.ModifyLoopSize(LeadPointLoop, MousePoint);
                if (changed && CloseShapeLoop != null)
                {
                    if (FoundLeadPoint != null && LeadPoint.IsOuterLeadWithSideBevelTransition(FoundLeadPoint.LeadPoint))
                    {
                        changed = LoopHelper.ModifyLoopSize(CloseShapeLoop, MousePoint);
                    }
                    else
                    {
                        LoopHelper.ModifyLoopBasedOnAnotherLoop(LeadPointLoop, CloseShapeLoop);
                    }
                }
                if (changed)
                {
                    ShowModifiedLead();
                }
            }
            else if (CloseShapeLoop != null)
            {
                changed = LoopHelper.ModifyLoopSize(CloseShapeLoop, MousePoint);
            }
            if (changed && TargetCamShape != null)
            {
                TargetCamShape.InvalidateOverlayGeometry();
                TargetCamShape.SetDirtyFlagOn();
            }
        }

        private void ShowModifiedLead()
        {
            CamCanvas canvas = (CamCanvas)CurrentCanvas;
            canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                canvas.ToolPath[(FoundLeadPoint ?? throw new UnreachableException("FoundLeadPoint has no value.")).LeadPointIndex] = FoundLeadPoint.LeadPoint;
            });
        }

        private List<IDrawObject>? FindContourLoop(CamCanvas camCanvas)
        {
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            ShapeFinder.ShapeHit? hit = FoundLeadPoint != null ? LeadSelectionHelper.GetSelectedContour(FoundLeadPoint, MousePoint) : ShapeFinder.FindBorderHit(camCanvas, MousePoint);
            if (hit == null)
            {
                return null;
            }
            if (hit.Boolean_0)
            {
                return null;
            }
            BevelType = hit.BevelCuttingType_0;
            CloseShapeTool? closeShapeTool = null;
            ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.GetSegmentHit(hit, MousePoint, camCanvas, null, hitWidth);
            if (segmentHit != null && !segmentHit.Boolean_0)
            {
                closeShapeTool = segmentHit.CloseShapeTool_0;
                if (closeShapeTool == null)
                {
                    return null;
                }
                if (!LoopHelper.HasLoops(closeShapeTool))
                {
                    return null;
                }
                CloseShapeTool? closeShape = hit.BevelCuttingType_0 == BevelCuttingType.Side
                    ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool0: true)
                    : ShapeHelper.CloneCloseShapeWithSameId(hit.IDrawObject_1 as CloseShapeTool, bool0: true);
                OldSideDrawingObjects = (closeShape ?? throw new UnreachableException("closeShapeTool2 has no value.")).CloseShapeParam.DrawingObjects;
                OldTopBevelCloseShape = closeShape.TopBevelCloseShape;
                OldBottomBevelCloseShape = closeShape.BottomBevelCloseShape;
                TargetCloseShape = closeShapeTool;
                TargetCamShape = segmentHit.CAMShapeTool_0;
                MousePoint = segmentHit.UnitPoint_0;
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(camCanvas, loops, MousePoint);
                return clickedLoop != null && clickedLoop.Count != 0 && clickedLoop.Count >= 3 ? clickedLoop : null;
            }
            return null;
        }

        private List<IDrawObject>? FindLeadLoop(CamCanvas camCanvas)
        {
            FoundLeadPoint = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(camCanvas, MousePoint);
            if (FoundLeadPoint == null)
            {
                return null;
            }
            if (!LoopHelper.CanModifyLoopsOfLeadPoint(FoundLeadPoint))
            {
                return null;
            }
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(FoundLeadPoint.LeadPoint.OriginalDrawObject as CloseShapeTool);
            if (closeShapeTool == null)
            {
                return null;
            }
            // These lead types keep the drawing objects of a loop on a child lead point.
            LeadPoint owner = FoundLeadPoint.LeadPoint is BevelCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint or AutoOrderedCommonCutCloseShapeLeadPoint
                ? FoundLeadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")
                : FoundLeadPoint.LeadPoint;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(owner.DrawObjects);
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
            return loops != null && loops.Count != 0 ? LoopHelper.GetClickedLoop(camCanvas, loops, MousePoint) : null;
        }

        private void CommitChange(CamCanvas camCanvas)
        {
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (TargetCamShape != null && TargetCloseShape != null)
            {
                if (BevelType == BevelCuttingType.Side)
                {
                    camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(TargetCamShape.UniqueID, TargetCloseShape.Id, OldSideDrawingObjects ?? throw new UnreachableException("OldSideDrawingObjects has no value.")));
                }
                else
                {
                    camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(TargetCamShape.UniqueID, TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, OldTopBevelCloseShape, OldBottomBevelCloseShape, OldSideDrawingObjects, FoundLeadPoint?.LeadPoint));
                }
                TargetCamShape.InvalidateOverlayGeometry();
                TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
                TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
                TargetCamShape.UpdateMeasurementsAndLocation();
            }
            if (FoundLeadPoint != null)
            {
                LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, FoundLeadPoint);
            }
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void RevertChange()
        {
            if (FoundLeadPoint != null)
            {
                CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[FoundLeadPoint.LeadPointIndex] = FoundLeadPoint.OriginalLeadPoint;
                });
            }
            if (TargetCamShape != null)
            {
                TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
                TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange(OldSideDrawingObjects ?? throw new UnreachableException("OldSideDrawingObjects has no value."));
                if (TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape != null && OldTopBevelCloseShape != null)
                {
                    TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().SetTopBevelCloseShape(OldTopBevelCloseShape);
                }
                if (TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null && OldBottomBevelCloseShape != null)
                {
                    TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().SetBottomBevelCloseShape(OldBottomBevelCloseShape);
                }
                TargetCamShape.InvalidateOverlayGeometry();
            }
        }

        private void ResetSelection()
        {
            TargetCamShape = null;
            TargetCloseShape = null;
            OldSideDrawingObjects = null;
            OldTopBevelCloseShape = null;
            OldBottomBevelCloseShape = null;
            CloseShapeLoop = null;
            LeadPointLoop = null;
            FoundLeadPoint = null;
        }
    }
}
