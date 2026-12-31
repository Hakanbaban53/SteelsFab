using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal class NestedList<T>
    {
        public List<T>? List;

        public NestedList()
        {
        }

        public NestedList(List<T> contour)
        {
            List = contour;
        }
    }
}
