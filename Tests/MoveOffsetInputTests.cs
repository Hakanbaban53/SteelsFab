using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class MoveOffsetInputTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task AClickReturnsFocusToMoveLengthButADragDoesNotStealIt(bool drag)
        {
            return OnUiThread(() =>
            {
                const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                ProtoBufInitializer.Init();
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
                    UcMoveCopyInputControl input = new();
                    surface.SetDrawingInput(input);
                    typeof(MainWorkspace).GetField("ucDrawingInputControlBase", hidden)!.SetValue(workspace, input);
                    canvas.SetCommand(new MoveCommand(CommonEnums.ECommandType.Move, input) { CommitsOnRelease = drag });
                    input.OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended.Step2, new UnitPoint(0, 0), null);
                    Dispatcher.UIThread.RunJobs();
                    _ = surface.CanvasD2D.Focus();

                    _ = typeof(MainWorkspace).GetMethod("ReturnToDrawingInput", hidden)!.Invoke(workspace, null);

                    Assert.Equal(!drag, input.FindControl<TextBox>("txtLength")!.IsFocused);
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

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public Task OffsetDialogFocusesDistanceAndEnterAcceptsWithoutChangingKeepOriginal(bool keepOriginal)
        {
            return OnUiThread(() =>
            {
                OffsetShapeCadParam settings = new() { KeepOriginalShape = keepOriginal };
                PropertyGridForm form = new(CommonEnums.PropertyGridUserControlType.OffsetCAD, settings, false);
                Window window = new() { Content = form };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                TextBox distance = Assert.Single(form.GetVisualDescendants(),
                    item => item is TextBox { Name: "txtOffsetBy" }) as TextBox ?? throw new InvalidOperationException();
                Assert.True(distance.IsFocused);
                foreach (char digit in "20")
                {
                    window.KeyTextInput(digit.ToString());
                    Dispatcher.UIThread.RunJobs();
                }
                window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
                window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
                Dispatcher.UIThread.RunJobs();
                Assert.True(form.Accepted);
                Assert.Equal(20, settings.OffsetBy);
                Assert.Equal(keepOriginal, settings.KeepOriginalShape);
                window.Close();
            });
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task OffsetStartedBeforeSelectionOpensSettingsOnTheFirstShapeClick(bool closed)
        {
            return OnUiThread(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                IDrawObject shape = closed
                    ? RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), 100, 50))
                    : LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, shape);
                bool presented = false;
                canvas.PresentPropertyGrid = _ =>
                {
                    presented = true;
                    return Task.CompletedTask;
                };
                OffsetCadCommand command = new();
                canvas.SetCommand(command);
                command.Execute();
                Assert.Same(command, canvas.CurrentCommand);
                command.Execute(new UnitPoint(50, 0), [shape], CommandEnums.CommandSenderType.MouseUp);
                Assert.True(presented);
                _ = Assert.Single(canvas.DataModel.ActiveDrawingObjects);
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
