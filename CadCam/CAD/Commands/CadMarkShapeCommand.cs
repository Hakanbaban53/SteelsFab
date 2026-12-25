using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    // Marking that draws new shapes at the centres of the circles.
    internal abstract class CadMarkShapeCommand(MarkingCommandArgs markingCommandArgs0) : CadMarkingCommand(markingCommandArgs0)
    {
        protected abstract List<IDrawObject> CreateMarks(IReadOnlyList<CircleTool> circles);

        // Removes and returns the marks of these circles from the drawn ones.
        protected abstract List<IDrawObject> TakeMarks(IReadOnlyList<CircleTool> circles, List<IDrawObject> drawn);

        private List<IDrawObject> DrawnMarks()
        {
            return [.. CurrentCanvas.DataModel.ActiveDrawingObjects.Where(shape => shape.IsMarkingCommandApplied)];
        }

        protected override void Revert()
        {
            List<CircleTool> circles = SmallCircles();
            List<IDrawObject> marks = circles.Count == 0 ? [] : TakeMarks(circles, DrawnMarks());
            if (marks.Count == 0)
            {
                ShowNoMatch();
                return;
            }
            CurrentCanvas.DataModel.DeleteObjects(marks);
        }

        protected override void Apply()
        {
            List<CircleTool> circles = SmallCircles();
            if (circles.Count == 0)
            {
                ShowNoMatch();
                return;
            }
            List<IDrawObject> replaced = ReplaceExistingMarks(circles, DrawnMarks());
            // Circles that are marked themselves are left alone, or turned back into cuts when overwriting.
            List<CircleTool> marked = [.. circles.Where(circle => circle.OperationMode.Mode == CommonEnums.EOperationMode.Marking)];
            if (!MarkingCommandArgs.IsOverWrite)
            {
                _ = circles.RemoveAll(marked.Contains);
            }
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
            if (marked.Count > 0 && MarkingCommandArgs.IsOverWrite)
            {
                List<CommonEnums.EOperationMode> oldModes = [];
                foreach (CircleTool circle in marked)
                {
                    oldModes.Add(circle.OperationMode.Mode);
                    circle.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                    circle.IsMarkingCommandApplied = false;
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoOperationMode([.. marked.Cast<IDrawObject>()], oldModes));
            }
            List<IDrawObject> marks = CreateMarks(GetDistinctCircles(circles));
            if (marks.Count > 0)
            {
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, marks);
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(marks);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }
    }
}
