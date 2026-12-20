using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public sealed class MaxDoubleValueLengthAttribute : Attribute
    {
        [field: CompilerGenerated]
        public int MaxLength
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public MaxDoubleValueLengthAttribute(int int1)
        {
            MaxLength = int1;
        }

        public int Int1 { get; }
    }
}
