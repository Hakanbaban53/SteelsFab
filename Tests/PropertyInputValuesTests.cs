using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using System.ComponentModel;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Property input values tests.</summary>
    public sealed class PropertyInputValuesTests
    {
        /// <summary>Invalid edit leaves the last accepted value.</summary>
        [Theory]
        [InlineData(nameof(ShapeInput.Angle), "360", "361", "ANGLE_VALUE_MESSAGE")]
        [InlineData(nameof(ShapeInput.Sides), "3", "2", "SIDES_VALUE_MESSAGE")]
        [InlineData(nameof(ShapeInput.Radius), "0", "-1", "INVALID_PROPERTY_VALUE_MESSAGE")]
        [InlineData(nameof(ShapeInput.Width), "1", "0", "INVALID_PROPERTY_VALUE_MESSAGE")]
        [InlineData(nameof(ShapeInput.Width), "1", "invalid", "INVALID_PROPERTY_VALUE_MESSAGE")]
        public void InvalidEditLeavesTheLastAcceptedValue(string name, string validInput, string invalidInput, string message)
        {
            ShapeInput input = new();
            PropertyDescriptor? property = TypeDescriptor.GetProperties(input)[name];

            Assert.Null(PropertyInputValues.SetFromText(input, property!, validInput));
            object? acceptedValue = property!.GetValue(input);
            Assert.Equal(validInput, property.Converter.ConvertToInvariantString(acceptedValue));
            Assert.Equal(message, PropertyInputValues.SetFromText(input, property, invalidInput));
            Assert.Equal(acceptedValue, property.GetValue(input));
        }

        private sealed class ShapeInput
        {
            public double Angle { get; set; }
            public int Sides { get; set; }
            public double Radius { get; set; }

            [NonZeroPositiveDoubleIndicator]
            public double Width { get; set; }
        }
    }
}
