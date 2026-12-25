using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class ErrorToolData
    {
        public ErrorToolType Type { get; private set; }

        public List<IDrawObject> ShapesToCheck { get; protected set; }

        protected ErrorToolData(ErrorToolType errorToolType1)
        {
            Type = errorToolType1;
            ShapesToCheck = [];
        }
    }
}
