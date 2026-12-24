using SteelsCAM.CadCam.Shared.Controls.NumericTextBox;
using Xunit;

namespace SteelsCAM.Tests
{
    public sealed class MarkingInputTests
    {
        [Theory]
        [InlineData("2.1250 MM", "MM", true)]
        [InlineData(".125 INCH", "INCH", true)]
        [InlineData(".", "MM", true)]
        [InlineData("2.12501 MM", "MM", true)]
        [InlineData("2.1250 mm", "MM", true)]
        [InlineData("2.12.5", "MM", false)]
        [InlineData("MM", "MM", false)]
        [InlineData("-2", "MM", false)]
        [InlineData("", "MM", false)]
        public void MarkingValueAcceptsSavedPrecisionAndRejectsInvalidNumbers(string text, string unit, bool expected)
        {
            Assert.Equal(expected, MarkingCustomTextBox.IsValidValue(text, unit));
        }

        [Theory]
        [InlineData("2.1250 MM", true)]
        [InlineData("2.12501 MM", false)]
        [InlineData("2..1", false)]
        public void MarkingTypingKeepsTheFourDecimalLimit(string text, bool expected)
        {
            Assert.Equal(expected, MarkingCustomTextBox.IsValidTyping(text, "MM"));
        }
    }
}
