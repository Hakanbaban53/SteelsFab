using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Linq;

internal class ContourHierarchy
{
    internal static List<ContourNode>? BuildTree(List<CloseShapeTool> shapes)
    {
        if (shapes != null && shapes.Count != 0)
        {
            List<ContourNode>? nodes = CreateNodes(shapes);
            if (nodes != null && nodes.Count != 0)
            {
                if (nodes.Count > 1)
                {
                    nodes = NestContainedContours(nodes);
                }
                return nodes;
            }
            return null;
        }
        return null;
    }

    internal static List<CloseShapeTool>? GetShapes(List<ContourNode> nodes)
    {
        return nodes?.Select(node => node.Shape).ToList();
    }

    internal static List<ContourNode>? GetChildren(CloseShapeTool? shape, List<ContourNode> nodes)
    {
        return nodes.FirstOrDefault(node => node.Shape == shape)?.Children;
    }

    private static List<ContourNode> NestContainedContours(List<ContourNode> nodes)
    {
        nodes = [.. nodes.OrderByDescending(candidate => candidate.Shape.BoundingBox.Area())];
        foreach (ContourNode node in nodes.ToList())
        {
            if (nodes.Count == 1)
            {
                break;
            }
            List<CloseShapeTool> contained = FindContainedShapes(node.Shape, [.. nodes.Select(candidate => candidate.Shape)]);
            if (contained.Count == 0)
            {
                continue;
            }
            List<ContourNode>? children = CreateNodes(contained);
            if (children != null && children.Count != 0)
            {
                if (children.Count > 1)
                {
                    children = NestContainedContours(children);
                }
                RemoveNested(children, nodes);
                children.ForEach(node.Children.Add);
            }
        }
        return nodes;
    }

    private static List<CloseShapeTool> FindContainedShapes(CloseShapeTool outer, List<CloseShapeTool> shapes)
    {
        double tolerance = 0.1;
        List<CloseShapeTool> contained = [];
        foreach (CloseShapeTool inner in shapes)
        {
            if (outer != inner && outer.GetBoundingRect().IntersectsWith(inner.GetBoundingRect()))
            {
                ContourRelation relation = outer.CompareContour(inner, tolerance);
                if (relation == ContourRelation.Contains)
                {
                    contained.Add(inner);
                }
            }
        }
        return contained;
    }

    private static void RemoveNested(List<ContourNode> children, List<ContourNode> roots)
    {
        foreach (ContourNode child in children)
        {
            if (child.Children != null && child.Children.Count > 0)
            {
                RemoveNested(child.Children, roots);
            }
            if (roots.FirstOrDefault(candidate => candidate.Shape == child.Shape) is { } nested)
            {
                _ = roots.Remove(nested);
            }
        }
    }

    private static List<ContourNode>? CreateNodes(List<CloseShapeTool> shapes)
    {
        if (shapes != null && shapes.Count != 0)
        {
            List<ContourNode> nodes = [];
            for (int i = 0; i < shapes.Count; i++)
            {
                nodes.Add(new ContourNode(shapes[i]));
            }
            return nodes;
        }
        return null;
    }

}
