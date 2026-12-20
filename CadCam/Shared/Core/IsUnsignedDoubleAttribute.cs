using System;

namespace SteelsCAM.CadCam
{
    public class IsUnsignedDoubleAttribute : Attribute
    {
        public readonly bool IsUnsignedDouble;

        public IsUnsignedDoubleAttribute(bool bool_0)
        {
            IsUnsignedDouble = bool_0;
        }
    }
}
