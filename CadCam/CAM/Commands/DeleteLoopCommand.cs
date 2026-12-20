using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class DeleteLoopCommand : BaseCommand
    {
        private bool bool_3 = true;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        private List<IDrawObject> CurrentLoop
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
                if (bool_3)
                {
                    method_1();
                }
                else
                {
                    method_0();
                }
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("SELECT_THE_CORNER_TO_BE_DELETED");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void method_0()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, MousePoint);
            if (@class == null || @class.Boolean_0)
            {
                return;
            }
            if (!bool_3)
            {
                List<CAMShapeTool> list = new();
                list.Add(@class.CAMShapeTool_0);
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
            ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wPFCamCanvas, null, num);
            if (class2 == null || class2.Boolean_0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            if (!LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool_))
            {
                return;
            }
            CloseShapeTool closeShapeTool = @class.BevelCuttingType_0 != BevelCuttingType.Side ? ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool_0: true) : ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            method_5(closeShapeTool_);
            _ = class2.Int32_0;
            CAMShapeTool cAMShapeTool_ = class2.CAMShapeTool_0;
            MousePoint = class2.UnitPoint_0;
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool_);
            List<IDrawObject> clickedLoop = LoopHelper.GetClickedLoop(wPFCamCanvas, loops, MousePoint);
            if (clickedLoop != null && clickedLoop.Count != 0)
            {
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                bool flag;
                if ((flag = LoopHelper.DeleteLoopsManually(@class.BevelCuttingType_0, closeShapeTool_, clickedLoop, @class.IDrawObject_1 as CloseShapeTool)) && BevelShapeHelper.HasBevelParameters(closeShapeTool_))
                {
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_);
                    BevelShapeHelper.smethod_20(closeShapeTool_);
                }
                cAMShapeTool_.UpdateMeasurementsAndLocation();
                ShapeHelper.ConvertCurveToArc(closeShapeTool_.CloseShapeParam.DrawingObjects, bool_0: true);
                if (flag)
                {
                    if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(cAMShapeTool_.UniqueID, closeShapeTool_.Id, drawingObjects));
                    }
                    else
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(cAMShapeTool_.UniqueID, cAMShapeTool_.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                    }
                    cAMShapeTool_.InvalidateOverlayGeometry();
                }
                wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                wPFCamCanvas.DoInvalidate();
            }
            else
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_.CloseShapeParam.DrawingObjects, bool_0: true);
            }
        }

        private void method_1()
        {
            CurrentLoop = null;
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            ToolPath toolPath = wPFCamCanvas.ToolPath;
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }

            bool flag2 = false;
            SelectedLeadPoint leadPointBasedOnLeadDrawingObjects = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, MousePoint);
            if (leadPointBasedOnLeadDrawingObjects == null)
            {
                method_0();
            }
            else
            {
                bool flag;
                if (!(flag = LoopHelper.CanDeleteLoopsFromLeadPoint(leadPointBasedOnLeadDrawingObjects)))
                {
                    return;
                }
                ShapeFinder.Class2133 @class = LeadSelectionHelper.smethod_0(leadPointBasedOnLeadDrawingObjects, MousePoint);
                if (@class == null || @class.Boolean_0)
                {
                    return;
                }
                CloseShapeTool closeShapeTool = null;
                ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wPFCamCanvas, null, num);
                if (class2 == null)
                {
                    if (leadPointBasedOnLeadDrawingObjects.LeadPoint is OuterCloseShapeLeadPoint)
                    {
                        CloseShapeTool closeShapeTool_ = leadPointBasedOnLeadDrawingObjects.LeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (LeadPoint.smethod_3(closeShapeTool_))
                        {
                            return;
                        }
                    }
                }
                else
                {
                    if (class2.Boolean_0)
                    {
                        return;
                    }
                    closeShapeTool = class2.CloseShapeTool_0;
                    flag2 = LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool);
                }
                if (flag && flag2)
                {
                    bool flag3;
                    if (!(flag3 = method_2(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint)))
                    {
                        return;
                    }
                    if (!(_ = method_4(leadPointBasedOnLeadDrawingObjects.LeadPoint)))
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        if (flag3)
                        {
                            LeadHelper.smethod_90(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                            LoopHelper.DeleteLoopCollectionFromParentLeadPoint(leadPointBasedOnLeadDrawingObjects.LeadPoint);
                        }
                        wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        wPFCamCanvas.DoInvalidate();
                        return;
                    }
                    bool flag4 = false;
                    CloseShapeTool closeShapeTool2 = (@class.BevelCuttingType_0 != BevelCuttingType.Side) ? ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool_0: true) : ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool_0: true);
                    List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
                    CloseShapeTool topBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
                    CloseShapeTool bottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
                    method_5(closeShapeTool);
                    _ = class2.Int32_0;
                    CAMShapeTool cAMShapeTool_ = class2.CAMShapeTool_0;
                    List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                    if (loops != null && loops.Count > 0)
                    {
                        List<IDrawObject> clickedLoop = LoopHelper.GetClickedLoop(wPFCamCanvas, loops, MousePoint);
                        if (clickedLoop != null)
                        {
                            if ((flag4 = (@class.BevelCuttingType_0 == BevelCuttingType.Bottom) ? LoopHelper.DeleteLoopsManually(@class.BevelCuttingType_0, closeShapeTool, clickedLoop, @class.IDrawObject_1 as CloseShapeTool) : LoopHelper.DeleteLoopsManually(@class.BevelCuttingType_0, closeShapeTool, clickedLoop)) && BevelShapeHelper.HasBevelParameters(closeShapeTool))
                            {
                                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                                BevelShapeHelper.smethod_20(closeShapeTool);
                            }
                            cAMShapeTool_.UpdateMeasurementsAndLocation();
                        }
                    }
                    ShapeHelper.ConvertCurveToArc(closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: true);
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (flag4)
                    {
                        if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(cAMShapeTool_.UniqueID, closeShapeTool.Id, drawingObjects));
                        }
                        else
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(cAMShapeTool_.UniqueID, cAMShapeTool_.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects, leadPointBasedOnLeadDrawingObjects.LeadPoint));
                        }
                        cAMShapeTool_.InvalidateOverlayGeometry();
                    }
                    if (flag3)
                    {
                        LeadHelper.smethod_90(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                        LoopHelper.DeleteLoopCollectionFromParentLeadPoint(leadPointBasedOnLeadDrawingObjects.LeadPoint);
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                else if (flag)
                {
                    bool flag5;
                    List<IDrawObject> list_;
                    if (!(flag5 = method_3(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint, out list_)))
                    {
                        return;
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (!list_.IsNullOrEmpty())
                    {
                        CAMShapeTool camShape = leadPointBasedOnLeadDrawingObjects.LeadPoint.CamShape;
                        CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.ClosedShapeOuterLayer;
                        CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closedShapeOuterLayer, bool_0: true);
                        List<IDrawObject> drawingObjects2 = closeShapeTool3.CloseShapeParam.DrawingObjects;
                        string uniqueID = camShape.UniqueID;
                        string id = closedShapeOuterLayer.Id;
                        foreach (IDrawObject item in list_)
                        {
                            closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Remove(item);
                        }
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(uniqueID, id, drawingObjects2));
                    }
                    if (flag5)
                    {
                        LeadHelper.smethod_90(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                wPFCamCanvas.DoInvalidate();
            }
        }

        private bool method_2(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, UnitPoint unitPoint_1)
        {
            return method_3(wpfcamCanvas_0, selectedLeadPoint_0, unitPoint_1, out _);
        }

        private bool method_3(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, UnitPoint unitPoint_1, out List<IDrawObject> list_1)
        {
            list_1 = null;
            if (selectedLeadPoint_0 == null)
            {
                return false;
            }
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool);
            if (closeShapeTool == null)
            {
                return false;
            }
            BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
            if (!(selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is LastCutCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is MicroJointCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                bevelCuttingType = selectedLeadPoint_0.LeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint_0.LeadPoint.DrawObjects);
            }
            else
            {
                bevelCuttingType = selectedLeadPoint_0.ChildLeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
            }
            if (closeShapeTool == null)
            {
                return false;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
            if (loops != null && loops.Count != 0)
            {
                List<IDrawObject> clickedLoop = LoopHelper.GetClickedLoop(wpfcamCanvas_0, loops, unitPoint_1);
                if (clickedLoop != null && clickedLoop.Count >= 3)
                {
                    CurrentLoop = clickedLoop;
                    if (selectedLeadPoint_0.IsOuterCloseShapeLead && LeadPoint.smethod_3(closeShapeTool))
                    {
                        IDrawObject idrawObject_0 = ShapeHelper.smethod_64(clickedLoop[0], closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: false);
                        IDrawObject idrawObject_1 = ShapeHelper.smethod_65(clickedLoop.Last(), closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: false);
                        bool flag = idrawObject_0.ShapeParam.HasBevel() || idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0;
                        bool flag2 = idrawObject_1.ShapeParam.HasBevel() || idrawObject_1.ShapeParam.Bevel.SideHeight == 0.0;
                        if (flag || flag2)
                        {
                            CloseShapeTool closedShapeOuterLayer = selectedLeadPoint_0.LeadPoint.CamShape.CAMShapeParam.ClosedShapeOuterLayer;
                            _ = selectedLeadPoint_0.LeadPoint.CamShape.UniqueID;
                            _ = closedShapeOuterLayer.Id;
                            CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closedShapeOuterLayer, bool_0: true);
                            _ = closeShapeTool2.CloseShapeParam.DrawingObjects;
                            List<IDrawObject> list = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
                            IDrawObject idrawObject_2 = list.FirstOrDefault((IDrawObject drawObject3) => drawObject3.FamilyId == idrawObject_0.FamilyId);
                            IDrawObject drawObject = list.FirstOrDefault((IDrawObject drawObject3) => drawObject3.FamilyId == idrawObject_1.FamilyId);
                            IDrawObject drawObject2 = ShapeHelper.smethod_65(idrawObject_2, list, bool_0: false);
                            list_1 = new List<IDrawObject>();
                            while (drawObject != drawObject2 && drawObject2 != null)
                            {
                                list_1.Add(drawObject2);
                                list.Remove(drawObject2);
                                drawObject2 = ShapeHelper.smethod_65(idrawObject_2, list, bool_0: false);
                            }
                        }
                    }
                    bool result;
                    if (result = (bevelCuttingType == BevelCuttingType.Bottom) ? LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, clickedLoop, (selectedLeadPoint_0.OriginalLeadPoint as BevelCloseShapeLeadPoint).OriginalSideCloseShape) : LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, clickedLoop))
                    {
                        if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                        {
                            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                            BevelShapeHelper.smethod_20(closeShapeTool);
                        }
                        LoopHelper.smethod_38(selectedLeadPoint_0, closeShapeTool);
                    }
                    return result;
                }
                return false;
            }
            return false;
        }

        private bool method_4(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return true;
            }
            if (!(leadPoint_0 is OuterCloseShapeLeadPoint))
            {
                return true;
            }
            if (CurrentLoop == null)
            {
                return false;
            }
            return !CurrentLoop.Any((IDrawObject idrawObject_0) => idrawObject_0.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel);
        }

        private void method_5(CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
        }
    }
}
