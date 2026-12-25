using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class MultipleParentErrorToolData : ErrorToolData
    {
        public MultipleParentErrorToolData(IReadOnlyList<IDrawObject> list1)
            : base(ErrorToolType.MultipleParent)
        {
            ShapesToCheck.AddRange(list1);
        }
    }
}
