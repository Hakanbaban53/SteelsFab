using System;
using System.IO;
using System.Linq;
using ProtoBuf;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.RotatingCalipers;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class CadGeometryTests
{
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
}
