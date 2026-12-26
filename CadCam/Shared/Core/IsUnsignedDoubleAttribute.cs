using System;

namespace SteelsFab.CadCam.Shared.Core
{
    [AttributeUsage(AttributeTargets.All)]
    internal sealed class IsUnsignedDoubleAttribute(bool isUnsignedDouble) : Attribute
    {
        public bool IsUnsignedDouble { get; } = isUnsignedDouble;
    }
}
