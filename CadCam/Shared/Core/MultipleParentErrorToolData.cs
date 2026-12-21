using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class MultipleParentErrorToolData : ErrorToolData
    {
        public MultipleParentErrorToolData(IReadOnlyList<IDrawObject> list1)
            : base(ErrorToolType.MultipleParent)
        {
            ShapesToCheck.AddRange(list1);
        }
    }
}
