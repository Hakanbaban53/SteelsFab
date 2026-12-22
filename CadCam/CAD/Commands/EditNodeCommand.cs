using System.Collections.Generic;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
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
                Method_1();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
            {
                Method0();
            }
            CurrentCanvas.DataModel.ObjectToEdit = null;
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        public override void Cancel()
        {
            CurrentCanvas.NewDrawingObject.OnMouseMove(CurrentCanvas, unitPoint_1);
        }

        private void Method0()
        {
            if (!unitPoint_1.IsNaN)
            {
                UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(CurrentCanvas.NewDrawingObject.ShapeParam, CurrentCanvas.NewDrawingObject.PointToEdit);
                CurrentCanvas.DataModel.SetUndoRedoEditedNode(CurrentCanvas.NewDrawingObject.Id, CurrentCanvas.NewDrawingObject.PointToEdit, unitPoint_1, pointToEdit);
            }
        }

        private void Method_1()
        {
            int pointToEdit = CurrentCanvas.NewDrawingObject.PointToEdit;
            if (unitPoint_1.IsEmpty)
            {
                unitPoint_1 = UndoRedoHelper.GetPointToEdit(CurrentCanvas.NewDrawingObject.ShapeParam, pointToEdit);
            }
            CurrentCanvas.NewDrawingObject.OnMouseMove(CurrentCanvas, MousePoint);
            if (CurrentCanvas.DataModel.ObjectToEdit is { } drawingObject)
            {
                CurrentCanvas.SetStatusBarMessage(drawingObject.GetInfoAsString());
            }
            CurrentCanvas.DoInvalidate();
        }
    }
}
