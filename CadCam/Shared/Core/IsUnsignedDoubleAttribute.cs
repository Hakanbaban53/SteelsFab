using System;

namespace SteelsCAM.CadCam.Shared.Core
{
    [AttributeUsage(AttributeTargets.All)]
    internal sealed class IsUnsignedDoubleAttribute(bool bool0) : Attribute
    {
        public bool IsUnsignedDouble { get; } = bool0;

        public bool Bool0 { get; }
    }
}
