using System;

namespace SteelsFab.CadCam.Shared.Core
{
    [AttributeUsage(AttributeTargets.All)]
    internal sealed class MaxDoubleValueLengthAttribute(int int1) : Attribute
    {
        public int MaxLength { get; private set; } = int1;

        public int Int1 { get; }
    }
}
