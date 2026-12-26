using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class JoinCommand : BaseCommand
    {
        public override void Execute()
        {
            CurrentCanvas.ClearStatusBarMessage();
            if (CanExecute())
            {
                JoinSelectedShapes();
                CurrentCanvas.DoInvalidate();
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        private void JoinSelectedShapes()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            List<IDrawObject> drawObjects = ShapeJoiner.FilterJoinableShapes(list);
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            List<JoinTool>? joins = ShapeJoiner.Join(drawObjects);
            if (joins.IsNullOrEmpty())
            {
                return;
            }
            lock (CurrentCanvas.DataModel.UndoRedoBuffer)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
                CurrentCanvas.DataModel.DeleteObjects(drawObjects);
                joins.ForEach(CurrentCanvas.DataModel.AddObject);
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(joins.ConvertAll((Converter<JoinTool, IDrawObject>)(joinTool => joinTool)));
                CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
            }
            UndoRedoBunch undoRedoBunch = new();
            undoRedoBunch.AddUndoRedoCommand(new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, drawObjects));
            undoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [.. joins.OfType<IDrawObject>()]));
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBunch);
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
