using System.Globalization;
using System.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using Xunit;

namespace SteelsCAM.Tests
{
    public sealed class BevelOffsetLimitTests
    {
        [Theory]
        [InlineData(30, 0.1)]
        [InlineData(10, 0.5)]
        [InlineData(45, 0.099)]
        public void OffsetsBelowTheIntersectionToleranceAreExplained(double angle, double height)
        {
            string top = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, height, angle);
            string bottom = BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, height, angle);

            Assert.NotNull(top);
            Assert.NotNull(bottom);
            Assert.NotEqual(top, bottom);
            Assert.Contains("0.1", top);
            Assert.DoesNotContain("{0}", top);
        }

        [Theory]
        [InlineData(20, 0.4)]
        [InlineData(45, 0.4)]
        [InlineData(45, 0.11)]
        [InlineData(30, 10)]
        [InlineData(0, 5)]
        [InlineData(30, 0)]
        public void OffsetsAtOrAboveTheToleranceOrWithoutBevelAreNotReported(double angle, double height)
        {
            Assert.Null(BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, height, angle));
            Assert.Null(BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, height, angle));
        }

        [Theory]
        [InlineData("en-US")]
        [InlineData("tr-TR")]
        [InlineData("de-DE")]
        [InlineData("es-ES")]
        [InlineData("hu-HU")]
        [InlineData("pl-PL")]
        [InlineData("pt-PT")]
        [InlineData("ru-RU")]
        [InlineData("ar-AE")]
        public void TooSmallOffsetMessagesExistInEveryLanguageWithTheMinimumPlaceholder(string culture)
        {
            CultureInfo previous = Thread.CurrentThread.CurrentUICulture;
            try
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(culture);
                foreach (string key in new[] { "TOP_BEVEL_OFFSET_TOO_SMALL", "BOTTOM_BEVEL_OFFSET_TOO_SMALL" })
                {
                    string text = CommonFunction.GetUIMessage(key);
                    Assert.False(string.IsNullOrWhiteSpace(text), $"{key} missing for {culture}");
                    Assert.Contains("{0}", text);
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentUICulture = previous;
            }
        }
    }
}
