using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CamWorkspaceTests
    {
        private static async Task Run(Func<Task> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                await test().ConfigureAwait(true);
                // Shapes still waiting to be drawn would reach the next session, which has its own thread.
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Fact]
        public Task ExportAndSimulationDoNotOverlapInAnyLayout()
        {
            return Run(() =>
            {
                CamWorkspacePanel panel = new();
                Window host = new() { Width = 300, Height = 600, Content = panel };
                host.Show();
                try
                {
                    foreach ((bool side, bool phone) in new[] { (true, false), (false, false), (false, true), (true, false) })
                    {
                        panel.SetLayout(side, phone, 600);
                        host.UpdateLayout();
                        Button simulate = panel.FindControl<Button>("Simulate")!;
                        Assert.Equal(!phone, simulate.IsVisible);
                        Assert.Equal(!side, panel.FindControl<Control>("DrawerHandle")!.IsVisible);
                        if (simulate.IsVisible)
                        {
                            Assert.False(simulate.Bounds.Intersects(panel.Export.Bounds), $"side {side}");
                        }
                    }
                }
                finally
                {
                    host.Close();
                }

                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task OpenDrawerLeavesRoomForExportOnShortScreens()
        {
            return Run(() =>
            {
                CamWorkspacePanel panel = new() { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom };
                Window host = new() { Width = 800, Height = 290, Content = panel };
                host.Show();
                try
                {
                    panel.SetLayout(sidePanel: false, isPhone: false, 290);
                    panel.ShowParts();
                    host.UpdateLayout();
                    Assert.True(panel.FindControl<Control>("Body")!.IsVisible);
                    Assert.InRange(panel.DesiredSize.Height, 200, 290);
                    Rect export = new(panel.Export.TranslatePoint(default, host)!.Value, panel.Export.Bounds.Size);
                    Assert.True(export.Bottom <= 290, export.ToString());
                }
                finally
                {
                    host.Close();
                }

                return Task.CompletedTask;
            });
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public Task TouchLayoutsKeepUndoAndRedoInTheStrip(bool cam, bool phone)
        {
            return Run(() =>
            {
                MainWindowTopTools tools = new();
                CommandToolButton undo = new() { Header = "Undo", HeaderResourceKey = "LPB_Undo", IconName = "undo", IsEnabled = false };
                CommandToolButton redo = new() { Header = "Redo", HeaderResourceKey = "LPB_Redo", IconName = "redo" };
                int undone = 0;
                undo.Click += (_, _) => undone++;
                tools.History = [undo, redo];
                tools.SetMode(cam);
                tools.ApplyLayout(isDesktop: false, phone, 412, 850);

                CommandToolButton[] strip = [.. tools.FindControl<Panel>("TopTouchStrip")!.Children.Cast<CommandToolButton>()];
                Assert.Equal(["undo", "redo"], strip.Take(2).Select(button => button.IconName));
                Assert.False(strip[0].IsEnabled);
                undo.IsEnabled = true;
                Assert.True(strip[0].IsEnabled);
                strip[0].InvokeClick();
                Assert.Equal(1, undone);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task MarginPageStacksItsDrawingUnderTheFieldsOnPhones()
        {
            return Run(async () =>
            {
                SheetMarginSettings page = new();
                Window host = new() { Width = 360, Height = 640, Content = page };
                host.Show();
                try
                {
                    Control preview = page.FindControl<Control>("marginPreview")!;
                    Control fields = page.FindControl<Control>("txtSheetTopMargin")!;
                    host.UpdateLayout();
                    Assert.True(preview.Bounds.Width > 250, preview.Bounds.ToString());
                    Assert.True(preview.TranslatePoint(default, host)!.Value.Y > fields.TranslatePoint(default, host)!.Value.Y);

                    host.Width = 900;
                    await Task.Delay(100).ConfigureAwait(true);
                    Assert.True(preview.TranslatePoint(new Point(preview.Bounds.Width, 0), host)!.Value.X
                        <= fields.TranslatePoint(default, host)!.Value.X);
                }
                finally
                {
                    host.Close();
                }
            });
        }

        [Fact]
        public Task EmptyJobCoversTheCanvasToolsOnlyInCam()
        {
            return Run(() =>
            {
                DrawingWorkspaceSurface surface = new();
                surface.PlaceCamTools(new Border(), beside: true);
                surface.SetMode(isCam: true);
                Control tools = surface.FindControl<Control>("CamOverlay")!;
                Assert.True(tools.IsVisible);
                Assert.False(surface.EmptyJob.IsVisible);

                surface.ShowEmptyJob(empty: true, canAddSheet: false);
                Assert.True(surface.EmptyJob.IsVisible);
                Assert.False(tools.IsVisible);
                Assert.False(surface.EmptyJob.AddSheet.IsVisible);
                surface.ShowEmptyJob(empty: true, canAddSheet: true);
                Assert.True(surface.EmptyJob.AddSheet.IsVisible);

                surface.SetMode(isCam: false);
                Assert.False(surface.EmptyJob.IsVisible);
                surface.SetMode(isCam: true);
                surface.ShowEmptyJob(empty: false, canAddSheet: true);
                Assert.False(surface.EmptyJob.IsVisible);
                Assert.True(tools.IsVisible);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public void JoinedPartsNeedEnoughPiecesOfEveryPart()
        {
            SinglePartInfo plate = new() { TotalParts = 3 };
            SinglePartInfo ring = new() { TotalParts = 1 };
            Assert.True(PartPanelHelper.HasPiecesFor([new(plate, 3), new(ring, 1)], out bool excluded));
            Assert.False(excluded);
            Assert.False(PartPanelHelper.HasPiecesFor([new(plate, 3), new(ring, 2)], out excluded));
            Assert.False(excluded);

            ring.Exclude = true;
            Assert.False(PartPanelHelper.HasPiecesFor([new(plate, 3), new(ring, 1)], out excluded));
            Assert.True(excluded);
        }
    }
}
