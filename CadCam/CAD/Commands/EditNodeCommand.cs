using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class EditNodeCommand : BaseCommand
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
            if (CurrentCanvas.NewDrawingObject is { } drawingObject)
            {
                drawingObject.OnMouseMove(CurrentCanvas, unitPoint_1);
            }
        }

        private void Method0()
        {
            if (!unitPoint_1.IsNaN)
            {
                if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
                {
                    return;
                }
                UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(drawingObject.ShapeParam, drawingObject.PointToEdit);
                CurrentCanvas.DataModel.SetUndoRedoEditedNode(drawingObject.Id, drawingObject.PointToEdit, unitPoint_1, pointToEdit);
            }
        }

        private void Method_1()
        {
            if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
            {
                return;
            }
            int pointToEdit = drawingObject.PointToEdit;
            if (unitPoint_1.IsEmpty)
            {
                unitPoint_1 = UndoRedoHelper.GetPointToEdit(drawingObject.ShapeParam, pointToEdit);
            }
            drawingObject.OnMouseMove(CurrentCanvas, MousePoint);
            if (CurrentCanvas.DataModel.ObjectToEdit is { } editedObject)
            {
                CurrentCanvas.SetStatusBarMessage(editedObject.GetInfoAsString());
            }
            CurrentCanvas.DoInvalidate();
        }
    }
}
