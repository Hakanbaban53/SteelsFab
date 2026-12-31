
namespace SteelsFab.CadCam.Shared.Core
{
    internal class StepLinesInputValues
    {
        [LocalizedDisplayName("First_Distance")]
        [NonZeroPositiveDoubleIndicator]
        [LocalizedDescription("Stepline_Description")]
        public double XDim { get; set; }

        [LocalizedDescription("Stepline_Description")]
        [NonZeroPositiveDoubleIndicator]
        [LocalizedDisplayName("Second_Distance")]
        public double YDim { get; set; }

        private StepLinesInputValues()
        {
            XDim = 5.0;
            YDim = 5.0;
        }

        public static StepLinesInputValues DefaultSetting()
        {
            return new StepLinesInputValues();
        }
    }
}
