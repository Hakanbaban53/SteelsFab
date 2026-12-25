using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Toolpaths;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class EssiFormatTests
    {
        [Fact]
        public void AGroupedProgramCanContainContoursWithoutAPartIdentifier()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", "standard-reference.mpg");
            IGrouping<string, EssiCloseShape>[] groups = [.. ESSIImportExport.OpenAllEssiShapes(path).GroupBy(shape => shape.CamShapeId)];
            Assert.Contains(groups, group => string.IsNullOrEmpty(group.Key));
            Assert.Contains(groups, group => group.Key?.Contains('|', StringComparison.Ordinal) == true);

            foreach (IGrouping<string, EssiCloseShape> group in groups)
            {
                Assert.NotNull(ESSIImportExport.ProcessEssiCloseShapeToCreateCamShapes([.. group], true, out _));
            }
        }

        [Fact]
        public void LegacyHeaderPreservesSheetMaterialAndOrigin()
        {
            const string text = "AJANCAM V1\nSheet 500X300\nSteel\nMild\n6\n2\nOrigin 1.5|2.5\n4\n";
            using StreamReader reader = new(new MemoryStream(Encoding.UTF8.GetBytes(text)));
            string? line = "3";
            int number = 3;
            string shape = string.Empty;
            EssiHeaderDetail? header = ESSIImportExport.ReadEssiComment(reader, ref line, ref number, ref shape);
            Assert.NotNull(header);
            Assert.Equal(500, header.SheetWidth);
            Assert.Equal(300, header.SheetHeight);
            Assert.Equal(6, header.MaterialThickness);
            Assert.Equal("Steel", header.MaterialName);
            Assert.Equal("Mild", header.MaterialType);
            Assert.Equal(1.5, header.OriginPoint.XWhole);
            Assert.Equal(2.5, header.OriginPoint.YWhole);
            Assert.Equal("4", line);
            Assert.Equal(11, number);
            Assert.Empty(shape);
        }

        [Theory]
        [InlineData("3\nAJANCAM V1\nSheet 500X300\n")]
        [InlineData("5\n+10+20\n")]
        [InlineData("7\n+10+20\n")]
        [InlineData("7\n+10+20\n+20+0\n")]
        [InlineData("9\n+10+20\n")]
        [InlineData("9\n+10+20\n+20+0\n")]
        public void UnterminatedEssiBlocksDoNotCreateContours(string commands)
        {
            using StringReader reader = new(commands);
            EssiSimulationJob job = EssiSimulationJob.Read(reader);
            Assert.True(job.IsIncomplete);
            Assert.Null(job.Header);
            Assert.Empty(job.Contours);

            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-essi-import-");
            try
            {
                string path = Path.Combine(directory.FullName, "interrupted.mpg");
                File.WriteAllText(path, commands);
                Assert.Empty(ESSIImportExport.OpenAllEssiShapes(path));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData("7", "8")]
        [InlineData("9", "10")]
        public void FeedCommandsInsideEssiBlocksPreserveTheImportedGeometry(string start, string end)
        {
            string prefix = $"5\n+50+50\n6\n{start}\n+10+20\n";
            string suffix = $"+20+0\n+0+20\n{end}\n";
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-essi-feed-");
            try
            {
                string path = Path.Combine(directory.FullName, "feed.mpg");
                File.WriteAllText(path, prefix + suffix);
                EssiCloseShape original = Assert.Single(ESSIImportExport.OpenAllEssiShapes(path));

                File.WriteAllText(path, prefix + "39\n1500\n" + suffix);
                EssiCloseShape withFeed = Assert.Single(ESSIImportExport.OpenAllEssiShapes(path));

                Assert.NotEmpty(original.DrawingShapes);
                Assert.Equal(original.DrawingShapes.Select(shape => shape.GetType()),
                    withFeed.DrawingShapes.Select(shape => shape.GetType()));
                Assert.Equal(original.LeadInOutPoint.LeadOutPoint, withFeed.LeadInOutPoint.LeadOutPoint);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void InvalidSheetHeaderLeavesSimulationGeometryReadable()
        {
            const string commands = "3\nAJANCAM V1\nSheet invalid\n4\n7\n+10+20\n+10+0\n8\n";
            using StringReader reader = new(commands);
            EssiSimulationJob job = EssiSimulationJob.Read(reader);

            Assert.False(job.IsIncomplete);
            Assert.Null(job.Header);
            Assert.Equal(2, Assert.Single(job.Contours).Moves.Count);
        }

        [Fact]
        public void SimulationMoveEqualityIncludesArcDirectionAndSourceLine()
        {
            UnitPoint start = new(1, 2);
            UnitPoint end = new(3, 4);
            UnitPoint center = new(1, 4);
            EssiSimulationMove move = new(start, end, center, true, UnitPoint.Empty, 8);
            EssiSimulationMove same = new(start, end, center, true, UnitPoint.Empty, 8);
            EssiSimulationMove reverse = new(start, end, center, false, UnitPoint.Empty, 8);
            EssiSimulationMove movedLine = new(start, end, center, true, UnitPoint.Empty, 9);
            EssiSimulationMove straight = new(start, end, null, true, UnitPoint.Empty, 8);

            Assert.Equal(same, move);
            Assert.Equal(same.GetHashCode(), move.GetHashCode());
            Assert.True(move.Equals((object)same));
            Assert.NotEqual(reverse, move);
            Assert.NotEqual(movedLine, move);
            Assert.NotEqual(straight, move);
        }

        [Fact]
        public void DebugSuffixRemovalPreservesJobPathCasing()
        {
            string debug = Path.Combine("Jobs", "MixedCase-DeBuG.MPG");

            Assert.Equal(Path.Combine("Jobs", "MixedCase.MPG"), ESSIImportExport.GenerateFileNameWithoutDebug(debug));
            Assert.Equal("MixedCase.MPG", ESSIImportExport.GenerateFileNameWithoutDebug("MixedCase-DeBuG.MPG"));
        }

        [Fact]
        public void ArcUsesTheOriginalPositionForBothOffsetPairs()
        {
            UnitPoint position = new(10, 20);
            List<UnitPoint> points = ESSIImportExport.ReadMove("+100-50+75+25-#+10-30", ref position, out UnitPoint bevel);
            Assert.Collection(points,
                endpoint => { Assert.Equal(20, endpoint.XWhole); Assert.Equal(15, endpoint.YWhole); },
                center => { Assert.Equal(17.5, center.XWhole); Assert.Equal(22.5, center.YWhole); });
            Assert.Equal(points[0], position);
            Assert.Equal(10, bevel.XWhole);
            Assert.Equal(-30, bevel.YWhole);
            Assert.Empty(ESSIImportExport.ReadMove("39", ref position, out _));
            Assert.Equal(points[0], position);
        }

        [Theory]
        [InlineData(BevelCuttingType.Top, "#-105+27", 27)]
        [InlineData(BevelCuttingType.Bottom, "#-105-31", -31)]
        internal void BevelAnglesRoundTripThroughTheMoveReader(BevelCuttingType cut, string expectedSuffix, double tilt)
        {
            BevelVGroove bevel = new() { TopAngle = 27, BottomAngle = -31 };
            string suffix = EssiHelper.FormatBevel(bevel, -105, cut, "#+0+0");

            UnitPoint position = new(5, 5);
            UnitPoint endpoint = Assert.Single(ESSIImportExport.ReadMove("+20-10" + suffix, ref position, out UnitPoint axes));

            Assert.Equal(expectedSuffix, suffix);
            Assert.Equal(new UnitPoint(7, 4), endpoint);
            Assert.Equal(endpoint, position);
            Assert.Equal(new UnitPoint(-105, tilt), axes);
        }

        [Fact]
        public void MissingAndLevelBevelsKeepTheirDistinctEssiCommands()
        {
            const string neutral = "#+0+0";
            BevelVGroove level = new();
            BevelVGroove topOnly = new() { TopAngle = 20, TopHeight = 2 };

            Assert.Equal(neutral, EssiHelper.FormatBevel(null, 32, BevelCuttingType.Top, neutral));
            Assert.Empty(EssiHelper.FormatStationaryBevel(null, 32, BevelCuttingType.Top, neutral));
            Assert.Equal("#+32+0", EssiHelper.FormatTransition(level, 32, neutral));
            Assert.Equal("+0+0#+32+0", EssiHelper.FormatStationaryTransition(level, 32, neutral, includeZeroTilt: false));
            Assert.Equal("+0+0#+32+20", EssiHelper.FormatStationaryTransition(topOnly, 32, neutral, includeZeroTilt: true));
            Assert.Equal(neutral, EssiHelper.FormatBevel(topOnly, 32, BevelCuttingType.Side, neutral));
        }

        [Fact]
        public void AxisProgramNormalizationRejectsAnUnterminatedCut()
        {
            StringBuilder incomplete = new("7\n+10+20#+10+15\n");

            _ = Assert.Throws<InvalidDataException>(() => ExportEssiCommand.PrepareAxisProgram(incomplete));
        }
    }
}
