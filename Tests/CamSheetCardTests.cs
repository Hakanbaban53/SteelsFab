using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Controls;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Desktop.Windows;
using Xunit;
using DrawingSize = SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CamSheetCardTests
    {
        [Fact]
        public async Task TouchSheetCardSelectsOnTapAndStepsItsCopies()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CamSheetStrip strip = new();
                UcSheetInfo first = new() { SheetSize = new DrawingSize(3000, 1500), IsSelected = true };
                UcSheetInfo second = new() { SheetSize = new DrawingSize(2000, 1000) };
                strip.SheetCards.Children.AddRange([first, second]);
                strip.SetLayout(390, touch: true);
                strip.ShowTitles();
                Window host = new() { Width = 390, Height = 500, Content = strip };
                DialogHelper.ApplyThemeResources(host);
                host.Show();
                try
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                    CountStepper copies = first.GetVisualDescendants().OfType<CountStepper>().Single();
                    Assert.True(copies.IsEffectivelyVisible);
                    Assert.False(second.GetVisualDescendants().OfType<CountStepper>().Single().IsEffectivelyVisible);
                    Assert.True(second.Bounds.Height < first.Bounds.Height);
                    Assert.All(first.GetVisualDescendants().OfType<Button>().Where(button => button.IsEffectivelyVisible),
                        button => Assert.True(button.Bounds.Width >= 44 && button.Bounds.Height >= 44));

                    int selections = 0;
                    second.SheetSelected += (_, _) => selections++;
                    // Hit testing works on the last rendered frame.
                    AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                    Point name = second.TranslatePoint(new Point(200, 30), host)!.Value;
                    host.MouseDown(name, MouseButton.Left);
                    Assert.Equal(0, selections);
                    host.MouseUp(name, MouseButton.Left);
                    Assert.Equal(1, selections);

                    int changes = 0;
                    first.SheetRepeatCountChanged += _ => changes++;
                    Button[] steps = [.. copies.GetVisualDescendants().OfType<RepeatButton>()];
                    Assert.False(steps[0].IsEnabled);
                    steps[1].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(2, first.SheetRepeatCount);
                    steps[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(1, first.SheetRepeatCount);
                    Assert.Equal(2, changes);

                    TextBox field = copies.GetVisualDescendants().OfType<TextBox>().Single();
                    field.Text = "12";
                    Assert.Equal(12, first.SheetRepeatCount);
                    field.Text = string.Empty;
                    Assert.Equal(12, first.SheetRepeatCount);
                    field.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
                    Assert.Equal(12.ToString(CultureInfo.CurrentCulture), field.Text);
                }
                finally
                {
                    host.Close();
                    // The compositor is shared, so nothing drawn here may be left for the thread of the next test.
                    Dispatcher.UIThread.RunJobs();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
