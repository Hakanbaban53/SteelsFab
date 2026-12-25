using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class StandardPartGalleryTests
    {
        [Fact]
        public void PartColorsCanBeGenerated()
        {
            Assert.StartsWith("#FF", ShapeHelper.CreateRandomColor(), StringComparison.Ordinal);
        }

        [Fact]
        public async Task ClosingThePartEditorLaterKeepsTheGalleryOnTheUiThread()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                StandardPartGallery gallery = new() { CurrentCanvas = canvas };
                Window window = new() { Content = gallery };
                window.Show();
                // A real editor window closes long after it was opened.
                gallery.PresentEditor = _ => Task.Delay(50, TestContext.Current.CancellationToken);
                UcStandardPartInfo card = new(Path.Combine(AppContext.BaseDirectory, "StandardParts", "MM", "Shape1.cca"));
                MethodInfo edit = typeof(StandardPartGallery).GetMethod("EditPart", BindingFlags.Instance | BindingFlags.NonPublic)!;
                await ((Task)edit.Invoke(gallery, [card])!).ConfigureAwait(true);
                window.Close();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }
}
