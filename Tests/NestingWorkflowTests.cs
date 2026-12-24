using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Shared.Commands;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.Desktop;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class NestingWorkflowTests
    {
        private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        [Theory]
        [InlineData(100, 3, false)]
        [InlineData(400, 0, true)]
        public async Task QuickFitAutoNestingPlacesPartsOrSaysWhyItCannot(double side, int placed, bool warns)
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(async () =>
            {
                ProtoBufInitializer.Init();
                MainWindow window = new();
                MainWorkspace workspace = (MainWorkspace)typeof(MainWindow).GetField("workspace", Hidden)!.GetValue(window)!;
                // The startup tip is modal and would hold the test.
                typeof(MainWorkspace).GetField("startupDrawingTipHandled", Hidden)!.SetValue(workspace, true);
                window.Show();
                CamCanvas canvas = (CamCanvas)typeof(MainWorkspace).GetField("camCanvas", Hidden)!.GetValue(workspace)!;
                canvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.eApplicationMode.CAM);
                canvas.ConfigurationSettings.SheetWidth = 500;
                canvas.ConfigurationSettings.SheetHeight = 300;

                CAMShapeTool part = new([.. Square(side)]) { Data = Path.Combine(Path.GetTempPath(), "part.dxf") };
                AddPart parts = new(canvas, []) { NestingType = CommonEnums.NestingAlgorithm.QuickFitAutoNesting };
                parts.LstCAMShapes = [.. Enumerable.Range(0, 3).Select(_ => (CAMShapeTool)part.Clone())];
                parts.lstNestingShapeGroup.Add(new(part, 3, 2, new RectangleF(0, 0, 490, 290)));
                _ = typeof(MainWorkspace).GetMethod("method_54", Hidden)!.Invoke(workspace, [parts]);
                object statusBar = typeof(MainWorkspace).GetField("drawingStatusBar", Hidden)!.GetValue(workspace)!;
                TextBlock status = (TextBlock)statusBar.GetType().GetField("lblOperationStatus", Hidden)!.GetValue(statusBar)!;
                string outcome = CommonFunction.GetUIMessage(warns ? "SHAPE_OUT_OF_SHEET" : "NESTING_COMPLETED").Trim();
                for (int attempt = 0; attempt < 200 && status.Text != outcome; attempt++)
                {
                    await Task.Delay(50, TestContext.Current.CancellationToken);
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
            }, TestContext.Current.CancellationToken);
        }

        private static IDrawObject[] Square(double side)
        {
            UnitPoint[] corners = [new(0, 0), new(side, 0), new(side, side), new(0, side)];
            return [.. corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])))];
        }
    }
}
