using SteelsFab.CadCam.CAM.Bevel;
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
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class SetEdgeCutModeCommand : BaseCommand
    {
        private bool bool_3;

        private bool bool_4;

        [field: CompilerGenerated]
        private bool IsCutEdgeModeState
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CommonEnums.SelectionMode SelectionMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject>? SelectedEdges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public SetEdgeCutModeCommand(bool bool6)
        {
            IsCutEdgeModeState = bool6;
            SelectionMode = CommonEnums.SelectionMode.Edge;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override bool CanExecute()
        {
            return true;
        }

        public override void Execute()
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            try
            {
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.Step1:
                        if ((wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).DataModel.SelectedCount > 0)
                        {
                            wPFCamCanvas.DataModel.RemoveSelectedObjects();
                        }
                        Method4(wPFCamCanvas);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        if (!SelectedEdges.IsNullOrEmpty())
                        {
                            bool_3 = false;
                            bool_4 = false;
                            List<IDrawObject> list = [.. SelectedEdges];
                            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                            for (int i = 0; i < list.Count; i++)
                            {
                                IDrawObject idrawObject_ = list[i];
                                UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
                                Execute(midPoint, CommandEnums.CommandSenderType.MouseDown);
                            }
                            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        }
                        Method5(wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value."));
                        Method4(wPFCamCanvas);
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
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            MousePoint = mousePoint;
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                switch (SelectionMode)
                {
                    case CommonEnums.SelectionMode.Part:
                        Method0();
                        break;
                    case CommonEnums.SelectionMode.Contour:
                        Method_1();
                        break;
                    case CommonEnums.SelectionMode.Edge:
                    default:
                        Method3();
                        break;
                }
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = (!IsCutEdgeMode()) ? CurrentCanvas.GetStatusBarMessage("SELECT_AN_EDGE_NOT_TO_CUT") : CurrentCanvas.GetStatusBarMessage("SELECT_AN_EDGE_TO_CUT");
                string statusBarMessage = CurrentCanvas.GetStatusBarMessage("SELECTION_MODE");
                string empty2 = GetSelectionMode() != CommonEnums.SelectionMode.Part
                    ? (GetSelectionMode() != CommonEnums.SelectionMode.Contour) ? CurrentCanvas.GetStatusBarMessage("SELECTION_MODE_EDGE") : CurrentCanvas.GetStatusBarMessage("SELECTION_MODE_CONTOUR")
                    : CurrentCanvas.GetStatusBarMessage("SELECTION_MODE_PART");
                statusBarMessage = $"{statusBarMessage}: {empty2}";
                string_ = $"{string_} | {statusBarMessage}";
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public bool IsCutEdgeMode()
        {
            return IsCutEdgeModeState;
        }

        public CommonEnums.SelectionMode GetSelectionMode()
        {
            return SelectionMode;
        }

        private void Method0()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            List<IDrawObject> hitObjects = wPFCamCanvas.DataModel.GetHitObjects(wPFCamCanvas, MousePoint);
            if (hitObjects == null || hitObjects.Count == 0 || hitObjects.First() is not CAMShapeTool)
            {
                return;
            }
            if (hitObjects.First() is not CAMShapeTool camshapeTool_0)
            {
                return;
            }
            if (Method6(camshapeTool_0, wPFCamCanvas.ToolPath))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (!LeadPoint.HasSideAndBevelTransition(closedShapeOuterLayer))
            {
                flag = Method2(camshapeTool_0, closedShapeOuterLayer);
            }
            else
            {
                flag3 = true;
            }
            if (closedShapeInnerObjects != null && closedShapeInnerObjects.Count > 0)
            {
                for (int i = 0; i < closedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[i];
                    if (closeShapeTool != null)
                    {
                        bool flag4;
                        if (LeadPoint.HasSideAndBevelTransition(closeShapeTool))
                        {
                            flag3 = true;
                        }
                        else if (flag4 = Method2(camshapeTool_0, closeShapeTool))
                        {
                            flag2 = flag4;
                        }
                    }
                }
            }
            List<CAMShapeTool>? list = null;
            if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list = [.. from cAMShapeTool2 in wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                        where cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && cAMShapeTool2 != camshapeTool_0
                        select cAMShapeTool2];
                if (list != null && list.Count > 0)
                {
                    for (int num = 0; num < list.Count; num++)
                    {
                        CAMShapeTool cAMShapeTool = list[num];
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                        List<CloseShapeTool> closedShapeInnerObjects2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                        _ = Method2(cAMShapeTool, closedShapeOuterLayer2);
                        if (closedShapeInnerObjects2 == null || closedShapeInnerObjects2.Count <= 0)
                        {
                            continue;
                        }
                        for (int num2 = 0; num2 < closedShapeInnerObjects2.Count; num2++)
                        {
                            CloseShapeTool closeShapeTool2 = closedShapeInnerObjects2[num2];
                            if (closeShapeTool2 != null)
                            {
                                _ = Method2(cAMShapeTool, closeShapeTool2);
                            }
                        }
                    }
                }
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            if (flag || flag2)
            {
                camshapeTool_0.InvalidateOverlayGeometry();
                if (list != null && list.Count > 0)
                {
                    list.ForEach(cAMShapeTool2 =>
                    {
                        cAMShapeTool2.InvalidateOverlayGeometry();
                    });
                }
                wPFCamCanvas.DoInvalidate();
            }
            if (flag3)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(IsCutEdgeModeState ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
        }

        private void Method_1()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            ShapeFinder.ShapeHit? class2133_0 = ShapeFinder.FindBorderHit(wPFCamCanvas, MousePoint);
            if (class2133_0 == null)
            {
                return;
            }
            if (Method6(class2133_0.CAMShapeTool_0, wPFCamCanvas.ToolPath))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            if (Method10(class2133_0.BevelCuttingType_0))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.CloseShapeHit? @class = ShapeFinder.GetSegmentHit(class2133_0, MousePoint, wPFCamCanvas, null, num, bool_0: false);
            if (@class == null || @class.Int32_0 < 0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = @class.CloseShapeTool_0;
            if (closeShapeTool_ == null)
            {
                return;
            }
            if (Method8(closeShapeTool_))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            List<CAMShapeTool>? list = null;
            if (closeShapeTool_.IsOuterShape && class2133_0.CAMShapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list = [.. from camshapeTool_0 in wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                        where camshapeTool_0.CommoncutGroupId == class2133_0.CAMShapeTool_0.CommoncutGroupId && camshapeTool_0 != class2133_0.CAMShapeTool_0
                        select camshapeTool_0];
            }
            if (list != null && list.Count > 0)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (!Method2(class2133_0.CAMShapeTool_0, closeShapeTool_))
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    return;
                }
                int num2 = 0;
                while (true)
                {
                    if (num2 < list.Count)
                    {
                        CAMShapeTool cAMShapeTool = list[num2];
                        if (cAMShapeTool != null)
                        {
                            CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                            if (closedShapeOuterLayer != null && !Method2(cAMShapeTool, closedShapeOuterLayer))
                            {
                                break;
                            }
                        }
                        num2++;
                        continue;
                    }
                    CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    class2133_0.CAMShapeTool_0.InvalidateOverlayGeometry();
                    list.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.InvalidateOverlayGeometry();
                    });
                    return;
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            else if (Method2(class2133_0.CAMShapeTool_0, closeShapeTool_))
            {
                class2133_0.CAMShapeTool_0.InvalidateOverlayGeometry();
            }
        }

        private bool Method2(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0: true);
            if (!((!IsCutEdgeModeState) ? CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closeShapeTool_0) : CutEdgeNotCutEdgeHelper.MarkAllCutEdge(closeShapeTool_0)))
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
                closeShapeTool_0.InvalidateContourRegion();
                return false;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCutEdgeNotCutEdge(camshapeTool_0.UniqueID, closeShapeTool_0.Id, collection));
            return true;
        }

        private void Method3()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, MousePoint);
            if (@class == null)
            {
                return;
            }
            if (Method7(@class.CAMShapeTool_0, wPFCamCanvas.ToolPath))
            {
                if (!bool_3)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CommonFunction.GetUIMessage(IsCutEdgeModeState ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                bool_3 = true;
                wPFCamCanvas.DoInvalidate();
                return;
            }
            if (Method10(@class.BevelCuttingType_0))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num, bool_0: false);
            if (class2 == null || class2.Int32_0 < 0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            if (closeShapeTool_ == null)
            {
                return;
            }
            if (Method9(closeShapeTool_))
            {
                if (!bool_4)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(IsCutEdgeModeState ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                bool_4 = true;
                wPFCamCanvas.DoInvalidate();
                return;
            }
            IDrawObject drawObject = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
            if (!CutEdgeNotCutEdgeHelper.CanSetMode(drawObject))
            {
                return;
            }
            List<IDrawObject> collection = closeShapeTool_.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0: true);
            bool flag = false;
            if (!((!IsCutEdgeModeState) ? CutEdgeNotCutEdgeHelper.SetNotCutEdge(drawObject, closeShapeTool_) : CutEdgeNotCutEdgeHelper.SetCutEdge(drawObject, closeShapeTool_)))
            {
                closeShapeTool_.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_.CloseShapeParam.DrawingObjects.AddRange(collection);
                closeShapeTool_.InvalidateContourRegion();
                return;
            }
            @class.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
            CAMShapeTool camshapeTool_0 = class2.CAMShapeTool_0;
            List<IUndoRedoBase> list = [new UndoRedoCutEdgeNotCutEdge(camshapeTool_0.UniqueID, closeShapeTool_.Id, collection)];
            List<IUndoRedoBase> list2 = list;
            List<CAMShapeTool>? list3 = null;
            if (closeShapeTool_.IsOuterShape && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list3 = [.. from cAMShapeTool2 in wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                         where cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && cAMShapeTool2 != camshapeTool_0
                         select cAMShapeTool2];
                if (list3 != null && list3.Count > 0)
                {
                    for (int num2 = 0; num2 < list3.Count; num2++)
                    {
                        CAMShapeTool cAMShapeTool = list3[num2];
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                        if (closedShapeOuterLayer == null)
                        {
                            continue;
                        }
                        List<IDrawObject> collection2 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0: true);
                        if (drawObject.ObjectType == CommonEnums.EShape.Line && (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore || drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider))
                        {
                            List<LineTool> list4 = [.. from lineTool_1 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                                    where lineTool_1.OperationMode.Mode is CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.CommonCutConsider
                                                       select lineTool_1];
                            if (list4 != null && list4.Count > 0)
                            {
                                LineParameter line = drawObject.ShapeParam as LineParameter ?? throw new UnreachableException("ShapeParam has no value.");
                                for (int num3 = 0; num3 < list4.Count; num3++)
                                {
                                    LineTool lineTool = list4[num3];
                                    if (lineTool == null)
                                    {
                                        continue;
                                    }
                                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(line, lineTool.LineParam);
                                    if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                                    {
                                        if (IsCutEdgeModeState)
                                        {
                                            lineTool.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: false, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                                        }
                                        else
                                        {
                                            lineTool.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: false, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                                        }
                                    }
                                }
                            }
                        }
                        flag = false;
                        if (flag = CutEdgeNotCutEdgeHelper.SetContourMode(isAutomatic: true, (!IsCutEdgeModeState) ? CommonEnums.CutEdgeNotCutEdgeMode.CutEdge : CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, closedShapeOuterLayer))
                        {
                            cAMShapeTool.ShapeParam.SetDirty(isDirty: true);
                            list2.Add(new UndoRedoCutEdgeNotCutEdge(cAMShapeTool.UniqueID, closedShapeOuterLayer.Id, collection2));
                            continue;
                        }
                        closeShapeTool_.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool_.CloseShapeParam.DrawingObjects.AddRange(collection);
                        closeShapeTool_.InvalidateContourRegion();
                        closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                        closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(collection2);
                        closedShapeOuterLayer.InvalidateContourRegion();
                        return;
                    }
                }
            }
            if (list2 != null)
            {
                if (list2.Count == 1)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCutEdgeNotCutEdge(camshapeTool_0.UniqueID, closeShapeTool_.Id, collection));
                }
                else if (list2.Count > 1)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    for (int num4 = 0; num4 < list2.Count; num4++)
                    {
                        IUndoRedoBase undoRedoBase = list2[num4];
                        if (undoRedoBase != null)
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBase);
                        }
                    }
                    CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
            }
            camshapeTool_0.InvalidateOverlayGeometry();
            if (list3 != null && list3.Count > 0)
            {
                list3.ForEach(cAMShapeTool2 =>
                {
                    cAMShapeTool2.InvalidateOverlayGeometry();
                });
            }
            wPFCamCanvas.DoInvalidate();
        }

        private void Method4(CamCanvas wpfcamCanvas_0)
        {
            wpfcamCanvas_0.SetCommand(new SelectCommand
            {
                ParentCommand = this
            });
        }

        private void Method5(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0.CurrentCommand is SetEdgeCutModeCommand)
            {
                SelectedEdges = null;
                CurrentCanvas.CurrentBevelCamShape = null;
                wpfcamCanvas_0.CurrentBevelCamShapeId = string.Empty;
                wpfcamCanvas_0.DataModel.RemoveSelectedObjects();
            }
        }

        private bool Method6(CAMShapeTool camshapeTool_0, ToolPath toolPath_0)
        {
            List<CAMShapeTool> list = [camshapeTool_0];
            if (!LoopHelper.IsToolPathExist(list, toolPath_0))
            {
                return false;
            }
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CommonFunction.GetUIMessage(IsCutEdgeModeState ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            return true;
        }

        private static bool Method7(CAMShapeTool camshapeTool_0, ToolPath toolPath_0)
        {
            List<CAMShapeTool> list = [camshapeTool_0];
            return LoopHelper.IsToolPathExist(list, toolPath_0);
        }

        private bool Method8(CloseShapeTool closeShapeTool_0)
        {
            if (!LeadPoint.HasSideAndBevelTransition(closeShapeTool_0))
            {
                return false;
            }
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(IsCutEdgeModeState ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            return true;
        }

        private static bool Method9(CloseShapeTool closeShapeTool_0)
        {
            return LeadPoint.HasSideAndBevelTransition(closeShapeTool_0);
        }

        private bool Method10(BevelCuttingType bevelCuttingType_0)
        {
            if (bevelCuttingType_0 == BevelCuttingType.Side)
            {
                return false;
            }
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(IsCutEdgeModeState ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            return true;
        }

    }
}
