using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class RTreeHelper
    {
        public static List<IDrawObject> ExtractIDrawObjects(IEnumerable<RTreeNode> items)
        {
            List<IDrawObject> list = [];
            if (items.IsNullOrEmpty())
            {
                return list;
            }
            foreach (RTreeNode item in items)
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
