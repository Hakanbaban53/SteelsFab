using SteelsFab.Pipe.Editors;
using SteelsFab.Pipe.Geometry;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class PipeDrawingTests
    {
        [Fact]
        public void FlatSurfaceDevelopmentUsesAnalyticZeroAngleWithoutArtificialSkew()
        {
            PipeCalculations engine = new();
            ArrayList geometry = [];
            ArrayList identifiers = [];
            ArrayList development = [];
            ArrayList developmentIdentifiers = [];

            engine.CalculatePipeOnFlatSurface(100, 200, 0, geometry, identifiers, development, developmentIdentifiers);

            Line[] lines = [.. development.Cast<Line>()];
            Assert.Equal(4, lines.Length);
            Assert.Equal(lines[2].GetStartPointX, lines[2].GetEndPointX, 12);
            _ = Assert.Throws<ArgumentOutOfRangeException>(() => engine.CalculatePipeOnFlatSurface(
                100, 200, 90, [], [], [], []));
        }

        [Fact]
        public void FlatSurfaceDevelopmentKeepsAdaptiveChordErrorWithinBudget()
        {
            const double radius = 100;
            const double angle = 45;
            PipeCalculations engine = new();
            ArrayList development = [];

            engine.CalculatePipeOnFlatSurface(radius * 2, 1000, angle,
                [], [], development, []);

            Line[] lines = [.. development.Cast<Line>()];
            double offset = 1000 - (radius * 2 * Math.Tan(angle * Math.PI / 180) / 2);
            double circumferenceRadius = radius;
            double maximumError = lines.Skip(2).Take(lines.Length - 3).Max(line =>
            {
                double middleY = (line.GetStartPointY + line.GetEndPointY) / 2;
                double theta = middleY / circumferenceRadius;
                double linearX = ((line.GetStartPointX + line.GetEndPointX) / 2) + offset;
                double exactX = radius * Math.Cos(theta) * Math.Tan(angle * Math.PI / 180);
                return Math.Abs(linearX - exactX);
            });

            Assert.InRange(maximumError, 0, 0.05 + 1e-9);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 3)]
        [InlineData(4, 3)]
        [InlineData(5, 2)]
        [InlineData(6, 2)]
        [InlineData(7, 2)]
        [InlineData(9, 3)]
        [InlineData(12, 1)]
        public void DrawingDefaultsBuildTheExistingModelAndDevelopments(int template, int numberOfDrawings)
        {
            PipeDrawingResult result = Calculate(template, PipeDrawingDefaults.Dimensions(template));
            Assert.Null(result.Error);
            Assert.Equal(numberOfDrawings, result.Drawings!.Length);
            Assert.All(result.Drawings, drawing => Assert.True(drawing.IsValid));
            Assert.True(PipeTemplateModel.TryGetBounds(result.Model!, out _, out _));
        }

        [Fact]
        public void ConeDevelopmentShowsItsAngleInDegrees()
        {
            PipeDrawingResult result = Calculate(12, PipeDrawingDefaults.Dimensions(12));
            Assert.Equal($"{PipeEditorText.PipeText("ConeAngle")} {PipeEditorText.Format(65.854)}°", result.Detail);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public void ConnectionDefaultsBuildFourDevelopments(int templateIndex)
        {
            PipeConnection.Template template = (PipeConnection.Template)templateIndex;
            double[] values = Array.ConvertAll(PipeConnection.DefaultDimensions(template), value => (double)value);
            PipeDrawingResult result = PipeConnection.Calculate(template, values);
            Assert.Null(result.Error);
            Assert.Equal(4, result.Drawings!.Length);
            Assert.All(result.Drawings, drawing => Assert.True(drawing.IsValid));
            Assert.True(PipeTemplateModel.TryGetBounds(result.Model!, out _, out _));
        }

        [Fact]
        public void PlaneDiagramSeatsEveryBranchOnThePlate()
        {
            PipeConnection.Template template = PipeConnection.Template.Plane;
            int height = PipeConnection.DefaultDimensions(template)[22];
            PipePreviewPart[] model = PipeConnection.BuildDiagramModel(template);
            PipePreviewPart[] branches = [.. model.Where(part => part.SelectionKey is >= 1 and <= 3)];

            Assert.Equal(3, branches.Length);
            Assert.All(branches, branch =>
            {
                Vector3[] rim = branch.RimLoops(includeInnerRims: false).Last();
                Assert.All(rim, point => Assert.InRange(point.Y, height - .001f, height + .001f));
            });
        }

        [Fact]
        public void ExpertDiagramSeatsBranchesOnTheLowerCylinderWall()
        {
            PipeConnection.Template template = PipeConnection.Template.Expert;
            int[] dimensions = PipeConnection.DefaultDimensions(template);
            float height = dimensions[22];
            float radius = dimensions[6] * .5f;
            PipePreviewPart[] model = PipeConnection.BuildDiagramModel(template);
            PipePreviewPart[] branches = [.. model.Where(part => part.SelectionKey is >= 1 and <= 3)];
            PipePreviewPart receiver = Assert.Single(model, part => part.SelectionKey == 4);

            Assert.Equal(3, branches.Length);
            Assert.All(branches, branch =>
            {
                Vector3[] rim = branch.RimLoops(includeInnerRims: false).Last();
                Assert.All(rim, point =>
                {
                    Assert.True(point.Y < height);
                    Assert.InRange(new Vector2(point.Y - height, point.Z).Length(), radius - .001f, radius + .001f);
                });
            });
            Assert.NotEmpty(receiver.OpeningEdges);
            Assert.All(receiver.OpeningEdges.SelectMany(edge => edge), point => Assert.True(point.Y < height));
        }

        [Fact]
        public void CylinderDevelopmentExportsBothCutEdgesAndOmitsSeamGuides()
        {
            double[] dimensions = [0, 100.5, 250.25];
            PipeDrawingResult result = Calculate(2, dimensions);
            PipeDevelopment drawing = Assert.Single(result.Drawings!);
            Assert.Equal(250.25, drawing.Width);
            Assert.Equal(100.5 * Math.PI, drawing.Height, 9);
            Assert.Equal(2, drawing.Lines.Count(line => line.GetRenk == 1));

            using MemoryStream stream = new();
            PipeCalculations.WriteDxf(stream, drawing.Lines);
            string dxf = Encoding.UTF8.GetString(stream.ToArray()).ReplaceLineEndings("\n");
            Assert.Equal(2, dxf.Split("\nPOLYLINE\n").Length - 1);
            Assert.Equal(4, dxf.Split("\nVERTEX\n").Length - 1);
            Assert.Contains("\n10\n-250.25\n", dxf, StringComparison.Ordinal);
            Assert.EndsWith("\n0\nEOF\n", dxf, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(0, 60, 1)]
        [InlineData(1, 60, 1)]
        [InlineData(2, 80, 1)]
        [InlineData(3, 60, 1)]
        [InlineData(0, 20, 3)]
        [InlineData(1, 20, 3)]
        [InlineData(2, 20, 3)]
        [InlineData(3, 20, 3)]
        public void BranchesThatLeanOnEachOtherShareOneHoleInTheMainPipe(int connection, double branchDiameter, int holes)
        {
            PipeConnection.Template template = (PipeConnection.Template)connection;
            double[] values = Array.ConvertAll(PipeConnection.DefaultDimensions(template), value => (double)value);
            values[10] = values[15] = values[20] = branchDiameter;
            Line[] cuts = [.. PipeConnection.Calculate(template, values).Drawings![0].Lines
                .Where(line => PipeCalculations.IsCutLine(line) && line.GetRenk > 1)];

            // A new outline starts wherever a line does not continue from the end of the one before it.
            int[] starts = [.. Enumerable.Range(0, cuts.Length).Where(i => i == 0 ||
                cuts[i].GetStartPointX != cuts[i - 1].GetEndPointX || cuts[i].GetStartPointY != cuts[i - 1].GetEndPointY)];
            Assert.Equal(holes, starts.Length);
            Assert.Equal(3, cuts.Select(line => line.GetRenk).Distinct().Count());
            for (int i = 0; i < starts.Length; i++)
            {
                Line last = cuts[(i + 1 < starts.Length ? starts[i + 1] : cuts.Length) - 1];
                Assert.Equal(cuts[starts[i]].GetStartPointX, last.GetEndPointX, 4);
                Assert.Equal(cuts[starts[i]].GetStartPointY, last.GetEndPointY, 4);
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void SelectedConnectionDevelopmentCopiesTheDxfEdgesInModelCoordinates(int selected)
        {
            PipeConnection.Template template = PipeConnection.Template.Expert;
            double[] values = Array.ConvertAll(PipeConnection.DefaultDimensions(template), value => (double)value);
            PipeDevelopment drawing = PipeConnection.Calculate(template, values).Drawings![selected];
            using MemoryStream output = new();
            PipeCalculations.WriteDxf(output, drawing.Lines);
            using StreamReader stream = new(new MemoryStream(output.ToArray()));
            (double X, double Y)[] vertices = [.. stream.ReadToEnd().ReplaceLineEndings("\n").Split("\nVERTEX\n").Skip(1)
                .Select(vertex => vertex.Split('\n')).Select(items =>
                    (X: double.Parse(items[3], System.Globalization.CultureInfo.InvariantCulture),
                     Y: double.Parse(items[5], System.Globalization.CultureInfo.InvariantCulture)))];

            LineTool[] copies = [.. PipeDevelopmentExport.CopyCutGeometry(drawing, 1).Cast<LineTool>()];
            LineTool[] inches = [.. PipeDevelopmentExport.CopyCutGeometry(drawing, 1 / 25.4).Cast<LineTool>()];
            Line[] expectedEnds = [.. drawing.Lines.Where(line => line.GetRenk != 1 &&
                (line.GetStartPointX != line.GetEndPointX || line.GetStartPointY != line.GetEndPointY))];
            Assert.NotEmpty(copies);
            Assert.Equal(expectedEnds.Length, copies.Length);
            for (int i = 0; i < copies.Length; i++)
            {
                LineParameter current = copies[i].LineParam;
                Assert.Equal(expectedEnds[i].GetStartPointX, current.StartPoint.XWhole, 8);
                Assert.Equal(expectedEnds[i].GetStartPointY, current.StartPoint.YWhole, 8);
                Assert.Contains(vertices, vertex => Math.Abs(vertex.X - current.EndPoint.XWhole) < .000001 &&
                    Math.Abs(vertex.Y - current.EndPoint.YWhole) < .000001);
                Assert.Equal(current.EndPoint.XWhole / 25.4, inches[i].LineParam.EndPoint.XWhole, 8);
                Assert.Equal(current.EndPoint.YWhole / 25.4, inches[i].LineParam.EndPoint.YWhole, 8);
            }
        }

        [Fact]
        public void InvalidCylinderLengthReturnsTheFieldAndNoGeometry()
        {
            PipeDrawingResult result = Calculate(2, [0, 110, 0]);
            Assert.Equal(2, result.ErrorField);
            Assert.Equal(PipeEditorText.PipeText("LengthMustBePositive"), result.Error);
            Assert.Null(result.Drawings);
            Assert.Null(result.Model);
        }

        [Theory]
        [InlineData(0, 2)]
        [InlineData(2, 4)]
        public void CylinderPreviewExposesRimsAndAxialWireSegments(float thickness, int rimCount)
        {
            Vector3 axis = new(0, 0, 100);
            PipePreviewPart tube = new(Vector3.Zero, axis, 20, 20, thickness, 0);

            Assert.Equal(rimCount, tube.RimLoops().Count());
            Assert.Equal(2, tube.RimLoops(includeInnerRims: false).Count());
            Assert.Empty(tube.OpeningEdges);
            (Vector3 Start, Vector3 End)[] wire = [.. tube.WireSegments()];
            Assert.Equal(8, wire.Length);
            Assert.All(wire, segment => Assert.Equal(axis, segment.End - segment.Start));
        }

        [Fact]
        public void SaddlePreviewExposesCutoutAsSegmentsAlongsideTheRims()
        {
            PipePreviewPart main = PipeCatalogArt.Drawing(6)[0];

            Assert.Equal(2, main.RimLoops().Count());
            Assert.NotEmpty(main.OpeningEdges);
            Assert.All(main.OpeningEdges, edge => Assert.Equal(2, edge.Length));
            Assert.True(main.WireSegments().Count() > 8);
        }

        private static PipeDrawingResult Calculate(int template, double[] dimensions)
        {
            Array.Resize(ref dimensions, 17);
            dimensions[16] = 360;
            ArrayList branches = [with(template == 9 ? PipeDrawingDefaults.VesselBranches() : [])];
            return PipeDrawing.Calculate(template, dimensions, branches, []);
        }
    }
}
