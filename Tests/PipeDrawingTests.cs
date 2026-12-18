using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using SteelsCAM.Pipe;
using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class PipeDrawingTests
{
    [Fact]
    public void FlatSurfaceDevelopmentUsesAnalyticZeroAngleWithoutArtificialSkew()
    {
        var engine = new PipeCalculations();
        var geometry = new ArrayList();
        var identifiers = new ArrayList();
        var development = new ArrayList();
        var developmentIdentifiers = new ArrayList();

        engine.CalculatePipeOnFlatSurface(100, 200, 0, geometry, identifiers, development, developmentIdentifiers);

        var lines = development.Cast<Line>().ToArray();
        Assert.Equal(4, lines.Length);
        Assert.Equal(lines[2].GetStartPointX, lines[2].GetEndPointX, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.CalculatePipeOnFlatSurface(
            100, 200, 90, new ArrayList(), new ArrayList(), new ArrayList(), new ArrayList()));
    }

    [Fact]
    public void FlatSurfaceDevelopmentKeepsAdaptiveChordErrorWithinBudget()
    {
        const double radius = 100;
        const double angle = 45;
        var engine = new PipeCalculations();
        var development = new ArrayList();

        engine.CalculatePipeOnFlatSurface(radius * 2, 1000, angle,
            new ArrayList(), new ArrayList(), development, new ArrayList());

        var lines = development.Cast<Line>().ToArray();
        double offset = 1000 - radius * 2 * Math.Tan(angle * Math.PI / 180) / 2;
        double circumferenceRadius = radius;
        double maximumError = lines.Skip(2).Take(lines.Length - 3).Max(line =>
        {
            double middleY = (line.GetStartPointY + line.GetEndPointY) / 2;
            double theta = middleY / circumferenceRadius;
            double linearX = (line.GetStartPointX + line.GetEndPointX) / 2 + offset;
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
        var result = Calculate(template, PipeDrawingDefaults.Dimensions(template));
        Assert.Null(result.Error);
        Assert.Equal(numberOfDrawings, result.Drawings.Length);
        Assert.All(result.Drawings, drawing => Assert.True(drawing.IsValid));
        Assert.True(PipeTemplateModel.TryGetBounds(result.Model, out _, out _));
    }

    [Fact]
    public void ConeDevelopmentShowsItsAngleInDegrees()
    {
        var result = Calculate(12, PipeDrawingDefaults.Dimensions(12));
        Assert.Equal($" · {PipeEditorText.PipeText("ConeAngle")} {PipeEditorText.Format(65.854)}°", result.Detail);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ConnectionDefaultsBuildFourDevelopments(int templateIndex)
    {
        var template = (PipeConnection.Template)templateIndex;
        var values = Array.ConvertAll(PipeConnection.DefaultDimensions(template), value => (double)value);
        var result = PipeConnection.Calculate(template, values);
        Assert.Null(result.Error);
        Assert.Equal(4, result.Drawings.Length);
        Assert.All(result.Drawings, drawing => Assert.True(drawing.IsValid));
        Assert.True(PipeTemplateModel.TryGetBounds(result.Model, out _, out _));
    }

    [Fact]
    public void PlaneDiagramSeatsEveryBranchOnThePlate()
    {
        var template = PipeConnection.Template.Plane;
        var height = PipeConnection.DefaultDimensions(template)[22];
        var model = PipeConnection.BuildDiagramModel(template);
        var branches = model.Where(part => part.SelectionKey is >= 1 and <= 3).ToArray();

        Assert.Equal(3, branches.Length);
        Assert.All(branches, branch =>
        {
            var rim = branch.RimLoops(includeInnerRims: false).Last();
            Assert.All(rim, point => Assert.InRange(point.Y, height - .001f, height + .001f));
        });
    }

    [Fact]
    public void ExpertDiagramSeatsBranchesOnTheLowerCylinderWall()
    {
        var template = PipeConnection.Template.Expert;
        int[] dimensions = PipeConnection.DefaultDimensions(template);
        float height = dimensions[22];
        float radius = dimensions[6] * .5f;
        var model = PipeConnection.BuildDiagramModel(template);
        var branches = model.Where(part => part.SelectionKey is >= 1 and <= 3).ToArray();
        var receiver = Assert.Single(model, part => part.SelectionKey == 4);

        Assert.Equal(3, branches.Length);
        Assert.All(branches, branch =>
        {
            var rim = branch.RimLoops(includeInnerRims: false).Last();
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
        var result = Calculate(2, dimensions);
        var drawing = Assert.Single(result.Drawings);
        Assert.Equal(250.25, drawing.Width);
        Assert.Equal(100.5 * Math.PI, drawing.Height, 9);
        Assert.Equal(2, drawing.Lines.Count(line => line.GetRenk == 1));

        using var stream = new MemoryStream();
        PipeCalculations.WriteDxf(stream, drawing.Lines);
        var dxf = Encoding.UTF8.GetString(stream.ToArray()).ReplaceLineEndings("\n");
        Assert.Equal(2, dxf.Split("\nPOLYLINE\n").Length - 1);
        Assert.Equal(4, dxf.Split("\nVERTEX\n").Length - 1);
        Assert.Contains("\n10\n-250.25\n", dxf);
        Assert.EndsWith("\n0\nEOF\n", dxf);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void SelectedConnectionDevelopmentCopiesTheDxfEdgesInModelCoordinates(int selected)
    {
        var template = PipeConnection.Template.Expert;
        var values = Array.ConvertAll(PipeConnection.DefaultDimensions(template), value => (double)value);
        var drawing = PipeConnection.Calculate(template, values).Drawings[selected];
        using var output = new MemoryStream();
        PipeCalculations.WriteDxf(output, drawing.Lines);
        using var stream = new StreamReader(new MemoryStream(output.ToArray()));
        var vertices = stream.ReadToEnd().ReplaceLineEndings("\n").Split("\nVERTEX\n").Skip(1)
            .Select(vertex => vertex.Split('\n')).Select(items =>
                (X: double.Parse(items[3], System.Globalization.CultureInfo.InvariantCulture),
                 Y: double.Parse(items[5], System.Globalization.CultureInfo.InvariantCulture))).ToArray();

        var copies = PipeDevelopmentExport.CopyCutGeometry(drawing, 1).Cast<LineTool>().ToArray();
        var inches = PipeDevelopmentExport.CopyCutGeometry(drawing, 1 / 25.4).Cast<LineTool>().ToArray();
        var expectedEnds = drawing.Lines.Where(line => line.GetRenk != 1 &&
            (line.GetStartPointX != line.GetEndPointX || line.GetStartPointY != line.GetEndPointY)).ToArray();
        Assert.NotEmpty(copies);
        Assert.Equal(expectedEnds.Length, copies.Length);
        for (int i = 0; i < copies.Length; i++)
        {
            var current = copies[i].LineParam;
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
        var result = Calculate(2, [0, 110, 0]);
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
        var axis = new Vector3(0, 0, 100);
        var tube = new PipePreviewPart(Vector3.Zero, axis, 20, 20, thickness, 0);

        Assert.Equal(rimCount, tube.RimLoops().Count());
        Assert.Equal(2, tube.RimLoops(includeInnerRims: false).Count());
        Assert.Empty(tube.OpeningEdges);
        var wire = tube.WireSegments().ToArray();
        Assert.Equal(8, wire.Length);
        Assert.All(wire, segment => Assert.Equal(axis, segment.End - segment.Start));
    }

    [Fact]
    public void SaddlePreviewExposesCutoutAsSegmentsAlongsideTheRims()
    {
        var main = PipeCatalogArt.Drawing(6)[0];

        Assert.Equal(2, main.RimLoops().Count());
        Assert.NotEmpty(main.OpeningEdges);
        Assert.All(main.OpeningEdges, edge => Assert.Equal(2, edge.Length));
        Assert.True(main.WireSegments().Count() > 8);
    }

    private static PipeDrawingResult Calculate(int template, double[] dimensions)
    {
        Array.Resize(ref dimensions, 17);
        dimensions[16] = 360;
        var branches = new ArrayList(template == 9 ? PipeDrawingDefaults.VesselBranches() : Array.Empty<VesselRadialPipes>());
        return PipeDrawing.Calculate(template, dimensions, branches, new ArrayList());
    }
}
