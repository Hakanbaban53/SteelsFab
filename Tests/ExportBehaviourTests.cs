using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.Data;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Compares generated cutting programs with output recorded before the nullable cleanup.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class ExportBehaviourTests
    {
        [Fact]
        public Task EssiAndGCodeOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("program", canvas =>
            {
                AddPart(canvas, [.. Rectangle(20, 20, 100, 70), CircleTool.GetCircle(new CircleParameter(new UnitPoint(70, 55), 15))]);
                AddPart(canvas, [CircleTool.GetCircle(new CircleParameter(new UnitPoint(220, 90), 40))]);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task MarkedPartOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("marking", canvas =>
            {
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(40, 40), new UnitPoint(90, 40)));
                line.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(95, 70), 8));
                circle.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                CAMShapeTool part = AddPart(canvas, [.. Rectangle(20, 20, 100, 70), line, circle]);
                Assert.NotEmpty(part.CAMShapeParam.MarkingShapes);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task BevelledPartOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("bevel", async canvas =>
            {
                CAMShapeTool part = AddPart(canvas, Rectangle(20, 20, 200, 150));
                canvas.DataModel.AddObjectToSelectedList(part);
                canvas.PresentBevelInput = form =>
                {
                    form.BevelOffsetInput.TopAngle = 45;
                    form.BevelOffsetInput.TopHeight = 5;
                    form.BevelOffsetInput.SideHeight = 5;
                    form.BevelOffsetInput.BottomAngle = 0;
                    form.BevelOffsetInput.BottomHeight = 0;
                    form.BevelOffsetInput.Mode = 2;
                    // Stands in for the dialog's Apply button.
                    typeof(BevelInputWithPreview).GetProperty("ApplyOperationMode", BindingFlags.Instance | BindingFlags.NonPublic)!
                        .SetValue(form, CommonEnums.ApplyOperationMode.OnlyCurrentPart);
                    return Task.CompletedTask;
                };
                await new BevelCommand { CurrentCanvas = canvas }.ApplyBevel();
                Assert.Contains(part.CAMShapeParam.ClosedShapeOuterLayer?.CloseShapeParam.DrawingObjects ?? [],
                    edge => edge.ShapeParam.Bevel != null);
            });
        }

        private static async Task AssertProgramsMatch(string name, Func<CamCanvas, Task> addParts)
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                await addParts(canvas);
                LeadHelper.InitializeLeadValidationParameters(canvas);
                LeadHelper.SetLeadValidationParameters();
                canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                canvas.ToolPath.GenerateToolPathAsPerSequence();
                canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                Assert.True(canvas.ToolPath.Count > 0);

                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-export-behaviour-");
                try
                {
                    string essi = Path.Combine(directory.FullName, "program.mpg");
                    ExportEssiCommand command = new() { CurrentCanvas = canvas };
                    command.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(essi);
                    AssertMatches(name + ".mpg.txt", File.ReadAllText(essi));
                    GenerateESSICommand programCommand = new() { CurrentCanvas = canvas };
                    string shapes = Path.Combine(directory.FullName, "shapes.mpg");
                    programCommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(shapes);
                    AssertMatches(name + ".shapes.txt", File.ReadAllText(shapes));
                    string versioned = Path.Combine(directory.FullName, "versioned.mpg");
                    programCommand.GenerateEssiCodeAsPerV6OrV7(versioned);
                    AssertMatches(name + ".versioned.txt", File.ReadAllText(versioned));
                    AssertMatches(name + ".nc.txt", ExportGCodeCommand.BuildProgram(canvas.ToolPath, preview: false, inches: false));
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

        private static CAMShapeTool AddPart(CamCanvas canvas, IDrawObject[] shapes)
        {
            CAMShapeTool part = new([.. shapes]);
            canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, part);
            return part;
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
            // Part identifiers are random, so number them in order of appearance.
            List<string> identifiers = [];
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i - 1] == "3" && lines[i].Length == 6 && lines[i][0] != '+' &&
                    lines[i].All(c => char.IsAsciiLetterOrDigit(c) || c is '+' or '/'))
                {
                    if (!identifiers.Contains(lines[i]))
                    {
                        identifiers.Add(lines[i]);
                    }
                    lines[i] = "part " + identifiers.IndexOf(lines[i]).ToString(CultureInfo.InvariantCulture);
                }
            }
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
