using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CamCanvasOverlayTests
    {
        [Fact]
        public async Task TouchToolsShowOneTaskAtATime()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CamCanvasOverlay overlay = new();
                overlay.SetLayout(sidePanel: false);
                Window host = new() { Content = overlay, Width = 390, Height = 500 };
                host.Show();
                try
                {
                    Assert.False(overlay.TaskCard.IsVisible);
                    Assert.True(overlay.ModePill.IsVisible);

                    // Selected parts: their actions and a way out, nothing else over the sheet.
                    overlay.ShowCommands(repeatLabel: null, canCancel: true, hint: null);
                    overlay.ShowSelection(new CamSelection(10, "1001", CanCopy: false));
                    host.UpdateLayout();
                    Assert.True(overlay.SelectionBar.IsVisible);
                    Assert.True(overlay.TaskDetail.IsVisible);
                    Assert.True(overlay.CancelButton.IsVisible);
                    Assert.False(overlay.CopyButton.IsEnabled);
                    Assert.False(overlay.ModePill.IsVisible);
                    Assert.Contains("10", overlay.TaskText.Text, System.StringComparison.Ordinal);
                    Assert.Contains("1001", overlay.TaskText.Text, System.StringComparison.Ordinal);
                    Assert.InRange(overlay.TouchTools.Bounds.Height, 1, 125);

                    // A running command: its step takes the place of the actions.
                    overlay.ShowCommands(repeatLabel: null, canCancel: true, hint: "Select reference point");
                    Assert.Equal("Select reference point", overlay.TaskText.Text);
                    Assert.False(overlay.SelectionBar.IsVisible);
                    Assert.False(overlay.TaskDetail.IsVisible);
                    Assert.True(overlay.ModePill.IsVisible);

                    overlay.ShowCommands(repeatLabel: null, canCancel: false, hint: "Select object");
                    overlay.ShowSelection(null);
                    Assert.False(overlay.TaskCard.IsVisible);
                    Assert.True(overlay.ModePill.IsVisible);
                }
                finally
                {
                    host.Close();
                }

                return true;
            }, CancellationToken.None);
        }
    }
}
