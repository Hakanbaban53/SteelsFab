using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class DeleteCommand : BaseCommand
    {
        [CompilerGenerated]
        private sealed class Class2048
        {
            private sealed class Class2049
            {

                public CAMShapeTool camshapeTool_0;

                public bool method_0(LeadPoint leadPoint_0)
                {
                    if (leadPoint_0.CamShape != null)
                    {
                        return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
                    }
                    return false;
                }
            }

            public CamCanvas camCanvas;

            public void method_0(CAMShapeTool camshapeTool_0)
            {
                camCanvas.ToolPath.RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID);
            }
        }

        private EventHandler eventHandler_0;

        public event EventHandler OnManualNestingPartRemoved
        {
            add
            {
                EventHandler eventHandler = eventHandler_0;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler eventHandler = eventHandler_0;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
        }

        public DeleteCommand()
        {
        }

        public DeleteCommand(EventHandler eventHandler_1)
        {
            OnManualNestingPartRemoved += eventHandler_1;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private void method_0()
        {
            if (!method_1())
            {
                Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas is CamCanvas)
            {
                method_3();
            }
            else
            {
                method_2();
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.DeletedShape;
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            method_8();
        }

        public void DeleteAllObjets()
        {
            bool flag = false;
            List<CAMShapeTool> list = null;
            if (eventHandler_0 != null)
            {
                list = new List<CAMShapeTool>();
                foreach (CAMShapeTool drawingObject in CurrentCanvas.DataModel.DrawingObjects)
                {
                    list.Add(drawingObject);
                }
                flag = true;
            }
            CurrentCanvas.DataModel.DeleteAllObject();
            if (flag)
            {
                eventHandler_0(list, null);
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.DeletedShape;
            CurrentCanvas.NewDrawingObject = null;
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            method_8();
        }

        private bool method_1()
        {
            return CurrentCanvas.DataModel.SelectedCount > 0;
        }

        private void method_2()
        {
            List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (list.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Image))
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
                    method_4(DimensionHelper.FindAssociatedDimensions(CurrentCanvas, drawObject));
                }
            }
            list.ForEach((IDrawObject idrawObject_0) =>
            {
                method_5(idrawObject_0);
                method_6(idrawObject_0);
            });
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                method_4(CurrentCanvas.GetAllDimensionShapes());
            }
            method_7();
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void method_3()
        {
            CamCanvas camCanvas = CurrentCanvas as CamCanvas;
            List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
            List<CompositeDimensionTool> list2 = CurrentCanvas.DataModel.SelectedObjects.OfType<CompositeDimensionTool>().ToList();
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            list.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                camCanvas.ToolPath.RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID);
            });
            if (camCanvas.ToolPath.Count == 1 && camCanvas.ToolPath[0] is OriginLeadPoint)
            {
                camCanvas.ToolPath.Clear();
            }
            for (int num = 0; num < list2.Count; num++)
            {
                CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.DimensionLayer, list2[num]);
            }
            for (int num2 = 0; num2 < list.Count; num2++)
            {
                method_4(DimensionHelper.FindAssociatedDimensions(CurrentCanvas, list[num2]));
            }
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                method_4(CurrentCanvas.GetAllDimensionShapes());
            }
            if (eventHandler_0 != null)
            {
                eventHandler_0(list, null);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void method_4(List<CompositeDimensionTool> list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.DimensionLayer, list_0);
            }
        }

        private void method_5(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return;
            }
            List<ErrorTool> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>().ToList();
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<ErrorTool> list2 = list.Where((ErrorTool errorTool_0) => (errorTool_0.ShapeParam as ErrorParameter).ShapesToCheckError.Exists((IDrawObject drawObject) => drawObject == idrawObject_0)).ToList();
            if (!list2.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list2);
            }
        }

        private void method_6(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return;
            }
            List<ContourErrorTool> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>().ToList();
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<ContourErrorTool> list2 = list.Where((ContourErrorTool errorToolV7_0) => (errorToolV7_0.ShapeParam as ContourErrorParameter).ErrorDrawingObjects.Exists((IDrawObject drawObject) => drawObject == idrawObject_0 || drawObject.ShapeParam.OriginalDrawing == idrawObject_0)).ToList();
            if (!list2.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list2);
            }
        }

        private void method_7()
        {
            if (CurrentCanvas.DataModel.ActiveDrawingObjects.IsNullOrEmpty())
            {
                List<ErrorTool> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>().ToList();
                if (!list.IsNullOrEmpty())
                {
                    CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list);
                }
                List<ContourErrorTool> list2 = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>().ToList();
                if (!list2.IsNullOrEmpty())
                {
                    CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.BackgroundLayer, list2);
                }
            }
        }

        private void method_8()
        {
            CurrentCanvas.DataModel.AllCanvasLayers.ForEach((ICanvasLayer icanvasLayer_0) =>
            {
                if (icanvasLayer_0.Objects.IsNullOrEmpty())
                {
                    icanvasLayer_0.ClearRTree();
                }
            });
        }

    }
}
