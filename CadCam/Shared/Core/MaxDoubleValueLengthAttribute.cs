using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    [AttributeUsage(AttributeTargets.All)]
    public sealed class MaxDoubleValueLengthAttribute(int int1) : Attribute
    {
        [field: CompilerGenerated]
        public int MaxLength
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = int1;

        public int Int1 { get; }
    }
}
