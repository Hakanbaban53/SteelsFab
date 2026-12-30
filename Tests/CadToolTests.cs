using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CadToolTests
    {
        [Fact]
        public Task AMirroredToolPressesTheButtonItStandsFor()
        {
            return Run(() =>
            {
                CommandToolButton source = new() { Name = "btnRectangle", HeaderResourceKey = "Rectangle", IconName = "rectangle" };
                int presses = 0;
                source.Click += (_, _) => presses++;
                CommandToolButton mirror = MainWindowSideTools.Mirror(source);

                mirror.InvokeClick();

                Assert.Equal(1, presses);
                Assert.True(source.IsChecked);
                Assert.True(mirror.IsChecked);
                source.SetCurrentValue(ToggleButton.IsCheckedProperty, false);
                Assert.False(mirror.IsChecked);
            });
        }

        internal static async Task Run(Action test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                test();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
