using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Controls.RulerControl;
using SteelsFab.CadCam.CAM.Canvases;
using Avalonia.Media;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadPhonePanelTests
    {
        [Theory]
        [InlineData(320)]
        [InlineData(412)]
        public Task PhoneShowsAllValuesOfAHoleSideBySide(int width)
        {
            return OnPhone(width, (canvas, _, host, window) =>
            {
                host.CadDrawer.Open();
                window.UpdateLayout();
                Assert.Equal(["inspectorAcross", "inspectorBottom", "inspectorDiameter", "inspectorDown", "inspectorLeft", "inspectorRight", "inspectorTop", "inspectorX", "inspectorY"],
                    VisibleBoxes(window).Union(["inspectorAcross", "inspectorDown"]).Order(StringComparer.Ordinal));
                TextBox left = Box(window, "inspectorLeft");
                Assert.True(left.Bounds.Width > 60);
                Assert.Equal(Box(window, "inspectorBottom").TranslatePoint(default, window)!.Value.Y, left.TranslatePoint(default, window)!.Value.Y);
                CadInspectorTests.Enter(window, left, "40");
                Assert.Equal(40, ((CircleParameter)canvas.DataModel.SelectedObjects.Single().ShapeParam).CenterPoint.X, 6);
                Assert.True(canvas.DataModel.DoUndo(canvas));
                Assert.Equal(30, ((CircleParameter)canvas.DataModel.SelectedObjects.Single().ShapeParam).CenterPoint.X, 6);
            });
        }

        [Fact]
        public Task DrawerStandsBelowTheRulerAndOpensAndClosesByItsHandle()
        {
            return OnPhone(412, (_, surface, host, window) =>
            {
                CadDrawer drawer = host.CadDrawer;
                Assert.False(drawer.IsOpen);
                Assert.False(host.StatusBar.IsVisible);
                Assert.True(host.CadTouchTools.IsVisible);
                double closed = drawer.Bounds.Height;
                double drawing = surface.Bounds.Height;

                Tap(window, drawer.DrawerHandle);
                Assert.True(drawer.IsOpen);
                Assert.True(drawer.Bounds.Height > closed + 100);
                // The drawing gives way instead of being covered, and its ruler stays in sight.
                Assert.Equal(drawing - (drawer.Bounds.Height - closed), surface.Bounds.Height, 1.0);
                double ruler = host.HorizontalRuler.TranslatePoint(new Point(0, host.HorizontalRuler.Bounds.Height), window)!.Value.Y;
                Assert.True(ruler <= drawer.TranslatePoint(default, window)!.Value.Y);

                Tap(window, drawer.DrawerHandle);
                Assert.False(drawer.IsOpen);
                Assert.Equal(drawing, surface.Bounds.Height, 1.0);
            });
        }

        [Fact]
        public Task AToolBringsItsValuesUpAndTakesThemDownAgain()
        {
            return OnPhone(412, (canvas, surface, host, window) =>
            {
                OffsetCadCommand offset = new();
                canvas.SetCommand(offset);
                offset.Execute();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                Assert.True(host.CadDrawer.IsOpen);
                Assert.False(surface.FindControl<Border>("toolFrame")!.IsVisible);
                // Other tool tests deliberately save replacement mode. This case adds a copy.
                window.GetVisualDescendants().OfType<CheckBox>().Single(control => control.Name == "toolKeepOriginal").IsChecked = true;
                CadInspectorTests.Enter(window, Box(window, "toolDistance"), "10");
                Assert.Equal(3, canvas.DataModel.ActiveDrawingObjects.Count);

                canvas.SetCommand(new SelectCommand());
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                Assert.False(host.CadDrawer.IsOpen);
            });
        }

        [Fact]
        public Task PanelNamesTheSelectionForTheTaskCard()
        {
            return OnPhone(412, (canvas, surface, _, _) =>
            {
                Assert.Contains("20", surface.SidePanel.Selection!.Value.Size, StringComparison.Ordinal);
                canvas.DeselectShapes();
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                Assert.Null(surface.SidePanel.Selection);
            });
        }

        [Fact]
        public async Task CadCardOffersValuesAndTracking()
        {
            await CadToolTests.Run(() =>
            {
                CanvasTouchTools tools = new();
                tools.UseForCad();
                Window window = new() { Content = tools, Width = 360, Height = 300 };
                window.Show();
                tools.ShowSelection(new TouchSelection("Circle", "Ø 20", CanCopy: true));
                window.UpdateLayout();
                Assert.True(tools.ValuesButton.IsVisible);
                Assert.True(tools.TrackingToggle.IsVisible);
                Assert.False(tools.RapidToggle.IsVisible);
                Assert.True(tools.SelectionBar.IsVisible);
                Assert.True(tools.DeleteButton.TranslatePoint(new Point(tools.DeleteButton.Bounds.Width, 0), window)!.Value.X <= 360);

                // An open drawer leaves little room, so the step of a tool replaces the view modes.
                tools.IsCompact = true;
                tools.ShowSelection(null);
                Assert.True(tools.ModePill.IsVisible);
                tools.ShowCommands(null, canCancel: true, "Select offset side");
                Assert.False(tools.ModePill.IsVisible);
                window.Close();
            }).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(1200)]
        [InlineData(1000)]
        public Task TabletToolRowScrollsInsteadOfWrapping(int width)
        {
            return CadToolTests.Run(() =>
            {
                MainWindowTopTools tools = new();
                tools.ApplyLayout(false, false, width, 850);
                tools.SetMode(false);
                Window window = new() { Width = width, Height = 300, Content = tools };
                window.Show();
                window.UpdateLayout();
                ScrollViewer scroll = tools.FindControl<ScrollViewer>("CadRowScroll")!;
                Assert.True(scroll.Extent.Height <= 60, $"CAD tool row wrapped to {scroll.Extent.Height} px");
                Assert.NotNull(tools.FindControl<Decorator>("CadRowHost")!.Child);
                window.Close();
            });
        }

        [Fact]
        public Task UprightTabletKeepsItsMainToolsInOneStrip()
        {
            return CadToolTests.Run(() =>
            {
                MainWindowTopTools tools = new();
                tools.ApplyLayout(false, false, 800, 1200);
                tools.SetMode(false);
                Window window = new() { Width = 800, Height = 300, Content = tools };
                window.Show();
                window.UpdateLayout();
                Panel strip = tools.FindControl<Panel>("TopTouchStrip")!;
                Assert.True(strip.IsVisible);
                Assert.Null(tools.FindControl<Decorator>("CadRowHost")!.Child);
                Assert.True(strip.Bounds.Width <= 800);
                Assert.Contains(strip.Children, child => Avalonia.Automation.AutomationProperties.GetAutomationId(child) == "RectangleShortcut");
                Assert.Contains(strip.Children, child => Avalonia.Automation.AutomationProperties.GetAutomationId(child) == "TopAllToolsShortcut");
                window.Close();
            });
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task PhoneKeepsFilesAboveTheDrawingAndToolsBelowIt(bool cam)
        {
            return CadToolTests.Run(() =>
            {
                MainWindowSideTools side = new();
                MainWindowTopTools top = new()
                {
                    PhoneFileMenu = side.LeftFileActions,
                    PhoneToolsHost = side.PhoneMainTools,
                    PhoneFileCommands = [side.qabtnNew, side.qabtnSave],
                    PhoneJobCommands = [side.btnNewJob, side.qabtnSave]
                };
                top.CommandChosen += side.CloseMenus;
                bool trimmed = false;
                top.BindCommand(top.btnTrim, _ => trimmed = true);
                Window window = new() { Width = 412, Height = 850, Content = new StackPanel { Children = { top, side } } };
                window.Show();
                side.SetMode(cam, false);
                top.SetMode(cam);
                Lay(phone: true);

                Panel strip = top.FindControl<Panel>("TopTouchStrip")!;
                Assert.Equal([cam ? "new-job" : "new", "save", "open"], strip.Children.Cast<CommandToolButton>().Select(button => button.IconName));
                Assert.Contains(side.qabtnOpen, side.FileMenu.Children);

                CommandToolButton tools = side.BottomMore;
                tools.Flyout!.ShowAt(tools);
                Dispatcher.UIThread.RunJobs();
                Assert.True(top.TopFullTools.IsEffectivelyVisible);
                Assert.True((cam ? top.TopLeadMenu : top.btnTrim).IsEffectivelyVisible);
                Assert.True(side.qabtnMoveShape.IsEffectivelyVisible);
                // The bars have these.
                Assert.All([side.qabtnNew, side.btnNewJob, side.qabtnSave, side.LeftFileActions, top.btnLine, top.btnRectangle, top.btnCircle, top.btnAutoToolPah],
                    button => Assert.False(button.IsEffectivelyVisible));
                if (!cam)
                {
                    Assert.False(side.qabtnMark.IsEffectivelyVisible);
                    CommandToolButton[] row = [top.TopArc, top.TopShapes, top.TopText, top.btnStandardShapeLib];
                    _ = Assert.Single(row.Select(button => button.TranslatePoint(default, top.TopFullTools)!.Value.Y).Distinct());
                    top.btnTrim.InvokeClick();
                    Assert.True(trimmed);
                    Assert.False(tools.Flyout.IsOpen);
                }

                side.CloseMenus();
                Lay(phone: false);
                Panel rail = (Panel)side.qabtnSave.Parent!;
                Assert.Equal(rail.Children.IndexOf(side.qabtnSave) - 1, rail.Children.IndexOf(side.qabtnOpen));
                Assert.True(side.qabtnOpen.IsEffectivelyVisible);
                Assert.True(top.btnLine.IsVisible);
                Assert.DoesNotContain("tile", top.btnTrim.Classes);
                Assert.Null(side.PhoneMainTools.Content);
                window.Close();

                void Lay(bool phone)
                {
                    double width = phone ? 412 : 800;
                    window.Width = width;
                    side.ApplyLayout(false, phone, width, 850);
                    top.ApplyLayout(false, phone, width, 850);
                    window.UpdateLayout();
                    Dispatcher.UIThread.RunJobs();
                }
            });
        }

        [Fact]
        public Task WideTabletKeepsThePanelBesideTheDrawingWithTouchTools()
        {
            return OnPhone(412, (_, surface, host, window) =>
            {
                window.Width = 1100;
                host.PlaceCadPanel(true, 280, touch: true);
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                Assert.Same(host.CadSidePanel, host.CadDrawer.Parent);
                Assert.False(host.StatusBar.IsVisible);
                Assert.True(host.CadTouchTools.IsVisible);
                Assert.True(host.CadCoordinates.IsVisible);
                // The values are on screen already, and tall enough for a finger.
                Assert.False(host.CadTouchTools.HasValuesButton);
                Assert.True(Box(window, "inspectorDiameter").Bounds.Height >= 40);
                Assert.True(host.CadDrawer.Send.IsEffectivelyVisible);
                Assert.False(host.CadDrawer.DrawerHandle.IsVisible);
                Assert.True(surface.SidePanel.Bounds.Height > 400);
            });
        }

        [Fact]
        public Task WorkspaceKeepsPhoneInputFocusedAboveKeyboardAndReturnsThePanelToTheSide()
        {
            return OnPhone(412, (_, surface, host, window) =>
            {
                host.CadDrawer.Open();
                window.UpdateLayout();
                TextBox left = Box(window, "inspectorLeft");
                Assert.True(left.Focus());
                window.Height = 400;
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                Assert.True(left.IsFocused);
                Assert.Same(left, Box(window, "inspectorLeft"));
                Assert.Same(host.CadDrawer.Panel, surface.SidePanel);
                Assert.True(left.TranslatePoint(new Point(0, left.Bounds.Height), window)!.Value.Y <= 400);

                window.Width = 900;
                host.PlaceCadPanel(true, 240);
                window.UpdateLayout();
                Assert.False(surface.SidePanel.IsPhone);
                Assert.False(host.CadTouchTools.IsVisible);
                Assert.True(host.StatusBar.IsVisible);
                Assert.Same(host.CadSidePanel, host.CadDrawer.Parent);
                Assert.False(host.CadDrawer.Send.IsEffectivelyVisible);
                Assert.True(Box(window, "inspectorRight").IsEffectivelyVisible);
            });
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public Task EmptyDrawingKeepsItsOriginAtTheBottomUntilTheViewIsMoved(bool moved)
        {
            return CadToolTests.Run(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                Window window = new() { Content = surface, Width = 400, Height = 70 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                float before = surface.CanvasD2D.CanvasRenderTarget.Transform.M32;
                if (moved)
                {
                    surface.CanvasD2D.MoveView(new System.Numerics.Vector2(10, 5));
                }

                window.Height = 700;
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                float after = surface.CanvasD2D.CanvasRenderTarget.Transform.M32;
                Assert.Equal(moved ? before + 5 : before + 630, after, 1f);
                window.Close();
            });
        }

        private static void Tap(Window window, Control control)
        {
            Point at = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
            window.MouseDown(at, MouseButton.Left);
            window.MouseUp(at, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
        }

        private static string[] VisibleBoxes(Window window)
        {
            return [.. window.GetVisualDescendants().OfType<TextBox>().Where(box => box.IsEffectivelyVisible).Select(box => box.Name!)];
        }

        private static TextBox Box(Window window, string name)
        {
            return window.GetVisualDescendants().OfType<TextBox>().Single(box => box.Name == name);
        }

        private static async Task OnPhone(int width, Action<CadCanvas, CadCanvasControl, DrawingWorkspaceSurface, Window> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                IDrawObject plate = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), 300, 200));
                IDrawObject hole = CircleTool.GetCircle(new CircleParameter(new UnitPoint(30, 170), 10));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, plate);
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, hole);
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                DrawingWorkspaceSurface host = new();
                host.SetSurfaces(surface, new CamCanvasControl(),
                    new RulerControl(surface.CanvasD2D, RulerOrientation.orHorizontal, FontFamily.Default),
                    new RulerControl(surface.CanvasD2D, RulerOrientation.orVertical, FontFamily.Default));
                host.SetRulerSize(24);
                host.PlaceCadPanel(false, 240);
                Window window = new() { Content = host, Width = width, Height = 740 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                canvas.SetCommand(new SelectCommand());
                canvas.DataModel.AddObjectToSelectedList(hole);
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                test(canvas, surface, host, window);
                window.Close();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
