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

        public DeleteCommand(EventHandler eventHandler1)
        {
            OnManualNestingPartRemoved += eventHandler1;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                Method0();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private void Method0()
        {
            if (!Method_1())
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas is CamCanvas)
            {
                Method3();
            }
            else
            {
                Method2();
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.DeletedShape;
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            Method8();
        }

        public void DeleteAllObjets()
        {
            bool flag = false;
            List<CAMShapeTool>? list = null;
            if (eventHandler_0 != null)
            {
                list = [.. CurrentCanvas.DataModel.DrawingObjects.Cast<CAMShapeTool>()];
                flag = true;
            }
            CurrentCanvas.DataModel.DeleteAllObject();
            if (flag)
            {
                (eventHandler_0 ?? throw new UnreachableException("eventHandler_0 has no value."))(list, EventArgs.Empty);
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.DeletedShape;
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            Method8();
        }

        private bool Method_1()
        {
            return CurrentCanvas.DataModel.SelectedCount > 0;
        }

        private void Method2()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (list.Exists(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Image))
            {
                int num;
                for (num = 0; num < list.Count; num++)
                {
                    CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.ImageLayer, list[num]);
                    list.RemoveAt(num);
                    num--;
                }
            }
            for (int num2 = 0; num2 < list.Count; num2++)
            {
                IDrawObject drawObject = list[num2];
                if (drawObject is CompositeDimensionTool)
                {
                    CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.DimensionLayer, drawObject);
                    list.RemoveAt(num2);
                    num2--;
                }
                else
                {
                    Method4(DimensionHelper.FindAssociatedDimensions(CurrentCanvas, drawObject));
                }
            }
            list.ForEach(idrawObject_0 =>
            {
                Method5(idrawObject_0);
                Method6(idrawObject_0);
            });
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                Method4(CurrentCanvas.GetAllDimensionShapes());
            }
            Method7();
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Method3()
        {
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            List<CompositeDimensionTool> list2 = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CompositeDimensionTool>()];
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            list.ForEach(camshapeTool_0 =>
            {
                (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).ToolPath.RemoveAll(leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_0.UniqueID);
            });
            if ((camCanvas ?? throw new UnreachableException("camCanvas has no value.")).ToolPath.Count == 1 && camCanvas.ToolPath[0] is OriginLeadPoint)
            {
                camCanvas.ToolPath.Clear();
            }
            for (int num = 0; num < list2.Count; num++)
            {
                CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.DimensionLayer, list2[num]);
            }
            for (int num2 = 0; num2 < list.Count; num2++)
            {
                Method4(DimensionHelper.FindAssociatedDimensions(CurrentCanvas, list[num2]));
            }
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                Method4(CurrentCanvas.GetAllDimensionShapes());
            }
            eventHandler_0?.Invoke(list, EventArgs.Empty);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Method4(List<CompositeDimensionTool>? list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.DimensionLayer, list_0);
            }
        }

        private void Method5(IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return;
            }
            List<ErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>()];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<ErrorTool> list2 = [.. list.Where(errorTool_0 => errorTool_0.ErrorParam.ShapesToCheckError.Exists(drawObject => drawObject == idrawObject_0))];
            if (!list2.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list2);
            }
        }

        private void Method6(IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return;
            }
            List<ContourErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>()];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<ContourErrorTool> list2 = [.. list.Where(errorToolV7_0 => errorToolV7_0.ErrorParameter.ErrorDrawingObjects.Exists(drawObject => drawObject == idrawObject_0 || drawObject.ShapeParam.OriginalDrawing == idrawObject_0))];
            if (!list2.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list2);
            }
        }

        private void Method7()
        {
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                List<ErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>()];
                if (!list.IsNullOrEmpty())
                {
                    CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list);
                }
                List<ContourErrorTool> list2 = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>()];
                if (!list2.IsNullOrEmpty())
                {
                    CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list2);
                }
            }
        }

        private void Method8()
        {
            CurrentCanvas.DataModel.AllCanvasLayers.ForEach(icanvasLayer_0 =>
            {
                if (icanvasLayer_0.Objects.IsNullOrEmpty())
                {
                    icanvasLayer_0.ClearRTree();
                }
            });
        }

    }
}
