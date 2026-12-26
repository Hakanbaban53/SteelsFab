using System;

namespace SteelsFab.CadCam.Shared.Core
{
    [AttributeUsage(AttributeTargets.All)]
    internal sealed class MaxDoubleValueLengthAttribute(int maxLength) : Attribute
    {
        public int MaxLength { get; private set; } = maxLength;
    }
}
