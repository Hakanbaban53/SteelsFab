using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ExceptionHandling
{
    public class CustomException : Exception
    {
        [field: CompilerGenerated]
        public List<IDrawObject> Shapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CustomException(string string_0, List<IDrawObject> list_1)
            : base(string_0)
        {
            Shapes = list_1;
        }

        public CustomException(string string_0)
            : base(string_0)
        {
        }
    }
}
