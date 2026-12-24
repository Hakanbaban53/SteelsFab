using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class ExplodeCommand : BaseCommand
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
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            List<IDrawObject> list2 = [];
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
            Method0();
        }

        private void Method0()
        {
            IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where(idrawObject_0 => idrawObject_0.IsSelected);
            foreach (IDrawObject item in enumerable)
            {
                item.IsSelected = false;
            }
        }
    }
}
