using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class RTreeHelper
    {
        public static List<IDrawObject> ExtractIDrawObjects(IEnumerable<RTreeNode> ienumerable_0)
        {
            List<IDrawObject> list = new();
            if (ienumerable_0.IsNullOrEmpty())
            {
                return list;
            }
            foreach (RTreeNode item in ienumerable_0)
            {
                list.Add(item.Data);
            }
            return list;
        }
    }
}
