using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class OpenShapeCommand : BaseCommand
    {
        public override void Execute()
        {
            if (CanExecute())
            {
                Method0();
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

        private void Method0()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                return;
            }
            List<CommonEnums.EOperationMode> list2 = [];
            foreach (IDrawObject item in list)
            {
                list2.Add(item.OperationMode.Mode);
                item.SetOperationMode((item.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) ? CommonEnums.EOperationMode.OpenShape : CommonEnums.EOperationMode.Cutting);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode(list, list2));
            CurrentCanvas.DataModel.DeselectedAllShapes();
            CurrentCanvas.DoInvalidate();
        }
    }
}
