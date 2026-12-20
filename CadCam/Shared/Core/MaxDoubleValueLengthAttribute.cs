using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class MaxDoubleValueLengthAttribute : Attribute
    {
        [field: CompilerGenerated]
        public int MaxLength
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public MaxDoubleValueLengthAttribute(int int_1)
        {
            MaxLength = int_1;
        }
    }
}
