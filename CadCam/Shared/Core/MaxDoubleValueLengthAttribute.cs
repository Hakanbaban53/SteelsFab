using System;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    [AttributeUsage(AttributeTargets.All)]
    internal sealed class MaxDoubleValueLengthAttribute(int int1) : Attribute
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
