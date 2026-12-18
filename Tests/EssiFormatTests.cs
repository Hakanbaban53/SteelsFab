using System;
using System.IO;
using System.Linq;
using System.Text;
using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class EssiFormatTests
{
    [Fact]
    public void AGroupedProgramCanContainContoursWithoutAPartIdentifier()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", "standard-reference.mpg");
        var importer = new ESSIImportExport();
        var groups = importer.OpenAllEssiShapes(path).GroupBy(shape => shape.CamShapeId).ToArray();
        Assert.Contains(groups, group => string.IsNullOrEmpty(group.Key));
        Assert.Contains(groups, group => group.Key?.Contains('|') == true);

        foreach (var group in groups)
            Assert.NotNull(importer.ProcessEssiCloseShapeToCreateCamShapes(group.ToList(), true, out _));
    }

    [Fact]
    public void LegacyHeaderPreservesSheetMaterialAndOrigin()
    {
        const string text = "AJANCAM V1\nSheet 500X300\nSteel\nMild\n6\n2\nOrigin 1.5|2.5\n4\n";
        using var reader = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(text)));
        string line = "3";
        int number = 3;
        string shape = string.Empty;
        var header = ESSIImportExport.ReadEssiComment(reader, ref line, ref number, ref shape);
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

    [Fact]
    public void ArcUsesTheOriginalPositionForBothOffsetPairs()
    {
        var position = new UnitPoint(10, 20);
        var points = ESSIImportExport.ReadMove("+100-50+75+25-#+10-30", ref position, out var bevel);
        Assert.Collection(points,
            endpoint => { Assert.Equal(20, endpoint.XWhole); Assert.Equal(15, endpoint.YWhole); },
            center => { Assert.Equal(17.5, center.XWhole); Assert.Equal(22.5, center.YWhole); });
        Assert.Equal(points[0], position);
        Assert.Equal(10, bevel.XWhole);
        Assert.Equal(-30, bevel.YWhole);
        Assert.Empty(ESSIImportExport.ReadMove("39", ref position, out _));
        Assert.Equal(points[0], position);
    }
}
