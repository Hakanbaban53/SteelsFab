using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class KeyboardAdornerTests
    {
        private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        [Theory]
        [InlineData(Key.R, "btnRectangle")]
        [InlineData(Key.O, "btnCircle")]
        [InlineData(Key.L, "btnLine")]
        [InlineData(Key.X, "btnTrim")]
        public Task AShortcutUsesTheSameCheckedStateAndCancellationAsAClick(Key key, string name)
        {
            return OnWorkspace((workspace, canvas) =>
            {
                MainWindowTopTools tools = Field<MainWindowTopTools>(workspace, "topTools");
                CommandToolButton button = Field<CommandToolButton>(tools, name);
                _ = typeof(MainWorkspace).GetMethod("StartToolByKey", Hidden)!.Invoke(workspace, [key]);
                Assert.True(button.IsChecked);
                Assert.True(canvas.CurrentCommand.CanCancelExecution);

                // Pressing the already-active tool follows the click's cancellation path too.
                _ = typeof(MainWorkspace).GetMethod("StartToolByKey", Hidden)!.Invoke(workspace, [key]);
                Assert.False(button.IsChecked);
                _ = Assert.IsType<NoneCommand>(canvas.CurrentCommand);
            });
        }

        [Theory]
        [InlineData(Key.LeftCtrl)]
        [InlineData(Key.RightCtrl)]
        public Task ReleasingControlClearsCrosshairsWithoutAPointerMove(Key key)
        {
            return OnWorkspace((workspace, canvas) =>
            {
                CadCanvasControl surface = Field<CadCanvasControl>(workspace, "cadCanvasDx");
                canvas.ConfigurationSettings.IsCrossHairLinesVisible = true;
                // Start a tool so a value editor is present: modifier keys must still reach the canvas.
                _ = typeof(MainWorkspace).GetMethod("StartToolByKey", Hidden)!.Invoke(workspace, [Key.L]);
                KeyEventArgs down = new() { Key = key, KeyModifiers = KeyModifiers.None, Source = surface.CanvasD2D };
                _ = typeof(MainWorkspace).GetMethod("HandleWorkspaceKeyDown", Hidden)!.Invoke(workspace, [surface, down]);
                Assert.Equal(KeyModifiers.Control, surface.CanvasD2D.InputModifiers);
                Assert.NotEmpty(canvas.DataModel.CrossHairLinesLayer.Objects);

                KeyEventArgs up = new() { Key = key, KeyModifiers = KeyModifiers.Control, Source = surface.CanvasD2D };
                _ = typeof(MainWorkspace).GetMethod("HandleWorkspaceKeyUp", Hidden)!.Invoke(workspace, [surface, up]);
                Assert.Equal(KeyModifiers.None, surface.CanvasD2D.InputModifiers);
                Assert.Empty(canvas.DataModel.CrossHairLinesLayer.Objects);
            });
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task EndingALineChainReplacesTheDrawingHintImmediately(bool complete)
        {
            return OnWorkspace((workspace, canvas) =>
            {
                string status = string.Empty;
                canvas.OperationStatus = text => status = text;
                SelectCommand selection = new();
                canvas.SetCommand(selection);
                selection.ShowCommandStatus();
                string selectionHint = status;
                Assert.NotEmpty(selectionHint);

                _ = typeof(MainWorkspace).GetMethod("StartToolByKey", Hidden)!.Invoke(workspace, [Key.L]);
                canvas.MousePoint = new UnitPoint(10, 10);
                canvas.CurrentCommand.Execute(canvas.MousePoint, CommandEnums.CommandSenderType.MouseDown);
                canvas.MousePoint = new UnitPoint(110, 60);
                canvas.CurrentCommand.Execute(canvas.MousePoint, CommandEnums.CommandSenderType.MouseDown);
                Assert.NotEqual(selectionHint, status);
                if (complete)
                {
                    canvas.CurrentCommand.Complete();
                }
                else
                {
                    _ = canvas.HandleDrawingKeyDown(Key.Enter, KeyModifiers.None);
                }
                _ = Assert.IsType<SelectCommand>(canvas.CurrentCommand);
                Assert.Equal(selectionHint, status);
                _ = Assert.Single(canvas.DataModel.ActiveDrawingObjects);
            });
        }

        private static T Field<T>(object target, string name)
        {
            return (T)target.GetType().GetField(name, Hidden)!.GetValue(target)!;
        }

        private static async Task OnWorkspace(Action<MainWorkspace, CadCanvas> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                ProtoBufInitializer.Init();
                MainWindow window = new();
                MainWorkspace workspace = Field<MainWorkspace>(window, "workspace");
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                Dispatcher.UIThread.RunJobs();
                CadCanvas canvas = Field<CadCanvas>(workspace, "cadCanvas");
                try
                {
                    test(workspace, canvas);
                }
                finally
                {
                    canvas.DataModel.UndoRedoBuffer.Dirty = false;
                    window.Close();
                    Dispatcher.UIThread.RunJobs();
                }
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
