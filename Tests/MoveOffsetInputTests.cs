using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class MoveOffsetInputTests
    {
        [Theory]
        [InlineData(false, false)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public Task AClickReturnsFocusToTheMoveOrRotateValueButADragDoesNotStealIt(bool drag, bool rotate)
        {
            return OnUiThread(() =>
            {
                const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", hidden)!.GetValue(window)!;
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", hidden)!.SetValue(workspace, true);
                window.Show();
                Dispatcher.UIThread.RunJobs();
                CadCanvas canvas = (CadCanvas)typeof(MainWorkspace).GetField("cadCanvas", hidden)!.GetValue(workspace)!;
                CadCanvasControl surface = (CadCanvasControl)typeof(MainWorkspace).GetField("cadCanvasDx", hidden)!.GetValue(workspace)!;
                try
                {
                    LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                    canvas.DataModel.AddObjectToSelectedList(line);
                    UcDrawingInputControlBase input = rotate ? new UcRotateInputControl() : new UcMoveCopyInputControl();
                    surface.SetDrawingInput(input);
                    typeof(MainWorkspace).GetField("ucDrawingInputControlBase", hidden)!.SetValue(workspace, input);
                    canvas.SetCommand(rotate ? new RotateCadCommand(input) : new MoveCommand(CommonEnums.ECommandType.Move, input) { CommitsOnRelease = drag });
                    input.OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended.Step2, new UnitPoint(0, 0), null);
                    Dispatcher.UIThread.RunJobs();
                    _ = surface.CanvasD2D.Focus();

                    _ = typeof(MainWorkspace).GetMethod("ReturnToDrawingInput", hidden)!.Invoke(workspace, null);

                    Assert.Equal(!drag, input.FindControl<TextBox>(rotate ? "txtAngle" : "txtLength")!.IsFocused);
                }
                finally
                {
                    canvas.DataModel.UndoRedoBuffer.Dirty = false;
                    window.Close();
                    Dispatcher.UIThread.RunJobs();
                }
            });
        }

        [Theory]
        [InlineData(60, 0, 120, 0)]
        [InlineData(0, 60, 0, 120)]
        [InlineData(30, 40, 72, 96)]
        public Task MoveUsesTypedLengthInThePointerDirection(double x, double y, double dx, double dy)
        {
            return OnUiThread(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                UcMoveCopyInputControl input = new();
                surface.SetDrawingInput(input);
                Window window = new() { Content = surface, Width = 800, Height = 600 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                canvas.DataModel.AddObjectToSelectedList(line);
                MoveCommand command = new(CommonEnums.ECommandType.Move, input);
                canvas.SetCommand(command);
                command.Execute(new UnitPoint(0, 0), CommandEnums.CommandSenderType.MouseDown);
                command.Execute(new UnitPoint(x, y), CommandEnums.CommandSenderType.MouseMove);
                Dispatcher.UIThread.RunJobs();
                _ = surface.CanvasD2D.Focus();
                input.FocusInput();
                TextBox length = input.FindControl<TextBox>("txtLength")!;
                Assert.True(length.IsFocused);
                length.SelectAll();
                window.KeyTextInput("120");
                Dispatcher.UIThread.RunJobs();
                int redraws = 0;
                canvas.OnCanvasInvalidated += (_, _) => redraws++;
                command.Execute(new UnitPoint(x, y), CommandEnums.KeySenderType.KeyDown, Key.Enter);
                Assert.True(redraws > 0);
                Assert.Equal(dx, line.LineParam.StartPoint.X, 6);
                Assert.Equal(dy, line.LineParam.StartPoint.Y, 6);
                Assert.Equal(100 + dx, line.LineParam.EndPoint.X, 6);
                Assert.Equal(dy, line.LineParam.EndPoint.Y, 6);
                window.Close();
            });
        }

        /// <summary>A typed value used to hold the spline and arc end where it was, because the other value never read the pointer.</summary>
        [Theory]
        [InlineData(false, "txtLength", "120", 0, 120)]
        [InlineData(true, "txtLength", "120", 0, 120)]
        [InlineData(false, "txtAngle", "0", 60, 0)]
        [InlineData(true, "txtAngle", "0", 60, 0)]
        public Task SplineAndArcEndsFollowThePointerWithATypedValue(bool arc, string field, string typed, double x, double y)
        {
            return OnUiThread(() =>
            {
                UcDrawingInputControlBase input = arc
                    ? new UcDrawArc2InputControl(CommandEnums.CommandStatusExtended.Step2)
                    : new UcEditSplineInputControl(CommandEnums.CommandStatusExtended.Step2);
                Window window = new() { Content = input, Width = 800, Height = 600 };
                window.Show();
                UnitPoint origin = new(0, 0);
                IDrawObject preview = arc
                    ? Arc3Tool.GetArc(new Arc3Parameter(CommonEnums.EArc3Type.kArc3P132, origin, origin, origin))
                    : LineTool.GetLine(new LineParameter(origin, new UnitPoint(30, 0)));
                input.OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended.Step2, origin, preview);
                _ = input.GetMousePoint(CommandEnums.CommandStatusExtended.Step2, new UnitPoint(30, 0), preview);
                Dispatcher.UIThread.RunJobs();
                TextBox box = input.FindControl<TextBox>(field)!;
                Assert.True(box.Focus());
                box.SelectAll();
                window.KeyTextInput(typed);
                Dispatcher.UIThread.RunJobs();

                UnitPoint end = input.GetMousePoint(CommandEnums.CommandStatusExtended.Step2, new UnitPoint(0, 60), preview);

                Assert.Equal(x, end.X, 6);
                Assert.Equal(y, end.Y, 6);
                window.Close();
            });
        }

        private static async Task OnUiThread(Action test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                test();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
