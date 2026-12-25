using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ModifyLoopCommand : BaseCommand
    {
        [field: CompilerGenerated]
        private List<IDrawObject>? CloseShapeLoop
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<IDrawObject>? LeadPointLoop
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private BevelCuttingType BevelType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CAMShapeTool? TargetCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CloseShapeTool? TargetCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<IDrawObject>? OldSideDrawingObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CloseShapeTool? OldTopBevelCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CloseShapeTool? OldBottomBevelCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public SelectedLeadPoint? FoundLeadPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
                        Method0();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method_1();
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
            Method5();
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_LOOP_THAT_YOU_WANT_TO_MODIFY");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("DRAG_MOUSE_TO_MODIFY_RADIUS_OR_LENGHT_OF_LOOP");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void Method0()
        {
            CamCanvas wpfcamCanvas_ = (CamCanvas)CurrentCanvas;
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                Method6();
                LeadPointLoop = Method3(wpfcamCanvas_);
                CloseShapeLoop = Method2(wpfcamCanvas_);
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
                bool flag = false;
                if (LeadPointLoop != null && CloseShapeLoop != null)
                {
                    if (flag = LoopHelper.IsValidLoop(wpfcamCanvas_, TargetCamShape, FoundLeadPoint, LeadPointLoop))
                    {
                        flag = LoopHelper.IsValidLoop(wpfcamCanvas_, TargetCamShape, TargetCloseShape, CloseShapeLoop);
                    }
                }
                else if (LeadPointLoop == null && CloseShapeLoop != null)
                {
                    flag = LoopHelper.IsValidLoop(wpfcamCanvas_, TargetCamShape, TargetCloseShape, CloseShapeLoop);
                }
                else if (LeadPointLoop != null && CloseShapeLoop == null)
                {
                    flag = LoopHelper.IsValidLoop(wpfcamCanvas_, TargetCamShape, FoundLeadPoint, LeadPointLoop);
                }
                if (flag)
                {
                    Method4(wpfcamCanvas_);
                }
                else
                {
                    Method5();
                }
                Method6();
            }
        }

        private void Method_1()
        {
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2 || (CloseShapeLoop == null && LeadPointLoop == null))
            {
                return;
            }
            bool flag = false;
            if (LeadPointLoop != null && CloseShapeLoop != null)
            {
                if (flag = LoopHelper.ModifyLoopSize(LeadPointLoop, MousePoint))
                {
                    if (FoundLeadPoint != null && LeadPoint.IsOuterLeadWithSideBevelTransition(FoundLeadPoint.LeadPoint))
                    {
                        flag = LoopHelper.ModifyLoopSize(CloseShapeLoop, MousePoint);
                    }
                    else
                    {
                        LoopHelper.ModifyLoopBasedOnAnotherLoop(LeadPointLoop, CloseShapeLoop);
                    }
                    if (flag)
                    {
                        CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[(FoundLeadPoint ?? throw new UnreachableException("FoundLeadPoint has no value.")).LeadPointIndex] = FoundLeadPoint.LeadPoint;
                        });
                    }
                }
            }
            else if (LeadPointLoop == null && CloseShapeLoop != null)
            {
                flag = LoopHelper.ModifyLoopSize(CloseShapeLoop, MousePoint);
            }
            else if (LeadPointLoop != null && CloseShapeLoop == null && (flag = LoopHelper.ModifyLoopSize(LeadPointLoop, MousePoint)))
            {
                CamCanvas camCanvas2 = (CamCanvas)CurrentCanvas;
                camCanvas2.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas2.ToolPath[(FoundLeadPoint ?? throw new UnreachableException("FoundLeadPoint has no value.")).LeadPointIndex] = FoundLeadPoint.LeadPoint;
                });
            }
            if (flag && TargetCamShape != null)
            {
                TargetCamShape.InvalidateOverlayGeometry();
                TargetCamShape.SetDirtyFlagOn();
            }
        }

        private List<IDrawObject>? Method2(CamCanvas wpfcamCanvas_0)
        {
            double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.ShapeHit? @class = FoundLeadPoint != null ? LeadSelectionHelper.GetSelectedContour(FoundLeadPoint, MousePoint) : ShapeFinder.FindBorderHit(wpfcamCanvas_0, MousePoint);
            if (@class == null)
            {
                return null;
            }
            if (@class.Boolean_0)
            {
                return null;
            }
            BevelType = @class.BevelCuttingType_0;
            CloseShapeTool? closeShapeTool = null;
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wpfcamCanvas_0, null, num);
            if (class2 != null && !class2.Boolean_0)
            {
                closeShapeTool = class2.CloseShapeTool_0;
                if (closeShapeTool == null)
                {
                    return null;
                }
                if (!LoopHelper.HasLoops(closeShapeTool))
                {
                    return null;
                }
                CloseShapeTool? closeShapeTool2 = @class.BevelCuttingType_0 == BevelCuttingType.Side
                    ? ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool0: true)
                    : ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool0: true);
                OldSideDrawingObjects = (closeShapeTool2 ?? throw new UnreachableException("closeShapeTool2 has no value.")).CloseShapeParam.DrawingObjects;
                OldTopBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
                OldBottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
                TargetCloseShape = closeShapeTool;
                TargetCamShape = class2.CAMShapeTool_0;
                MousePoint = class2.UnitPoint_0;
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(wpfcamCanvas_0, loops, MousePoint);
                return clickedLoop != null && clickedLoop.Count != 0 && clickedLoop.Count >= 3 ? clickedLoop : null;
            }
            return null;
        }

        private List<IDrawObject>? Method3(CamCanvas wpfcamCanvas_0)
        {
            double hitWidth = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
            }
            FoundLeadPoint = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wpfcamCanvas_0, MousePoint);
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
            if (FoundLeadPoint.LeadPoint is not BevelCloseShapeLeadPoint and not LastCutCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                _ = FoundLeadPoint.LeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(FoundLeadPoint.LeadPoint.DrawObjects);
            }
            else
            {
                _ = (FoundLeadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(FoundLeadPoint.ChildLeadPoint.DrawObjects);
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
            return loops != null && loops.Count != 0 ? LoopHelper.GetClickedLoop(wpfcamCanvas_0, loops, MousePoint) : null;
        }

        private void Method4(CamCanvas wpfcamCanvas_0)
        {
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (TargetCamShape != null && TargetCloseShape != null)
            {
                if (BevelType == BevelCuttingType.Side)
                {
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(TargetCamShape.UniqueID, TargetCloseShape.Id, OldSideDrawingObjects ?? throw new UnreachableException("OldSideDrawingObjects has no value.")));
                }
                else
                {
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(TargetCamShape.UniqueID, TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, OldTopBevelCloseShape, OldBottomBevelCloseShape, OldSideDrawingObjects, FoundLeadPoint?.LeadPoint));
                }
                TargetCamShape.InvalidateOverlayGeometry();
                TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
                TargetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
                TargetCamShape.UpdateMeasurementsAndLocation();
            }
            if (FoundLeadPoint != null)
            {
                LeadHelper.ReplaceSelectedLeadPoint(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, FoundLeadPoint);
            }
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Method5()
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

        private void Method6()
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
