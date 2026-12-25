using System;
using System.ComponentModel.DataAnnotations;

namespace SteelsFab.CadCam.Shared.Core
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    internal sealed class GreaterThanZeroValueAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value != null && double.TryParse(value.ToString(), out _))
            {
                _ = double.TryParse(value.ToString(), out double result);
                return result > 0.0;
            }
            return false;
        }
    }
}
