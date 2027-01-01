using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.Shared.Controls;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class AddPartCardTests
    {
        [Fact]
        public async Task TouchPartsAreCardsWithStepsAndRemoval()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                AddPart form = new() { IsAddPart = true };
                form.UseTouchLayout();
                form.StartPresentation();
                Window host = new() { Width = 390, Height = 700, Content = form };
                DialogHelper.ApplyThemeResources(host);
                host.Show();
                try
                {
                    Assert.False(form.FindControl<Button>("btnQuickNesting")!.IsEffectivelyVisible);
                    Assert.True(form.PrepareTransferredGeometry("first", Circle(30)));
                    Assert.True(form.PrepareTransferredGeometry("second", Circle(20), excluded: 2));
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

                    Assert.False(form.FindControl<DataGrid>("dgvShapeDetails")!.IsEffectivelyVisible);
                    Assert.True(form.FindControl<Button>("btnQuickNesting")!.IsEffectivelyVisible);
                    CountStepper[] counts = [.. form.GetVisualDescendants().OfType<CountStepper>()];
                    Assert.Equal(2, counts.Length);
                    Assert.All(counts, count => Assert.True(count.Bounds.Width > 0 && count.TranslatePoint(new(count.Bounds.Width, 0), host)!.Value.X < 390));

                    AddPartDataGrid first = form.SelectedShapes[0];
                    AddPartDataGrid second = form.SelectedShapes[1];
                    Assert.Null(first.ImportChanges);
                    Assert.Contains("2", second.ImportChanges, StringComparison.Ordinal);
                    CountStepper count = counts.Single(stepper => stepper.DataContext == first);
                    count.GetVisualDescendants().OfType<RepeatButton>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(2, first.Quantity);
                    count.GetVisualDescendants().OfType<TextBox>().Single().Text = "0";
                    Assert.Equal(2, first.Quantity);

                    string file = first.FilePath;
                    Assert.True(File.Exists(file));
                    form.GetVisualDescendants().OfType<Button>().Single(button => button.DataContext == first
                        && Avalonia.Automation.AutomationProperties.GetAutomationId(button) == "btnRemovePart")
                        .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Same(second, Assert.Single(form.SelectedShapes));
                    Assert.False(File.Exists(file));
                }
                finally
                {
                    host.Close();
                    await form.EndPresentation().ConfigureAwait(true);
                    // The compositor is shared, so nothing drawn here may be left for the thread of the next test.
                    Dispatcher.UIThread.RunJobs();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public async Task TheStartFolderListsItsDrawingsWithoutBeingReselected()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                string folder = Directory.CreateTempSubdirectory("steelsfab-start-folder-").FullName;
                await File.WriteAllTextAsync(Path.Combine(folder, "plate.dxf"), string.Empty, CancellationToken.None).ConfigureAwait(true);
                AddPart form = new() { IsAddPart = true };
                Configuration settings = Configuration.GetConfiguration();
                string previous = settings.OpenFileDialogFolderPath;
                UcDesktopFolderBrowser browser = form.FindControl<UcDesktopFolderBrowser>("wPFExplorerTree1")!;
                browser.SetSelectedFilePath(folder);
                browser.FileExplorer.BindFiles(string.Empty, string.Empty);
                settings.OpenFileDialogFolderPath = folder;
                Window host = new() { Width = 1000, Height = 700, Content = form };
                DialogHelper.ApplyThemeResources(host);
                try
                {
                    form.StartPresentation();
                    host.Show();
                    Dispatcher.UIThread.RunJobs();

                    ListBox files = browser.FileExplorer.FindControl<ListBox>("lstFiles")!;
                    Assert.Equal("plate.dxf", Assert.IsType<KeyValuePair<string, string>>(Assert.Single(files.Items)).Value);
                }
                finally
                {
                    settings.OpenFileDialogFolderPath = previous;
                    host.Close();
                    await form.EndPresentation().ConfigureAwait(true);
                    Dispatcher.UIThread.RunJobs();
                    Directory.Delete(folder, recursive: true);
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private static List<IDrawObject> Circle(double radius)
        {
            return [CircleTool.GetCircle(new CircleParameter(new UnitPoint(50, 50), radius))];
        }
    }
}
