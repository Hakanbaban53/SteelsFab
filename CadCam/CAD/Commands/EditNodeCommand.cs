using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class EditNodeCommand : BaseCommand
    {
        private UnitPoint unitPoint = UnitPoint.Empty;

        public EditNodeCommand()
        {
            CaptureSnapPoint = true;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                DragNode();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
            {
                CommitNodeEdit();
            }
            CurrentCanvas.DataModel.ObjectToEdit = null;
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        public override void Cancel()
        {
            if (CurrentCanvas.NewDrawingObject is { } drawingObject)
            {
                drawingObject.OnMouseMove(CurrentCanvas, unitPoint);
            }
        }

        private void CommitNodeEdit()
        {
            if (!unitPoint.IsNaN)
            {
                if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
                {
                    return;
                }
                UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(drawingObject.ShapeParam, drawingObject.PointToEdit);
                CurrentCanvas.DataModel.SetUndoRedoEditedNode(drawingObject.Id, drawingObject.PointToEdit, unitPoint, pointToEdit);
            }
        }

        private void DragNode()
        {
            if (CurrentCanvas.NewDrawingObject is not { } drawingObject)
            {
                return;
            }
            int pointToEdit = drawingObject.PointToEdit;
            if (unitPoint.IsEmpty)
            {
                unitPoint = UndoRedoHelper.GetPointToEdit(drawingObject.ShapeParam, pointToEdit);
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
