using SteelsCAM.CadCam.Shared.ShapeHelpers;
using Xunit;
using Unit = SteelsCAM.CadCam.Shared.Core.CommonEnums.EMeasurementUnit;

namespace SteelsCAM.Tests
{
    /// <summary>Drawing measurement settings.</summary>
    [CollectionDefinition("Drawing measurement settings", DisableParallelization = true)]
    public sealed class DrawingMeasurementSettings;

    /// <summary>Measurement unit tests.</summary>
    [Collection("Drawing measurement settings")]
    public sealed class MeasurementUnitTests
    {
        /// <summary>Applying inch settings twice or after millimeters keeps the same tolerances.</summary>
        [Fact]
        public void ApplyingInchSettingsTwiceOrAfterMillimetersKeepsTheSameTolerances()
        {
            (Unit, double, double, double, double, double, double, double, double, double, double, double, float, float, float, double) original = Settings();
            try
            {
                CommonConstants.Update(Unit.MM);
                Assert.Equal(0.1, CommonConstants.CamCorrectCountourTolerance);
                CommonConstants.Update(Unit.INCH);
                (Unit, double, double, double, double, double, double, double, double, double, double, double, float, float, float, double) inch = Settings();
                Assert.Equal(0.003937, CommonConstants.CamCorrectCountourTolerance);

                CommonConstants.Update(Unit.INCH);
                Assert.Equal(inch, Settings());
                CommonConstants.Update(Unit.MM);
                CommonConstants.Update(Unit.INCH);
                Assert.Equal(inch, Settings());
            }
            finally
            {
                (CommonConstants.CurrentMeasurementUnit, CommonConstants.MMScan, CommonConstants.InsideTestDistance,
                    CommonConstants.InsideTestDistancePointFive, CommonConstants.MeetTolerance, CommonConstants.PointTolerance,
                    CommonConstants.ResolveTolerance, CommonConstants.ArrangeTolerance, CommonConstants.CheckCloseShapeTolerance,
                    CommonConstants.CamCorrectCountourTolerance, CommonConstants.EssiPrecision, CommonConstants.IntersectionTestTolerance,
                    CommonConstants.LineIntersectionTestTolerance, CommonConstants.LineIntersectionTolerance,
                    CommonConstants.CloseShapeLineIntersectionTestTolerance, CommonConstants.DigitOneTolerance) = original;
            }
        }

        private static (Unit, double, double, double, double, double, double, double, double, double, double, double, float, float, float, double)
            Settings()
        {
            return (CommonConstants.CurrentMeasurementUnit, CommonConstants.MMScan, CommonConstants.InsideTestDistance,
                CommonConstants.InsideTestDistancePointFive, CommonConstants.MeetTolerance, CommonConstants.PointTolerance,
                CommonConstants.ResolveTolerance, CommonConstants.ArrangeTolerance, CommonConstants.CheckCloseShapeTolerance,
                CommonConstants.CamCorrectCountourTolerance, CommonConstants.EssiPrecision, CommonConstants.IntersectionTestTolerance,
                CommonConstants.LineIntersectionTestTolerance, CommonConstants.LineIntersectionTolerance,
                CommonConstants.CloseShapeLineIntersectionTestTolerance, CommonConstants.DigitOneTolerance);
        }
    }
}
