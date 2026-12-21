using System;

namespace SteelsCAM.CadCam
{
    public sealed class IsUnsignedDoubleAttribute(bool bool0) : Attribute
    {
        public bool IsUnsignedDouble { get; } = bool0;

        public bool Bool0 { get; }
    }
}
