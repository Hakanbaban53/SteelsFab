using System;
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
    public class SetEdgeCutModeCommand : BaseCommand
    {
        private bool bool_3;

        private bool bool_4;

        [CompilerGenerated]
        private bool bool_5;

        [CompilerGenerated]
        private CommonEnums.SelectionMode selectionMode_0;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        private bool _IsCutEdgeMode
        {
            [CompilerGenerated]
            get
            {
                return bool_5;
            }
            [CompilerGenerated]
            set
            {
                bool_5 = value;
            }
        }

        private CommonEnums.SelectionMode _SelectionMode
        {
            [CompilerGenerated]
            get
            {
                return selectionMode_0;
            }
            [CompilerGenerated]
            set
            {
                selectionMode_0 = value;
            }
        }

        public List<IDrawObject> SelectedEdges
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

        public SetEdgeCutModeCommand(bool bool_6)
        {
            _IsCutEdgeMode = bool_6;
            _SelectionMode = CommonEnums.SelectionMode.Edge;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override bool CanExecute()
        {
            return true;
        }

        public override void Execute()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            try
            {
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.Step1:
                        if (wPFCamCanvas.DataModel.SelectedCount > 0)
                        {
                            wPFCamCanvas.DataModel.RemoveSelectedObjects();
                        }
                        method_4(wPFCamCanvas);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        if (!SelectedEdges.IsNullOrEmpty())
                        {
                            bool_3 = false;
                            bool_4 = false;
                            List<IDrawObject> list = new();
                            list.AddRange(SelectedEdges);
                            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                            for (int i = 0; i < list.Count; i++)
                            {
                                IDrawObject idrawObject_ = list[i];
                                UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
                                Execute(midPoint, CommandEnums.CommandSenderType.MouseDown);
                            }
                            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        }
                        method_5(wPFCamCanvas);
                        method_4(wPFCamCanvas);
                        break;
                }
            }
            catch (Exception exception_)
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
                switch (_SelectionMode)
                {
                    case CommonEnums.SelectionMode.Part:
                        method_0();
                        break;
                    case CommonEnums.SelectionMode.Contour:
                        method_1();
                        break;
                    default:
                        method_3();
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
                string empty2;
                if (GetSelectionMode() != CommonEnums.SelectionMode.Part)
                {
                    empty2 = (GetSelectionMode() != CommonEnums.SelectionMode.Contour) ? CurrentCanvas.GetStatusBarMessage("SELECTION_MODE_EDGE") : CurrentCanvas.GetStatusBarMessage("SELECTION_MODE_CONTOUR");
                }
                else
                {
                    empty2 = CurrentCanvas.GetStatusBarMessage("SELECTION_MODE_PART");
                }
                statusBarMessage = $"{statusBarMessage}: {empty2}";
                string_ = $"{string_} | {statusBarMessage}";
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public bool IsCutEdgeMode()
        {
            return _IsCutEdgeMode;
        }

        public CommonEnums.SelectionMode GetSelectionMode()
        {
            return _SelectionMode;
        }

        private void method_0()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            List<IDrawObject> hitObjects = wPFCamCanvas.DataModel.GetHitObjects(wPFCamCanvas, MousePoint);
            if (hitObjects == null || hitObjects.Count == 0 || !(hitObjects.First() is CAMShapeTool))
            {
                return;
            }
            CAMShapeTool camshapeTool_0 = hitObjects.First() as CAMShapeTool;
            if (camshapeTool_0 == null)
            {
                return;
            }
            if (method_6(camshapeTool_0, wPFCamCanvas.ToolPath))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (!LeadPoint.smethod_3(closedShapeOuterLayer))
            {
                flag = method_2(camshapeTool_0, closedShapeOuterLayer);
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
                        if (LeadPoint.smethod_3(closeShapeTool))
                        {
                            flag3 = true;
                        }
                        else if (flag4 = method_2(camshapeTool_0, closeShapeTool))
                        {
                            flag2 = flag4;
                        }
                    }
                }
            }
            List<CAMShapeTool> list = null;
            if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list = (from cAMShapeTool2 in wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                        where cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && cAMShapeTool2 != camshapeTool_0
                        select cAMShapeTool2).ToList();
                if (list != null && list.Count > 0)
                {
                    for (int num = 0; num < list.Count; num++)
                    {
                        CAMShapeTool cAMShapeTool = list[num];
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                        List<CloseShapeTool> closedShapeInnerObjects2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                        method_2(cAMShapeTool, closedShapeOuterLayer2);
                        if (closedShapeInnerObjects2 == null || closedShapeInnerObjects2.Count <= 0)
                        {
                            continue;
                        }
                        for (int num2 = 0; num2 < closedShapeInnerObjects2.Count; num2++)
                        {
                            CloseShapeTool closeShapeTool2 = closedShapeInnerObjects2[num2];
                            if (closeShapeTool2 != null)
                            {
                                method_2(cAMShapeTool, closeShapeTool2);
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
                    list.ForEach((CAMShapeTool cAMShapeTool2) =>
                    {
                        cAMShapeTool2.InvalidateOverlayGeometry();
                    });
                }
                wPFCamCanvas.DoInvalidate();
            }
            if (flag3)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(_IsCutEdgeMode ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
        }

        private void method_1()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            ShapeFinder.Class2133 class2133_0 = ShapeFinder.smethod_9(wPFCamCanvas, MousePoint);
            if (class2133_0 == null)
            {
                return;
            }
            if (method_6(class2133_0.CAMShapeTool_0, wPFCamCanvas.ToolPath))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            if (method_10(class2133_0.BevelCuttingType_0))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.Class2134 @class = ShapeFinder.smethod_7(class2133_0, MousePoint, wPFCamCanvas, null, num, bool_0: false);
            if (@class == null || @class.Int32_0 < 0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = @class.CloseShapeTool_0;
            if (closeShapeTool_ == null)
            {
                return;
            }
            if (method_8(closeShapeTool_))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            List<CAMShapeTool> list = null;
            if (closeShapeTool_.IsOuterShape && class2133_0.CAMShapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list = (from camshapeTool_0 in wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                        where camshapeTool_0.CommoncutGroupId == class2133_0.CAMShapeTool_0.CommoncutGroupId && camshapeTool_0 != class2133_0.CAMShapeTool_0
                        select camshapeTool_0).ToList();
            }
            if (list != null && list.Count > 0)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (!method_2(class2133_0.CAMShapeTool_0, closeShapeTool_))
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
                            CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                            if (closedShapeOuterLayer != null && !method_2(cAMShapeTool, closedShapeOuterLayer))
                            {
                                break;
                            }
                        }
                        num2++;
                        continue;
                    }
                    CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    class2133_0.CAMShapeTool_0.InvalidateOverlayGeometry();
                    list.ForEach((CAMShapeTool camshapeTool_0) =>
                    {
                        camshapeTool_0.InvalidateOverlayGeometry();
                    });
                    return;
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            else if (method_2(class2133_0.CAMShapeTool_0, closeShapeTool_))
            {
                class2133_0.CAMShapeTool_0.InvalidateOverlayGeometry();
            }
        }

        private bool method_2(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId(bool_0: true);
            if (!((!_IsCutEdgeMode) ? CutEdgeNotCutEdgeHelper.smethod_10(closeShapeTool_0) : CutEdgeNotCutEdgeHelper.smethod_9(closeShapeTool_0)))
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
                closeShapeTool_0.InvalidateContourRegion();
                return false;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCutEdgeNotCutEdge(camshapeTool_0.UniqueID, closeShapeTool_0.Id, collection));
            return true;
        }

        private void method_3()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, MousePoint);
            if (@class == null)
            {
                return;
            }
            if (method_7(@class.CAMShapeTool_0, wPFCamCanvas.ToolPath))
            {
                if (!bool_3)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CommonFunction.GetUIMessage(_IsCutEdgeMode ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                bool_3 = true;
                wPFCamCanvas.DoInvalidate();
                return;
            }
            if (method_10(@class.BevelCuttingType_0))
            {
                wPFCamCanvas.DoInvalidate();
                return;
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wPFCamCanvas, null, num, bool_0: false);
            if (class2 == null || class2.Int32_0 < 0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            if (closeShapeTool_ == null)
            {
                return;
            }
            if (method_9(closeShapeTool_))
            {
                if (!bool_4)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(_IsCutEdgeMode ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                bool_4 = true;
                wPFCamCanvas.DoInvalidate();
                return;
            }
            IDrawObject drawObject = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
            if (!CutEdgeNotCutEdgeHelper.smethod_0(drawObject))
            {
                return;
            }
            List<IDrawObject> collection = closeShapeTool_.CloseShapeParam.DrawingObjects.CloneWithSameId(bool_0: true);
            bool flag = false;
            if (!((!_IsCutEdgeMode) ? CutEdgeNotCutEdgeHelper.smethod_12(drawObject, closeShapeTool_) : CutEdgeNotCutEdgeHelper.smethod_11(drawObject, closeShapeTool_)))
            {
                closeShapeTool_.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_.CloseShapeParam.DrawingObjects.AddRange(collection);
                closeShapeTool_.InvalidateContourRegion();
                return;
            }
            @class.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
            CAMShapeTool camshapeTool_0 = class2.CAMShapeTool_0;
            List<IUndoRedoBase> list = new();
            list.Add(new UndoRedoCutEdgeNotCutEdge(camshapeTool_0.UniqueID, closeShapeTool_.Id, collection));
            List<IUndoRedoBase> list2 = list;
            List<CAMShapeTool> list3 = null;
            if (closeShapeTool_.IsOuterShape && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list3 = (from cAMShapeTool2 in wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                         where cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && cAMShapeTool2 != camshapeTool_0
                         select cAMShapeTool2).ToList();
                if (list3 != null && list3.Count > 0)
                {
                    for (int num2 = 0; num2 < list3.Count; num2++)
                    {
                        CAMShapeTool cAMShapeTool = list3[num2];
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                        if (closedShapeOuterLayer == null)
                        {
                            continue;
                        }
                        List<IDrawObject> collection2 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId(bool_0: true);
                        if (drawObject.ObjectType == CommonEnums.eShape.Line && (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore || drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider))
                        {
                            List<LineTool> list4 = (from lineTool_1 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
                                                    where lineTool_1.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore || lineTool_1.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider
                                                    select lineTool_1).ToList();
                            if (list4 != null && list4.Count > 0)
                            {
                                LineParameter line = drawObject.ShapeParam as LineParameter;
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
                                        if (_IsCutEdgeMode)
                                        {
                                            lineTool.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: false, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                                        }
                                        else
                                        {
                                            lineTool.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: false, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                                        }
                                    }
                                }
                            }
                        }
                        flag = false;
                        if (flag = CutEdgeNotCutEdgeHelper.smethod_13(bool_0: true, (!_IsCutEdgeMode) ? CommonEnums.CutEdgeNotCutEdgeMode.CutEdge : CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, closedShapeOuterLayer))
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
                list3.ForEach((CAMShapeTool cAMShapeTool2) =>
                {
                    cAMShapeTool2.InvalidateOverlayGeometry();
                });
            }
            wPFCamCanvas.DoInvalidate();
        }

        private void method_4(CamCanvas wpfcamCanvas_0)
        {
            wpfcamCanvas_0.SetCommand(new SelectCommand
            {
                ParentCommand = this
            });
        }

        private void method_5(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0.CurrentCommand is SetEdgeCutModeCommand)
            {
                SelectedEdges = null;
                CurrentCanvas.CurrentBevelCamShape = null;
                wpfcamCanvas_0.CurrentBevelCamShapeId = string.Empty;
                wpfcamCanvas_0.DataModel.RemoveSelectedObjects();
            }
        }

        private bool method_6(CAMShapeTool camshapeTool_0, ToolPath toolPath_0)
        {
            List<CAMShapeTool> list = new();
            list.Add(camshapeTool_0);
            if (!LoopHelper.IsToolPathExist(list, toolPath_0))
            {
                return false;
            }
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CommonFunction.GetUIMessage(_IsCutEdgeMode ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            return true;
        }

        private bool method_7(CAMShapeTool camshapeTool_0, ToolPath toolPath_0)
        {
            List<CAMShapeTool> list = new();
            list.Add(camshapeTool_0);
            if (!LoopHelper.IsToolPathExist(list, toolPath_0))
            {
                return false;
            }
            return true;
        }

        private bool method_8(CloseShapeTool closeShapeTool_0)
        {
            if (!LeadPoint.smethod_3(closeShapeTool_0))
            {
                return false;
            }
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(_IsCutEdgeMode ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            return true;
        }

        private bool method_9(CloseShapeTool closeShapeTool_0)
        {
            if (!LeadPoint.smethod_3(closeShapeTool_0))
            {
                return false;
            }
            return true;
        }

        private bool method_10(BevelCuttingType bevelCuttingType_0)
        {
            if (bevelCuttingType_0 == BevelCuttingType.Side)
            {
                return false;
            }
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY"), CommonFunction.GetUIMessage(_IsCutEdgeMode ? "CUT_EDGE" : "NOT_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            return true;
        }

    }
}
