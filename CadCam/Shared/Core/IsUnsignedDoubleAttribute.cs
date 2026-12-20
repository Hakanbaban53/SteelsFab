using System;

namespace SteelsCAM.CadCam
{
    public class IsUnsignedDoubleAttribute(bool bool_0) : Attribute
    {
        public readonly bool IsUnsignedDouble = bool_0;
    }
}
