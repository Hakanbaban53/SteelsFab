using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class MultipleParentErrorToolData : ErrorToolData
    {
        public MultipleParentErrorToolData(List<IDrawObject> list_1)
            : base(ErrorToolType.MultipleParent)
        {
            ShapesToCheck.AddRange(list_1);
        }
    }
}
