using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.Data;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Compares generated cutting programs with output recorded before the nullable cleanup.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class ExportBehaviourTests
    {
        [Fact]
        public async Task EssiAndGCodeOutputMatchesTheRecordedPrograms()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, new CAMShapeTool(
                    [.. Rectangle(20, 20, 100, 70), CircleTool.GetCircle(new CircleParameter(new UnitPoint(70, 55), 15))]));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, new CAMShapeTool(
                    [CircleTool.GetCircle(new CircleParameter(new UnitPoint(220, 90), 40))]));
                LeadHelper.InitializeLeadValidationParameters(canvas);
                LeadHelper.SetLeadValidationParameters();
                canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                canvas.ToolPath.GenerateToolPathAsPerSequence();
                canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                Assert.True(canvas.ToolPath.Count > 1);

                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-export-behaviour-");
                try
                {
                    string essi = Path.Combine(directory.FullName, "program.mpg");
                    ExportEssiCommand command = new() { CurrentCanvas = canvas };
                    command.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(essi);
                    AssertMatches("program.mpg.txt", File.ReadAllText(essi));
                    AssertMatches("program.nc.txt", ExportGCodeCommand.BuildProgram(canvas.ToolPath, preview: false, inches: false));
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, TestContext.Current.CancellationToken);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void UpdatingALeadLengthWithoutALeadObjectKeepsTheLength(bool leadOut)
        {
            OuterCloseShapeLeadPoint lead = new() { LeadInLength = 4, LeadOutLength = 6 };

            LeadPoint.UpdateLeadObjectLength(lead, null, leadOut);

            Assert.Equal((4, 6), (lead.LeadInLength, lead.LeadOutLength));
        }

        private static IDrawObject[] Rectangle(double x, double y, double width, double height)
        {
            UnitPoint[] corners = [new(x, y), new(x + width, y), new(x + width, y + height), new(x, y + height)];
            return [.. corners.Select((start, index) =>
                (IDrawObject)LineTool.GetLine(new LineParameter(start, corners[(index + 1) % corners.Length])))];
        }

        private static void AssertMatches(string name, string actual)
        {
            // The product version changes with each release, and the sheet size comes from the local profile.
            string[] lines = [.. actual.ReplaceLineEndings("\n").Split('\n')
                .Select(line => line.StartsWith(ProductIdentity.Name + " V", StringComparison.Ordinal) ? ProductIdentity.Name
                    : line.StartsWith("Sheet ", StringComparison.Ordinal) ? "Sheet" : line)];
            string normalized = string.Join('\n', lines);
            if (Environment.GetEnvironmentVariable("STEELSCAM_RECORD_EXPORTS") is { Length: > 0 } target)
            {
                File.WriteAllText(Path.Combine(target, name), normalized);
                return;
            }
            string expected = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Export", name));
            Assert.Equal(expected.ReplaceLineEndings("\n"), normalized);
        }
    }
}
