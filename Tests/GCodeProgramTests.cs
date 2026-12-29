using SteelsFab.Simulator.Core;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Lead;
using Xunit;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class GCodeProgramTests
    {
        private const string LegacyTriangle = """
		G90
		G00 X0 Y0
		G00 X10 Y20
		M07
		G01 X30 Y20
		G01 X30 Y40
		G01 X10 Y20
		M08
		G01 X5 Y20
		""";

        [Theory]
        [InlineData(".NC")]
        [InlineData(".CAM")]
        public void LegacyAjanDispatchImportsOnlyTheThreeCutEdges(string extension)
        {
            DirectoryInfo folder = Directory.CreateTempSubdirectory("steels-ajan-");
            try
            {
                string path = Path.Combine(folder.FullName, "legacy" + extension);
                File.WriteAllText(path, LegacyTriangle);
                LineTool[] edges = [.. DrawingFileFormats.ForPath(path).Open(path).Cast<LineTool>()];
                Assert.Equal(3, edges.Length);
                Assert.Equal((10d, 20d), (edges[0].LineParam.StartPoint.XWhole, edges[0].LineParam.StartPoint.YWhole));
                Assert.Equal(edges[0].LineParam.StartPoint, edges[^1].LineParam.EndPoint);
                EssiSimulationContour cut = Assert.Single(GCodeProgram.ReadFile(path, LegacyTriangle).Contours, item => item.ProgramMotion == ProgramMotionKind.Cut);
                Assert.Equal([5, 6, 7], cut.Moves.Select(move => move.Line));
            }
            finally
            {
                folder.Delete(recursive: true);
            }
        }

        // Written by AJANCAM V10.0.0.1 for an 80 mm circle with arc leads and a 1 mm kerf.
        private const string AjanCircle = "G90\nG00 X0 Y0\nG00 X77 Y14\nM07\nG03 X74.1 Y16.9 I-1.4 J1.4\nG02 X16.9 Y74.1 I-28.6 J28.6\n"
            + "G02 X74.1 Y16.9 I28.6 J-28.6\nM08\nG03 X74.1 Y14 I1.4 J-1.4\n";

        [Theory]
        [InlineData("circle.NC")]
        [InlineData("circle.CAM")]
        public void AjanLeadArcsRoundedToOneDecimalOpen(string fileName)
        {
            EssiSimulationJob job = GCodeProgram.ReadFile(fileName, AjanCircle);

            EssiSimulationContour cut = Assert.Single(job.Contours, item => item.ProgramMotion == ProgramMotionKind.Cut);
            Assert.Equal(3, cut.Moves.Count);
            Assert.InRange(cut.Moves[1].Radius, 40.4, 40.5);
        }

        [Fact]
        public void AjanArcsFartherApartThanRoundingAreRefused()
        {
            _ = Assert.Throws<InvalidDataException>(() =>
                GCodeProgram.ReadFile("circle.CAM", AjanCircle.Replace("X74.1 Y16.9 I-1.4 J1.4", "X73.8 Y17.2 I-1.4 J1.4", StringComparison.Ordinal)));
        }

        [Fact]
        public void GenericNcCoolantWordsAreNotInterpretedAsTorchSwitches()
        {
            const string generic = "G90\nG17 G21\nG00 X0 Y0\nM07\nG01 X5 F100\nM08\nM30";
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GCodeProgram.ReadFile("generic.nc", generic));
            Assert.Contains("[M07]", error.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void EssiWithNcExtensionUsesTheEssiGeometryAndSourceLines()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", "standard-reference.mpg");
            string text = File.ReadAllText(path);
            EssiSimulationJob expected = GCodeProgram.ReadFile(path, text);
            EssiSimulationJob actual = GCodeProgram.ReadFile("legacy.Nc", text);
            Assert.False(actual.IsGCode);
            Assert.Equal(expected.Contours.SelectMany(contour => contour.Moves).Select(move => (move.Start, move.End, move.Line)),
                actual.Contours.SelectMany(contour => contour.Moves).Select(move => (move.Start, move.End, move.Line)));
        }

        [Fact]
        public void ProgramUsesModalCoordinatesAndSeparateAbsoluteArcCenters()
        {
            const string program = """
			(comment: G99 M07)
			n10g17g20g90
			n20g0x1
			n30g91g90.1
			n40g3x-1y1i0j0f12.5
			n50g21g1x-25.4f254
			n60y-25.4
			n70m30
			""";

            SimulationDocument document = new("modal.GCODE", program);
            SimulationTimeline timeline = document.BuildTimeline(1000);
            EssiSimulationMove arc = Assert.Single(document.Job.Contours.SelectMany(item => item.Moves), move => move.Center.HasValue);
            Assert.Equal(25.4, arc.Radius, 8);
            Assert.Equal(Math.PI / 2, arc.Sweep, 8);
            Assert.Equal(25.4 / Math.Sqrt(2), arc.At(.5).XWhole, 8);
            Assert.Equal(25.4 / Math.Sqrt(2), arc.At(.5).YWhole, 8);
            Assert.Equal(5, arc.Line);
            Assert.Equal(317.5, document.Job.Contours[1].FeedRate, 8);
            Assert.Equal(254, document.Job.Contours[2].FeedRate, 8);
            Assert.Equal(new UnitPoint(-25.4, 0), document.Job.Contours[2].Moves[^1].End);
            Assert.Contains(timeline.Steps, step => step.Line == 3 && step.Phase == PlaybackSound.Traverse);
            Assert.DoesNotContain(timeline.Steps, step => step.Phase is PlaybackSound.Cutting or PlaybackSound.Piercing);
            Assert.Equal(7, timeline.Steps[^1].Line);
        }

        [Theory]
        [InlineData("G2X1Y1R1", "R1")]
        [InlineData("G2X1Y1I.25", "G2X1Y1I.25")]
        [InlineData("G1X1Z0", "Z0")]
        [InlineData("G90G91", "G91")]
        [InlineData("G17G18", "G18")]
        [InlineData("G41", "G41")]
        [InlineData("M07", "M07")]
        [InlineData("#1=7", "#1=7")]
        [InlineData("G1X1e2", "e2")]
        [InlineData("M98", "M98")]
        public void InvalidBlocksIdentifyTheSourceLine(string command, string word)
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() =>
                GCodeProgram.ReadFile("job.gcode", $"G90\n{command}\nG1X4\nM30"));
            Assert.Contains("2", error.Message, StringComparison.Ordinal);
            Assert.Contains($"[{word}]", error.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData("job.nc", "(M7 G90)\nrandom text")]
        [InlineData("job.gcode", "G90\nG1X5")]
        [InlineData("job.cam", "G90\nM7\nG1X5")]
        [InlineData("job.mpg", LegacyTriangle)]
        [InlineData("job.txt", LegacyTriangle)]
        public void AmbiguousOrIncompleteJobsDoNotOpen(string name, string text)
        {
            _ = Assert.Throws<InvalidDataException>(() => GCodeProgram.ReadFile(name, text));
        }

        [Theory]
        [InlineData(false, "G02", -270)]
        [InlineData(true, "G03", 90)]
        public void ExportedArcUsesItsSignedSweepAndInvariantPrecision(bool ccw, string code, int degrees)
        {
            UnitPoint center = new(0, 0);
            UnitPoint start = new(10.25, 0);
            UnitPoint end = new(0, 10.25);
            ArcTool arc = ArcTool.GetArc(new ArcParameter(center, 10.25, start, end,
                ccw ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW));
            OuterCloseShapeLeadPoint lead = new()
            {
                LeadInPoint = start,
                LeadOutPoint = end,
                IsLiloPointOnShapeDifferent = true,
                LiPointOnShape = start,
                LoPointOnShape = end,
                DrawObjects = [arc],
                OriginalDrawObject = CloseShapeTool.CreateCloseShapeFromShapes([arc])
            };
            ToolPath path = [new OriginLeadPoint(), lead];

            CultureInfo previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
                string program = ExportGCodeCommand.BuildProgram(path, preview: true, inches: false);
                Assert.Contains($"{code} X0 Y10.25 I-10.25 J0", program, StringComparison.Ordinal);
                EssiSimulationMove move = Assert.Single(GCodeProgram.Read(program, ajan: false).Contours.SelectMany(contour => contour.Moves),
                    move => move.Center.HasValue);
                Assert.Equal(degrees * Math.PI / 180, move.Sweep, 8);
                Assert.Equal(center, move.Center);
                Assert.Equal(end, move.End);
                Assert.Equal(10.25, move.Radius, 10);
                Assert.Equal(10.25 * Math.Abs(degrees) * Math.PI / 180, move.Length, 8);
                Assert.Equal((ccw ? 1 : -1) * 10.25 / Math.Sqrt(2), move.At(.5).XWhole, 8);
                Assert.Equal((ccw ? 1 : -1) * 10.25 / Math.Sqrt(2), move.At(.5).YWhole, 8);
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        [Fact]
        public void ExportedPreviewProgramRoundTripsIntoSimulationWithTheSameMove()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(30, 0)));
            OuterCloseShapeLeadPoint lead = new()
            {
                LeadInPoint = new UnitPoint(0, 0),
                LeadOutPoint = new UnitPoint(30, 0),
                IsLiloPointOnShapeDifferent = true,
                LiPointOnShape = new UnitPoint(0, 0),
                LoPointOnShape = new UnitPoint(30, 0),
                DrawObjects = [line],
                OriginalDrawObject = CloseShapeTool.CreateCloseShapeFromShapes([line])
            };
            ToolPath path = [new OriginLeadPoint(), lead];

            string program = ExportGCodeCommand.BuildProgram(path, preview: true, inches: false);
            EssiSimulationJob imported = GCodeProgram.Read(program, ajan: false);
            SimulationDocument simulation = new("roundtrip.GCODE", program);
            SimulationTimeline timeline = simulation.BuildTimeline(1000);
            EssiSimulationContour importedContour = Assert.Single(imported.Contours,
                contour => contour.ProgramMotion == ProgramMotionKind.Feed);
            EssiSimulationMove importedMove = Assert.Single(importedContour.Moves);
            EssiSimulationContour simulatedContour = Assert.Single(simulation.Job.Contours,
                contour => contour.ProgramMotion == ProgramMotionKind.Feed);
            EssiSimulationMove simulatedMove = Assert.Single(simulatedContour.Moves);

            Assert.Equal(importedMove.Start, simulatedMove.Start);
            Assert.Equal(importedMove.End, simulatedMove.End);
            Assert.Equal(importedMove.Line, simulatedMove.Line);
            Assert.Contains(timeline.Steps, step => step.Line == importedMove.Line &&
                step.Phase == PlaybackSound.Silent);
            Assert.Equal(new UnitPoint(30, 0), simulatedMove.End);
        }

        [Fact]
        public void EditingTheModelInvalidatesTheExistingToolPath()
        {
            CamCanvas canvas = new();
            canvas.Initialize();
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(5, 0)));
            OuterCloseShapeLeadPoint lead = new()
            {
                OriginalDrawObject = CloseShapeTool.CreateCloseShapeFromShapes([line]),
                DrawObjects = [line],
                LeadInPoint = new UnitPoint(0, 0),
                LeadOutPoint = new UnitPoint(5, 0),
                IsLiloPointOnShapeDifferent = true,
                LiPointOnShape = new UnitPoint(0, 0),
                LoPointOnShape = new UnitPoint(5, 0)
            };
            canvas.ToolPath = [new OriginLeadPoint(), lead];
            canvas.MarkToolPathCurrent();

            Assert.True(canvas.IsToolPathCurrent);
            canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer,
                LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(5, 0))));

            Assert.False(canvas.IsToolPathCurrent);
        }

        [Theory]
        [InlineData(0.00001, false)]
        [InlineData(0.00009, false)]
        [InlineData(0.00009, true)]
        public void PreviewJoinsTheRoundingGapBeforeAnArc(double gap, bool inches)
        {
            UnitPoint start = new(0, 0);
            UnitPoint arcStart = new(10, 0);
            UnitPoint end = new(15, 5);
            LineTool line = LineTool.GetLine(new LineParameter(start, new UnitPoint(10, -gap)));
            ArcTool arc = ArcTool.GetArc(new ArcParameter(new UnitPoint(10, 5), 5, arcStart, end, CommonEnums.EArc3PDirection.kCCW));
            OuterCloseShapeLeadPoint lead = new()
            {
                LeadInPoint = start,
                LeadOutPoint = end,
                IsLiloPointOnShapeDifferent = true,
                LiPointOnShape = start,
                LoPointOnShape = end,
                DrawObjects = [line, arc],
                OriginalDrawObject = CloseShapeTool.CreateCloseShapeFromShapes([line, arc])
            };

            string program = ExportGCodeCommand.BuildProgram([new OriginLeadPoint(), lead], preview: true, inches);

            double units = inches ? 25.4 : 1;
            EssiSimulationMove move = Assert.Single(GCodeProgram.Read(program, ajan: false).Contours.SelectMany(contour => contour.Moves),
                item => item.Center.HasValue);
            Assert.Equal((10 * units, 0d), (move.Start.XWhole, move.Start.YWhole));
            Assert.Equal(5 * units, move.Radius, 8);
        }

        [Theory]
        [InlineData(0.004, true, false, true)]
        [InlineData(0.004, false, false, true)]
        [InlineData(0.0001, false, true, true)]
        [InlineData(0.006, true, false, false)]
        [InlineData(0.006, false, false, false)]
        [InlineData(0.004, false, true, false)]
        public void OnlyRoundingGapsBetweenLinesAreClosed(double gap, bool preview, bool inches, bool closes)
        {
            UnitPoint start = new(0, 0);
            UnitPoint second = new(10, gap);
            UnitPoint end = new(10, 20);
            LineTool first = LineTool.GetLine(new LineParameter(start, new UnitPoint(10, 0)));
            LineTool last = LineTool.GetLine(new LineParameter(second, end));
            OuterCloseShapeLeadPoint lead = new()
            {
                LeadInPoint = start,
                LeadOutPoint = end,
                IsLiloPointOnShapeDifferent = true,
                LiPointOnShape = start,
                LoPointOnShape = end,
                DrawObjects = [first, last],
                OriginalDrawObject = CloseShapeTool.CreateCloseShapeFromShapes([first, last])
            };
            ToolPath path = [new OriginLeadPoint(), lead];

            if (closes)
            {
                string program = ExportGCodeCommand.BuildProgram(path, preview, inches);
                Assert.Contains($"G01 X{ExportGCodeCommand.Number(10 * (inches && !preview ? 25.4 : 1))} Y", program, StringComparison.Ordinal);
            }
            else
            {
                _ = Assert.Throws<InvalidDataException>(() => ExportGCodeCommand.BuildProgram(path, preview, inches));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AjanProgramHasAtMostThreeDecimals(bool inches)
        {
            UnitPoint start = new(1.00000003, -0.00001);
            UnitPoint end = new(106.0000000305, 20.12345678);
            LineTool line = LineTool.GetLine(new LineParameter(start, end));

            string ajan = ExportGCodeCommand.BuildProgram(PathOf(line, start, end), preview: false, inches);
            string preview = ExportGCodeCommand.BuildProgram(PathOf(line, start, end), preview: true, inches);

            Assert.DoesNotMatch(@"\.\d{4}|-0(?![.\d])", ajan);
            Assert.Contains(inches ? "X2692.4 Y511.136" : "X106 Y20.123", ajan, StringComparison.Ordinal);
            Assert.Contains("X106.0000000305 Y20.12345678", preview, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(500, 0.00005)]
        [InlineData(500, 0.0009)]
        [InlineData(500, 5)]
        [InlineData(5, 0.004)]
        [InlineData(5, 180)]
        [InlineData(5, 359.999)]
        [InlineData(5, 359.9)]
        [InlineData(5, 360)]
        [InlineData(0.004, 180)]
        [InlineData(0.004, 300)]
        [InlineData(0.05, 90)]
        public void AjanRoundingKeepsTheArcSweep(double radius, double degrees)
        {
            // Every start angle meets the rounding grid differently; none may turn a tiny arc into a full circle or lose a full one.
            for (double angle = 0.37; angle < 360; angle += 7.31)
            {
                foreach (int side in new[] { 1, -1 })
                {
                    UnitPoint center = new(612.34567, 598.76543);
                    UnitPoint start = At(angle);
                    UnitPoint end = degrees == 360 ? start : At(angle + (side * degrees));
                    ArcTool arc = ArcTool.GetArc(new ArcParameter(center, radius, start, end,
                        side > 0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW));

                    string program = ExportGCodeCommand.BuildProgram(PathOf(arc, start, end), preview: false, inches: false);

                    double cut = GCodeProgram.Read(program, ajan: true).Contours
                        .Where(contour => contour.ProgramMotion == ProgramMotionKind.Cut).Sum(contour => contour.Moves.Sum(move => move.Length));
                    double expected = 1 + (radius * degrees * Math.PI / 180);
                    Assert.True(Math.Abs(cut - expected) < 0.02, $"angle {angle}, side {side}: {cut} instead of {expected}\n{program}");

                    UnitPoint At(double at)
                    {
                        return new(center.XWhole + (radius * Math.Cos(at * Math.PI / 180)), center.YWhole + (radius * Math.Sin(at * Math.PI / 180)));
                    }
                }
            }
        }

        private static ToolPath PathOf(IDrawObject shape, UnitPoint start, UnitPoint end)
        {
            // The lead starts one unit away, so there is a cut even when the shape itself rounds to nothing.
            OuterCloseShapeLeadPoint lead = new()
            {
                LeadInPoint = new UnitPoint(start.XWhole - 1, start.YWhole),
                LeadOutPoint = end,
                IsLiloPointOnShapeDifferent = true,
                LiPointOnShape = start,
                LoPointOnShape = end,
                DrawObjects = [shape],
                OriginalDrawObject = CloseShapeTool.CreateCloseShapeFromShapes([shape])
            };
            return [new OriginLeadPoint(), lead];
        }

        [Theory]
        [InlineData("G90\nG00 X0 Y0\nM7\nG01 X5 Y0\nM8")]
        [InlineData("N5 G90\nN10 G00 X0 Y0\nN20 M07\nN30 G01 X5 Y0\nN40 M08")]
        [InlineData("%\nG90\nG00 X0 Y0\nM07\nG01 X5 Y0\nM08\n%")]
        public void AjanNcOpensLikeTheSameCamProgram(string program)
        {
            EssiSimulationJob nc = GCodeProgram.ReadFile("job.nc", program);
            Assert.True(nc.IsAjan);
            Assert.Equal(GCodeProgram.ReadFile("job.cam", program).Contours.Select(contour => contour.ProgramMotion),
                nc.Contours.Select(contour => contour.ProgramMotion));
        }

        [Fact]
        public void PercentMarkersAroundAPreviewProgramAreSkipped()
        {
            EssiSimulationJob job = GCodeProgram.ReadFile("job.gcode", "%\nG90\nG1X5F100\nM30\n%");
            Assert.Equal(3, Assert.Single(Assert.Single(job.Contours).Moves).Line);
        }

        [Fact]
        public void TinyFullCircleUsesThePreviousEndpoint()
        {
            EssiSimulationJob job = GCodeProgram.Read("G17G90G91.1\nG0X.001\nG2I-.001\nM2", ajan: false);
            EssiSimulationMove circle = Assert.Single(job.Contours[^1].Moves);
            Assert.Equal(0.001 * Math.Tau, circle.Length, 10);
            Assert.Equal(-.001, circle.At(.5).XWhole, 10);
            Assert.Equal(-Math.Tau, circle.Sweep, 10);
        }
    }
}
