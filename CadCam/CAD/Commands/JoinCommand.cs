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
            List<IDrawObject> list2 = ShapeJoiner.FilterJoinableShapes(list);
            if (list2.IsNullOrEmpty())
            {
                return;
            }
            List<JoinTool>? list3 = ShapeJoiner.Join(list2);
            if (list3.IsNullOrEmpty())
            {
                return;
            }
            lock (CurrentCanvas.DataModel.UndoRedoBuffer)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
                CurrentCanvas.DataModel.DeleteObjects(list2);
                list3.ForEach(CurrentCanvas.DataModel.AddObject);
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list3.ConvertAll((Converter<JoinTool, IDrawObject>)(joinTool_0 => joinTool_0)));
                CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
            }
            UndoRedoBunch undoRedoBunch = new();
            undoRedoBunch.AddUndoRedoCommand(new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list2));
            undoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [.. list3.OfType<IDrawObject>()]));
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBunch);
            Method2();
        }

        private void Method2()
        {
            IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where(idrawObject_0 => idrawObject_0.IsSelected);
            foreach (IDrawObject item in enumerable)
            {
                item.IsSelected = false;
            }
        }

    }
}
