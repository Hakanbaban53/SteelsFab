using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using Avalonia.Headless;
using System.Threading.Tasks;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Message icon tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class MessageIconTests
    {
        [Theory]
        [InlineData(CommonEnums.MessageBoxIcon.None)]
        [InlineData(CommonEnums.MessageBoxIcon.Information)]
        internal async Task PlainAndInformationMessagesOpen(CommonEnums.MessageBoxIcon icon)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                _ = new FrmMessageBoxExtended("text", "title", CommonEnums.MessageBoxButtons.Ok, icon);
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
