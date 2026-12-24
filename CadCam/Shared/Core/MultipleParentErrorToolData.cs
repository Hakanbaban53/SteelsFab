using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Core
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
