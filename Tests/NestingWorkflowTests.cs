using System;
using System.Collections.Generic;
using SteelsFab.CadCam.CAM.Commands;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class NestingWorkflowTests
    {
        private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        [Theory]
        [InlineData(100, 3, false)]
        [InlineData(400, 0, true)]
        public async Task QuickFitAutoNestingPlacesPartsOrSaysWhyItCannot(double side, int placed, bool warns)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", Hidden)!.GetValue(window)!;
                // The startup tip is modal and would hold the test.
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", Hidden)!.GetValue(workspace)!;
                canvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.CAM);
                canvas.ConfigurationSettings.SheetWidth = 500;
                canvas.ConfigurationSettings.SheetHeight = 300;

                CAMShapeTool part = new([.. Square(side)]) { Data = Path.Combine(Path.GetTempPath(), "part.dxf") };
                AddPart parts = new(canvas, [])
                {
                    NestingType = CommonEnums.NestingAlgorithm.QuickFitAutoNesting,
                    LstCAMShapes = [.. Enumerable.Range(0, 3).Select(_ => (CAMShapeTool)part.Clone())]
                };
                parts.NestingShapeGroupList.Add(new(part, 3));
                _ = typeof(MainWorkspace).GetMethod("NestAddedParts", Hidden)!.Invoke(workspace, [parts]);
                object statusBar = typeof(MainWorkspace).GetField("drawingStatusBar", Hidden)!.GetValue(workspace)!;
                TextBlock status = (TextBlock)statusBar.GetType().GetField("lblOperationStatus", Hidden)!.GetValue(statusBar)!;
                string outcome = CommonFunction.GetUIMessage(warns ? "SHAPE_OUT_OF_SHEET" : "NESTING_COMPLETED").Trim();
                for (int attempt = 0; attempt < 200 && status.Text != outcome; attempt++)
                {
                    await Task.Delay(50, TestContext.Current.CancellationToken).ConfigureAwait(true);
                    Dispatcher.UIThread.RunJobs();
                }

                Assert.Equal(outcome, status.Text);
                Assert.Equal(placed, canvas.GetCurrentCamShapes().Count);
                Assert.Equal(warns, window.OwnedWindows.OfType<MessageBoxWindow>().Any());
                foreach (Window dialog in window.OwnedWindows.ToArray())
                {
                    dialog.Close();
                }

                // Closing with unsaved work would ask whether to save it.
                typeof(MainWorkspace).GetField("camWorkspaceChanged", Hidden)!.SetValue(workspace, false);
                canvas.DataModel.UndoRedoBuffer.Dirty = false;
                window.Close();
                Dispatcher.UIThread.RunJobs();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public async Task ApplicationMenuKeepsItsCornerOnEveryWidthAndTab()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                MainWindowRibbon ribbon = new(() => { });
                Window window = new() { Content = ribbon };
                window.Show();
                double[] widths = [1500, 900, 420];
                Button menu = ribbon.AppMenuButton;
                foreach (double width in widths)
                {
                    window.Width = width;
                    ribbon.SetCompact(width < 1000);
                    for (int tab = 0; tab < 3; tab++)
                    {
                        ribbon.SelectedTabIndex = tab;
                        Dispatcher.UIThread.RunJobs();
                        window.UpdateLayout();
                        Assert.Equal(width, window.ClientSize.Width);
                        Assert.True(menu.IsEffectivelyVisible);
                        Assert.Equal(width, menu.TranslatePoint(new Point(menu.Bounds.Width, 0), window)!.Value.X, 0);
                    }
                }

                window.Close();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public async Task TabRowLeavesRoomForWindowButtonsOnlyWhenItIsTheTitleBar()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                MainWindowRibbon ribbon = new(() => { });
                Window window = new() { Content = ribbon, Width = 420, Title = "part.NEST" };
                window.Show();
                Thickness Room()
                {
                    Dispatcher.UIThread.RunJobs();
                    window.UpdateLayout();
                    double left = ribbon.ModeTabs.TranslatePoint(default, window)!.Value.X;
                    double right = ribbon.AppMenuButton.TranslatePoint(new Point(ribbon.AppMenuButton.Bounds.Width, 0), window)!.Value.X;
                    return new Thickness(left, 0, 420 - right, 0);
                }

                // Android hosts the workspace without a window, so nothing ever asks for a title bar there.
                Assert.Equal(default, Room());
                Assert.False(ribbon.DocumentTitle.IsVisible);
                ribbon.SetTitleBar(true);
                Assert.Equal(OperatingSystem.IsMacOS() ? new Thickness(78, 0, 0, 0) : new Thickness(0, 0, 135, 0), Room());
                Assert.True(ribbon.DocumentTitle.IsVisible);
                ribbon.SetTitleBar(false);
                Assert.Equal(default, Room());
                Assert.False(ribbon.DocumentTitle.IsVisible);
                window.Close();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public async Task ChangingWorkspaceTabKeepsTheOpenSheetSize()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", Hidden)!.GetValue(window)!;
                // The startup tip is modal and would hold the test.
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", Hidden)!.GetValue(workspace)!;
                MainWindowRibbon ribbon = (MainWindowRibbon)typeof(MainWorkspace).GetField("ribbonMain", Hidden)!.GetValue(workspace)!;
                ribbon.SelectedTabIndex = 1;
                canvas.SelectedPanel!.SheetSize = new(500, 300);

                ribbon.SelectedTabIndex = 0;
                ribbon.SelectedTabIndex = 1;

                Assert.Equal(500, canvas.ConfigurationSettings.SheetWidth);
                Assert.Equal(300, canvas.ConfigurationSettings.SheetHeight);

                // Later tests share the application mode and the remembered tab.
                ribbon.SelectedTabIndex = 0;

                // Closing with unsaved work would ask whether to save it.
                typeof(MainWorkspace).GetField("camWorkspaceChanged", Hidden)!.SetValue(workspace, false);
                canvas.DataModel.UndoRedoBuffer.Dirty = false;
                window.Close();
                return Task.FromResult(true);
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task SavingANestingLeavesNoEmptyCardOverTheSheet(bool saved)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", Hidden)!.GetValue(window)!;
                // The startup tip is modal and would hold the test.
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", Hidden)!.GetValue(workspace)!;
                MainWindowRibbon ribbon = (MainWindowRibbon)typeof(MainWorkspace).GetField("ribbonMain", Hidden)!.GetValue(workspace)!;
                ribbon.SelectedTabIndex = 1;
                CamCanvasOverlay overlay = (CamCanvasOverlay)typeof(MainWorkspace).GetField("camOverlay", Hidden)!.GetValue(workspace)!;
                string? name = null;
                SaveCamFileCommand command = new(CommonEnums.EApplicationMode.CAM)
                {
                    Destination = ("sheet" + FileManager.GetFileExtension(CommonEnums.FileExtension.CCA), CommonEnums.FileExtension.CCA),
                    SaveNesting = nesting =>
                    {
                        name = nesting;
                        return saved;
                    }
                };

                _ = typeof(MainWorkspace).GetMethod("SaveCam", Hidden)!.Invoke(workspace, [command]);
                Dispatcher.UIThread.RunJobs();

                Assert.Equal("sheet", name);
                Assert.Equal(saved, command.WorkspaceSaved);
                Assert.False(overlay.TouchTools.TaskCard.IsVisible);

                // Later tests share the application mode and the remembered tab.
                ribbon.SelectedTabIndex = 0;

                // Closing with unsaved work would ask whether to save it.
                typeof(MainWorkspace).GetField("camWorkspaceChanged", Hidden)!.SetValue(workspace, false);
                canvas.DataModel.UndoRedoBuffer.Dirty = false;
                window.Close();
                return Task.FromResult(true);
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Theory]
        [InlineData("ESSIPDF", "program.pdf", true)]
        [InlineData("ESSIPDF", "program.mpg", true)]
        [InlineData("ESSIPDF", "other.pdf", false)]
        [InlineData("ESSI", "program.pdf", false)]
        public async Task SavingAProgramAsksBeforeReplacingAnythingItWrites(string formatName, string existing, bool asks)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CommonEnums.FileExtension format = Enum.Parse<CommonEnums.FileExtension>(formatName);
                string folder = Directory.CreateTempSubdirectory("steelsfab-replace-").FullName;
                await File.WriteAllTextAsync(Path.Combine(folder, existing), "kept", TestContext.Current.CancellationToken).ConfigureAwait(true);
                CamCanvas canvas = new();
                canvas.Initialize();
                using SaveFileDialogWithPreview dialog = new(CommonEnums.EApplicationMode.CAM, format);
                typeof(SaveFileDialogWithPreview).GetProperty("SelectedFormat", Hidden)!.SetValue(dialog, format);
                dialog.SetConfirmedFilePath(Path.Combine(folder, "program.mpg"));
                int questions = 0;
                // Closing the question is the same as cancelling the save.
                using IDisposable answer = Window.WindowOpenedEvent.AddClassHandler<MessageBoxWindow>((question, _) =>
                {
                    questions++;
                    Dispatcher.UIThread.Post(question.Close);
                });
                try
                {
                    dialog.Show();
                    SaveCamFileCommand command = new(CommonEnums.EApplicationMode.CAM) { CurrentCanvas = canvas };
                    object? confirmed = typeof(SaveCamFileCommand).GetMethod("ConfirmSave", Hidden)!.Invoke(command, [dialog]);

                    Assert.Equal(!asks, confirmed);
                    Assert.Equal(asks ? 1 : 0, questions);
                    Assert.Equal("kept", await File.ReadAllTextAsync(Path.Combine(folder, existing), TestContext.Current.CancellationToken).ConfigureAwait(true));
                }
                finally
                {
                    dialog.Close();
                    Dispatcher.UIThread.RunJobs();
                    Directory.Delete(folder, recursive: true);
                }
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        /// <summary>
        /// The phone keeps the nesting in the sheet stock and writes the same sheets where the user chose; cancelling the
        /// choice saves nothing.
        /// </summary>
        [Theory]
        [InlineData("file")]
        [InlineData("folder")]
        [InlineData("cancel")]
        [InlineData("failure")]
        public async Task SavingANestingWithoutWindowsAsksWhereToWriteIt(string choice)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", Hidden)!.GetValue(window)!;
                // The startup tip is modal and would hold the test.
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", Hidden)!.GetValue(workspace)!;
                MainWindowRibbon ribbon = (MainWindowRibbon)typeof(MainWorkspace).GetField("ribbonMain", Hidden)!.GetValue(workspace)!;
                ribbon.SelectedTabIndex = 1;
                canvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.CAM);
                canvas.ConfigurationSettings.SheetWidth = 150;
                canvas.ConfigurationSettings.SheetHeight = 150;
                int sheets = choice == "folder" ? 2 : 1;
                // The phone shows its dialogs on a layer over the workspace.
                Control content = (Control)workspace.Content!;
                workspace.Content = null;
                workspace.Content = new Grid { Children = { content } };
                PropertyInfo count = typeof(MainWorkspace).GetProperty("CamSheetsCount", Hidden)!;
                for (int attempt = 0; attempt < 2 && (int)count.GetValue(workspace)! < sheets; attempt++)
                {
                    _ = typeof(MainWorkspace).GetMethod("LoadStockSheet", Hidden)!.Invoke(workspace, [null, 150d, 150d]);
                    Dispatcher.UIThread.RunJobs();
                }
                Assert.Equal(sheets, (int)count.GetValue(workspace)!);

                // The default stock folder is the desktop of whoever runs the tests.
                Configuration settings = Configuration.GetConfiguration();
                string previousStock = settings.SheetStockHoldingDirectoryPath;
                string stock = settings.SheetStockHoldingDirectoryPath = Directory.CreateTempSubdirectory("steelsfab-stock-").FullName;
                DirectoryInfo chosen = Directory.CreateTempSubdirectory("steelsfab-chosen-");
                StoragePicker storage = StoragePicker.Create(choice, chosen.FullName);
                FieldInfo provider = typeof(TopLevel).GetField("_storageProvider", Hidden)!;
                provider.SetValue(window, storage);
                List<string> shown = [];
                Action<string, string, CommonEnums.MessageBoxIcon>? present = DialogHelper.PresentInline;
                DialogHelper.PresentInline = (text, _, _) => shown.Add(text);
                try
                {
                    Task save = (Task)typeof(MainWorkspace).GetMethod("SaveCamWithStorage", Hidden)!
                        .Invoke(workspace, [CommonEnums.FileExtension.CCA, false])!;
                    bool told = false;
                    for (int attempt = 0; attempt < 400 && !save.IsCompleted; attempt++)
                    {
                        await Task.Delay(25, TestContext.Current.CancellationToken).ConfigureAwait(true);
                        Dispatcher.UIThread.RunJobs();
                        if (window.GetVisualDescendants().OfType<DialogMessage>().FirstOrDefault() is { } message)
                        {
                            told = true;
                            message.GetVisualDescendants().OfType<Button>().First(button => button.IsVisible)
                                .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        }
                    }
                    Assert.True(save.IsCompleted);
                    await save.ConfigureAwait(true);

                    string[] kept = Directory.GetFiles(stock);
                    string[] written = Directory.GetFiles(chosen.FullName);
                    bool cancelled = choice == "cancel";
                    Assert.Equal(!cancelled, told);
                    Assert.Empty(shown);
                    Assert.Equal(cancelled ? 0 : sheets, kept.Count(path => path.EndsWith(".ssh", StringComparison.Ordinal)));
                    Assert.Equal(cancelled || choice == "failure" ? 0 : sheets, written.Length);
                    byte[][] stocked = [.. kept.Where(NestFileActivation.IsNestFile).Select(File.ReadAllBytes)];
                    Assert.All(written, path =>
                    {
                        Assert.True(NestFileActivation.IsNestFile(path));
                        Assert.Contains(stocked, sheet => sheet.AsSpan().SequenceEqual(File.ReadAllBytes(path)));
                        Assert.NotNull(SheetHelper.LoadSheet(path));
                    });
                    Assert.True(((Control)typeof(MainWorkspace).GetField("workspace", Hidden)!.GetValue(workspace)!).IsEnabled);
                }
                finally
                {
                    DialogHelper.PresentInline = present;
                    settings.SheetStockHoldingDirectoryPath = previousStock;
                    Directory.Delete(stock, recursive: true);
                    chosen.Delete(recursive: true);

                    // Later tests share the application mode and the remembered tab.
                    ribbon.SelectedTabIndex = 0;

                    // Closing with unsaved work would ask whether to save it.
                    typeof(MainWorkspace).GetField("camWorkspaceChanged", Hidden)!.SetValue(workspace, false);
                    canvas.DataModel.UndoRedoBuffer.Dirty = false;
                    window.Close();
                }

                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public async Task RectangularCommonCutReplacesOnlyThePickedPart()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", Hidden)!.GetValue(window)!;
                // The startup tip is modal and would hold the test.
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", Hidden)!.GetValue(workspace)!;
                canvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.CAM);
                canvas.ConfigurationSettings.SheetWidth = 500;
                canvas.ConfigurationSettings.SheetHeight = 300;

                CAMShapeTool part = new([.. Square(100)]) { Data = Path.Combine(Path.GetTempPath(), "part.dxf") };
                AddPart parts = new(canvas, [])
                {
                    NestingType = CommonEnums.NestingAlgorithm.QuickFitAutoNesting,
                    LstCAMShapes = [.. Enumerable.Range(0, 3).Select(_ => (CAMShapeTool)part.Clone())]
                };
                parts.NestingShapeGroupList.Add(new(part, 3));
                _ = typeof(MainWorkspace).GetMethod("NestAddedParts", Hidden)!.Invoke(workspace, [parts]);
                // The shapes appear before the nesting ends, and closing while it runs asks a modal question.
                for (int attempt = 0; attempt < 1200 && (workspace.IsCamBusy || canvas.GetCurrentCamShapes().Count < 3); attempt++)
                {
                    await Task.Delay(50, TestContext.Current.CancellationToken).ConfigureAwait(true);
                    Dispatcher.UIThread.RunJobs();
                }

                Assert.False(workspace.IsCamBusy);

                foreach (CAMShapeTool shape in canvas.GetCurrentCamShapes())
                {
                    canvas.DataModel.AddObjectToSelectedList(shape);
                }

                canvas.PartsCollection.Add(new SinglePartInfo { Data = (string)part.Data!, TotalParts = 3, NestedParts = 3, RealPart = part });
                CAMShapeTool picked = (CAMShapeTool)canvas.DataModel.SelectedObjects.First();
                LineTool edge = picked.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.OfType<LineTool>().First();
                LineParameter line = (LineParameter)edge.ShapeParam;
                UnitPoint middle = new((line.StartPoint.XWhole + line.EndPoint.XWhole) / 2, (line.StartPoint.YWhole + line.EndPoint.YWhole) / 2);
                RectangularCommonCutCommand command = new() { CurrentCanvas = canvas };
                command.Execute();
                command.Execute(middle, CommandEnums.CommandSenderType.MouseUp);

                List<CAMShapeTool> remaining = canvas.GetCurrentCamShapes();
                Assert.Equal(2, remaining.Count);
                Assert.DoesNotContain(remaining, shape => shape.UniqueID == picked.UniqueID);
                Assert.Equal(2, canvas.PartsCollection.Single().NestedParts);

                foreach (Window dialog in window.OwnedWindows.ToArray())
                {
                    dialog.Close();
                }

                // Closing with unsaved work would ask whether to save it.
                typeof(MainWorkspace).GetField("camWorkspaceChanged", Hidden)!.SetValue(workspace, false);
                canvas.DataModel.UndoRedoBuffer.Dirty = false;
                window.Close();
                Dispatcher.UIThread.RunJobs();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static IDrawObject[] Square(double side)
        {
            UnitPoint[] corners = [new(0, 0), new(side, 0), new(side, side), new(0, side)];
            return [.. corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])))];
        }
    }
}
