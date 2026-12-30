using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Drawing and typing on a phone, whose keyboard and finger both cover the drawing.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class PhoneInputTests
    {
        private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

        [Fact]
        public Task ADrawingToolLeavesTheKeyboardClosedUntilAValueIsTapped()
        {
            return OnPhone(workspace =>
            {
                MainWindowTopTools tools = Field<MainWindowTopTools>(workspace, "topTools");
                CadCanvasControl surface = Field<CadCanvasControl>(workspace, "cadCanvasDx");
                Control input = Field<ContentControl>(surface, "drawingInputHost");
                TextBox[] Boxes()
                {
                    return [.. input.GetVisualDescendants().OfType<TextBox>().Where(box => box.IsEffectivelyVisible && box.IsEffectivelyEnabled)];
                }

                foreach (CommandToolButton tool in new[] { tools.btnRectangle, tools.btnCircle, tools.btnLine })
                {
                    tool.InvokeClick();
                    Settle();
                    Assert.NotEmpty(Boxes());
                    Assert.False(input.IsKeyboardFocusWithin);

                    // A point was placed on the drawing.
                    _ = typeof(CadCanvasControl).GetMethod("AfterClick", Hidden)!.Invoke(surface, null);
                    Settle();
                    Assert.False(input.IsKeyboardFocusWithin);
                }

                // Once a value is being typed, the next step may move on to the next box.
                _ = Boxes()[0].Focus();
                ScreenKeyboard.FocusField(input, Boxes()[^1]);
                Assert.True(Boxes()[^1].IsFocused);
            });
        }

        [Fact]
        public Task TheSpacingFieldStaysOpenWhenTheKeyboardTakesTheHeight()
        {
            return OnPhone(workspace =>
            {
                MainWindowRibbon ribbon = Field<MainWindowRibbon>(workspace, "ribbonMain");
                ribbon.SelectedTabIndex = 1;
                Settle();
                CamWorkspacePanel panel = Field<CamWorkspacePanel>(workspace, "camWorkspacePanel");
                CamCanvasOverlay overlay = Field<CamCanvasOverlay>(workspace, "camOverlay");
                panel.FindControl<RadioButton>("SegmentSettings")!.IsChecked = true;
                Settle();
                overlay.SpacingChip.Flyout!.ShowAt(overlay.SpacingChip);
                Settle();
                Assert.True(overlay.CamPartSpacing.Focus());

                Window window = (Window)TopLevel.GetTopLevel(workspace)!;
                window.Height = 540;
                Settle();

                Assert.True(overlay.SpacingChip.Flyout.IsOpen);
                Assert.True(overlay.CamPartSpacing.IsFocused);
                overlay.SpacingChip.Flyout.Hide();
                ribbon.SelectedTabIndex = 0;
            });
        }

        /// <summary>A tool started without a selection used to do nothing, because only the status bar said what it needs.</summary>
        [Fact]
        public Task AToolAsksForItsShapesAndGoesOnWithThem()
        {
            return OnPhone(workspace =>
            {
                CadCanvas canvas = Field<CadCanvas>(workspace, "cadCanvas");
                IDrawObject plate = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0, 0), 50, 50));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, plate);
                canvas.DeselectShapes();
                CanvasTouchTools card = Field<CanvasTouchTools>(workspace, "cadTouchTools");
                CommandToolButton explode = Field<MainWindowTopTools>(workspace, "topTools").btnExplode;

                explode.InvokeClick();
                Settle();
                Assert.True(canvas.IsMultiSelecting);
                Assert.Equal(explode.Header, card.TaskText.Text);
                Assert.False(card.ContinueButton.IsVisible);

                canvas.SelectAllShapes();
                _ = typeof(MainWorkspace).GetMethod("RefreshCadTouchTools", Hidden)!.Invoke(workspace, null);
                Assert.True(card.ContinueButton.IsVisible);
                Assert.False(card.SelectionBar.IsVisible);

                card.ContinueButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Settle();
                Assert.False(canvas.IsMultiSelecting);
                Assert.Equal(4, canvas.DataModel.ActiveDrawingObjects.Count);
            });
        }

        /// <summary>These steps end with Enter, which a phone without a focused field has no key for.</summary>
        [Fact]
        public Task APolygonGoesOnWithoutAKeyboard()
        {
            return OnPhone(workspace =>
            {
                CadCanvas canvas = Field<CadCanvas>(workspace, "cadCanvas");
                CanvasTouchTools card = Field<CanvasTouchTools>(workspace, "cadTouchTools");
                Field<MainWindowTopTools>(workspace, "topTools").btnPolygon.InvokeClick();
                Settle();
                _ = typeof(MainWorkspace).GetMethod("RefreshCadTouchTools", Hidden)!.Invoke(workspace, null);
                Assert.True(card.FinishButton.IsVisible);

                card.FinishButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Settle();
                Assert.Equal(CommandEnums.CommandStatusExtended.Step2, ((DrawCommand)canvas.CurrentCommand).CurrentCommandStatusExtended);
                Assert.False(card.FinishButton.IsVisible);
            });
        }

        [Fact]
        public Task APhoneListsTheCommandsOfItsBarsOnlyThere()
        {
            return OnPhone(workspace =>
            {
                MainWindowSideTools tools = Field<MainWindowSideTools>(workspace, "sideTools");
                Assert.False(tools.qabtnNew.IsVisible);
                Assert.False(tools.qabtnSave.IsVisible);
                Assert.False(tools.LeftHistoryGrid.IsVisible);
                // An upright tablet has undo and redo above the drawing too.
                TopLevel.GetTopLevel(workspace)!.Width = 800;
                Settle();
                Assert.True(tools.qabtnSave.IsVisible);
                Assert.False(tools.LeftHistoryGrid.IsVisible);
                TopLevel.GetTopLevel(workspace)!.Width = 1300;
                Settle();
                Assert.True(tools.qabtnNew.IsVisible);
                Assert.False(tools.btnNewJob.IsVisible);
                Assert.True(tools.qabtnSave.IsVisible);
                Assert.True(tools.LeftHistoryGrid.IsVisible);
            });
        }

        [Fact]
        public Task TheToolPathIsOfferedOnceOnAPhone()
        {
            return OnPhone(workspace =>
            {
                MainWindowTopTools tools = Field<MainWindowTopTools>(workspace, "topTools");
                Assert.False(tools.btnAutoToolPah.IsVisible);
                TopLevel.GetTopLevel(workspace)!.Width = 1300;
                Settle();
                Assert.True(tools.btnAutoToolPah.IsVisible);
            });
        }

        /// <summary>The enlarged view follows the finger, stays on the drawing and never lies under the values or the finger.</summary>
        [Theory]
        [InlineData(200, 400)]
        [InlineData(5, 400)]
        [InlineData(395, 400)]
        [InlineData(200, 60)]
        [InlineData(20, 60)]
        [InlineData(390, 5)]
        [InlineData(200, 590)]
        public void TheEnlargedViewStaysClearOfTheFingerAndTheValues(double x, double y)
        {
            const double radius = DrawingCanvasSurface.LoupeRadius;
            const double values = 50;
            Point center = DrawingCanvasSurface.PlaceLoupe(new Point(x, y), new Size(400, 600), values);

            Assert.True(Point.Distance(center, new Point(x, y)) >= radius + 20);
            Assert.InRange(center.X, radius, 400 - radius);
            Assert.InRange(center.Y, values + radius, 600 - radius);
        }

        private static void Settle()
        {
            Dispatcher.UIThread.RunJobs();
        }

        private static T Field<T>(object target, string name)
        {
            return (T)target.GetType().GetField(name, Hidden)!.GetValue(target)!;
        }

        private static Task OnPhone(Action<MainWorkspace> test)
        {
            return CadToolTests.Run(() =>
            {
                ProtoBufInitializer.Init();
                bool opens = ScreenKeyboard.OpensOnFocus;
                ScreenKeyboard.OpensOnFocus = true;
                MainWindow window = new();
                MainWorkspace workspace = Field<MainWorkspace>(window, "workspace");
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                // The markers of a drawing are shared between windows, and each test window has a thread of its own.
                Field<CadCanvasControl>(workspace, "cadCanvasDx").CanvasD2D.IsVisible = false;
                Field<CamCanvasControl>(workspace, "camCanvasDx").CanvasD2D.IsVisible = false;
                window.MinWidth = window.MinHeight = 0;
                window.Width = 412;
                window.Height = 880;
                window.Show();
                Settle();
                // An earlier test may have left the application in CAM.
                Field<MainWindowRibbon>(workspace, "ribbonMain").SelectedTabIndex = 0;
                Settle();
                CommonCanvas[] canvases = [Field<CadCanvas>(workspace, "cadCanvas"), Field<CamCanvas>(workspace, "camCanvas")];
                try
                {
                    test(workspace);
                }
                finally
                {
                    ScreenKeyboard.OpensOnFocus = opens;
                    typeof(MainWorkspace).GetField("camWorkspaceChanged", Hidden)!.SetValue(workspace, false);
                    foreach (CommonCanvas canvas in canvases)
                    {
                        canvas.DataModel.UndoRedoBuffer.Dirty = false;
                    }

                    window.Close();
                    Settle();
                }
            });
        }
    }
}
