using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ExceptionHandling
{
    public class CustomException : Exception
    {
        [CompilerGenerated]
        private List<IDrawObject> list_0;

        public List<IDrawObject> Shapes
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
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
