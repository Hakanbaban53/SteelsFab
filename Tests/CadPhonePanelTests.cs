using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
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
        public Task PhoneLeadsWithDiameterLeftAndTopAndExpandsWithoutReplacingInputs(int width)
        {
            return OnPhone(width, (canvas, surface, window) =>
            {
                TextBox diameter = Box(window, "inspectorDiameter");
                TextBox left = Box(window, "inspectorLeft");
                TextBox top = Box(window, "inspectorTop");
                Assert.Equal(["inspectorDiameter", "inspectorLeft", "inspectorTop"], VisibleBoxes(window));
                Assert.Equal("20", diameter.Text);
                Assert.Equal("30", left.Text);
                Assert.Equal("30", top.Text);
                Assert.True(diameter.Bounds.Width > 60);
                CadInspectorTests.Enter(window, left, "40");
                Assert.Equal(40, ((CircleParameter)canvas.DataModel.SelectedObjects.Single().ShapeParam).CenterPoint.X, 6);

                _ = left.Focus();
                surface.SidePanel.IsExpanded = true;
                window.UpdateLayout();
                Assert.Same(left, Box(window, "inspectorLeft"));
                Assert.True(left.IsFocused);
                Assert.Contains("inspectorRight", VisibleBoxes(window));
                Assert.Contains("inspectorX", VisibleBoxes(window));
                Assert.True(Box(window, "inspectorRight").IsEffectivelyVisible);
                Assert.True(surface.SidePanel.Bounds.Width <= width);

                surface.SidePanel.IsExpanded = false;
                Assert.Equal(["inspectorDiameter", "inspectorLeft", "inspectorTop"], VisibleBoxes(window));
                _ = canvas.DataModel.DoUndo(canvas);
                Assert.Equal(30, ((CircleParameter)canvas.DataModel.SelectedObjects.Single().ShapeParam).CenterPoint.X, 6);
            });
        }

        [Fact]
        public Task GripCanBeTappedAndDraggedInBothDirections()
        {
            return OnPhone(412, (_, surface, window) =>
            {
                Button grip = window.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "cadSheetGrip");
                grip.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.True(surface.SidePanel.IsExpanded);
                window.UpdateLayout();
                Point at = grip.TranslatePoint(new Point(20, 14), window)!.Value;
                window.MouseDown(at, MouseButton.Left);
                window.MouseMove(at + new Vector(0, 60));
                window.MouseUp(at + new Vector(0, 60), MouseButton.Left);
                Assert.False(surface.SidePanel.IsExpanded);
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                at = grip.TranslatePoint(new Point(20, 14), window)!.Value;
                window.MouseDown(at, MouseButton.Left);
                window.MouseMove(at - new Vector(0, 60));
                window.MouseUp(at - new Vector(0, 60), MouseButton.Left);
                Assert.True(surface.SidePanel.IsExpanded);
            });
        }

        [Fact]
        public Task ToolValuesShareThePhoneSheetAndTheAvailableKeyboardViewport()
        {
            return OnPhone(412, (canvas, surface, window) =>
            {
                IDrawObject selected = canvas.DataModel.SelectedObjects.Single();
                OffsetCadCommand offset = new();
                canvas.SetCommand(offset);
                offset.Execute();
                Dispatcher.UIThread.RunJobs();
                Assert.NotNull(surface.SidePanel.Tool.Child);
                Assert.False(surface.FindControl<Border>("toolFrame")!.IsVisible);
                Assert.True(Box(window, "toolDistance").IsEffectivelyVisible);
                surface.SidePanel.FitPhoneHeight(220);
                window.Height = 300;
                window.UpdateLayout();
                ScrollViewer scroll = surface.SidePanel.GetVisualDescendants().OfType<ScrollViewer>().First();
                Assert.True(scroll.MaxHeight <= 156);
                CadInspectorTests.Enter(window, Box(window, "toolDistance"), "10");
                Assert.Contains(selected, canvas.DataModel.ActiveDrawingObjects);
                Assert.Equal(3, canvas.DataModel.ActiveDrawingObjects.Count);
            });
        }

        [Fact]
        public Task IdlePhoneShowsItsPartsAndASelectionActionKeepsTheExistingCommandRoute()
        {
            return OnPhone(412, (canvas, surface, window) =>
            {
                string? action = null;
                surface.SidePanel.SelectionAction += (_, key) => action = key;
                Button move = window.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "cadSheetLPB_MoveShape");
                move.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal("LPB_MoveShape", action);
                canvas.DeselectShapes();
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                Assert.Empty(VisibleBoxes(window));
                Assert.False(move.IsEffectivelyVisible);
                Assert.True(surface.SidePanel.IsVisible);
            });
        }

        [Theory]
        [InlineData(900)]
        [InlineData(690)]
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
        public Task WorkspaceKeepsPhoneInputFocusedAboveKeyboardAndReturnsThePanelToTheSide()
        {
            return OnPhone(412, (canvas, surface, window) =>
            {
                ((Grid)window.Content!).Children.Clear();
                DrawingWorkspaceSurface host = new();
                host.SetSurfaces(surface, new CamCanvasControl(),
                    new RulerControl(surface.CanvasD2D, RulerOrientation.orHorizontal, FontFamily.Default),
                    new RulerControl(surface.CanvasD2D, RulerOrientation.orVertical, FontFamily.Default));
                window.Content = host;
                host.PlaceCadPanel(false, 240);
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                TextBox left = Box(window, "inspectorLeft");
                _ = left.Focus();
                window.Height = 420;
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                Assert.True(left.IsFocused);
                Assert.Same(left, Box(window, "inspectorLeft"));
                Assert.Same(host.FindControl<Border>("CadBottomSheet"), surface.SidePanel.Parent);
                Assert.True(surface.SidePanel.Bounds.Height <= host.Bounds.Height);

                window.Width = 900;
                host.PlaceCadPanel(true, 240);
                window.UpdateLayout();
                Assert.False(surface.SidePanel.IsPhone);
                Assert.Same(host.FindControl<Border>("CadSidePanel"), surface.SidePanel.Parent);
                Assert.True(Box(window, "inspectorRight").IsEffectivelyVisible);
            });
        }

        private static string[] VisibleBoxes(Window window)
        {
            return [.. window.GetVisualDescendants().OfType<TextBox>().Where(box => box.IsEffectivelyVisible).Select(box => box.Name!)];
        }

        private static TextBox Box(Window window, string name)
        {
            return window.GetVisualDescendants().OfType<TextBox>().Single(box => box.Name == name);
        }

        private static async Task OnPhone(int width, Action<CadCanvas, CadCanvasControl, Window> test)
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
                surface.DockInspector(true, true);
                Grid root = new();
                root.Children.Add(surface);
                surface.SidePanel.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom;
                root.Children.Add(surface.SidePanel);
                Window window = new() { Content = root, Width = width, Height = 740 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                _ = window.CaptureRenderedFrame();
                canvas.SetCommand(new SelectCommand());
                canvas.DataModel.AddObjectToSelectedList(hole);
                canvas.DoInvalidate();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                test(canvas, surface, window);
                window.Close();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
