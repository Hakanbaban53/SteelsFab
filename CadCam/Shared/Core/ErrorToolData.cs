using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class ErrorToolData
    {
        [field: CompilerGenerated]
        public ErrorToolType Type
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> ShapesToCheck
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            protected set;
        }

        protected ErrorToolData(ErrorToolType errorToolType1)
        {
            Type = errorToolType1;
            ShapesToCheck = [];
        }
    }
}
