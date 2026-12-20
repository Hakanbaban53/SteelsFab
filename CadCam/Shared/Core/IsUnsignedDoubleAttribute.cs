using System;

namespace SteelsCAM.CadCam
{
    public sealed class IsUnsignedDoubleAttribute(bool bool0) : Attribute
    {
        public readonly bool IsUnsignedDouble = bool0;

        public bool Bool0 { get; }
    }
}
