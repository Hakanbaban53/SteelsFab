using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.UndoRedo;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    /// <summary>Marks the holes of CAM parts that are smaller than the chosen diameter, or removes those marks.</summary>
    internal abstract class CamMarkingCommand(MarkingCommandArgs markingCommandArgs) : MarkingCommand(markingCommandArgs)
    {
        protected abstract MarkingOptions Option { get; }

        /// <summary>Whether a hole that already carries a mark is looked at even when marks are not overwritten.</summary>
        protected virtual bool AlwaysFindsMarkedHoles => false;

        /// <summary>Adds the mark of one hole to its part.</summary>
        /// <returns>What undo needs to take the mark away.</returns>
        protected abstract MappedData MarkHole(CAMShapeTool part, CloseShapeTool hole);

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            bool done = MarkingCommandArgs.CurrentOperationType == OperationType.Apply
                ? TryApplyMarking(out bool hasLeadShapes)
                : MarkingCommandOptionHelper.PerformRevertOperation(CurrentCanvas, MarkingCommandArgs.SelectedMarkingOption,
                    MarkingCommandArgs.ShapesToPerformMarking, MarkingCommandArgs.SelectedMarkingValue, isSilent: true, out hasLeadShapes);
            if (!done)
            {
                string message = CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING");
                _ = Common.ShowMessage(hasLeadShapes
                        ? string.Format(CultureInfo.CurrentCulture, "{0} {1}", message, CommonFunction.GetUIMessage("TRYLEADDELETE_INFO"))
                        : message,
                    string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool TryApplyMarking(out bool hasLeadShapes)
        {
            hasLeadShapes = false;
            bool overwrite = MarkingCommandArgs.IsOverWrite;
            List<CAMShapeTool> parts = [.. MarkingCommandArgs.ShapesToPerformMarking.OfType<CAMShapeTool>()];
            List<Tuple<string, List<IDrawObject>>> holes = [.. MarkingCommandOptionHelper
                .FindElligibleMarkingCloseShapes(parts, MarkingCommandArgs.SelectedMarkingValue, overwrite || AlwaysFindsMarkedHoles)
                .Select(part => new Tuple<string, List<IDrawObject>>(part.Item1, [.. part.Item2]))];
            if (holes.Count == 0 || !MarkingCommandOptionHelper.FilterLeadGeneratedShapes(CurrentCanvas, holes, out hasLeadShapes))
            {
                return false;
            }
            MarkingCommandOptionHelper.IgnoreAlreadyPredefineMarkingShapes(holes);
            MarkingCommandOptionHelper.FindAndPeformRevertMarkingForCam(CurrentCanvas, overwrite, holes);
            if (!MarkingCommandOptionHelper.HasAnyHoleFound(holes))
            {
                return false;
            }

            Dictionary<string, List<MappedData>> marks = [];
            foreach ((string partId, List<IDrawObject> partHoles) in holes)
            {
                if (parts.Find(part => part.UniqueID == partId) is not { } part)
                {
                    continue;
                }
                foreach (CloseShapeTool hole in partHoles.OfType<CloseShapeTool>().Where(hole => hole.IsCircle))
                {
                    MappedData mark = MarkHole(part, hole);
                    mark.ParentCloseShapeId = hole.Id;
                    if (!marks.TryGetValue(partId, out List<MappedData>? partMarks))
                    {
                        marks.Add(partId, partMarks = []);
                    }
                    partMarks.Add(mark);
                    part.SetDirtyFlagOn();
                    part.UpdateMeasurements();
                }
            }
            if (marks.Count != 0)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoAddMarkingOption(Option, marks));
            }
            return true;
        }
    }
}
