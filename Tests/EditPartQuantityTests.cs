using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class EditPartQuantityTests
    {
        [Fact]
        public async Task StepButtonsStopAtThePlacedPartsAndKeepTheDraft()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                SinglePartInfo part = new() { TotalParts = 4, NestedParts = 3 };
                EditPartQuantityForm form = new(part);
                Window host = new() { Content = form };
                host.Show();
                try
                {
                    TextBox quantity = form.FindControl<TextBox>("txtQuantity")!;
                    Button fewer = form.FindControl<RepeatButton>("Fewer")!;
                    Button more = form.FindControl<RepeatButton>("More")!;
                    Assert.True(fewer.IsEnabled);
                    Click(fewer);
                    Assert.Equal("3", quantity.Text);
                    Assert.False(fewer.IsEnabled);
                    Click(more);
                    Click(more);
                    Assert.Equal("5", quantity.Text);
                    Assert.Equal(4, part.TotalParts);

                    quantity.Text = string.Empty;
                    Dispatcher.UIThread.RunJobs();
                    Assert.False(fewer.IsEnabled);
                    Click(more);
                    Assert.Equal("3", quantity.Text);
                    quantity.Text = int.MaxValue.ToString(CultureInfo.CurrentCulture);
                    Click(more);
                    Assert.Equal(int.MaxValue.ToString(CultureInfo.CurrentCulture), quantity.Text);

                    quantity.Text = "6";
                    form.FindControl<RadioButton>("rbtnExclude")!.IsChecked = true;
                    Click(form.FindControl<Button>("btnOk")!);
                    Assert.Equal(6, part.TotalParts);
                    Assert.True(part.Exclude);
                }
                finally
                {
                    host.Close();
                    Dispatcher.UIThread.RunJobs();
                }
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private static void Click(Button button)
        {
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
        }
    }
}
