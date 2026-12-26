using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class MultipleParentErrorToolData : ErrorToolData
    {
        public MultipleParentErrorToolData(IReadOnlyList<IDrawObject> drawObjects)
            : base(ErrorToolType.MultipleParent)
        {
            ShapesToCheck.AddRange(drawObjects);
        }
    }
}
