using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Desktop.Windows;
using SteelsFab.Localization;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class NestFileActivationTests
    {
        /// <summary>Version 0.1.4 wrote protobuf behind this header.</summary>
        private static readonly byte[] OldFormat = [(byte)'P', (byte)'B', 10, 0];

        [Fact]
        public async Task CancellingIncomingSheetPreservesTheUnsavedJob()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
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

        [Fact]
        public async Task NestFileFromVersion014ExplainsItselfAndKeepsTheWindowOpen()
        {
            string path = Path.Combine(Directory.CreateTempSubdirectory("steelsfab-old-nest-").FullName, "old.NEST");
            await File.WriteAllBytesAsync(path, OldFormat, TestContext.Current.CancellationToken).ConfigureAwait(true);
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
                List<string> shown = [];
                Action<string, string, CommonEnums.MessageBoxIcon>? original = DialogHelper.PresentInline;
                MainWindow window = new(path, false);
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", hidden)!.GetValue(window)!;
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", hidden)!.SetValue(workspace, true);
                try
                {
                    DialogHelper.PresentInline = (text, _, _) => shown.Add(text);
                    window.Show();
                    Dispatcher.UIThread.RunJobs();
                    await workspace.InitialDrawingOpened.ConfigureAwait(true);
                    Assert.Equal([LocalizedText.GetRequired("Drawing.UnsupportedNativeFormat")], shown);
                    Assert.True(window.IsVisible);
                }
                finally
                {
                    DialogHelper.PresentInline = original;
                    window.Close();
                }
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
            Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
        }

        [Fact]
        public async Task StockSheetFromVersion014DoesNotHideTheOthers()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                Configuration settings = Configuration.GetConfiguration();
                string previous = settings.SheetStockHoldingDirectoryPath;
                string stock = settings.SheetStockHoldingDirectoryPath = Directory.CreateTempSubdirectory("steelsfab-stock-").FullName;
                List<string> shown = [];
                Action<string, string, CommonEnums.MessageBoxIcon>? original = DialogHelper.PresentInline;
                Window window = new() { Width = 900, Height = 600 };
                try
                {
                    DialogHelper.PresentInline = (text, _, _) => shown.Add(text);
                    await File.WriteAllBytesAsync(Path.Combine(stock, "old.ssh"), OldFormat, TestContext.Current.CancellationToken).ConfigureAwait(true);
                    Assert.True(SerializationHelper.JsonSerialize(new SheetStockDetails { Code = "new", SheetFilePath = "new.nest" }, Path.Combine(stock, "new.ssh")));
                    UcSheetStockHolding list = new();
                    window.Content = list;
                    window.Show();
                    DataGrid grid = list.FindControl<DataGrid>("dgSheetStock")!;
                    for (int attempt = 0; attempt < 200 && shown.Count == 0; attempt++)
                    {
                        await Task.Delay(25, TestContext.Current.CancellationToken).ConfigureAwait(true);
                        Dispatcher.UIThread.RunJobs();
                    }
                    Assert.Equal("new", Assert.Single(grid.ItemsSource!.Cast<SheetStockDetails>()).Code);
                    Assert.Contains("old", Assert.Single(shown), StringComparison.Ordinal);
                }
                finally
                {
                    DialogHelper.PresentInline = original;
                    settings.SheetStockHoldingDirectoryPath = previous;
                    window.Close();
                    Directory.Delete(stock, recursive: true);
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
