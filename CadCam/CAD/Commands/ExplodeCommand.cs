using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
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
            List<IDrawObject> drawObjects = [];
            drawObjects = ExplodeHelper.ExplodeObjects(list);
            if (drawObjects.Count > 0)
            {
                lock (CurrentCanvas.DataModel.UndoRedoBuffer)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
                    CurrentCanvas.DataModel.DeleteObjects(list);
                    drawObjects.ForEach(CurrentCanvas.DataModel.AddObject);
                    CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObjects);
                    CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
                }
                UndoRedoBunch undoRedoBunch = new();
                undoRedoBunch.AddUndoRedoCommand(new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list));
                undoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, drawObjects));
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBunch);
            }
            DeselectAll();
        }

        private void DeselectAll()
        {
            IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where(drawObject => drawObject.IsSelected);
            foreach (IDrawObject item in enumerable)
            {
                item.IsSelected = false;
            }
        }
    }
}
