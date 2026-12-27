using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadToolRailTests
    {
        [Fact]
        public async Task AToolInTheStripPressesTheButtonItStandsFor()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CommandToolButton source = new() { Name = "btnRectangle", HeaderResourceKey = "Rectangle", IconName = "rectangle" };
                int presses = 0;
                source.Click += (_, _) => presses++;
                CadToolRail rail = new(source);
                CommandToolButton mirror = rail.Tools.Children.OfType<CommandToolButton>().First();

                mirror.InvokeClick();

                Assert.Equal(1, presses);
                Assert.True(source.IsChecked);
                Assert.True(mirror.IsChecked);
                source.SetCurrentValue(ToggleButton.IsCheckedProperty, false);
                Assert.False(mirror.IsChecked);
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
