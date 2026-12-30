using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using SteelsFab.Appearance;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    /// <summary>Repeats the selection in rows and columns, or around a centre that can be clicked on the drawing.</summary>
    internal class CopyAsArrayByOptionCadCommand : BaseCommand, IToolWithSettings
    {
        private sealed record Fields(RadioButton Polar, DrawingNumericTextBox Columns, DrawingNumericTextBox StepX, DrawingNumericTextBox Rows,
            DrawingNumericTextBox StepY, DrawingNumericTextBox Count, DrawingNumericTextBox CenterX, DrawingNumericTextBox CenterY, CheckBox Turn);

        private CadToolSettings? settings;

        private Fields? fields;

        public CopyAsArrayByOptionCadCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
        }

        public CadToolSettings Settings => settings ??= CreateSettings();

        private bool IsPolar => fields?.Polar.IsChecked == true;

        public override void Execute()
        {
            if (CanExecute())
            {
                CaptureSnapPoint = IsPolar;
                ShowCommandStatus(IsPolar ? CommandEnums.CommandStatusExtended.Step2 : CommandEnums.CommandStatusExtended.Step1);
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!IsPolar || !CanExecute())
            {
                return;
            }

            MousePoint = mousePoint;
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                fields!.CenterX.Text = CadToolSettings.Format(mousePoint.X);
                fields.CenterY.Text = CadToolSettings.Format(mousePoint.Y);
            }

            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("COPYARRAY",
                (CommandEnums.CommandStatusExtended.Step1, "INPUT_VARIABLES"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_CENTER_POINT"));
            Settings.Hint = IsPolar ? CadToolSettings.Text("CadPanel.ArrayCenterHint") : null;
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas is not null and CadCanvas)
            {
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
                        CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return false;
                }
                return true;
            }
            return false;
        }

        private CadToolSettings CreateSettings()
        {
            const int quantity = 4;
            // Copies that do not touch each other to start with.
            RectangleF size = RectangleHelper.GetBoundingRectangle(SelectedShapes());
            double gap = 10 * CommonConstants.MMScan;
            CadToolSettings created = new(CadToolSettings.Text("Wpf.mainwindow.CopyAsArray"));
            (_, _, RadioButton polar) = created.AddChoice("toolArray", CadToolSettings.Text("CadPanel.ArrayGrid"), CadToolSettings.Text("CadPanel.ArrayPolar"));
            AvaloniaCommandIcon picture = created.AddPicture();
            UniformGrid grid = created.AddGroup();
            UniformGrid circle = created.AddGroup();
            fields = new Fields(polar,
                created.AddNumber(grid, "toolColumns", CadToolSettings.Text("CadPanel.Columns"), quantity, whole: true),
                created.AddNumber(grid, "toolStepX", CadToolSettings.Text("CadPanel.ColumnStep"), Math.Abs(size.Width) + gap, positive: false),
                created.AddNumber(grid, "toolRows", CadToolSettings.Text("CadPanel.Rows"), quantity, whole: true),
                created.AddNumber(grid, "toolStepY", CadToolSettings.Text("CadPanel.RowStep"), Math.Abs(size.Height) + gap, positive: false),
                created.AddNumber(circle, "toolCount", CadToolSettings.Text("CadPanel.Count"), quantity, whole: true),
                created.AddNumber(circle, "toolCenterX", CadToolSettings.Text("CadPanel.CenterX"), 0, positive: false),
                created.AddNumber(circle, "toolCenterY", CadToolSettings.Text("CadPanel.CenterY"), 0, positive: false),
                created.AddCheck("toolTurn", CadToolSettings.Text("CadPanel.TurnCopies"), on: true));
            _ = created.AddApply(Apply);

            void ShowKind()
            {
                bool around = polar.IsChecked == true;
                grid.IsVisible = !around;
                circle.IsVisible = fields.Turn.IsVisible = around;
                picture.IconName = around ? "preview-polar-array" : "preview-rectangular-array";
                created.ShowError(null);
            }

            polar.IsCheckedChanged += (_, _) =>
            {
                ShowKind();
                Execute();
            };
            ShowKind();
            return created;
        }

        private List<IDrawObject> SelectedShapes()
        {
            return [.. CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension, CommonEnums.EShape.Image)];
        }

        private void Apply()
        {
            Settings.ShowError(null);
            if ((IsPolar ? PolarCopies(SelectedShapes()) : GridCopies(SelectedShapes())) is not { } copies)
            {
                return;
            }

            copies.ForEach(copy => copy.IsSelected = false);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, copies);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.SetStatusBarMessage(string.Empty);
            CurrentCanvas.DoInvalidate();
        }

        private List<IDrawObject>? PolarCopies(List<IDrawObject> shapes)
        {
            if (!Settings.TryRead(fields!.Count, out double count) || !Settings.TryRead(fields.CenterX, out double x) ||
                !Settings.TryRead(fields.CenterY, out double y))
            {
                return null;
            }

            List<IDrawObject> copies = [];
            UnitPoint center = new(x, y);
            UnitPoint corner = new(RectangleHelper.GetBoundingRectangle(shapes).Location);
            for (int place = 1; place < count; place++)
            {
                double angle = place * 360.0 / count;
                foreach (IDrawObject shape in shapes)
                {
                    IDrawObject copy = shape.Clone();
                    if (fields.Turn.IsChecked == true)
                    {
                        copy.RotateShape(angle, center);
                    }
                    else
                    {
                        copy.Move(PointHelper.GetRotatedPoint(new UnitPoint(corner.X, corner.Y), center, angle) - corner);
                    }

                    copies.Add(copy);
                }
            }

            return copies;
        }

        private List<IDrawObject>? GridCopies(List<IDrawObject> shapes)
        {
            if (!Settings.TryRead(fields!.Columns, out double columns) || !Settings.TryRead(fields.StepX, out double stepX) ||
                !Settings.TryRead(fields.Rows, out double rows) || !Settings.TryRead(fields.StepY, out double stepY))
            {
                return null;
            }

            List<IDrawObject> copies = [];
            for (int row = 0; row < rows; row++)
            {
                for (int column = row == 0 ? 1 : 0; column < columns; column++)
                {
                    foreach (IDrawObject shape in shapes)
                    {
                        IDrawObject copy = shape.Clone();
                        copy.Move(new UnitPoint(column * stepX, row * stepY));
                        copies.Add(copy);
                    }
                }
            }

            return copies;
        }
    }
}
