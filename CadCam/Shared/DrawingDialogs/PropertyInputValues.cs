using SteelsFab.CadCam.Shared.Core;
using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal static class PropertyInputValues
    {
        internal static string? SetFromText(object? input, PropertyDescriptor property, string text)
        {
            EditorMetadata.EnsureRegistered();
            object? value;
            try
            {
                value = property.ConverterFromRegisteredType.ConvertFromString(null, CultureInfo.CurrentCulture, text);
            }
            catch (FormatException error) when (error.Message is "ROTATION_VALUE_MESSAGE" or "INVALID_OFFSET_BY_VALUE")
            {
                return error.Message;
            }
            catch (Exception error) when (error is FormatException or ArgumentException or OverflowException or NotSupportedException)
            {
                return "INVALID_PROPERTY_VALUE_MESSAGE";
            }
            return SetValue(input, property, value);
        }

        internal static string? SetValue(object? input, PropertyDescriptor property, object? value)
        {
            string? error = Validate(property, value);
            if (error != null)
            {
                return error;
            }

            property.SetValue(input, value);
            return null;
        }

        private static string? Validate(PropertyDescriptor property, object? value)
        {
            return value is double number && !double.IsFinite(number)
                ? "INVALID_PROPERTY_VALUE_MESSAGE"
                : (property.Name is "Angle" or "StartAngle" or "EndAngle")
                && !(Convert.ToSingle(value, CultureInfo.CurrentCulture) is >= 0f and <= 360f)
                ? "ANGLE_VALUE_MESSAGE"
                : property.Name == "Sides" && value is int sides && sides is < 3 or > 360
                ? "SIDES_VALUE_MESSAGE"
                : value is double distance && ((property.Name == "Radius" && distance < 0.0)
                || (property.Attributes.Matches(new NonZeroPositiveDoubleIndicatorAttribute()) && distance <= 0.0))
                ? "INVALID_PROPERTY_VALUE_MESSAGE"
                : null;
        }
    }
}
