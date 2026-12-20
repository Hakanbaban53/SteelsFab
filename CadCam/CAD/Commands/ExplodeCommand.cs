using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command.CommandHelper;
using SteelsCAM.CadCam.UndoRedo;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ExplodeCommand : BaseCommand
    {
        public override void Execute()
        {
            CurrentCanvas.ClearStatusBarMessage();
            if (CanExecute())
            {
                PerformExplode();
                CurrentCanvas.DoInvalidate();
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        public void PerformExplode()
        {
            List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
            if (list.Count == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            List<IDrawObject> list2 = new();
            list2 = ExplodeHelper.ExplodeObjects(list);
            if (list2.Count > 0)
            {
                lock (CurrentCanvas.DataModel.UndoRedoBuffer)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
                    CurrentCanvas.DataModel.DeleteObjects(list);
                    list2.ForEach(CurrentCanvas.DataModel.AddObject);
                    CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list2);
                    CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
                }
                UndoRedoBunch undoRedoBunch = new();
                undoRedoBunch.AddUndoRedoCommand(new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list));
                undoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, list2));
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBunch);
            }
            method_0();
        }

        private void method_0()
        {
            IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected);
            foreach (IDrawObject item in enumerable)
            {
                item.IsSelected = false;
            }
        }
    }
}
