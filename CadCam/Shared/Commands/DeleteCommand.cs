using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class DeleteCommand : BaseCommand
    {

        private EventHandler? eventHandler_0;

        public event EventHandler OnManualNestingPartRemoved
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
            if (list.Exists(shape => shape.ObjectType == CommonEnums.EShape.Image))
            {
                int num;
                for (num = 0; num < list.Count; num++)
                {
                    CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.ImageLayer, list[num]);
                    list.RemoveAt(num);
                    num--;
                }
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
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            List<CompositeDimensionTool> compositeDimensions = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CompositeDimensionTool>()];
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            list.ForEach(camShape =>
            {
                (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).ToolPath.RemoveAll(leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID);
            });
            if ((camCanvas ?? throw new UnreachableException("camCanvas has no value.")).ToolPath.Count == 1 && camCanvas.ToolPath[0] is OriginLeadPoint)
            {
                camCanvas.ToolPath.Clear();
            }
            for (int num = 0; num < compositeDimensions.Count; num++)
            {
                CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.DimensionLayer, compositeDimensions[num]);
            }
            for (int index = 0; index < list.Count; index++)
            {
                DeleteDimensions(DimensionHelper.FindAssociatedDimensions(CurrentCanvas, list[index]));
            }
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                DeleteDimensions(CurrentCanvas.GetAllDimensionShapes());
            }
            eventHandler_0?.Invoke(list, EventArgs.Empty);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void DeleteDimensions(List<CompositeDimensionTool>? compositeDimensions)
        {
            if (!compositeDimensions.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.DimensionLayer, compositeDimensions);
            }
        }

        private void DeleteErrorsOf(IDrawObject? shape)
        {
            if (shape == null)
            {
                return;
            }
            List<ErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>()];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<ErrorTool> errors = [.. list.Where(error => error.ErrorParam.ShapesToCheckError.Exists(drawObject => drawObject == shape))];
            if (!errors.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, errors);
            }
        }

        private void DeleteContourErrorsOf(IDrawObject? shape)
        {
            if (shape == null)
            {
                return;
            }
            List<ContourErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>()];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<ContourErrorTool> contourErrors = [.. list.Where(error => error.ErrorParameter.ErrorDrawingObjects.Exists(drawObject => drawObject == shape || drawObject.ShapeParam.OriginalDrawing == shape))];
            if (!contourErrors.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, contourErrors);
            }
        }

        private void DeleteAllErrorsIfEmpty()
        {
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                List<ErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>()];
                if (!list.IsNullOrEmpty())
                {
                    CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list);
                }
                List<ContourErrorTool> contourErrors = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>()];
                if (!contourErrors.IsNullOrEmpty())
                {
                    CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, contourErrors);
                }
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
