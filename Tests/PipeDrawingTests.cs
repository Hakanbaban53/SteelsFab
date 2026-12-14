using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using SteelsCAM.Pipe;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class PipeDrawingTests
{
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
    public void CylinderDevelopmentExportsBothCutEdgesAndOmitsSeamGuides()
    {
        double[] dimensions = [0, 100.5, 250.25];
        var result = Calculate(2, dimensions);
        var drawing = Assert.Single(result.Drawings);
        Assert.Equal(250.25, drawing.Width);
        Assert.Equal(100.5 * Math.PI, drawing.Height, 9);
        Assert.Equal(2, drawing.Lines.Count(line => line.GetRenk == 1));

        using var stream = new MemoryStream();
        Hesaplamalar.WriteDxf(stream, drawing.Lines);
        var dxf = Encoding.UTF8.GetString(stream.ToArray()).ReplaceLineEndings("\n");
        Assert.Equal(2, dxf.Split("\nPOLYLINE\n").Length - 1);
        Assert.Equal(4, dxf.Split("\nVERTEX\n").Length - 1);
        Assert.Contains("\n10\n-250.25\n", dxf);
        Assert.EndsWith("\n0\nEOF\n", dxf);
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
