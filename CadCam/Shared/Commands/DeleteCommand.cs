using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class DeleteCommand : BaseCommand
    {

        public event EventHandler? OnManualNestingPartRemoved;

        public DeleteCommand()
        {
        }

        public DeleteCommand(EventHandler partRemovedHandler)
        {
            OnManualNestingPartRemoved += partRemovedHandler;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                DeleteSelection();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private void DeleteSelection()
        {
            if (!HasSelection())
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas is CamCanvas)
            {
                DeleteCamSelection();
            }
            else
            {
                DeleteCadSelection();
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.DeletedShape;
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            ClearEmptyLayerTrees();
        }

        private bool HasSelection()
        {
            return CurrentCanvas.DataModel.SelectedCount > 0;
        }

        private void DeleteCadSelection()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            // With an image in the selection nothing is left in the list, so no associated dimension or error is removed.
            if (list.Exists(shape => shape.ObjectType == CommonEnums.EShape.Image))
            {
                list.ForEach(shape => CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.ImageLayer, shape));
                list.Clear();
            }
            for (int index = 0; index < list.Count; index++)
            {
                IDrawObject drawObject = list[index];
                if (drawObject is CompositeDimensionTool)
                {
                    CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.DimensionLayer, drawObject);
                    list.RemoveAt(index);
                    index--;
                }
                else
                {
                    DeleteDimensions(DimensionHelper.FindAssociatedDimensions(CurrentCanvas, drawObject));
                }
            }
            list.ForEach(shape =>
            {
                DeleteErrorsOf(shape);
                DeleteContourErrorsOf(shape);
            });
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                DeleteDimensions(CurrentCanvas.GetAllDimensionShapes());
            }
            DeleteAllErrorsIfEmpty();
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void DeleteCamSelection()
        {
            CamCanvas camCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("The current canvas is not a CAM canvas.");
            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            List<CompositeDimensionTool> compositeDimensions = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CompositeDimensionTool>()];
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            list.ForEach(camShape =>
                camCanvas.ToolPath.RemoveAll(leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID));
            if (camCanvas.ToolPath.Count == 1 && camCanvas.ToolPath[0] is OriginLeadPoint)
            {
                camCanvas.ToolPath.Clear();
            }
            compositeDimensions.ForEach(dimension => CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.DimensionLayer, dimension));
            list.ForEach(camShape => DeleteDimensions(DimensionHelper.FindAssociatedDimensions(CurrentCanvas, camShape)));
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                DeleteDimensions(CurrentCanvas.GetAllDimensionShapes());
            }
            OnManualNestingPartRemoved?.Invoke(list, EventArgs.Empty);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void DeleteDimensions(List<CompositeDimensionTool>? compositeDimensions)
        {
            if (!compositeDimensions.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.DimensionLayer, compositeDimensions);
            }
        }

        private void DeleteErrorsOf(IDrawObject shape)
        {
            DeleteFromBackground<ErrorTool>(error => error.ErrorParam.ShapesToCheckError.Exists(drawObject => drawObject == shape));
        }

        private void DeleteContourErrorsOf(IDrawObject shape)
        {
            DeleteFromBackground<ContourErrorTool>(error => error.ErrorParameter.ErrorDrawingObjects.Exists(
                drawObject => drawObject == shape || drawObject.ShapeParam.OriginalDrawing == shape));
        }

        private void DeleteAllErrorsIfEmpty()
        {
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                DeleteFromBackground<ErrorTool>(_ => true);
                DeleteFromBackground<ContourErrorTool>(_ => true);
            }
        }

        private void DeleteFromBackground<T>(Func<T, bool> matches)
            where T : IDrawObject
        {
            List<T> found = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<T>().Where(matches)];
            if (!found.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, found);
            }
        }

        private void ClearEmptyLayerTrees()
        {
            CurrentCanvas.DataModel.AllCanvasLayers.ForEach(canvasLayer =>
            {
                if (canvasLayer.Objects.IsNullOrEmpty())
                {
                    canvasLayer.ClearRTree();
                }
            });
        }

    }
}
