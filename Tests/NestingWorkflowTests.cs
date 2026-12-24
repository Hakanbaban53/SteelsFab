using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsCAM.CadCam.Shared.Commands;
using SteelsCAM.Desktop.Windows;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Nesting workflow tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class NestingWorkflowTests
    {
        private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        /// <summary>Quick fit auto nesting places parts or says why it cannot.</summary>
        [Theory]
        [InlineData(100, 3, false)]
        [InlineData(400, 0, true)]
        public async Task QuickFitAutoNestingPlacesPartsOrSaysWhyItCannot(double side, int placed, bool warns)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                ProtoBufInitializer.Init();
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", Hidden)!.GetValue(window)!;
                // The startup tip is modal and would hold the test.
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", Hidden)!.GetValue(workspace)!;
                canvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.CAM);
                canvas.ConfigurationSettings.SheetWidth = 500;
                canvas.ConfigurationSettings.SheetHeight = 300;

                CAMShapeTool part = new([.. Square(side)]) { Data = Path.Combine(Path.GetTempPath(), "part.dxf") };
                AddPart parts = new(canvas, [])
                {
                    NestingType = CommonEnums.NestingAlgorithm.QuickFitAutoNesting,
                    LstCAMShapes = [.. Enumerable.Range(0, 3).Select(_ => (CAMShapeTool)part.Clone())]
                };
                parts.NestingShapeGroupList.Add(new(part, 3));
                _ = typeof(MainWorkspace).GetMethod("NestAddedParts", Hidden)!.Invoke(workspace, [parts]);
                object statusBar = typeof(MainWorkspace).GetField("drawingStatusBar", Hidden)!.GetValue(workspace)!;
                TextBlock status = (TextBlock)statusBar.GetType().GetField("lblOperationStatus", Hidden)!.GetValue(statusBar)!;
                string outcome = CommonFunction.GetUIMessage(warns ? "SHAPE_OUT_OF_SHEET" : "NESTING_COMPLETED").Trim();
                for (int attempt = 0; attempt < 200 && status.Text != outcome; attempt++)
                {
                    await Task.Delay(50, TestContext.Current.CancellationToken).ConfigureAwait(true);
                    Dispatcher.UIThread.RunJobs();
                }

                Assert.Equal(outcome, status.Text);
                Assert.Equal(placed, canvas.GetCurrentCamShapes().Count);
                Assert.Equal(warns, window.OwnedWindows.OfType<FrmMessageBoxExtended>().Any());
                foreach (Window dialog in window.OwnedWindows.ToArray())
                {
                    dialog.Close();
                }

                // Closing with unsaved work would ask whether to save it.
                typeof(MainWorkspace).GetField("camWorkspaceChanged", Hidden)!.SetValue(workspace, false);
                canvas.DataModel.UndoRedoBuffer.Dirty = false;
                window.Close();
                Dispatcher.UIThread.RunJobs();
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static IDrawObject[] Square(double side)
        {
            UnitPoint[] corners = [new(0, 0), new(side, 0), new(side, side), new(0, side)];
            return [.. corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])))];
        }
    }
}
