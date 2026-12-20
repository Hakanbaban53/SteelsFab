using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.UndoRedo;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class OpenShapeCommand : BaseCommand
    {
        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return true;
        }

        private void method_0()
        {
            List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
            if (list.Count == 0)
            {
                return;
            }
            List<CommonEnums.eOperationMode> list2 = new();
            foreach (IDrawObject item in list)
            {
                list2.Add(item.OperationMode.Mode);
                item.SetOperationMode((item.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape) ? CommonEnums.eOperationMode.OpenShape : CommonEnums.eOperationMode.Cutting);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode(list, list2));
            CurrentCanvas.DataModel.DeselectedAllShapes();
            CurrentCanvas.DoInvalidate();
        }
    }
}
