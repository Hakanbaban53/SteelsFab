using System;
using System.Collections.Generic;
using Avalonia.Controls.Primitives;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;

namespace SteelsFab.CadCam.CAD.Commands
{
    /// <summary>Creates hole circles directly, independently of the selection-based Array tool.</summary>
    internal sealed class BoltCircleCadCommand : BaseCommand, IToolWithSettings, IToolWithPreview
    {
        private sealed record Fields(DrawingNumericTextBox Pitch, DrawingNumericTextBox Hole, DrawingNumericTextBox Count,
            DrawingNumericTextBox Angle, DrawingNumericTextBox X, DrawingNumericTextBox Y);

        private CadToolSettings? settings;
        private Fields? fields;
        private bool updating;

        public CadToolSettings Settings => settings ??= CreateSettings();

        public IReadOnlyList<IDrawObject> Preview { get; private set; } = [];

        public override bool CanExecute()
        {
            return CurrentCanvas is CadCanvas;
        }

        public override void Execute()
        {
            CaptureSnapPoint = true;
            _ = Settings;
            RefreshPreview();
            ShowCommandStatus();
        }

        private CadToolSettings CreateSettings()
        {
            CadToolSettings created = new(CadToolSettings.Text("CadBolt.Title"));
            UniformGrid group = created.AddGroup();
            fields = new Fields(
                created.AddNumber(group, "toolBoltPitch", CadToolSettings.Text("CadBolt.Pitch"), 100),
                created.AddNumber(group, "toolBoltHole", CadToolSettings.Text("CadBolt.Hole"), 10),
                created.AddNumber(group, "toolBoltCount", CadToolSettings.Text("CadBolt.Count"), 8, whole: true),
                created.AddNumber(group, "toolBoltAngle", CadToolSettings.Text("CadBolt.Angle"), 0, positive: false),
                created.AddNumber(group, "toolBoltX", CadToolSettings.Text("CadBolt.CenterX"), 0, positive: false),
                created.AddNumber(group, "toolBoltY", CadToolSettings.Text("CadBolt.CenterY"), 0, positive: false));
            _ = created.AddApply(Apply);
            foreach (DrawingNumericTextBox box in Boxes())
            {
                box.TextChanged += (_, _) =>
                {
                    if (!updating)
                    {
                        RefreshPreview();
                    }
                };
            }
            return created;
        }

        private DrawingNumericTextBox[] Boxes()
        {
            return [fields!.Pitch, fields.Hole, fields.Count, fields.Angle, fields.X, fields.Y];
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType != CommandEnums.CommandSenderType.MouseDown ||
                !double.IsFinite(mousePoint.X) || !double.IsFinite(mousePoint.Y))
            {
                return;
            }

            _ = Settings;
            updating = true;
            fields!.X.Text = CadToolSettings.Format(mousePoint.X);
            fields.Y.Text = CadToolSettings.Format(mousePoint.Y);
            updating = false;
            RefreshPreview();
        }

        private List<IDrawObject>? ReadPattern()
        {
            double[] values = new double[6];
            DrawingNumericTextBox[] boxes = Boxes();
            for (int index = 0; index < boxes.Length; index++)
            {
                if (!DoubleProperty.TryParseTyped(boxes[index].Text, out values[index]) || !double.IsFinite(values[index]))
                {
                    return null;
                }
            }

            double pitch = values[0], hole = values[1], count = values[2], angle = values[3] % 360;
            if (pitch <= 0 || hole <= 0 || count < 1 || count > 1000 || count != Math.Truncate(count) ||
                hole > pitch || (count > 1 && hole > pitch * Math.Sin(Math.PI / count)))
            {
                return null;
            }

            List<IDrawObject> circles = [];
            for (int index = 0; index < (int)count; index++)
            {
                double radians = (angle + (index * 360 / count)) * Math.PI / 180;
                double x = values[4] + (pitch / 2 * Math.Cos(radians));
                double y = values[5] + (pitch / 2 * Math.Sin(radians));
                if (!double.IsFinite(x) || !double.IsFinite(y) ||
                    !double.IsFinite(Math.Abs(x) + (hole / 2)) || !double.IsFinite(Math.Abs(y) + (hole / 2)))
                {
                    return null;
                }
                CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(x, y), hole / 2));
                circle.IsSelected = false;
                circles.Add(circle);
            }
            return circles;
        }

        private void RefreshPreview()
        {
            List<IDrawObject>? circles = ReadPattern();
            Preview = circles ?? [];
            Settings.ShowError(circles == null ? CadToolSettings.Text("CadBolt.Invalid") : null);
            CurrentCanvas.DoInvalidate();
        }

        private void Apply()
        {
            List<IDrawObject>? circles = ReadPattern();
            if (circles == null)
            {
                Settings.ShowError(CadToolSettings.Text("CadBolt.Invalid"));
                return;
            }

            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, circles);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            Preview = [];
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.ClearStatusBarMessage();
            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            Settings.Hint = CadToolSettings.Text("CadBolt.Hint");
            CurrentCanvas.SetStatusBarMessage(Settings.Title, Settings.Hint);
        }

        public override void Cancel()
        {
            Preview = [];
            CurrentCanvas.ClearStatusBarMessage();
            CurrentCanvas.DoInvalidate();
        }
    }
}
