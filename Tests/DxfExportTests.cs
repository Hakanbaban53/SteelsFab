using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class DxfExportTests
{
    [Fact]
    public void ReadsLegacyR12EntitiesInTurkishCulture()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            using var input = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF"));
            var document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
            Assert.True(input.CanRead);
            Assert.Contains("Steel's CAM", document.CreatedBy);
            var entities = document.entities.method_12().Cast<DXFLibrary.Entity>().ToArray();
            Assert.Collection(entities,
                entity =>
                {
                    var line = Assert.IsType<DXFLibrary.Line>(entity);
                    Assert.Equal((1.25, -7.5, 13.75, -7.5), (line.StartX, line.StartY, line.EndX, line.EndY));
                },
                entity =>
                {
                    var circle = Assert.IsType<DXFLibrary.Circle>(entity);
                    Assert.Equal((8.25, 10.5, 2.75), (circle.X, circle.Y, circle.Radius));
                },
                entity =>
                {
                    var arc = Assert.IsType<DXFLibrary.Arc>(entity);
                    Assert.Equal((8.25, 10.5, 4.25, 350.0, 25.0), (arc.X, arc.Y, arc.Radius, arc.StartAngle, arc.EndAngle));
                });
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Theory]
    [InlineData("not a DXF drawing")]
    [InlineData("0\nSECTION\n2\nCLASSES\n")]
    [InlineData("0\nSECTION\n2\nENTITIES\n0\nLINE\n10\n1.25\n")]
    public void InvalidOrTruncatedDrawingsFailWithoutClosingTheInput(string content)
    {
        using var input = new MemoryStream(Encoding.ASCII.GetBytes(content));
        Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
        Assert.True(input.CanRead);
    }

    [Fact]
    public void ExportReplacesAnExistingFileAndPreservesLegacyCommentsAndCoordinates()
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-dxf-");
        try
        {
            var path = Path.Combine(directory.FullName, "ölçü.dxf");
            File.WriteAllText(path, "previous file");
            var document = new DxfDocument();
            var line = new Line(new Vector2(1.25, -7.5), new Vector2(13.75, -7.5));
            line.SetDxfComment("cutting");
            document.AddEntity(line);

            Assert.True(DxfExportCompatibility.Save(document, path));
            Assert.Contains("\n999\ncutting\n", File.ReadAllText(path).ReplaceLineEndings("\n"));
            Assert.Single(Directory.EnumerateFiles(directory.FullName));
            var reopened = DxfDocument.Load(path);
            var savedLine = Assert.Single(reopened.Entities.Lines);
            Assert.Equal(line.StartPoint, savedLine.StartPoint);
            Assert.Equal(line.EndPoint, savedLine.EndPoint);
            using var stream = File.OpenRead(path);
            var imported = DXFLibrary.Reader.Read(stream, TestContext.Current.CancellationToken);
            var legacyLine = Assert.Single(imported.entities.method_12().OfType<DXFLibrary.Line>());
            Assert.Equal((1.25, -7.5, 13.75, -7.5), (legacyLine.StartX, legacyLine.StartY, legacyLine.EndX, legacyLine.EndY));
            Assert.Equal("cutting", legacyLine.Comment);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
