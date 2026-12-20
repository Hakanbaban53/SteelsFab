using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ModifyLoopCommand : BaseCommand
    {
        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private List<IDrawObject> list_1;

        [CompilerGenerated]
        private BevelCuttingType bevelCuttingType_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_0;

        [CompilerGenerated]
        private List<IDrawObject> list_2;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_1;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_2;

        [CompilerGenerated]
        private SelectedLeadPoint selectedLeadPoint_0;

        private List<IDrawObject> CloseShapeLoop
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        private List<IDrawObject> LeadPointLoop
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        private BevelCuttingType BevelType
        {
            [CompilerGenerated]
            get
            {
                return bevelCuttingType_0;
            }
            [CompilerGenerated]
            set
            {
                bevelCuttingType_0 = value;
            }
        }

        private CAMShapeTool TargetCamShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        private CloseShapeTool TargetCloseShape
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_0 = value;
            }
        }

        private List<IDrawObject> OldSideDrawingObjects
        {
            [CompilerGenerated]
            get
            {
                return list_2;
            }
            [CompilerGenerated]
            set
            {
                list_2 = value;
            }
        }

        private CloseShapeTool OldTopBevelCloseShape
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_1;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_1 = value;
            }
        }

        private CloseShapeTool OldBottomBevelCloseShape
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_2;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_2 = value;
            }
        }

        public SelectedLeadPoint FoundLeadPoint
        {
            [CompilerGenerated]
            get
            {
                return selectedLeadPoint_0;
            }
            [CompilerGenerated]
            set
            {
                selectedLeadPoint_0 = value;
            }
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
                        method_0();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_1();
                        break;
                }
                ShowCommandStatus(CurrentCommandStatusExtended);
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            method_5();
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
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void method_0()
        {
            CamCanvas wpfcamCanvas_ = CurrentCanvas as CamCanvas;
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                method_6();
                LeadPointLoop = method_3(wpfcamCanvas_);
                CloseShapeLoop = method_2(wpfcamCanvas_);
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
                    method_4(wpfcamCanvas_);
                }
                else
                {
                    method_5();
                }
                method_6();
            }
        }

        private void method_1()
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
                    if (FoundLeadPoint != null && LeadPoint.smethod_4(FoundLeadPoint.LeadPoint))
                    {
                        flag = LoopHelper.ModifyLoopSize(CloseShapeLoop, MousePoint);
                    }
                    else
                    {
                        LoopHelper.ModifyLoopBasedOnAnotherLoop(LeadPointLoop, CloseShapeLoop);
                    }
                    if (flag)
                    {
                        CamCanvas camCanvas = CurrentCanvas as CamCanvas;
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[FoundLeadPoint.LeadPointIndex] = FoundLeadPoint.LeadPoint;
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
                CamCanvas camCanvas2 = CurrentCanvas as CamCanvas;
                camCanvas2.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas2.ToolPath[FoundLeadPoint.LeadPointIndex] = FoundLeadPoint.LeadPoint;
                });
            }
            if (flag && TargetCamShape != null)
            {
                TargetCamShape.InvalidateOverlayGeometry();
                TargetCamShape.SetDirtyFlagOn();
            }
        }

        private List<IDrawObject> method_2(CamCanvas wpfcamCanvas_0)
        {
            double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.Class2133 @class = FoundLeadPoint != null ? LeadSelectionHelper.smethod_0(FoundLeadPoint, MousePoint) : ShapeFinder.smethod_9(wpfcamCanvas_0, MousePoint);
            if (@class == null)
            {
                return null;
            }
            if (@class.Boolean_0)
            {
                return null;
            }
            BevelType = @class.BevelCuttingType_0;
            CloseShapeTool closeShapeTool = null;
            ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wpfcamCanvas_0, null, num);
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
                CloseShapeTool closeShapeTool2;
                if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
                {
                    closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool_0: true);
                }
                else
                {
                    closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool_0: true);
                }
                OldSideDrawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
                OldTopBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
                OldBottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
                TargetCloseShape = closeShapeTool;
                TargetCamShape = class2.CAMShapeTool_0;
                MousePoint = class2.UnitPoint_0;
                List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                List<IDrawObject> clickedLoop = LoopHelper.GetClickedLoop(wpfcamCanvas_0, loops, MousePoint);
                if (clickedLoop != null && clickedLoop.Count != 0 && clickedLoop.Count >= 3)
                {
                    return clickedLoop;
                }
                return null;
            }
            return null;
        }

        private List<IDrawObject> method_3(CamCanvas wpfcamCanvas_0)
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
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(FoundLeadPoint.LeadPoint.OriginalDrawObject as CloseShapeTool);
            if (closeShapeTool == null)
            {
                return null;
            }
            if (!(FoundLeadPoint.LeadPoint is BevelCloseShapeLeadPoint) && !(FoundLeadPoint.LeadPoint is LastCutCloseShapeLeadPoint) && !(FoundLeadPoint.LeadPoint is MicroJointCloseShapeLeadPoint) && !(FoundLeadPoint.LeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(FoundLeadPoint.LeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                _ = FoundLeadPoint.LeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(FoundLeadPoint.LeadPoint.DrawObjects);
            }
            else
            {
                _ = FoundLeadPoint.ChildLeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(FoundLeadPoint.ChildLeadPoint.DrawObjects);
            }
            if (closeShapeTool == null)
            {
                return null;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
            if (loops != null && loops.Count != 0)
            {
                return LoopHelper.GetClickedLoop(wpfcamCanvas_0, loops, MousePoint);
            }
            return null;
        }

        private void method_4(CamCanvas wpfcamCanvas_0)
        {
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (TargetCamShape != null && TargetCloseShape != null)
            {
                if (BevelType == BevelCuttingType.Side)
                {
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(TargetCamShape.UniqueID, TargetCloseShape.Id, OldSideDrawingObjects));
                }
                else
                {
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(TargetCamShape.UniqueID, TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.Id, OldTopBevelCloseShape, OldBottomBevelCloseShape, OldSideDrawingObjects, (FoundLeadPoint != null) ? FoundLeadPoint.LeadPoint : null));
                }
                TargetCamShape.InvalidateOverlayGeometry();
                TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.InvalidateContourRegion();
                TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
                TargetCamShape.UpdateMeasurementsAndLocation();
            }
            if (FoundLeadPoint != null)
            {
                LeadHelper.smethod_90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, FoundLeadPoint);
            }
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void method_5()
        {
            if (FoundLeadPoint != null)
            {
                CamCanvas camCanvas = CurrentCanvas as CamCanvas;
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[FoundLeadPoint.LeadPointIndex] = FoundLeadPoint.OriginalLeadPoint;
                });
            }
            if (TargetCamShape != null)
            {
                TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(OldSideDrawingObjects);
                if (TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null && OldTopBevelCloseShape != null)
                {
                    TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.SetTopBevelCloseShape(OldTopBevelCloseShape);
                }
                if (TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null && OldBottomBevelCloseShape != null)
                {
                    TargetCamShape.CAMShapeParam.ClosedShapeOuterLayer.SetBottomBevelCloseShape(OldBottomBevelCloseShape);
                }
                TargetCamShape.InvalidateOverlayGeometry();
            }
        }

        private void method_6()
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
