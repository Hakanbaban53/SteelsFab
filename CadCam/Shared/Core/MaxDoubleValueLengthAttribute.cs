using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class MaxDoubleValueLengthAttribute : Attribute
    {
        [CompilerGenerated]
        private int int_0;

        public int MaxLength
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            private set
            {
                int_0 = value;
            }
        }

        public MaxDoubleValueLengthAttribute(int int_1)
        {
            MaxLength = int_1;
        }
    }
}
