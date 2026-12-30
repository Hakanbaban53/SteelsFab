using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.CAD.Commands
{
    /// <summary>Cuts two picked edges back from their corner by two distances and joins them with new lines.</summary>
    internal abstract class TwoEdgeCutCommand : BaseCommand, IToolWithSettings
    {
        private LineTool? pickedFirst;

        private CadToolSettings? settings;

        private DrawingNumericTextBox? firstDistance;

        private DrawingNumericTextBox? secondDistance;

        public CadToolSettings Settings => settings ??= CreateSettings();

        private List<IDrawObject> explodedShapes = [];

        private List<IDrawObject> explodedEdges = [];

        protected TwoEdgeCutCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        protected abstract string StatusTitle { get; }

        /// <summary>The resource with the name of the tool.</summary>
        protected abstract string TitleResource { get; }

        /// <summary>The distances used last time.</summary>
        protected abstract (double First, double Second) SavedDistances { get; }

        protected abstract void SaveDistances(double first, double second);

        /// <summary>Shortens the two edges and returns the lines that join them, or null if they cannot be joined.</summary>
        protected abstract List<LineTool>? JoinEdges(LineParameter first, LineParameter second, (double First, double Second) cut);

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            ArgumentNullException.ThrowIfNull(hitList);
            if (CanExecute())
            {
                MousePoint = mousePoint;
                PickEdge(hitList, mousePoint);
                CurrentCanvas.DoInvalidate();
                ShowCommandStatus(CurrentCommandStatusExtended);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(StatusTitle,
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_FIRST_EDGE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_EDGE"));
            Settings.Hint = CurrentCanvas.GetStatusBarMessage(CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2
                ? "SELECT_SECOND_EDGE" : "SELECT_FIRST_EDGE");
        }

        private void PickEdge(List<IDrawObject> hitList, UnitPoint mousePoint)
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
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
            }
            else if (hits.Count == 1)
            {
                UseEdge(hits[0]);
            }
        }

        private void UseEdge(LineTool pickedLine)
        {
            Settings.ShowError(null);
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
            if (!Settings.TryRead(firstDistance!, out double first) || !Settings.TryRead(secondDistance!, out double second))
            {
                return;
            }

            List<IDrawObject> originals = [firstLine.CloneDrawingObjectWithSameId(), pickedLine.CloneDrawingObjectWithSameId()];
            KeepDistances(first, second);
            if (JoinEdges(firstLine.LineParam, pickedLine.LineParam, (first, second)) is { } newLines)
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

        private CadToolSettings CreateSettings()
        {
            CadToolSettings created = new(CadToolSettings.Text(TitleResource));
            Avalonia.Controls.Primitives.UniformGrid values = created.AddGroup();
            firstDistance = created.AddNumber(values, "toolFirstDistance", CadToolSettings.Text("CadPanel.FirstDistance"), SavedDistances.First);
            secondDistance = created.AddNumber(values, "toolSecondDistance", CadToolSettings.Text("CadPanel.SecondDistance"), SavedDistances.Second);
            return created;
        }

        private void KeepDistances(double first, double second)
        {
            if (SavedDistances == (first, second))
            {
                return;
            }

            SaveDistances(first, second);
            Configuration.Save(CurrentCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            CurrentCanvas.UpdateConfiguration();
        }

        protected void ShowTooLarge()
        {
            Settings.ShowError(CommonFunction.GetUIMessage("DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES"));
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
