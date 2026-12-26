using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class OpenShapeCommand : BaseCommand
    {
        public override void Execute()
        {
            if (CanExecute())
            {
                ToggleOpenShape();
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

        private void ToggleOpenShape()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects];
            if (list.Count == 0)
            {
                return;
            }
            List<CommonEnums.EOperationMode> eOperationModes = [];
            foreach (IDrawObject item in list)
            {
                eOperationModes.Add(item.OperationMode.Mode);
                item.SetOperationMode((item.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) ? CommonEnums.EOperationMode.OpenShape : CommonEnums.EOperationMode.Cutting);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode(list, eOperationModes));
            CurrentCanvas.DataModel.DeselectedAllShapes();
            CurrentCanvas.DoInvalidate();
        }
    }
}
