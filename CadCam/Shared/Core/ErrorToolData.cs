using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class ErrorToolData
    {
        [CompilerGenerated]
        private ErrorToolType errorToolType_0;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        public ErrorToolType Type
        {
            [CompilerGenerated]
            get
            {
                return errorToolType_0;
            }
            [CompilerGenerated]
            private set
            {
                errorToolType_0 = value;
            }
        }

        public List<IDrawObject> ShapesToCheck
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            protected set
            {
                list_0 = value;
            }
        }

        protected ErrorToolData(ErrorToolType errorToolType_1)
        {
            Type = errorToolType_1;
            ShapesToCheck = new List<IDrawObject>();
        }
    }
}
