using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class CadMarkCirclePointCommand(MarkingCommandArgs markingCommandArgs0) : CadMarkingCommand(markingCommandArgs0)
    {
        protected override void Revert()
        {
            List<CircleTool> circles = SmallCircles(shape => shape.OperationMode.Mode == CommonEnums.EOperationMode.Marking);
            if (circles.Count == 0)
            {
                ShowNoMatch();
                return;
            }
            SetModes(circles, CommonEnums.EOperationMode.Cutting, false);
        }

        protected override void Apply()
        {
            List<CircleTool> circles = SmallCircles(shape => shape.OperationMode.Mode != CommonEnums.EOperationMode.Marking);
            List<IDrawObject> replaced = circles.Count == 0 ? [] : ReplaceExistingMarks(circles,
                [.. CurrentCanvas.DataModel.ActiveDrawingObjects.Where(shape => shape.IsMarkingCommandApplied && shape.ObjectType != CommonEnums.EShape.Circle)]);
            if (circles.Count == 0)
            {
                ShowNoMatch();
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (replaced.Count > 0)
            {
                CurrentCanvas.DataModel.DeleteObjects(replaced);
            }
            SetModes(circles, CommonEnums.EOperationMode.Marking, true);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void SetModes(List<CircleTool> circles, CommonEnums.EOperationMode mode, bool markingApplied)
        {
            List<CommonEnums.EOperationMode> oldModes = [];
            foreach (CircleTool circle in circles)
            {
                oldModes.Add(circle.OperationMode.Mode);
                circle.SetOperationMode(mode);
                circle.IsMarkingCommandApplied = markingApplied;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode([.. circles.Cast<IDrawObject>()], oldModes));
        }
    }
}
