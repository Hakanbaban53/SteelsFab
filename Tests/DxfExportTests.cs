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
	public void ReadsRationalSplineWeightsThroughTheDrawingConversion()
	{
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(CreateSplineDxf("10\n100\n20\n0\n30\n0\n41\n1\n10\n100\n20\n100\n30\n0\n41\n0.7071067812\n10\n0\n20\n100\n30\n0\n41\n1")));
		var document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
		var entity = Assert.Single(document.entities.method_12().OfType<DXFLibrary.SpLine>());
		Assert.Equal(3, entity.Weights.Count);
		Assert.Equal(1f, entity.Weights[0], precision: 6);
		Assert.Equal(0.7071067812f, entity.Weights[1], precision: 6);
		Assert.Equal(1f, entity.Weights[2], precision: 6);

		var splineTool = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(entity));
		var writtenEntity = Assert.IsType<DXFLibrary.SpLine>(splineTool.GetDXFEntity());
		Assert.Equal(entity.Weights, writtenEntity.Weights);
		var closestPoint = splineTool.SplineParam.SplinePoints
			.OrderBy(point => Math.Abs(point.X - 70.7106781187) + Math.Abs(point.Y - 70.7106781187))
			.First();
		Assert.InRange(closestPoint.X, 70.0, 72.0);
		Assert.InRange(closestPoint.Y, 70.0, 72.0);
	}

	[Fact]
	public void ReadsSplineWithoutWeightsAsAnUnweightedSpline()
	{
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(CreateSplineDxf("10\n100\n20\n0\n30\n0\n10\n100\n20\n100\n30\n0\n10\n0\n20\n100\n30\n0")));
		var document = DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken);
		var entity = Assert.Single(document.entities.method_12().OfType<DXFLibrary.SpLine>());
		var splineTool = Assert.IsType<SplineTool>(DXFImportExportExtended.DrawSPLineDXF(entity));

		var closestPoint = splineTool.SplineParam.SplinePoints
			.OrderBy(point => Math.Abs(point.X - 75) + Math.Abs(point.Y - 75))
			.First();
		Assert.InRange(closestPoint.X, 74.0, 76.0);
		Assert.InRange(closestPoint.Y, 74.0, 76.0);
	}

	[Fact]
	public void RejectsSplineWithAnIncompleteWeightList()
	{
		using var input = new MemoryStream(Encoding.ASCII.GetBytes(CreateSplineDxf("41\n1\n10\n100\n20\n0\n30\n0\n10\n100\n20\n100\n30\n0\n10\n0\n20\n100\n30\n0")));
		Assert.Throws<InvalidDataException>(() => DXFLibrary.Reader.Read(input, TestContext.Current.CancellationToken));
	}

	[Fact]
	public void AppliesNegativeInsertRotationToBlockGeometry()
	{
		var block = new DXFLibrary.Block();
		block.AddEntity(new DXFLibrary.Line(0, 0, 10, 0, 0));
		block.SetName("ROTATED");
		var blocks = new DXFLibrary.Blocks();
		blocks.addBlock(block);

		var insert = new DXFLibrary.Insert("ROTATED", 0, 0, 0, 0, 0, 1, 1, 1, -90);
		var insertTool = Assert.IsType<InsertTool>(DXFImportExportExtended.DrawInsertDXF(insert, blocks, bool_0: false));
		var line = Assert.IsType<LineTool>(Assert.Single(insertTool.InsertParam.InsertObjects));

		Assert.Equal(0, line.LineParam.StartPoint.XWhole, 8);
		Assert.Equal(0, line.LineParam.StartPoint.YWhole, 8);
		Assert.Equal(0, line.LineParam.EndPoint.XWhole, 8);
		Assert.Equal(-10, line.LineParam.EndPoint.YWhole, 8);
	}

	private static string CreateSplineDxf(string controlPointData)
	{
		return $"0\nSECTION\n2\nENTITIES\n0\nSPLINE\n70\n0\n71\n2\n72\n6\n73\n3\n40\n0\n40\n0\n40\n0\n40\n1\n40\n1\n40\n1\n{controlPointData}\n0\nENDSEC\n0\nEOF\n";
	}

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
