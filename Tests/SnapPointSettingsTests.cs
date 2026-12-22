using System.Collections.Generic;
using SteelsCAM.CadCam;
using Xunit;
using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.Tests
{
    public sealed class SnapPointSettingsTests
    {
        [Fact]
        public void DivisionSnapSettingRoundTripsItsConfiguredValue()
        {
            SnapPointSettings settings = new(true);

            Assert.True(settings.DivisionSnapPointEnable);

            settings.DivisionSnapPointEnable = false;
            Assert.False(settings.DivisionSnapPointEnable);

            settings.DivisionSnapPointEnable = true;
            Assert.True(settings.DivisionSnapPointEnable);

            settings.SnapPointEnable = false;
            Assert.False(settings.IsAnySnapPointActive());
            settings.SnapPointEnable = true;
            Assert.True(settings.IsAnySnapPointActive());
        }

        [Fact]
        public void SnapPointSelectionSkipsEmptyCandidates()
        {
            OriginSnapPoint nearest = new(new UnitPoint(2, 3));
            SnapPointData nearestCandidate = new() { SnapPoint = nearest };
            SnapPointData? result = SnapPointHelper.FindNearestSnapCandidate(
                [null, new SnapPointData(), nearestCandidate, new SnapPointData { SnapPoint = nearest }],
                new UnitPoint(2, 3));

            Assert.Same(nearestCandidate, result);
            Assert.Null(SnapPointHelper.FindNearestSnapCandidate([null, new SnapPointData()], new UnitPoint(2, 3)));
        }

        [Fact]
        public void DivisionSnapSettingProducesEightCircleDivisionPoints()
        {
            SnapPointSettings settings = new(false)
            {
                DivisionSnapPointEnable = true
            };
            Assert.True(settings.IsAnySnapPointActive());
            CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 10));

            List<ISnapPoint> points = circle.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, null, settings, UnitPoint.Empty, null);

            Assert.Equal(8, points.Count);
        }
    }
}
