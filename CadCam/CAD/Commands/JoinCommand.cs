using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.UndoRedo;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class JoinCommand : BaseCommand
    {
        public override void Execute()
        {
            CurrentCanvas.ClearStatusBarMessage();
            if (CanExecute())
            {
                method_0();
                CurrentCanvas.DoInvalidate();
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        private void method_0()
        {
            List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
            if (list.Count == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            List<IDrawObject> list2 = Class822.smethod_0(list);
            if (list2.IsNullOrEmpty())
            {
                return;
            }
            List<JoinTool> list3 = Class822.Join(list2);
            if (list3.IsNullOrEmpty())
            {
                return;
            }
            lock (CurrentCanvas.DataModel.UndoRedoBuffer)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
                CurrentCanvas.DataModel.DeleteObjects(list2);
                list3.ForEach(CurrentCanvas.DataModel.AddObject);
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list3.ConvertAll((Converter<JoinTool, IDrawObject>)((JoinTool joinTool_0) => joinTool_0)));
                CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
            }
            UndoRedoBunch undoRedoBunch = new();
            undoRedoBunch.AddUndoRedoCommand(new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list2));
            undoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, list3.OfType<IDrawObject>().ToList()));
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBunch);
            method_2();
        }

        private void method_2()
        {
            IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected);
            foreach (IDrawObject item in enumerable)
            {
                item.IsSelected = false;
            }
        }

    }
}
