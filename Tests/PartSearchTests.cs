using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using Xunit;

namespace SteelsFab.Tests
{
    public sealed class PartSearchTests
    {
        [Fact]
        public void NearbySearchFindsEveryTouchingAreaInOrderAndSkipsTheRest()
        {
            List<RectangleF> areas = [.. Enumerable.Range(0, 400).Select(i =>
                new RectangleF(i * 7919 % 3001, i * 5477 % 2999, i * 31 % 120, i * 17 % 120))];
            BoundsIndex<int> index = new([.. Enumerable.Range(0, areas.Count)], i => [areas[i]]);

            foreach (RectangleF area in areas)
            {
                List<int> near = [.. index.Near(area)];

                Assert.Empty(Enumerable.Range(0, areas.Count).Where(i => areas[i].IntersectsWith(area)).Except(near));
                Assert.Equal(near.Order(), near);
                Assert.True(near.Count < 40);
            }
        }

        [Fact]
        public void NearbySearchUsesEveryAreaOfAnItem()
        {
            BoundsIndex<string> index = new(["part"], _ => [new RectangleF(0, 0, 10, 10), new RectangleF(0, 0, 60, 10)]);

            Assert.Equal(["part"], index.Near(new RectangleF(50, 5, 1, 1)));
            Assert.Empty(index.Near(new RectangleF(200, 5, 1, 1)));
            Assert.Empty(new BoundsIndex<string>([], _ => []).Near(new RectangleF(0, 0, 1, 1)));
        }

        [Theory]
        [InlineData(20, true, false)]
        [InlineData(0.05, true, false)]
        [InlineData(0.015, true, false)]
        [InlineData(0.005, false, false)]
        [InlineData(-0.005, false, false)]
        [InlineData(-0.015, false, true)]
        [InlineData(-0.05, false, true)]
        [InlineData(-20, false, true)]
        public void LeadPointIsJudgedTheSameNearAndFarFromACurvedEdge(double outside, bool validOuter, bool validInner)
        {
            // A half disc: the flat side on the X axis, the arc of radius 50 above it.
            CloseShapeTool contour = new CAMShapeTool([
                LineTool.GetLine(new LineParameter(new UnitPoint(-50, 0), new UnitPoint(50, 0))),
                CurveTool.GetCurve(new CurveParameter(new UnitPoint(0, 0), 50, new UnitPoint(50, 0), new UnitPoint(-50, 0), CommonEnums.EArc3PDirection.kCCW))]).CAMShapeParam.RequireClosedShapeOuterLayer();
            double angle = 1.1;
            UnitPoint point = new((50 + outside) * Math.Cos(angle), (50 + outside) * Math.Sin(angle));

            Assert.Equal(validOuter, contour.IsLeadPointValid(point, isOuterLead: true));
            Assert.Equal(validInner, contour.IsLeadPointValid(point, isOuterLead: false));
        }
    }
}
