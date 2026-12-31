using System;
using System.IO;
using System.Threading.Tasks;
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class NestFileActivationTests
    {
        [Fact]
        public async Task CancellingIncomingSheetPreservesTheUnsavedJob()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
                ProtoBufInitializer.Init();
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", hidden)!.GetValue(window)!;
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", hidden)!.SetValue(workspace, true);
                window.Show();
                Dispatcher.UIThread.RunJobs();
                await workspace.InitialDrawingOpened.ConfigureAwait(true);
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", hidden)!.GetValue(workspace)!;
                typeof(MainWorkspace).GetField("camWorkspaceChanged", hidden)!.SetValue(workspace, true);
                double width = canvas.ConfigurationSettings.SheetWidth;
                int prompts = 0;
                Action<string, string, CommonEnums.MessageBoxIcon>? original = DialogHelper.PresentInline;
                try
                {
                    // The existing nonblocking dialog adapter answers a question with Cancel.
                    DialogHelper.PresentInline = (_, _, _) => prompts++;
                    await window.OpenAssociatedNestFile("incoming.NEST").ConfigureAwait(true);
                    Assert.Equal(1, prompts);
                    Assert.Equal(width, canvas.ConfigurationSettings.SheetWidth);
                    Assert.True((bool)typeof(MainWorkspace).GetField("camWorkspaceChanged", hidden)!.GetValue(workspace)!);
                }
                finally
                {
                    DialogHelper.PresentInline = original;
                    typeof(MainWorkspace).GetField("camWorkspaceChanged", hidden)!.SetValue(workspace, false);
                    canvas.DataModel.UndoRedoBuffer.Dirty = false;
                    window.Close();
                }
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Theory]
        [InlineData("sheet.NEST", true)]
        [InlineData("sheet.nest", true)]
        [InlineData("sheet.nest.exe", false)]
        [InlineData("drawing.dxf", false)]
        [InlineData(null, false)]
        public void OnlyClaimsNestDocuments(string? name, bool supported)
        {
            Assert.Equal(supported, NestFileActivation.IsNestFile(name));
        }

        [Fact]
        public void StagesBytesWithoutTextDecodingAndKeepsNamesAndCopiesIndependent()
        {
            string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            try
            {
                byte[] bytes = [0, 255, 128, 13, 10, 0, 239, 187, 191];
                using MemoryStream input = new(bytes);
                string first = NestFileActivation.Stage(input, "levha boşluk.NEST", root);
                Assert.Equal(bytes, File.ReadAllBytes(first));
                Assert.Equal("levha boşluk.NEST", Path.GetFileName(first));
                input.Position = 0;
                string second = NestFileActivation.Stage(input, "levha boşluk.NEST", root);
                Assert.NotEqual(first, second);
                Assert.Equal(bytes, File.ReadAllBytes(second));
                _ = Assert.Throws<InvalidDataException>(() => NestFileActivation.Stage(input, "other.bin", root));
                Assert.Equal(2, Directory.GetFiles(root, "*", SearchOption.AllDirectories).Length);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        [Fact]
        public async Task ForwardsToRunningInstanceButNotToADifferentProfile()
        {
            string profile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            using NestFileActivation owner = new(profile);
            using NestFileActivation client = new(profile);
            using NestFileActivation other = new(profile + "-other");
            TaskCompletionSource<string> received = new(TaskCreationOptions.RunContinuationsAsynchronously);
            Task listener = owner.ListenAsync(path => received.TrySetResult(path));
            string file = Path.Combine(profile, "sheet with spaces.NEST");
            Assert.True(await client.TryForwardAsync(file));
            Assert.Equal(file, await received.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken));
            Assert.False(await other.TryForwardAsync(file));
            Assert.False(await client.TryForwardAsync("not a sheet.bin"));
            owner.Dispose();
            await listener.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        }
    }
}
