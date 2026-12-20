using SteelsCAM.CadCam;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class SnapPointSettingsTests
{
	[Fact]
	public void DivisionSnapSettingRoundTripsItsConfiguredValue()
	{
		var settings = new SnapPointSettings(true);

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
		var nearest = new VertextSnapPoint(null, null, new UnitPoint(2, 3));
		var result = SnapPointHelper.smethod_7(
			[null, new SnapPointData(), new SnapPointData { SnapPoint = nearest }],
			new UnitPoint(2, 3));

		Assert.Same(nearest, result.SnapPoint);
	}

	[Fact]
	public void DivisionSnapSettingProducesEightCircleDivisionPoints()
	{
		var settings = new SnapPointSettings(false)
		{
			DivisionSnapPointEnable = true
		};
		Assert.True(settings.IsAnySnapPointActive());
		var circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(0, 0), 10));

		var points = circle.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, null, settings, UnitPoint.Empty, null);

		Assert.Equal(8, points.Count);
	}
}
