using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using SteelsCAM.Desktop.Windows;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Standard part gallery tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class StandardPartGalleryTests
    {
        /// <summary>Part colors can be generated.</summary>
        [Fact]
        public void PartColorsCanBeGenerated()
        {
            Assert.StartsWith("#FF", ShapeHelper.CreateRandomColor(), StringComparison.Ordinal);
        }

        /// <summary>Closing the part editor later keeps the gallery on the ui thread.</summary>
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
