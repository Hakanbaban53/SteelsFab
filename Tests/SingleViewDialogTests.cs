using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class SingleViewDialogTests
    {
        /// <summary>Without windows a message is shown inside the workspace and a question confirms nothing.</summary>
        [Fact]
        public async Task QuestionsAreShownWithoutBeingConfirmed()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                List<string> shown = [];
                DialogHelper.PresentInline = (text, _, _) => shown.Add(text);
                try
                {
                    Assert.Equal(CommonEnums.MessageBoxResult.Ok, Common.ShowMessage("saved"));
                    Assert.Equal(CommonEnums.MessageBoxResult.No,
                        Common.ShowMessage("deduct?", buttons: CommonEnums.MessageBoxButtons.YesNo));
                    Assert.Equal(CommonEnums.MessageBoxResult.Cancel,
                        Common.ShowMessage("continue?", buttons: CommonEnums.MessageBoxButtons.OkCancel));
                }
                finally
                {
                    DialogHelper.PresentInline = null;
                }

                Assert.Equal(["saved", "deduct?", "continue?"], shown);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>A destination chosen beforehand is written without opening the save window.</summary>
        [Fact]
        public async Task SaveUsesTheChosenDestination()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-destination-");
                DialogHelper.PresentInline = (_, _, _) => { };
                try
                {
                    CamCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                    canvas.SelectedPanel = new UcSheetInfo(canvas.CurrentSheetName, ref canvas);
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer,
                        LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(5, 0))));
                    string path = Path.Combine(directory.FullName, "part.dxf");
                    SaveCamFileCommand command = new(CommonEnums.EApplicationMode.CAM)
                    {
                        Destination = (path, CommonEnums.FileExtension.DXF)
                    };
                    canvas.SetCommand(command);

                    command.Execute();

                    Assert.True(File.Exists(path));
                }
                finally
                {
                    DialogHelper.PresentInline = null;
                    directory.Delete(recursive: true);
                }

                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
