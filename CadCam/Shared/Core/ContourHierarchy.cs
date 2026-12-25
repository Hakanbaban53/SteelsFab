using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Linq;

internal class ContourHierarchy
{
    internal static List<ContourNode>? Smethod_0(List<CloseShapeTool> list_0)
    {
        if (list_0 != null && list_0.Count != 0)
        {
            List<ContourNode>? list = Smethod6(list_0);
            if (list != null && list.Count != 0)
            {
                if (list.Count > 1)
                {
                    list = Smethod3(list);
                }
                return list;
            }
            return null;
        }
        return null;
    }

    internal static List<CloseShapeTool>? Smethod1(List<ContourNode> list_0)
    {
        return list_0?.Select(class1335_0 => class1335_0.CloseShapeTool_0).ToList();
    }

    internal static List<ContourNode>? Smethod2(CloseShapeTool? closeShapeTool_0, List<ContourNode> list_0)
    {
        return list_0.FirstOrDefault(class1335_0 => class1335_0.CloseShapeTool_0 == closeShapeTool_0)?.List_0;
    }

    private static List<ContourNode> Smethod3(List<ContourNode> list_0)
    {
        list_0 = [.. list_0.OrderByDescending(@class => @class.CloseShapeTool_0.BoundingBox.Area())];
        foreach (ContourNode class1335_0 in list_0.ToList())
        {
            if (list_0.Count == 1)
            {
                break;
            }
            List<CloseShapeTool> list = Smethod4(class1335_0.CloseShapeTool_0, [.. list_0.Select(@class => @class.CloseShapeTool_0)]);
            if (list.Count == 0)
            {
                continue;
            }
            List<ContourNode>? list2 = Smethod6(list);
            if (list2 != null && list2.Count != 0)
            {
                if (list2.Count > 1)
                {
                    list2 = Smethod3(list2);
                }
                Smethod5(list2, list_0);
                list2.ForEach(class1335_0.List_0.Add);
            }
        }
        return list_0;
    }

    private static List<CloseShapeTool> Smethod4(CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
    {
        double tolerance = 0.1;
        List<CloseShapeTool> list = [];
        foreach (CloseShapeTool item in list_0)
        {
            if (closeShapeTool_0 != item && closeShapeTool_0.GetBoundingRect().IntersectsWith(item.GetBoundingRect()))
            {
                ContourRelation intersectionDetail = closeShapeTool_0.CompareContour(item, tolerance);
                if (intersectionDetail == ContourRelation.Contains)
                {
                    list.Add(item);
                }
            }
        }
        return list;
    }

    private static void Smethod5(List<ContourNode> list_0, List<ContourNode> list_1)
    {
        foreach (ContourNode class1335_0 in list_0)
        {
            if (class1335_0.List_0 != null && class1335_0.List_0.Count > 0)
            {
                Smethod5(class1335_0.List_0, list_1);
            }
            if (list_1.FirstOrDefault(@class => @class.CloseShapeTool_0 == class1335_0.CloseShapeTool_0) is { } nested)
            {
                _ = list_1.Remove(nested);
            }
        }
    }

    private static List<ContourNode>? Smethod6(List<CloseShapeTool> list_0)
    {
        if (list_0 != null && list_0.Count != 0)
        {
            List<ContourNode> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                list.Add(new ContourNode(list_0[i]));
            }
            return list;
        }
        return null;
    }

}
