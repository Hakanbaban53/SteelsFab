using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAD.Commands
{
    /// <summary>Inspects two snapped points without adding drawing objects or undo records.</summary>
    internal sealed class MeasureCadCommand : BaseCommand, IToolWithSettings, IToolWithPreview
    {
        private CadToolSettings? settings;
        private TextBlock? result;
        private UnitPoint? first;
        private bool finished;
        private CompositeFormat? resultFormat;

        public CadToolSettings Settings => settings ??= CreateSettings();

        public IReadOnlyList<IDrawObject> Preview { get; private set; } = [];

        public override bool CanExecute()
        {
            return CurrentCanvas is CadCanvas;
        }

        public override void Execute()
        {
            CaptureSnapPoint = true;
            ShowCommandStatus();
        }

        private CadToolSettings CreateSettings()
        {
            CadToolSettings created = new(CadToolSettings.Text("CadMeasure.Title"));
            resultFormat = CompositeFormat.Parse(CadToolSettings.Text("CadMeasure.Result"));
            result = created.Add(new TextBlock
            {
                Name = "toolMeasureResult",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Avalonia.Thickness(4, 8),
                FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft
                    ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
            });
            created.Hint = CadToolSettings.Text("CadMeasure.FirstHint");
            return created;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!double.IsFinite(mousePoint.X) || !double.IsFinite(mousePoint.Y))
            {
                return;
            }

            if (first is { } anchor && !finished &&
                !double.IsFinite(double.Hypot(mousePoint.X - anchor.X, mousePoint.Y - anchor.Y)))
            {
                return;
            }

            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                if (first == null || finished)
                {
                    first = mousePoint;
                    finished = false;
                }
                else
                {
                    finished = true;
                }
            }

            if (first != null && (!finished || commandSenderType == CommandEnums.CommandSenderType.MouseDown))
            {
                if (first is not { } origin)
                {
                    return;
                }

                _ = Settings;
                double dx = mousePoint.X - origin.X;
                double dy = mousePoint.Y - origin.Y;
                double distance = double.Hypot(dx, dy);
                double angle = Math.Atan2(dy, dx) * 180 / Math.PI;
                if (angle < 0)
                {
                    angle += 360;
                }

                result!.Text = string.Format(CultureInfo.CurrentCulture, resultFormat!,
                    distance, dx, dy, angle);
                LineTool line = LineTool.GetLine(new LineParameter(origin, mousePoint));
                line.IsSelected = false;
                Preview = [line];
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void ShowCommandStatus()
        {
            Settings.Hint = CadToolSettings.Text(finished ? "CadMeasure.RepeatHint" : first == null ? "CadMeasure.FirstHint" : "CadMeasure.SecondHint");
            CurrentCanvas.SetStatusBarMessage(Settings.Title, Settings.Hint);
        }

        public override void Cancel()
        {
            first = null;
            finished = false;
            Preview = [];
            if (result != null)
            {
                result.Text = string.Empty;
            }
            CurrentCanvas.ClearStatusBarMessage();
            CurrentCanvas.DoInvalidate();
        }
    }
}
