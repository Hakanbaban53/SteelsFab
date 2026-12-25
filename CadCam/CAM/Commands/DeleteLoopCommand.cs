using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteLoopCommand : BaseCommand
    {
        private readonly bool bool_3 = true;

        [field: CompilerGenerated]
        private List<IDrawObject>? CurrentLoop
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
                    Method_1();
                }
                else
                {
                    Method0();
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

        private void Method0()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, MousePoint);
            if (@class == null || @class.Boolean_0)
            {
                return;
            }
            if (!bool_3)
            {
                List<CAMShapeTool> list = [@class.CAMShapeTool_0];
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
            if (class2 == null || class2.Boolean_0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            if (!LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool_))
            {
                return;
            }
            CloseShapeTool? closeShapeTool = @class.BevelCuttingType_0 != BevelCuttingType.Side ? ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool0: true) : ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool0: true);
            List<IDrawObject> drawingObjects = (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            Method5(closeShapeTool_);
            _ = class2.Int32_0;
            CAMShapeTool cAMShapeTool_ = class2.CAMShapeTool_0;
            MousePoint = class2.UnitPoint_0;
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool_);
            List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(wPFCamCanvas, loops, MousePoint);
            if (clickedLoop != null && clickedLoop.Count != 0)
            {
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                bool flag;
                if ((flag = LoopHelper.DeleteLoopsManually(@class.BevelCuttingType_0, closeShapeTool_, clickedLoop, @class.IDrawObject_1 as CloseShapeTool)) && BevelShapeHelper.HasBevelParameters(closeShapeTool_))
                {
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_);
                    BevelShapeHelper.Smethod20(closeShapeTool_);
                }
                cAMShapeTool_.UpdateMeasurementsAndLocation();
                ShapeHelper.ConvertCurveToArc(closeShapeTool_.CloseShapeParam.DrawingObjects, bool0: true);
                if (flag)
                {
                    if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(cAMShapeTool_.UniqueID, closeShapeTool_.Id, drawingObjects));
                    }
                    else
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(cAMShapeTool_.UniqueID, cAMShapeTool_.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                    }
                    cAMShapeTool_.InvalidateOverlayGeometry();
                }
                wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                wPFCamCanvas.DoInvalidate();
            }
            else
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_.CloseShapeParam.DrawingObjects, bool0: true);
            }
        }

        private void Method_1()
        {
            CurrentLoop = null;
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            ToolPath toolPath = wPFCamCanvas.ToolPath;
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }

            bool flag2 = false;
            SelectedLeadPoint? leadPointBasedOnLeadDrawingObjects = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, MousePoint);
            if (leadPointBasedOnLeadDrawingObjects == null)
            {
                Method0();
            }
            else
            {
                bool flag;
                if (!(flag = LoopHelper.CanDeleteLoopsFromLeadPoint(leadPointBasedOnLeadDrawingObjects)))
                {
                    return;
                }
                ShapeFinder.ShapeHit? @class = LeadSelectionHelper.GetSelectedContour(leadPointBasedOnLeadDrawingObjects, MousePoint);
                if (@class == null || @class.Boolean_0)
                {
                    return;
                }
                CloseShapeTool? closeShapeTool = null;
                ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num);
                if (class2 == null)
                {
                    if (leadPointBasedOnLeadDrawingObjects.LeadPoint is OuterCloseShapeLeadPoint)
                    {
                        CloseShapeTool? closeShapeTool_ = leadPointBasedOnLeadDrawingObjects.LeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (LeadPoint.HasSideAndBevelTransition(closeShapeTool_))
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
                    if (!(flag3 = Method2(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint)))
                    {
                        return;
                    }
                    if (!(_ = Method4(leadPointBasedOnLeadDrawingObjects.LeadPoint)))
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        if (flag3)
                        {
                            LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                            LoopHelper.DeleteLoopCollectionFromParentLeadPoint(leadPointBasedOnLeadDrawingObjects.LeadPoint);
                        }
                        wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        wPFCamCanvas.DoInvalidate();
                        return;
                    }
                    bool flag4 = false;
                    CloseShapeTool? closeShapeTool2 = (@class.BevelCuttingType_0 != BevelCuttingType.Side) ? ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool0: true) : ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool0: true);
                    List<IDrawObject> drawingObjects = (closeShapeTool2 ?? throw new UnreachableException("closeShapeTool2 has no value.")).CloseShapeParam.DrawingObjects;
                    CloseShapeTool? topBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
                    CloseShapeTool? bottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
                    Method5(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value."));
                    _ = (class2 ?? throw new UnreachableException("class2 has no value.")).Int32_0;
                    CAMShapeTool cAMShapeTool_ = class2.CAMShapeTool_0;
                    List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
                    if (loops != null && loops.Count > 0)
                    {
                        List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(wPFCamCanvas, loops, MousePoint);
                        if (clickedLoop != null)
                        {
                            if ((flag4 = (@class.BevelCuttingType_0 == BevelCuttingType.Bottom) ? LoopHelper.DeleteLoopsManually(@class.BevelCuttingType_0, closeShapeTool, clickedLoop, @class.IDrawObject_1 as CloseShapeTool) : LoopHelper.DeleteLoopsManually(@class.BevelCuttingType_0, closeShapeTool, clickedLoop)) && BevelShapeHelper.HasBevelParameters(closeShapeTool))
                            {
                                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                                BevelShapeHelper.Smethod20(closeShapeTool);
                            }
                            cAMShapeTool_.UpdateMeasurementsAndLocation();
                        }
                    }
                    ShapeHelper.ConvertCurveToArc(closeShapeTool.CloseShapeParam.DrawingObjects, bool0: true);
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (flag4)
                    {
                        if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(cAMShapeTool_.UniqueID, closeShapeTool.Id, drawingObjects));
                        }
                        else
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(cAMShapeTool_.UniqueID, cAMShapeTool_.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects, leadPointBasedOnLeadDrawingObjects.LeadPoint));
                        }
                        cAMShapeTool_.InvalidateOverlayGeometry();
                    }
                    if (flag3)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                        LoopHelper.DeleteLoopCollectionFromParentLeadPoint(leadPointBasedOnLeadDrawingObjects.LeadPoint);
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                else if (flag)
                {
                    bool flag5;
                    if (!(flag5 = Method3(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint, out List<IDrawObject>? list_)))
                    {
                        return;
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (!list_.IsNullOrEmpty())
                    {
                        CAMShapeTool? camShape = leadPointBasedOnLeadDrawingObjects.LeadPoint.CamShape;
                        CloseShapeTool closedShapeOuterLayer = (camShape ?? throw new UnreachableException("camShape has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer();
                        CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closedShapeOuterLayer, bool0: true);
                        List<IDrawObject> drawingObjects2 = closeShapeTool3.CloseShapeParam.DrawingObjects;
                        string uniqueID = camShape.UniqueID;
                        string id = closedShapeOuterLayer.Id;
                        foreach (IDrawObject item in list_)
                        {
                            _ = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Remove(item);
                        }
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(uniqueID, id, drawingObjects2));
                    }
                    if (flag5)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                wPFCamCanvas.DoInvalidate();
            }
        }

        private bool Method2(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, UnitPoint unitPoint_1)
        {
            return Method3(wpfcamCanvas_0, selectedLeadPoint_0, unitPoint_1, out _);
        }

        private bool Method3(CamCanvas wpfcamCanvas_0, SelectedLeadPoint? selectedLeadPoint_0, UnitPoint unitPoint_1, out List<IDrawObject>? list_1)
        {
            list_1 = null;
            if (selectedLeadPoint_0 == null)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool);
            if (closeShapeTool == null)
            {
                return false;
            }
            BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
            if (selectedLeadPoint_0.LeadPoint is not BevelCloseShapeLeadPoint and not LastCutCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                bevelCuttingType = selectedLeadPoint_0.LeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint_0.LeadPoint.DrawObjects);
            }
            else
            {
                bevelCuttingType = (selectedLeadPoint_0.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(closeShapeTool);
            if (loops != null && loops.Count != 0)
            {
                List<IDrawObject>? clickedLoop = LoopHelper.GetClickedLoop(wpfcamCanvas_0, loops, unitPoint_1);
                if (clickedLoop != null && clickedLoop.Count >= 3)
                {
                    CurrentLoop = clickedLoop;
                    if (selectedLeadPoint_0.IsOuterCloseShapeLead && LeadPoint.HasSideAndBevelTransition(closeShapeTool))
                    {
                        IDrawObject? idrawObject_0 = ShapeHelper.GetPreviousNonLoopShape(clickedLoop[0], closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: false);
                        IDrawObject? idrawObject_1 = ShapeHelper.GetNextNonLoopShape(clickedLoop.Last(), closeShapeTool.CloseShapeParam.DrawingObjects, bool_0: false);
                        bool flag = (idrawObject_0 ?? throw new UnreachableException("idrawObject_0 has no value.")).ShapeParam.HasBevel() || (idrawObject_0.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).SideHeight == 0.0;
                        bool flag2 = (idrawObject_1 ?? throw new UnreachableException("idrawObject_1 has no value.")).ShapeParam.HasBevel() || (idrawObject_1.ShapeParam.Bevel ?? throw new UnreachableException("Bevel has no value.")).SideHeight == 0.0;
                        if (flag || flag2)
                        {
                            CloseShapeTool closedShapeOuterLayer = selectedLeadPoint_0.LeadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer();
                            _ = selectedLeadPoint_0.LeadPoint.RequireCamShape().UniqueID;
                            _ = closedShapeOuterLayer.Id;
                            CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closedShapeOuterLayer, bool0: true);
                            _ = closeShapeTool2.CloseShapeParam.DrawingObjects;
                            List<IDrawObject> list = [.. closedShapeOuterLayer.CloseShapeParam.DrawingObjects];
                            IDrawObject? idrawObject_2 = list.FirstOrDefault(drawObject3 => drawObject3.FamilyId == idrawObject_0.FamilyId);
                            IDrawObject? drawObject = list.FirstOrDefault(drawObject3 => drawObject3.FamilyId == idrawObject_1.FamilyId);
                            list_1 = [];
                            if (idrawObject_2 != null)
                            {
                                IDrawObject? drawObject2 = ShapeHelper.GetNextNonLoopShape(idrawObject_2, list, bool_0: false);
                                while (drawObject != drawObject2 && drawObject2 != null)
                                {
                                    list_1.Add(drawObject2);
                                    _ = list.Remove(drawObject2);
                                    drawObject2 = ShapeHelper.GetNextNonLoopShape(idrawObject_2, list, bool_0: false);
                                }
                            }
                        }
                    }
                    bool result;
                    if (result = (bevelCuttingType == BevelCuttingType.Bottom) ? LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, clickedLoop, ((BevelCloseShapeLeadPoint)selectedLeadPoint_0.OriginalLeadPoint).OriginalSideCloseShape) : LoopHelper.DeleteLoopsManually(bevelCuttingType, closeShapeTool, clickedLoop))
                    {
                        if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                        {
                            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                            BevelShapeHelper.Smethod20(closeShapeTool);
                        }
                        LoopHelper.UpdateSelectedLeadDrawing(selectedLeadPoint_0, closeShapeTool);
                    }
                    return result;
                }
                return false;
            }
            return false;
        }

        private bool Method4(LeadPoint leadPoint_0)
        {
            return leadPoint_0 == null || leadPoint_0 is not OuterCloseShapeLeadPoint || (CurrentLoop != null && !CurrentLoop.Any(idrawObject_0 => idrawObject_0.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel));
        }

        private static void Method5(CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
        }
    }
}
