using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.CAD.Commands
{
    /// <summary>Cuts two picked edges back from their corner by two distances and joins them with new lines.</summary>
    internal abstract class TwoEdgeCutCommand : BaseCommand
    {
        private LineTool? pickedFirst;

        private (double First, double Second)? distances;

        private List<IDrawObject> explodedShapes = [];

        private List<IDrawObject> explodedEdges = [];

        protected TwoEdgeCutCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        protected abstract string StatusTitle { get; }

        protected abstract CommonEnums.PropertyGridUserControlType DistanceDialog { get; }

        /// <summary>The distances used last time.</summary>
        protected abstract (double First, double Second) SavedDistances { get; }

        protected abstract void SaveDistances(double first, double second);

        /// <summary>Shortens the two edges and returns the lines that join them, or null if they cannot be joined.</summary>
        protected abstract Task<List<LineTool>?> JoinEdges(LineParameter first, LineParameter second);

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            ArgumentNullException.ThrowIfNull(hitList);
            if (CanExecute())
            {
                MousePoint = mousePoint;
                await PickEdge(hitList, mousePoint).ConfigureAwait(true);
                CurrentCanvas.DoInvalidate();
                ShowCommandStatus(CurrentCommandStatusExtended);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(StatusTitle,
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_FIRST_EDGE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_EDGE"),
                (CommandEnums.CommandStatusExtended.Step3, "INPUT_THE_DIMENSION"));
        }

        private async Task PickEdge(List<IDrawObject> hitList, UnitPoint mousePoint)
        {
            if (hitList.Count == 0 || CurrentCommandStatusExtended is not (CommandEnums.CommandStatusExtended.Step1 or CommandEnums.CommandStatusExtended.Step2))
            {
                return;
            }

            List<IDrawObject> edges = ExplodeHelper.ExplodeComplexToSimple(CurrentCanvas, hitList);
            if (edges.Count > hitList.Count)
            {
                explodedShapes.AddRange(hitList);
                explodedEdges.AddRange(edges);
            }
            List<LineTool> hits = [.. LineHelper.GetLines(edges).Where(line => LineHelper.IsPointInLine(
                line.LineParam, mousePoint, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))];
            if (hits.Count > 1)
            {
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
            }
            else if (hits.Count == 1)
            {
                await UseEdge(hits[0]).ConfigureAwait(true);
            }
        }

        private async Task UseEdge(LineTool pickedLine)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                pickedFirst = pickedLine;
                CurrentCanvas.DataModel.AddObjectToSelectedList(pickedLine);
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }
            if (pickedFirst is not LineTool firstLine)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            if (firstLine == pickedLine)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(pickedLine);
                pickedFirst = null;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            List<IDrawObject> originals = [firstLine.CloneDrawingObjectWithSameId(), pickedLine.CloneDrawingObjectWithSameId()];
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
            if (await JoinEdges(firstLine.LineParam, pickedLine.LineParam).ConfigureAwait(true) is { } newLines)
            {
                AddWithUndo(originals, [firstLine, pickedLine], newLines);
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            pickedFirst = null;
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private void AddWithUndo(List<IDrawObject> originals, List<IDrawObject> changed, List<LineTool> newLines)
        {
            newLines.ForEach(CurrentCanvas.DataModel.AddObject);
            UndoRedoBunch changes = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(originals, changed)
                ?? throw new InvalidOperationException("Neither edge was changed.");
            changes.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [.. newLines]));
            if (explodedShapes.Count != 0)
            {
                changes.InsertUndoRedoCommand(0, new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, explodedEdges));
                changes.InsertUndoRedoCommand(0, new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, explodedShapes));
                explodedShapes = [];
                explodedEdges = [];
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(changes);
        }

        /// <summary>Asks for the distances once; they are kept until the command ends. Null if the dialog was cancelled.</summary>
        protected async Task<(double First, double Second)?> AskDistances()
        {
            if (distances is null)
            {
                (double first, double second) = SavedDistances;
                DistanceInputParam input = new() { Distance1 = first, Distance2 = second };
                if (!await CurrentCanvas.EditProperties(DistanceDialog, input).ConfigureAwait(true))
                {
                    return null;
                }

                distances = (input.Distance1, input.Distance2);
                SaveDistances(input.Distance1, input.Distance2);
                Configuration.Save(CurrentCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
                CurrentCanvas.UpdateConfiguration();
            }
            return distances;
        }

        protected async Task ShowTooLarge()
        {
            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error).ConfigureAwait(true);
        }

        /// <summary>Gives a line a new length by moving one of its ends along it.</summary>
        /// <returns>The end that moved.</returns>
        protected static UnitPoint Shorten(LineParameter line, bool moveStart, double length)
        {
            if (moveStart)
            {
                double backwards = LineHelper.LineAngle(line.EndPoint, line.StartPoint);
                return line.StartPoint = HitUtil.LineEndpointFloating(line.EndPoint, ConversionHelper.DegressToRadians(backwards), length, roundToWhole: false);
            }

            double forwards = LineHelper.LineAngle(line.StartPoint, line.EndPoint);
            return line.EndPoint = HitUtil.LineEndpointFloating(line.StartPoint, ConversionHelper.DegressToRadians(forwards), length, roundToWhole: false);
        }

        protected static double Length(LineParameter line)
        {
            return PointHelper.Distance(line.StartPoint, line.EndPoint).RoundToThreePrecision();
        }
    }
}
