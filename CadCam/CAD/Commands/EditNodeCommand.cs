using System.Collections.Generic;
using SteelsCAM.CadCam.UndoRedo;

namespace SteelsCAM.CadCam.Command
{
    public class EditNodeCommand : BaseCommand
    {
        private UnitPoint unitPoint_1 = UnitPoint.Empty;

        public EditNodeCommand()
        {
            CaptureSnapPoint = true;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                method_1();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
            {
                method_0();
            }
            CurrentCanvas.DataModel.ObjectToEdit = null;
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        public override void Cancel()
        {
            CurrentCanvas.NewDrawingObject.OnMouseMove(CurrentCanvas, unitPoint_1);
        }

        private void method_0()
        {
            if (!unitPoint_1.IsNaN)
            {
                UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(CurrentCanvas.NewDrawingObject.ShapeParam, CurrentCanvas.NewDrawingObject.PointToEdit);
                CurrentCanvas.DataModel.SetUndoRedoEditedNode(CurrentCanvas.NewDrawingObject.Id, CurrentCanvas.NewDrawingObject.PointToEdit, unitPoint_1, pointToEdit);
            }
        }

        private void method_1()
        {
            int pointToEdit = CurrentCanvas.NewDrawingObject.PointToEdit;
            if (unitPoint_1.IsEmpty)
            {
                unitPoint_1 = UndoRedoHelper.GetPointToEdit(CurrentCanvas.NewDrawingObject.ShapeParam, pointToEdit);
            }
            CurrentCanvas.NewDrawingObject.OnMouseMove(CurrentCanvas, MousePoint);
            if (CurrentCanvas.DataModel.ObjectToEdit != null)
            {
                CurrentCanvas.SetStatusBarMessage(CurrentCanvas.DataModel.ObjectToEdit.GetInfoAsString());
            }
            CurrentCanvas.DoInvalidate();
        }
    }
}
