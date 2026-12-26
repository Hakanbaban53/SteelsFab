using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Commands;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MirrorCommand(CommonEnums.EFlipType flipDirection) : BaseCommand
    {

        public override void Execute()
        {
            if (CanExecute())
            {
                Mirror(flipDirection);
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
            return true;
        }

        private void Mirror(CommonEnums.EFlipType eFlipType)
        {
            if (CurrentCanvas is CamCanvas)
            {
                switch (CurrentCanvas.CurrentCommand)
                {
                    case ManualNestingCommand:
                        MirrorNestedShape(eFlipType);
                        break;
                    case MoveCommand moveCommand:
                        MirrorWhileMoving(moveCommand.ParentCommandType, eFlipType);
                        break;
                    case CopyAsArrayCommand:
                        MirrorSelection(eFlipType);
                        Flip([.. CurrentCanvas.DataModel.TemporaryLayer.Objects.OfType<CAMShapeTool>()], eFlipType);
                        break;
                    default:
                        MirrorSelection(eFlipType);
                        break;
                }
                (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).ForceUpdateGeometry();
                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Reset();
            }
            else
            {
                List<IDrawObject> selected = [.. CurrentCanvas.DataModel.SelectedObjects];
                CanvasCommandHelper.HandleFlipForCAD(selected, eFlipType);
                CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(CurrentCanvas.DataModel.SelectedObjects.Select(drawObject => drawObject.Id), eFlipType);
            }
            CurrentCanvas.DoInvalidate();
            if (CurrentCanvas is CamCanvas)
            {
                LeadHelper.ShowLeadDistortionWarning();
            }
        }

        private void MirrorWhileMoving(CommonEnums.ECommandType parentCommand, CommonEnums.EFlipType eFlipType)
        {
            if (parentCommand == CommonEnums.ECommandType.ManualNesting)
            {
                MirrorNestedShape(eFlipType);
            }
            else if (parentCommand == CommonEnums.ECommandType.Move)
            {
                MirrorCopies(eFlipType);
                MirrorSelection(eFlipType);
            }
            else if (parentCommand == CommonEnums.ECommandType.Copy)
            {
                MirrorCopies(eFlipType);
            }
            else if (parentCommand is CommonEnums.ECommandType.GroupObjects or CommonEnums.ECommandType.ConnectObjects)
            {
                MirrorGroupCopies(eFlipType);
            }
            else
            {
                MirrorSelection(eFlipType);
            }
        }

        private void MirrorNestedShape(CommonEnums.EFlipType eFlipType)
        {
            if (ManualNesting.CurrentShape is not { } currentShape)
            {
                MirrorSelection(eFlipType);
                return;
            }
            CAMShapeTool currentShapeShadow = ManualNesting.RequireCurrentShapeShadow();
            CloseShapeTool currentShapeOffsetted = ManualNesting.RequireCurrentShapeOffsetted();
            CanvasCommandHelper.MoveExceptOuter(currentShapeShadow, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            CanvasCommandHelper.MoveExceptOuter(currentShape, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            Flip([currentShape], eFlipType);
            Flip([currentShapeShadow], eFlipType);
            UnitPoint offSet = currentShapeShadow.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(currentShapeOffsetted.BoundingBox);
            currentShapeOffsetted.Move(offSet);
            currentShapeOffsetted.UpdateMeasurementsAndLocation();
        }

        private void MirrorCopies(CommonEnums.EFlipType eFlipType)
        {
            ApplyMoveOffsetsToCopies();
            Flip(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType);
            Flip(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType);
        }

        private void MirrorGroupCopies(CommonEnums.EFlipType eFlipType)
        {
            ApplyMoveOffsetsToCopies();
            Flip(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType);
            Flip(CurrentCanvas.MCommandHelper.OriginalCAMShapes, eFlipType);
            Flip(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType);
        }

        private void ApplyMoveOffsetsToCopies()
        {
            CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach(copy =>
            {
                CanvasCommandHelper.MoveExceptOuter(copy, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
            });
            CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach(copy =>
            {
                CanvasCommandHelper.MoveExceptOuter(copy, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            });
        }

        private void MirrorSelection(CommonEnums.EFlipType flipType)
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            SelectWholeCommonCutGroups();
            List<CAMShapeTool> selectedShapes = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            Flip(selectedShapes, flipType);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<int> handledGroups = [];

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, forceShow: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
            selectedShapes.ForEach(camShape =>
            {
                bool isFirstOfGroup;
                if ((isFirstOfGroup = !handledGroups.Contains(camShape.CommoncutGroupId)) && camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.HasCutEdge(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    handledGroups.Add(camShape.CommoncutGroupId);
                }
                if (!camCanvas.ToolPath.MirrorLeadPoints(camShape, flipType, camCanvas, DimensionUpdateHelper.AxisForFlip, isFirstOfGroup))
                {
                    camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camShape);
                }
            });
            DimensionUpdateHelper.FlipType = flipType;
            LoopHelper.RemoveIntersectingLoops(camCanvas, selectedShapes);
            CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(from shape in CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                                                            select shape.UniqueID, flipType);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        // Mirroring only some parts of a common cut would pull them off their shared edges, so the whole group is mirrored.
        private void SelectWholeCommonCutGroups()
        {
            HashSet<int> groupIds = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                .Select(camShape => camShape.CommoncutGroupId)
                .Where(groupId => groupId != CommonConstants.DefaultCommonCutGroupId)];
            foreach (CAMShapeTool member in CurrentCanvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>()
                .Where(camShape => groupIds.Contains(camShape.CommoncutGroupId)).ToList())
            {
                CurrentCanvas.DataModel.AddObjectToSelectedList(member);
            }
        }

        private void Flip(IEnumerable<CAMShapeTool> camShapes, CommonEnums.EFlipType eFlipType)
        {
            List<IDrawObject> objects = [];
            foreach (CAMShapeTool item in camShapes)
            {
                objects.Add(item);
                item.UpdateMeasurementsAndLocation();
                if (item.OffsettedPart != null)
                {
                    objects.Add(item.OffsettedPart);
                    item.OffsettedPart.UpdateMeasurementsAndLocation();
                }
            }
            CanvasCommandHelper.HandleFlipForCAMWithoutIntersection(objects, eFlipType);
            for (int i = 0; i < objects.Count; i++)
            {
                IDrawObject drawObject = objects[i];
                switch (drawObject)
                {
                    case CloseShapeTool closeShape when closeShape.ObjectType == CommonEnums.EShape.ClosedShape:
                        closeShape.UpdateMeasurementsAndLocation();
                        break;
                    case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.EShape.CAMShape:
                        camShape.UpdateMeasurementsAndLocation();
                        camShape.ResetDrawingGeometry();
                        drawObject.UpdateInRTree();
                        break;
                    default:
                        break;
                }
            }
            CurrentCanvas.DataModel.UpdateRTree();
        }
    }
}
