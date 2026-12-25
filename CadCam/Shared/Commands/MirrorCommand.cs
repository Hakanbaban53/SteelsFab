using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Commands;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MirrorCommand(CommonEnums.EFlipType eFlipType1) : BaseCommand
    {
        private EventHandler? eventHandler_0;

        private readonly CommonEnums.EFlipType eFlipType_0 = eFlipType1;

        public event EventHandler OnManualNestingPartRotated
        {
            add
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                Method0(eFlipType_0);
                CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
            }
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0 && ManualNesting.CurrentShape == null && CurrentCanvas.MCommandHelper.CopyOfCAMShapes.Count == 0)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return !CommonCutLeadPatternSelectionHelper.IsPatternExist();
        }

        private void Method0(CommonEnums.EFlipType eFlipType_1)
        {
            if (CurrentCanvas is CamCanvas)
            {
                if (CurrentCanvas.CurrentCommand is ManualNestingCommand)
                {
                    Method2(eFlipType_1);
                }
                else if (CurrentCanvas.CurrentCommand is MoveCommand moveCommand)
                {
                    CommonEnums.ECommandType command = moveCommand.ParentCommandType;
                    if (command == CommonEnums.ECommandType.ManualNesting)
                    {
                        Method2(eFlipType_1);
                    }
                    else if (command == CommonEnums.ECommandType.Move)
                    {
                        Method4(eFlipType_1);
                        Method6(eFlipType_1);
                    }
                    else if (command == CommonEnums.ECommandType.Copy)
                    {
                        Method4(eFlipType_1);
                    }
                    else if (command is CommonEnums.ECommandType.GroupObjects or CommonEnums.ECommandType.ConnectObjects)
                    {
                        Method5(eFlipType_1);
                    }
                    else
                    {
                        Method6(eFlipType_1);
                    }
                }
                else if (CurrentCanvas.CurrentCommand is CopyAsArrayCommand)
                {
                    Method6(eFlipType_1);
                    List<CAMShapeTool> ienumerable_ = [.. CurrentCanvas.DataModel.TemporaryLayer.Objects.OfType<CAMShapeTool>()];
                    Method7(ienumerable_, eFlipType_1);
                }
                else
                {
                    Method6(eFlipType_1);
                }
                (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).ForceUpdateGeometry();
                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_0();
            }
            else
            {
                List<IDrawObject> list_ = [.. CurrentCanvas.DataModel.SelectedObjects];
                CanvasCommandHelper.HandleFlipForCAD(list_, eFlipType_1);
                CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(CurrentCanvas.DataModel.SelectedObjects.Select(idrawObject_0 => idrawObject_0.Id), eFlipType_1);
            }
            CurrentCanvas.DoInvalidate();
            if (CurrentCanvas is CamCanvas)
            {
                LeadHelper.ShowLeadDistortionWarning();
            }
        }

        private void Method2(CommonEnums.EFlipType eFlipType_1)
        {
            Method3(eFlipType_1);
        }

        private void Method3(CommonEnums.EFlipType eFlipType_1)
        {
            if (ManualNesting.CurrentShape is not { } currentShape)
            {
                Method6(eFlipType_1);
                return;
            }
            CAMShapeTool currentShapeShadow = ManualNesting.RequireCurrentShapeShadow();
            CloseShapeTool currentShapeOffsetted = ManualNesting.RequireCurrentShapeOffsetted();
            CanvasCommandHelper.MoveExceptOuter(currentShapeShadow, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            CanvasCommandHelper.MoveExceptOuter(currentShape, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            Method7([currentShape], eFlipType_1);
            Method7([currentShapeShadow], eFlipType_1);
            UnitPoint offSet = currentShapeShadow.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(currentShapeOffsetted.BoundingBox);
            currentShapeOffsetted.Move(offSet);
            currentShapeOffsetted.UpdateMeasurementsAndLocation();
        }

        private void Method4(CommonEnums.EFlipType eFlipType_1)
        {
            CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            });
            CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            });
            Method7(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType_1);
            Method7(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType_1);
        }

        private void Method5(CommonEnums.EFlipType eFlipType_1)
        {
            CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            });
            CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            });
            Method7(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType_1);
            Method7(CurrentCanvas.MCommandHelper.OriginalCAMShapes, eFlipType_1);
            Method7(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType_1);
        }

        private void Method6(CommonEnums.EFlipType eFlipType_1)
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            Method7(list, eFlipType_1);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<int> list_0 = [];

            LeadHelper.SetLeadDistortionWarning(bool_2: false, bool_3: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
            list.ForEach(camshapeTool_0 =>
            {
                bool flag;
                if ((flag = !list_0.Contains(camshapeTool_0.CommoncutGroupId)) && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.HasCutEdge(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    list_0.Add(camshapeTool_0.CommoncutGroupId);
                }
                if (!camCanvas.ToolPath.MirrorLeadPoints(camshapeTool_0, eFlipType_1, camCanvas, DimensionUpdateHelper.AxisForFlip, flag))
                {
                    camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
                }
            });
            DimensionUpdateHelper.FlipType = eFlipType_1;
            LoopHelper.RemoveIntersectingLoops(camCanvas, list);
            CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(from camshapeTool_0 in CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                                                            select camshapeTool_0.UniqueID, eFlipType_1);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Method7(IEnumerable<CAMShapeTool> ienumerable_0, CommonEnums.EFlipType eFlipType_1)
        {
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in ienumerable_0)
            {
                list.Add(item);
                item.UpdateMeasurementsAndLocation();
                if (item.OffsettedPart != null)
                {
                    list.Add(item.OffsettedPart);
                    item.OffsettedPart.UpdateMeasurementsAndLocation();
                }
            }
            CanvasCommandHelper.HandleFlipForCAMWithoutIntersection(list, eFlipType_1);
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                switch (drawObject)
                {
                    case CloseShapeTool closeShape when closeShape.ObjectType == CommonEnums.EShape.ClosedShape:
                        closeShape.UpdateMeasurementsAndLocation();
                        break;
                    case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.EShape.CAMShape:
                        {
                            CAMShapeTool cAMShapeTool = camShape;
                            cAMShapeTool.UpdateMeasurementsAndLocation();
                            cAMShapeTool.ResetDrawingGeometry();
                            drawObject.UpdateInRTree();
                            break;
                        }
                    default:
                        break;
                }
            }
            CurrentCanvas.DataModel.UpdateRTree();
        }
    }
}
