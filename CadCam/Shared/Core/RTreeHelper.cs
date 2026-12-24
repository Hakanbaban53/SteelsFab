using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class RTreeHelper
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
                if (item.Data is { } data)
                {
                    list.Add(data);
                }
            }
            return list;
        }
    }
}
