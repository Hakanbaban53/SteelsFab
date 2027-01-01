using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.Data;
using SteelsFab.CadCam.Shared.Commands;
using Xunit;

namespace SteelsFab.Tests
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
                _ = AddPart(canvas, [.. Rectangle(20, 20, 100, 70), CircleTool.GetCircle(new CircleParameter(new UnitPoint(70, 55), 15))]);
                _ = AddPart(canvas, [CircleTool.GetCircle(new CircleParameter(new UnitPoint(220, 90), 40))]);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task MarkedPartOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("marking", canvas =>
            {
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(40, 40), new UnitPoint(90, 40)));
                line.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(95, 70), 8));
                circle.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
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
                await new BevelCommand { CurrentCanvas = canvas }.ApplyBevel().ConfigureAwait(true);
                Assert.Contains(part.CAMShapeParam.ClosedShapeOuterLayer?.CloseShapeParam.DrawingObjects ?? [],
                    edge => edge.ShapeParam.Bevel != null);
            });
        }

        [Fact]
        public Task CommonCutPartsOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("commoncut", canvas =>
            {
                CAMShapeTool source = AddPart(canvas, Rectangle(40, 40, 60, 60));
                CAMShapeTool target = AddPart(canvas, Rectangle(125, 40, 60, 60));
                source.UniqueID = IDrawObject.GenerateNewID("UID");
                target.UniqueID = IDrawObject.GenerateNewID("UID");
                CommonCutBySelectionCommand command = new();
                canvas.SetCommand(command);
                try
                {
                    UnitPoint nearEdge = new(99.999, 70);
                    command.Execute(nearEdge, CommandEnums.CommandSenderType.MouseMove);
                    GuideTool arrow = canvas.DataModel.TemporaryLayer.GuideObjects.OfType<GuideTool>().First();
                    RectangleF bounds = arrow.GetRectangle();
                    command.Execute(new UnitPoint(bounds.X + (bounds.Width / 2f), bounds.Y + (bounds.Height / 2f)), [],
                        CommandEnums.CommandSenderType.MouseUp);
                }
                finally
                {
                    command.Cancel();
                    CommonCutGuideHelper.Reset();
                }
                Assert.Contains(canvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>(), part => part.CommoncutGroupId > 0);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task MicroJointPartOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("microjoint", canvas =>
            {
                CAMShapeTool part = AddPart(canvas, Rectangle(20, 20, 100, 70));
                MicroJointCommand command = new();
                canvas.SetCommand(command);
                // The joint length comes from the local profile, so fix it for the recording.
                double length = canvas.ConfigurationSettings.MicroJointLength;
                canvas.ConfigurationSettings.MicroJointLength = 5;
                try
                {
                    command.Execute(new UnitPoint(70, 20), [], CommandEnums.CommandSenderType.MouseUp);
                }
                finally
                {
                    canvas.ConfigurationSettings.MicroJointLength = length;
                }
                Assert.Contains(part.CAMShapeParam.ClosedShapeOuterLayer?.CloseShapeParam.DrawingObjects ?? [],
                    edge => edge.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task MovedLeadOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("movedlead", AddSimplePart, async canvas =>
            {
                canvas.CurrentShape = CommonEnums.EShape.LeadInLeadOut;
                canvas.PresentPartScope = form =>
                {
                    // Stands in for the dialog's Apply button.
                    typeof(PartScopeSelection).GetProperty("Applied", BindingFlags.Instance | BindingFlags.NonPublic)!
                        .SetValue(form, true);
                    return Task.CompletedTask;
                };
                MoveLeadCommand command = new();
                canvas.SetCommand(command);
                string before = Leads(canvas);
                await command.MoveAt(new UnitPoint(120, 60)).ConfigureAwait(true);
                Assert.NotEqual(before, Leads(canvas));
            });
        }

        [Fact]
        public Task DeletedLeadOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("deletedlead", canvas =>
            {
                _ = AddPart(canvas, Rectangle(20, 20, 100, 70));
                _ = AddPart(canvas, Rectangle(200, 20, 60, 60));
                return Task.CompletedTask;
            }, canvas =>
            {
                canvas.CurrentShape = CommonEnums.EShape.LeadInLeadOut;
                DeleteLeadCommand command = new();
                canvas.SetCommand(command);
                int before = canvas.ToolPath.Count;
                command.DeleteLead(new UnitPoint(230, 20));
                Assert.Equal(before - 1, canvas.ToolPath.Count);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public Task MissingLeadObjectsOutputMatchesTheRecordedPrograms()
        {
            return AssertProgramsMatch("missinglead", AddSimplePart, canvas =>
            {
                foreach (LeadPoint lead in canvas.ToolPath)
                {
                    lead.LeadInObject = null;
                    lead.LeadOutObject = null;
                }
                return Task.CompletedTask;
            });
        }

        private static Task AddSimplePart(CamCanvas canvas)
        {
            _ = AddPart(canvas, Rectangle(20, 20, 100, 70));
            return Task.CompletedTask;
        }

        [Fact]
        public async Task DrawingSavedWithThreeDecimalsTransfersToCamAndExports()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "rounded-three-decimals.dxf");
                List<IDrawObject> shapes = new DxfImportExport().Open(path);
                PartTransferGeometry? validation = PartTransferGeometry.Check(shapes);
                Assert.NotNull(validation);

                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                CAMShapeTool part = AddPart(canvas, [.. shapes]);
                Assert.True(validation.Matches([part], 0.1));
                LeadHelper.InitializeLeadValidationParameters(canvas);
                LeadHelper.SetLeadValidationParameters();
                canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                canvas.ToolPath.GenerateToolPathAsPerSequence();
                canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();

                Assert.Contains("G02", ExportGCodeCommand.BuildProgram(canvas.ToolPath, preview: true, inches: false), StringComparison.Ordinal);
                Assert.Contains("M07", ExportGCodeCommand.BuildProgram(canvas.ToolPath, preview: false, inches: false), StringComparison.Ordinal);
                return Task.FromResult(true);
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        [Fact]
        public async Task ProgramIsSavedAfterTheLanguageChanges()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CultureInfo originalCulture = CultureInfo.CurrentUICulture;
                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-export-language-");
                try
                {
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
                    CamCanvas canvas = new();
                    canvas.Initialize();
                    canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                    canvas.CurrentSheetReplicateCount = 1;
                    canvas.CurrentSheetIndex = 0;
                    canvas.MultiSheetFileNames.Add(Path.Combine(directory.FullName, "1.CCM"));
                    _ = AddPart(canvas, Rectangle(100, 100, 50, 30));
                    _ = AddPart(canvas, Rectangle(200, 100, 50, 30));
                    LeadHelper.InitializeLeadValidationParameters(canvas);
                    LeadHelper.SetLeadValidationParameters();
                    canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    canvas.ToolPath.GenerateToolPathAsPerSequence();
                    canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();

                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-DE");
                    IReadOnlyList<string> saved = [];
                    new ExportEssiCommand
                    {
                        CurrentCanvas = canvas,
                        ExportEssiOnly = true,
                        ExportDirectory = directory.FullName,
                        ExportFileNameOnly = "program",
                        CurrentFileExtension = ".MPG",
                        OutputWritten = (files, _) => saved = files
                    }.Execute();

                    string file = Assert.Single(saved);
                    Assert.True(new FileInfo(file).Length > 0);
                }
                finally
                {
                    CultureInfo.CurrentUICulture = originalCulture;
                    directory.Delete(recursive: true);
                }
                return Task.FromResult(true);
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static string Leads(CamCanvas canvas)
        {
            return string.Join('|', canvas.ToolPath.Select(lead => FormattableString.Invariant(
                $"{lead.LeadInObject?.GetRectangle().X:F3},{lead.LeadInObject?.GetRectangle().Y:F3}")));
        }

        private static async Task AssertProgramsMatch(string name, Func<CamCanvas, Task> addParts,
            Func<CamCanvas, Task>? editToolPath = null)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(async () =>
            {
                CamCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
                await addParts(canvas).ConfigureAwait(true);
                LeadHelper.InitializeLeadValidationParameters(canvas);
                LeadHelper.SetLeadValidationParameters();
                canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                canvas.ToolPath.GenerateToolPathAsPerSequence();
                canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                Assert.True(canvas.ToolPath.Count > 0);
                if (editToolPath != null)
                {
                    await editToolPath(canvas).ConfigureAwait(true);
                }

                DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-export-behaviour-");
                try
                {
                    string essi = Path.Combine(directory.FullName, "program.mpg");
                    string Written(string file, Action<string> write)
                    {
                        string path = Path.Combine(directory.FullName, file);
                        write(path);
                        return File.ReadAllText(path);
                    }
                    ExportEssiCommand command = new() { CurrentCanvas = canvas };
                    AssertMatches(name + ".mpg.txt", Output(() => Written("program.mpg", command.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended)));
                    AssertMatches(name + ".nc.txt", Output(() => ExportGCodeCommand.BuildProgram(canvas.ToolPath, preview: false, inches: false)));
                }
                finally
                {
                    directory.Delete(recursive: true);
                }
                return true;
            }, TestContext.Current.CancellationToken).ConfigureAwait(true);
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

        // A format that refuses a toolpath must keep refusing it with the same message.
        private static string Output(Func<string> generate)
        {
            try
            {
                return generate();
            }
            catch (Exception error) when (error is InvalidDataException or InvalidOperationException or NullReferenceException
                or ArgumentException)
            {
                return error.GetType().Name + ": " + error.Message;
            }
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
                if (lines[i - 1] == "3" && lines[i].Length == 6 && !lines[i].All(c => c == '+' || char.IsAsciiDigit(c)) &&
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
            if (Environment.GetEnvironmentVariable("STEELSFAB_RECORD_EXPORTS") is { Length: > 0 } target)
            {
                File.WriteAllText(Path.Combine(target, name), normalized);
                return;
            }
            string expected = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Export", name));
            Assert.Equal(expected.ReplaceLineEndings("\n"), normalized);
        }
    }
}
