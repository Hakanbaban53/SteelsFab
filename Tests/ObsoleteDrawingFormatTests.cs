using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Localization;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class ObsoleteDrawingFormatTests
    {
        [Theory]
        [InlineData("old.CCA")]
        [InlineData("old.cca")]
        [InlineData("old.PIPE")]
        [InlineData("old.PiPe")]
        public void ObsoleteUserFormatsAreRejectedEvenWhenRequestedByOldCallers(string path)
        {
            Assert.True(FileManager.IsObsoleteDrawingPath(path));
            Assert.False(FileManager.HasSupportedExtension(path,
                [CommonEnums.FileExtension.LegacyCca, CommonEnums.FileExtension.PIPE]));
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => FileManager.RejectObsoleteDrawing(path));
            Assert.Equal(LocalizedText.GetRequired("Drawing.ObsoleteCadFormat"), error.Message);
            Assert.Contains("DXF", error.Message, StringComparison.Ordinal);
            Assert.Contains("NEST", error.Message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("part.dxf", "DXF")]
        [InlineData("sheet.NEST", "CCA")]
        [InlineData("program.MPG", "ESSI")]
        [InlineData("program.NC", "NC")]
        [InlineData("program.CAM", "GCODE")]
        public void SupportedFormatsRemainSelectable(string path, string format)
        {
            CommonEnums.FileExtension type = Enum.Parse<CommonEnums.FileExtension>(format);
            Assert.False(FileManager.IsObsoleteDrawingPath(path));
            FileManager.RejectObsoleteDrawing(path);
            Assert.True(FileManager.HasSupportedExtension(path, [type]));
        }

        [Fact]
        public void PickersNeverOfferCcaOrPipeAndNestStillMeansNest()
        {
            Dictionary<CommonEnums.FileExtension, string> filters = FileManager.GetFilters(CommonEnums.FileExtension.DXF,
                CommonEnums.FileExtension.LegacyCca, CommonEnums.FileExtension.PIPE, CommonEnums.FileExtension.CCA)!;
            Assert.Equal(2, filters.Count);
            Assert.Contains(CommonEnums.FileExtension.DXF, filters.Keys);
            Assert.Contains(CommonEnums.FileExtension.CCA, filters.Keys);
            Assert.Equal("*.NEST", FileManager.GetSearchPattern(CommonEnums.FileExtension.CCA));
            CommonEnums.EApplicationMode previous = ApplicationInfo.ApplicationMode;
            try
            {
                ApplicationInfo.ApplicationMode = CommonEnums.EApplicationMode.CAD;
                Assert.Equal([CommonEnums.FileExtension.DXF], Desktop.Windows.AddPart.SupportedPartFileTypes());
                ApplicationInfo.ApplicationMode = CommonEnums.EApplicationMode.PipeCam;
                Assert.Equal([CommonEnums.FileExtension.DXF], Desktop.Windows.AddPart.SupportedPartFileTypes());
            }
            finally
            {
                ApplicationInfo.ApplicationMode = previous;
            }
        }

        [Theory]
        [InlineData("en-US")]
        [InlineData("tr-TR")]
        [InlineData("de-DE")]
        [InlineData("es-ES")]
        [InlineData("hu-HU")]
        [InlineData("pl-PL")]
        [InlineData("pt-PT")]
        [InlineData("ru-RU")]
        [InlineData("ar-AE")]
        public void UnsupportedMessageIsLocalizedAndExplainsSupportedFormats(string culture)
        {
            CultureInfo previous = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
                string message = LocalizedText.GetRequired("Drawing.ObsoleteCadFormat");
                Assert.Contains("DXF", message, StringComparison.Ordinal);
                Assert.Contains("NEST", message, StringComparison.Ordinal);
                Assert.DoesNotContain("Drawing.", message, StringComparison.Ordinal);
            }
            finally
            {
                CultureInfo.CurrentUICulture = previous;
            }
        }

        [Theory]
        [InlineData("old.CCA")]
        [InlineData("old.PIPE")]
        public async Task ExplicitOpenAndPreviewRejectObsoleteFilesWithoutChangingTheDrawing(string path)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(1, 2), new UnitPoint(3, 4)));
                canvas.DataModel.AddObject(line);
                canvas.IsDirty = true;
                string originalName = canvas.FileName;
                OpenFileCommand command = new() { CurrentCanvas = canvas };
                _ = await Assert.ThrowsAsync<InvalidDataException>(() => command.PrepareCadImportAsync(path)).ConfigureAwait(true);
                int errors = 0;
                canvas.PresentCommandDialog = (message, _, _, _) =>
                {
                    Assert.Equal(LocalizedText.GetRequired("Drawing.ObsoleteCadFormat"), message);
                    errors++;
                    return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
                };
                Assert.False(await canvas.ReadCcaAsync(path).ConfigureAwait(true));
                Assert.Equal(1, errors);
                using OpenFileSelection selection = new();
                _ = Assert.Throws<InvalidDataException>(() => selection.PreviewDocument(path));
                Assert.Empty(selection.SelectedFiles);
                Assert.Same(line, Assert.Single(canvas.DataModel.ActiveLayer.Objects));
                Assert.Equal(originalName, canvas.FileName);
                Assert.True(canvas.IsDirty);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(".CCA")]
        [InlineData(".PIPE")]
        [InlineData(".DXF")]
        public async Task DrawingSaveAlwaysWritesDxfWithoutOverwritingObsoleteSource(string extension)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo folder = Directory.CreateTempSubdirectory("steelsfab-dxf-only-");
                try
                {
                    CadCanvas canvas = new();
                    canvas.Initialize();
                    canvas.FileName = Path.Combine(folder.FullName, "drawing" + extension);
                    canvas.DataModel.AddObject(LineTool.GetLine(new LineParameter(new UnitPoint(1, 2), new UnitPoint(3, 4))));
                    bool obsolete = FileManager.IsObsoleteDrawingPath(canvas.FileName);
                    if (obsolete)
                    {
                        File.WriteAllText(canvas.FileName, "old source");
                    }
                    string source = canvas.FileName;
                    Assert.True(canvas.Save());
                    Assert.Equal(".DXF", Path.GetExtension(canvas.FileName));
                    _ = Assert.Single(new DxfImportExport().Open(canvas.FileName));
                    if (obsolete)
                    {
                        Assert.Equal("old source", File.ReadAllText(source));
                    }
                    return true;
                }
                finally
                {
                    folder.Delete(recursive: true);
                }
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
