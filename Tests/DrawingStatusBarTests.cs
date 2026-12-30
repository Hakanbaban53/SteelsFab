using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class DrawingStatusBarTests
    {
        [Fact]
        public async Task StatusBarItemsShareOneCenterLineAndButtonSize()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                DrawingStatusBar bar = new();
                bar.SetCoordinates("389.296", "-202.346", "mm");
                bar.SetOperationStatus("Select reference point");
                bar.SetCommandCancellation(true);
                bar.SetRepeatAction("Repeat", () => { });
                Window host = new() { Content = bar, Width = 1000, SizeToContent = SizeToContent.Height };
                host.Show();
                try
                {
                    host.UpdateLayout();
                    Control[] items = [bar.lblCanvasCordX, bar.lblCanvasCordY, bar.CanvasCoordinateUnit, bar.snapMode, bar.orthogonalMode,
                        bar.trackingMode, bar.lblOperationStatus, bar.btnRepeatCommand, bar.btnCancelCommand, bar.CanvasZoomReadout, bar.stbtnZoomWindow];
                    double center = CenterOf(bar.stbtnZoomWindow);
                    Assert.All(items, item => Assert.InRange(CenterOf(item), center - 1, center + 1));
                    Assert.All([bar.snapMode, bar.orthogonalMode, bar.trackingMode, bar.btnRepeatCommand, bar.btnCancelCommand],
                        (Control item) => Assert.Equal(bar.stbtnZoomWindow.Bounds.Size, item.Bounds.Size));
                    double CenterOf(Control item)
                    {
                        return item.TranslatePoint(new Point(0, item.Bounds.Height / 2), host)!.Value.Y;
                    }
                }
                finally
                {
                    host.Close();
                    Dispatcher.UIThread.RunJobs();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
