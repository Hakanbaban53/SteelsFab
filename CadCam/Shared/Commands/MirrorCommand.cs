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

        private void Method0(CommonEnums.EFlipType eFlipType)
        {
            if (CurrentCanvas is CamCanvas)
            {
                if (CurrentCanvas.CurrentCommand is ManualNestingCommand)
                {
                    Method2(eFlipType);
                }
                else if (CurrentCanvas.CurrentCommand is MoveCommand moveCommand)
                {
                    CommonEnums.ECommandType command = moveCommand.ParentCommandType;
                    if (command == CommonEnums.ECommandType.ManualNesting)
                    {
                        Method2(eFlipType);
                    }
                    else if (command == CommonEnums.ECommandType.Move)
                    {
                        Method4(eFlipType);
                        Method6(eFlipType);
                    }
                    else if (command == CommonEnums.ECommandType.Copy)
                    {
                        Method4(eFlipType);
                    }
                    else if (command is CommonEnums.ECommandType.GroupObjects or CommonEnums.ECommandType.ConnectObjects)
                    {
                        Method5(eFlipType);
                    }
                    else
                    {
                        Method6(eFlipType);
                    }
                }
                else if (CurrentCanvas.CurrentCommand is CopyAsArrayCommand)
                {
                    Method6(eFlipType);
                    List<CAMShapeTool> ienumerable_ = [.. CurrentCanvas.DataModel.TemporaryLayer.Objects.OfType<CAMShapeTool>()];
                    Method7(ienumerable_, eFlipType);
                }
                else
                {
                    Method6(eFlipType);
                }
                (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).ForceUpdateGeometry();
                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_0();
            }
            else
            {
                List<IDrawObject> list_ = [.. CurrentCanvas.DataModel.SelectedObjects];
                CanvasCommandHelper.HandleFlipForCAD(list_, eFlipType);
                CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(CurrentCanvas.DataModel.SelectedObjects.Select(drawObject => drawObject.Id), eFlipType);
            }
            CurrentCanvas.DoInvalidate();
            if (CurrentCanvas is CamCanvas)
            {
                LeadHelper.ShowLeadDistortionWarning();
            }
        }

        private void Method2(CommonEnums.EFlipType eFlipType)
        {
            Method3(eFlipType);
        }

        private void Method3(CommonEnums.EFlipType eFlipType)
        {
            if (ManualNesting.CurrentShape is not { } currentShape)
            {
                Method6(eFlipType);
                return;
            }
            CAMShapeTool currentShapeShadow = ManualNesting.RequireCurrentShapeShadow();
            CloseShapeTool currentShapeOffsetted = ManualNesting.RequireCurrentShapeOffsetted();
            CanvasCommandHelper.MoveExceptOuter(currentShapeShadow, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            CanvasCommandHelper.MoveExceptOuter(currentShape, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            Method7([currentShape], eFlipType);
            Method7([currentShapeShadow], eFlipType);
            UnitPoint offSet = currentShapeShadow.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(currentShapeOffsetted.BoundingBox);
            currentShapeOffsetted.Move(offSet);
            currentShapeOffsetted.UpdateMeasurementsAndLocation();
        }

        private void Method4(CommonEnums.EFlipType eFlipType)
        {
            CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            });
            CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            });
            Method7(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType);
            Method7(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType);
        }

        private void Method5(CommonEnums.EFlipType eFlipType)
        {
            CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            });
            CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
            {
                CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            });
            Method7(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType);
            Method7(CurrentCanvas.MCommandHelper.OriginalCAMShapes, eFlipType);
            Method7(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType);
        }

        private void Method6(CommonEnums.EFlipType flipType)
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            Method7(list, flipType);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<int> list_0 = [];

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
            list.ForEach(camShape =>
            {
                bool flag;
                if ((flag = !list_0.Contains(camShape.CommoncutGroupId)) && camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.HasCutEdge(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    list_0.Add(camShape.CommoncutGroupId);
                }
                if (!camCanvas.ToolPath.MirrorLeadPoints(camShape, flipType, camCanvas, DimensionUpdateHelper.AxisForFlip, flag))
                {
                    camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camShape);
                }
            });
            DimensionUpdateHelper.FlipType = flipType;
            LoopHelper.RemoveIntersectingLoops(camCanvas, list);
            CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(from camshapeTool_0 in CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                                                            select camshapeTool_0.UniqueID, flipType);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Method7(IEnumerable<CAMShapeTool> camShapes, CommonEnums.EFlipType eFlipType)
        {
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in camShapes)
            {
                list.Add(item);
                item.UpdateMeasurementsAndLocation();
                if (item.OffsettedPart != null)
                {
                    list.Add(item.OffsettedPart);
                    item.OffsettedPart.UpdateMeasurementsAndLocation();
                }
            }
            CanvasCommandHelper.HandleFlipForCAMWithoutIntersection(list, eFlipType);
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
