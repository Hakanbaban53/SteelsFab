using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public static class RTreeHelper
    {
        public static List<IDrawObject> ExtractIDrawObjects(IEnumerable<RTreeNode> ienumerable0)
        {
            List<IDrawObject> list = [];
            if (ienumerable0.IsNullOrEmpty())
            {
                return list;
            }
            foreach (RTreeNode item in ienumerable0)
            {
                list.Add(item.Data);
            }
            return list;
        }
    }
}
