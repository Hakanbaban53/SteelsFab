using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using ProtoBuf;
using SkiaSharp;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.RotatingCalipers;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class CadGeometryTests
{
    [Fact]
    public void CamReportLabelChecksThePartAndItsHolesWithoutACanvas()
    {
        var center = new UnitPoint(0, 0);
        var part = new CAMShapeTool
        {
            ShapeParam = new CAMShapeParameter
            {
                ClosedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(CircleTool.GetCircle(new CircleParameter(center, 20))),
                ClosedShapeInnerObjects = [CloseShapeTool.CreateCloseShapeFromDrawObject(CircleTool.GetCircle(new CircleParameter(center, 5)))]
            }
        };

        Assert.True(part.ContainsMaterialPoint(new UnitPoint(10, 0)));
        Assert.False(part.ContainsMaterialPoint(center));
        Assert.False(part.ContainsMaterialPoint(new UnitPoint(25, 0)));
    }

    [Fact]
    public void CamTransferChecksClosurePositionAndOperationRoles()
    {
        static LineTool Line(double x1, double y1, double x2, double y2) =>
            LineTool.GetLine(new LineParameter(new UnitPoint(x1, y1), new UnitPoint(x2, y2)));

        var mark = Line(31, 31, 52, 31);
        mark.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
        var hole = CircleTool.GetCircle(new CircleParameter(new UnitPoint(15, 15), 5));
        List<IDrawObject> source =
        [
            Line(0, 0, 200, 0), Line(200, 0, 200, 100), Line(200, 100, 0, 100), Line(0, 100, 0, 0),
            hole, mark
        ];
        var validated = PartTransferGeometry.Check(source);
        Assert.NotNull(validated);

        var part = new CAMShapeTool(source.CloneWithSameId());
        Assert.NotNull(part.CAMShapeParam.ClosedShapeOuterLayer);
        Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects);
        Assert.Single(part.CAMShapeParam.MarkingShapes);
        Assert.True(validated.Matches([part], 0.1));

        var markInPart = Assert.Single(Assert.Single(part.CAMShapeParam.MarkingShapes).CloseShapeParam.DrawingObjects);
        part.CAMShapeParam.OpenShapes.Add(Assert.Single(part.CAMShapeParam.MarkingShapes));
        part.CAMShapeParam.MarkingShapes.Clear();
        Assert.False(validated.Matches([part], 0.1));
        part.CAMShapeParam.MarkingShapes.Add(Assert.Single(part.CAMShapeParam.OpenShapes));
        part.CAMShapeParam.OpenShapes.Clear();
        Assert.Same(markInPart, Assert.Single(Assert.Single(part.CAMShapeParam.MarkingShapes).CloseShapeParam.DrawingObjects));
        Assert.True(validated.Matches([part], 0.1));

        var holeInPart = Assert.Single(Assert.Single(part.CAMShapeParam.ClosedShapeInnerObjects).CloseShapeParam.DrawingObjects);
        holeInPart.Move(new UnitPoint(3, 0));
        Assert.False(validated.Matches([part], 0.1));
        Assert.Null(PartTransferGeometry.Check([Line(0.09, 0, 200, 0), .. source.Skip(1)]));
    }

    [Fact]
    public void CamTransferRetainsMarkingInsideNestedInserts()
    {
        var mark = LineTool.GetLine(new LineParameter(new UnitPoint(10, 10), new UnitPoint(20, 10)));
        mark.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
        var inner = InsertTool.GetInsert(new InsertParameter(0, 0, [mark], moveObjects: false));
        var outer = InsertTool.GetInsert(new InsertParameter(0, 0, [inner], moveObjects: false));
        List<IDrawObject> shapes = [outer];

        var expanded = Assert.IsType<LineTool>(Assert.Single(shapes.ExpandInsertsForTransfer()));
        Assert.Equal(CommonEnums.eOperationMode.Marking, expanded.OperationMode.Mode);
        Assert.Equal(mark.LineParam.StartPoint, expanded.LineParam.StartPoint);
        Assert.Equal(mark.LineParam.EndPoint, expanded.LineParam.EndPoint);
    }

    [Theory]
    [InlineData(15, true)]
    [InlineData(5, false)]
    [InlineData(3, false)]
    public void CamTransferRejectsCutContoursThatTouchOrCross(double distanceFromEdge, bool expected)
    {
        var outer = CircleTool.GetCircle(new CircleParameter(new UnitPoint(50, 50), 50));
        var inner = CircleTool.GetCircle(new CircleParameter(new UnitPoint(distanceFromEdge, 50), 5));
        List<IDrawObject> source = [outer, inner];
        var validated = PartTransferGeometry.Check(source);
        Assert.NotNull(validated);

        var part = new CAMShapeTool([outer.Clone()]);
        part.CAMShapeParam.ClosedShapeInnerObjects.Add(new CAMShapeTool([inner.Clone()]).CAMShapeParam.ClosedShapeOuterLayer);
        Assert.Equal(expected, validated.Matches([part], 0.1));
    }

    [Fact]
    public void PreRenameBinaryDrawingKeepsItsDimensionGeometry()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-dimension.bin");
        var dimension = SerializationHelper.ProtoDeserialize<CompositeDimensionParameter>(path);

        Assert.NotNull(dimension);
        Assert.Equal("Old drawing measurement", dimension.DimensionText);
        Assert.Equal(23.75, dimension.MousePoint.XWhole);
        Assert.Equal(-2.5, dimension.MousePoint.YWhole);
    }

    [Fact]
    public void LegacyDrawingFontKeepsItsNameSizeAndStyleWithoutGdi()
    {
        // A .NET Framework System.Drawing.Font serialized by the former drawing format.
        byte[] legacy = Convert.FromBase64String(
            "AAEAAAD/////AQAAAAAAAAAMAgAAAFFTeXN0ZW0uRHJhd2luZywgVmVyc2lvbj00LjAuMC4wLCBDdWx0dXJlPW5ldXRyYWwsIFB1YmxpY0tleVRva2VuPWIwM2Y1ZjdmMTFkNTBhM2EFAQAAABNTeXN0ZW0uRHJhd2luZy5Gb250BAAAAAROYW1lBFNpemUFU3R5bGUEVW5pdAEABAQLGFN5c3RlbS5EcmF3aW5nLkZvbnRTdHlsZQIAAAAbU3lzdGVtLkRyYXdpbmcuR3JhcGhpY3NVbml0AgAAAAIAAAAGAwAAAAVBcmlhbAAASEEF/P///xhTeXN0ZW0uRHJhd2luZy5Gb250U3R5bGUBAAAAB3ZhbHVlX18ACAIAAAADAAAABfv///8bU3lzdGVtLkRyYXdpbmcuR3JhcGhpY3NVbml0AQAAAAd2YWx1ZV9fAAgCAAAAAwAAAAs=");

        using var stream = new MemoryStream(legacy);
#pragma warning disable SYSLIB0011
        var formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter { Binder = LegacyDrawingBinder.Instance };
        var imported = Assert.IsType<LegacyDrawingFont>(formatter.Deserialize(stream));
#pragma warning restore SYSLIB0011
        Assert.Equal("Arial", imported.Font.FamilyName);
        Assert.Equal(12.5f, imported.Font.Size);
        Assert.Equal(CadFontStyle.Bold | CadFontStyle.Italic, imported.Font.Style);
    }

    [Theory]
    [InlineData(4, 3, -3, 4)]
    [InlineData(0, 0, 0, 0)]
    public void LxdCoordinateRotationPreservesTheArcBulge(double x, double y, double expectedX, double expectedY)
    {
        var coordinate = new LXDCordinates(new UnitPoint(x, y), -0.5);
        coordinate.Rotate(Matrix.CreateRotation(Math.PI / 2));

        Assert.Equal(expectedX, coordinate.X, 10);
        Assert.Equal(expectedY, coordinate.Y, 10);
        Assert.Equal(-0.5, coordinate.Bulge);
    }

    [Fact]
    public void BevelSurfaceHolePointLiesInsideAConcaveContourInEitherWinding()
    {
        var contour = new[] { new Point(0, 0), new Point(5, 0), new Point(5, 1),
            new Point(1, 1), new Point(1, 5), new Point(0, 5) }.ToList();

        Assert.Equal(new Point(2.5, 0.004), GeometryHelper.GetAnyPointInside(contour));

        contour.Reverse();
        Assert.Equal(new Point(0.5, 4.996), GeometryHelper.GetAnyPointInside(contour));
    }

    [Fact]
    public void UnitPointRetainsFullPrecisionAndProtobufFieldNumbers()
    {
        byte[] legacyPoint = [0x09, 0, 0, 0, 0, 0, 0, 0xF4, 0x3F, 0x11, 0, 0, 0, 0, 0, 0, 0x04, 0xC0];
        using var fixture = new MemoryStream(legacyPoint);
        var origin = Serializer.Deserialize<UnitPoint>(fixture);
        Assert.Equal(1.25, origin.XWhole);
        Assert.Equal(-2.5, origin.YWhole);
        Assert.True(origin.IsConnected(new UnitPoint(1.2500005, -2.5), .000001));
        Assert.False(origin.IsConnected(new UnitPoint(1.25001, -2.5), .000001));

        using var saved = new MemoryStream();
        Serializer.Serialize(saved, origin);
        Assert.Equal(legacyPoint, saved.ToArray());
    }

    [Fact]
    public void OrientedBoundsPreserveTheAreaOfARotatedRectangle()
    {
        var points = new[] { (0, 0), (8, 0), (8, 3), (0, 3), (4, 1) }.Select(point =>
        {
            var (x, y) = point;
            return new UnitPoint((x - y) / Math.Sqrt(2), (x + y) / Math.Sqrt(2));
        }).ToList();
        var result = CCOMBBGenerator.CreateOrientedBoundingBox(points);
        Assert.NotNull(result);
        Assert.Equal(4, result.OBB.Count);
        double twiceArea = result.OBB.Select((p, i) =>
        {
            var next = result.OBB[(i + 1) % result.OBB.Count];
            return p.XWhole * next.YWhole - p.YWhole * next.XWhole;
        }).Sum();
        Assert.Equal(24, Math.Abs(twiceArea) / 2, 7);
    }

    [Fact]
    public void IntersectionIncludesTouchingEdgesAtLegacyPrecision()
    {
        var origin = new RectangleF(0, 0, 10, 10);
        Assert.True(origin.IntersectsWith(new RectangleF(10, 2, 5, 1)));
        Assert.False(origin.IntersectsWith(new RectangleF(10.001, 2, 5, 1)));
    }

    [Theory]
    [InlineData(0, 5, 1, 150)]
    [InlineData(0, 15, 2, 200)]
    [InlineData(100_000_000, 5, 1, 150)]
    public void StockContourUnionKeepsEachClosedRegion(int originX, int secondX, int regionCount, double expectedArea)
    {
        var contours = ShapeClippingHelper.Union(Rectangle(originX), Rectangle(originX + secondX));

        Assert.Equal(regionCount, contours.Count);
        Assert.All(contours, contour => Assert.Equal(contour[0], contour[^1]));
        Assert.Equal(expectedArea, contours.Sum(contour => Math.Abs(contour.Zip(contour.Skip(1),
            (start, end) => (start.XWhole - originX) * end.YWhole - (end.XWhole - originX) * start.YWhole).Sum()) / 2));
        Assert.All(contours.SelectMany(contour => contour), point => Assert.InRange(point.YWhole, -20, -10));

        static UnitPoint[] Rectangle(double x) =>
            [new(x, -20), new(x + 10, -20), new(x + 10, -10), new(x, -10), new(x, -20)];
    }

    [Fact]
    public void StockSheetClippingKeepsACircularOpeningAndUsesCadCoordinatesForLabels()
    {
        using var sheet = ShapeClippingHelper.Rectangle(new Rect(0, -50, 100, 50));
        var opening = new CanvasContour(new Point(50, -25), [], new Size(10, 8));
        using var cut = ShapeClippingHelper.CreatePath([opening]);
        Assert.True(ShapeClippingHelper.IsInside(cut, sheet));
        Assert.False(ShapeClippingHelper.IsInside(sheet, sheet));
        ShapeClippingHelper.Exclude(sheet, cut);

        Assert.True(sheet.Contains(2, -2));
        Assert.False(sheet.Contains(50, -25));
        Assert.False(ShapeClippingHelper.IsInside(cut, sheet));
        var contours = ShapeClippingHelper.GetStockContours(sheet, scale: 2);
        Assert.Equal(2, contours.Count);
        Assert.All(contours, contour => Assert.Equal(contour[0], contour[^1]));
        Assert.Equal(100, contours.SelectMany(contour => contour).Max(point => point.YWhole));
    }

    [Fact]
    public void StockSheetClippingCanRemoveTheEntireSheet()
    {
        using var sheet = ShapeClippingHelper.Rectangle(new Rect(0, -30, 90, 30));
        using var cut = ShapeClippingHelper.Rectangle(new Rect(-10, -40, 110, 50));
        ShapeClippingHelper.Exclude(sheet, cut);

        Assert.True(sheet.IsEmpty);
        Assert.Empty(ShapeClippingHelper.GetStockContours(sheet));
    }

    [Fact]
    public void WidenedRemnantCutSplitsTheSheetAtTheSpecifiedWidth()
    {
        using var sheet = ShapeClippingHelper.Rectangle(new Rect(0, -10, 10, 10));
        using var centerLine = new SKPath();
        centerLine.MoveTo(4, -11);
        centerLine.LineTo(4, 1);

        using var kerf = ShapeClippingHelper.Widen(centerLine, width: 0.5);
        Assert.Equal(new SKRect(3.75f, -11, 4.25f, 1), kerf.TightBounds);
        ShapeClippingHelper.Exclude(sheet, kerf);

        var pieces = ShapeClippingHelper.GetStockContours(sheet)
            .OrderBy(contour => contour.Min(point => point.XWhole)).ToArray();
        Assert.Equal(2, pieces.Length);
        Assert.Equal(3.75, pieces[0].Max(point => point.XWhole));
        Assert.Equal(4.25, pieces[1].Min(point => point.XWhole));
        Assert.Equal(95, ShapeClippingHelper.GetArea(sheet));
    }

    [Fact]
    public void LeadValidationRejectsTheSheetEdgeAndPreviouslyCutMaterial()
    {
        using var sheet = ShapeClippingHelper.Rectangle(new Rect(0, 0, 100, 100));
        using var hole = ShapeClippingHelper.Rectangle(new Rect(40, 40, 20, 20));
        ShapeClippingHelper.Exclude(sheet, hole);
        var stock = ShapeClippingHelper.PrepareRegion(sheet);

        Assert.True(ShapeClippingHelper.ContainsLead(stock, Line(0, 20, 100, 20)));
        Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(0, 0, 100, 0)));
        Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(-5, 20, 20, 20)));
        Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(30, 50, 70, 50)));
        Assert.False(ShapeClippingHelper.ContainsLead(stock, Line(42, 50, 58, 50)));

        static CanvasContour Line(double x1, double y1, double x2, double y2) =>
            new(new Point(x1, y1), [new(new Point(x2, y2))]);
    }

    [Fact]
    public void ArcLeadValidationUsesTheWholeArc()
    {
        using var sheet = ShapeClippingHelper.Rectangle(new Rect(0, 0, 100, 100));
        var stock = ShapeClippingHelper.PrepareRegion(sheet);

        var inside = new CanvasContour(new Point(20, 30), [new(new Point(60, 30), 20, Clockwise: true)]);
        var crossing = new CanvasContour(new Point(20, 5), [new(new Point(60, 5), 20, Clockwise: true)]);

        Assert.True(ShapeClippingHelper.ContainsLead(stock, inside));
        Assert.False(ShapeClippingHelper.ContainsLead(stock, crossing));
    }

    [Fact]
    public void StockAreaSubtractsAHoleWithTheSameDirectionAsTheOuterContour()
    {
        using var sheet = new SKPath { FillType = SKPathFillType.EvenOdd };
        sheet.AddRect(new SKRect(0, 0, 100, 50));
        sheet.AddRect(new SKRect(30, 10, 40, 20));

        Assert.Equal(4900, ShapeClippingHelper.GetArea(sheet));
    }
}
