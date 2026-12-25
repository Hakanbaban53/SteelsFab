using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RTree
    {
        private readonly int maxChildren;

        private readonly int minChildren;

        private readonly bool sortOnBulkLoad = true;

        private RTreeNode root;

        private List<IDrawObject> UpdateItems { get; set; }

        public RTree(int maxEntries = 9)
        {
            UpdateItems = [];
            maxChildren = Math.Max(4, maxEntries);
            minChildren = (int)Math.Max(2.0, Math.Ceiling(maxChildren * 0.4));
            Clear();
        }

        public RTree(bool sortItems)
            : this()
        {
            sortOnBulkLoad = sortItems;
        }

        public void AddToUpdateList(IDrawObject drawObject)
        {
            UpdateItems.Add(drawObject);
        }

        public void UpdateTree()
        {
            if (UpdateItems.Count == 0)
            {
                return;
            }
            Remove(UpdateItems);
            List<RTreeNode> list = [];
            foreach (IDrawObject updateItem in UpdateItems)
            {
                list.Add(new RTreeNode(updateItem, updateItem.GetEnvelope()));
            }
            Insert(list);
            UpdateItems = [];
        }

        public void Insert(RTreeNode node, bool recalculateRootBounds = true)
        {
            ArgumentNullException.ThrowIfNull(node);
            InsertAtLevel(node, root.Height - 1);
            if (recalculateRootBounds)
            {
                RecalculateEnvelope(root);
            }
        }

        public void Insert(IEnumerable<RTreeNode> nodes)
        {
            List<RTreeNode> items = [.. nodes];
            if (items.Count < minChildren)
            {
                foreach (RTreeNode item in items)
                {
                    Insert(item, recalculateRootBounds: false);
                }
                RecalculateEnvelope(root);
                return;
            }
            RTreeNode subtree = BuildSubtree(items, 0, 0);
            if (root.Children.Count == 0)
            {
                root = subtree;
            }
            else if (root.Height == subtree.Height)
            {
                SplitRoot(root, subtree);
            }
            else
            {
                if (root.Height < subtree.Height)
                {
                    (subtree, root) = (root, subtree);
                }
                InsertAtLevel(subtree, root.Height - subtree.Height - 1);
            }
            RecalculateEnvelope(root);
        }

        public void Remove(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.RTreeNode != null)
            {
                RTreeNode? changed = null;
                RTreeNode? parent = drawObject.RTreeNode.Parent;
                if (parent == null)
                {
                    Clear();
                }
                else
                {
                    _ = parent.Children.Remove(drawObject.RTreeNode);
                    changed = parent;
                }
                if (changed != null)
                {
                    CondenseFrom(changed);
                }
            }
        }

        public void Remove(IReadOnlyList<IDrawObject> drawObjects)
        {
            HashSet<RTreeNode> changedParents = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                if (item.RTreeNode == null)
                {
                    continue;
                }
                RTreeNode? parent = item.RTreeNode.Parent;
                if (parent == null)
                {
                    Clear();
                    continue;
                }
                _ = parent.Children.Remove(item.RTreeNode);
                _ = changedParents.Add(parent);
            }
            foreach (RTreeNode changed in changedParents)
            {
                CondenseFrom(changed);
            }
        }

        public IEnumerable<RTreeNode> SearchContaining(Envelope area)
        {
            RTreeNode? node = root;
            ArgumentNullException.ThrowIfNull(area);
            if (!area.Intersects(node.Envelope))
            {
                return [];
            }
            List<RTreeNode> found = [];
            Stack<RTreeNode> pending = new();
            while (node != null)
            {
                for (int i = 0; i < node.Children.Count; i++)
                {
                    RTreeNode child = node.Children[i];
                    Envelope envelope = child.Envelope;
                    if (!area.Intersects(envelope))
                    {
                        continue;
                    }
                    if (node.IsLeaf)
                    {
                        if (area.Contains(envelope))
                        {
                            found.Add(child);
                        }
                    }
                    else if (area.Contains(envelope))
                    {
                        CollectItems(child, found);
                    }
                    else
                    {
                        pending.Push(child);
                    }
                }
                _ = pending.TryPop(out node);
            }
            return found;
        }

        public IEnumerable<RTreeNode> SearchIntersectingOrContaining(Envelope area, Func<IDrawObject, Envelope, bool, bool> touches, bool isSearchInnerEdgeInRange)
        {
            RTreeNode? node = root;
            ArgumentNullException.ThrowIfNull(area);
            if (!area.Intersects(node.Envelope))
            {
                return [];
            }
            List<RTreeNode> found = [];
            Stack<RTreeNode> pending = new();
            while (node != null)
            {
                for (int i = 0; i < node.Children.Count; i++)
                {
                    RTreeNode child = node.Children[i];
                    Envelope envelope = child.Envelope;
                    if (area.Intersects(envelope))
                    {
                        if (node.IsLeaf && child.Data is { } data &&
                            (area.Contains(envelope) || (touches != null && touches(data, area, isSearchInnerEdgeInRange))))
                        {
                            found.Add(child);
                        }
                        else if (area.Contains(envelope))
                        {
                            CollectItems(child, found);
                        }
                        else
                        {
                            pending.Push(child);
                        }
                    }
                }
                _ = pending.TryPop(out node);
            }
            return found;
        }

        public IEnumerable<RTreeNode> SearchIntersecting(Envelope area)
        {
            RTreeNode? node = root;
            ArgumentNullException.ThrowIfNull(area);
            if (!area.Intersects(node.Envelope))
            {
                return [];
            }
            List<RTreeNode> found = [];
            Stack<RTreeNode> pending = new();
            while (node != null)
            {
                for (int i = 0; i < node.Children.Count; i++)
                {
                    RTreeNode child = node.Children[i];
                    Envelope envelope = child.Envelope;
                    if (area.Intersects(envelope))
                    {
                        if (node.IsLeaf)
                        {
                            found.Add(child);
                        }
                        else if (area.Contains(envelope))
                        {
                            CollectItems(child, found);
                        }
                        else
                        {
                            pending.Push(child);
                        }
                    }
                }
                _ = pending.TryPop(out node);
            }
            return found;
        }

        public IEnumerable<RTreeNode> Search(double xWhole, double yWhole, double tolerance)
        {
            RTreeNode? node = root;
            if (!node.Envelope.ContainsPoint(xWhole, yWhole, tolerance))
            {
                return [];
            }
            List<RTreeNode> found = [];
            Stack<RTreeNode> pending = new();
            while (node != null)
            {
                for (int i = 0; i < node.Children.Count; i++)
                {
                    RTreeNode child = node.Children[i];
                    Envelope envelope = child.Envelope;
                    if (envelope.ContainsPoint(xWhole, yWhole, tolerance))
                    {
                        if (node.IsLeaf)
                        {
                            found.Add(child);
                        }
                        else
                        {
                            pending.Push(child);
                        }
                    }
                }
                _ = pending.TryPop(out node);
            }
            return found;
        }

        [MemberNotNull(nameof(root))]
        public void Clear()
        {
            root = new RTreeNode
            {
                IsLeaf = true,
                Height = 1
            };
        }

        private RTreeNode BuildSubtree(List<RTreeNode> items, int depth, int height)
        {
            int count = items.Count;
            int capacity = maxChildren;
            RTreeNode node;
            if (count <= capacity)
            {
                RTreeNode leaf = new()
                {
                    IsLeaf = true,
                    Height = 1
                };
                node = leaf;
                foreach (RTreeNode item in items)
                {
                    node.Children.Add(item);
                    item.Parent = node;
                }
            }
            else
            {
                if (depth == 0)
                {
                    height = (int)Math.Ceiling(Math.Log(count) / Math.Log(capacity));
                    capacity = (int)Math.Ceiling(count / Math.Pow(capacity, height - 1));
                    if (sortOnBulkLoad)
                    {
                        items.Sort(CompareByLeftEdge);
                    }
                }
                RTreeNode branch = new()
                {
                    Height = height
                };
                node = branch;
                int sliceSize = (int)(Math.Ceiling(count / (double)capacity) * Math.Ceiling(Math.Sqrt(capacity)));
                int groupSize = (int)Math.Ceiling(count / (double)capacity);
                for (int i = 0; i < count; i += sliceSize)
                {
                    int sliceCount = (i + sliceSize >= items.Count) ? (items.Count - i) : sliceSize;
                    List<RTreeNode> slice = items.GetRange(i, sliceCount);
                    for (int j = 0; j < slice.Count; j += groupSize)
                    {
                        int groupCount = (j + groupSize >= slice.Count) ? (slice.Count - j) : groupSize;
                        RTreeNode child = BuildSubtree(slice.GetRange(j, groupCount), depth + 1, height - 1);
                        child.Parent = node;
                        node.Children.Add(child);
                    }
                }
            }
            RecalculateEnvelope(node);
            return node;
        }

        private static void CollectItems(RTreeNode? node, List<RTreeNode> items)
        {
            Stack<RTreeNode> pending = new();
            while (node != null)
            {
                if (node.IsLeaf)
                {
                    items.AddRange(node.Children);
                }
                else
                {
                    foreach (RTreeNode child in node.Children)
                    {
                        pending.Push(child);
                    }
                }
                _ = pending.TryPop(out node);
            }
        }

        private void InsertAtLevel(RTreeNode node, int level)
        {
            Envelope envelope = node.Envelope;
            List<RTreeNode> path = [];
            RTreeNode? target = ChooseSubtree(envelope, root, level, path);
            if (target != null)
            {
                target.Children.Add(node);
                target.Envelope.Extend(envelope);
                node.Parent = target;
                while (level >= 0 && path[level].Children.Count > maxChildren)
                {
                    SplitNode(path, level);
                    level--;
                }
                ExtendPath(envelope, path, level);
            }
        }

        private static double UnclampedOverlapArea(Envelope firstEnvelope, Envelope secondEnvelope)
        {
            double left = Math.Max(firstEnvelope.X1, secondEnvelope.X1);
            double bottom = Math.Max(firstEnvelope.Y1, secondEnvelope.Y1);
            double right = Math.Min(firstEnvelope.X2, secondEnvelope.X2);
            double top = Math.Min(firstEnvelope.Y2, secondEnvelope.Y2);
            return (right - left) * (top - bottom);
        }

        private static double OverlapArea(Envelope firstEnvelope, Envelope secondEnvelope)
        {
            double left = Math.Max(firstEnvelope.X1, secondEnvelope.X1);
            double bottom = Math.Max(firstEnvelope.Y1, secondEnvelope.Y1);
            double right = Math.Min(firstEnvelope.X2, secondEnvelope.X2);
            double top = Math.Min(firstEnvelope.Y2, secondEnvelope.Y2);
            return Math.Max(0.0, right - left) * Math.Max(0.0, top - bottom);
        }

        private static RTreeNode? ChooseSubtree(Envelope envelope, RTreeNode? node, int level, List<RTreeNode> path)
        {
            if (node == null)
            {
                return null;
            }
            while (node is not null)
            {
                path.Add(node);
                if (node.IsLeaf || path.Count - 1 == level)
                {
                    break;
                }
                double bestArea = double.MaxValue;
                double bestGrowth = double.MaxValue;
                RTreeNode? best = null;
                for (int i = 0; i < node.Children.Count; i++)
                {
                    RTreeNode child = node.Children[i];
                    double area = child.Envelope.Area;
                    double growth = UnclampedOverlapArea(envelope, child.Envelope) - area;
                    if (growth < bestGrowth)
                    {
                        bestGrowth = growth;
                        bestArea = (area < bestArea) ? area : bestArea;
                        best = child;
                    }
                    else if (growth == bestGrowth && area < bestArea)
                    {
                        bestArea = area;
                        best = child;
                    }
                }
                node = best;
            }
            return node;
        }

        private void SplitNode(List<RTreeNode> path, int level)
        {
            RTreeNode node = path[level];
            int count = node.Children.Count;
            SortChildrenForSplit(node, minChildren, count);
            RTreeNode sibling = new()
            {
                Height = node.Height
            };
            int splitIndex = ChooseSplitIndex(node, minChildren, count);
            List<RTreeNode> moved = node.Children.GetRange(splitIndex, node.Children.Count - splitIndex);
            sibling.Children.AddRange(moved);
            moved.ForEach(child =>
            {
                child.Parent = sibling;
            });
            node.Children.RemoveRange(splitIndex, node.Children.Count - splitIndex);
            if (node.IsLeaf)
            {
                sibling.IsLeaf = true;
            }
            RecalculateEnvelope(node);
            RecalculateEnvelope(sibling);
            if (level > 0)
            {
                RTreeNode parentNode = path[level - 1];
                parentNode.Children.Add(sibling);
                sibling.Parent = parentNode;
            }
            else
            {
                SplitRoot(node, sibling);
            }
        }

        private void SplitRoot(RTreeNode firstRTreeNode, RTreeNode secondRTreeNode)
        {
            root = new RTreeNode
            {
                Children = { firstRTreeNode, secondRTreeNode },
                Height = firstRTreeNode.Height + 1
            };
            firstRTreeNode.Parent = root;
            secondRTreeNode.Parent = root;
            RecalculateEnvelope(root);
        }

        private static int ChooseSplitIndex(RTreeNode node, int minEntries, int count)
        {
            double bestOverlap = double.MaxValue;
            double bestArea = double.MaxValue;
            int bestIndex = 0;
            for (int i = minEntries; i <= count - minEntries; i++)
            {
                Envelope firstHalf = EnvelopeOfChildren(node, 0, i);
                Envelope secondHalf = EnvelopeOfChildren(node, i, count);
                double overlap = OverlapArea(firstHalf, secondHalf);
                double totalArea = firstHalf.Area + secondHalf.Area;
                if (overlap < bestOverlap)
                {
                    bestOverlap = overlap;
                    bestIndex = i;
                    bestArea = (totalArea < bestArea) ? totalArea : bestArea;
                }
                else if (overlap == bestOverlap && totalArea < bestArea)
                {
                    bestArea = totalArea;
                    bestIndex = i;
                }
            }
            return bestIndex;
        }

        private void CondenseFrom(RTreeNode start)
        {
            RTreeNode? node = start;
            while (true)
            {
                if (node == null)
                {
                    return;
                }
                if (node.Children.Count == 0)
                {
                    RTreeNode? parent = node.Parent;
                    if (parent == null)
                    {
                        break;
                    }
                    _ = parent.Children.Remove(node);
                    node = parent;
                }
                else
                {
                    RecalculateEnvelope(node);
                    node = node.Parent;
                }
            }
            Clear();
        }

        private static void RecalculateEnvelope(RTreeNode node)
        {
            node.Envelope = EnvelopeOfChildren(node, 0, node.Children.Count);
        }

        private static Envelope EnvelopeOfChildren(RTreeNode node, int start, int end)
        {
            Envelope envelope = new(node.Children[start].Envelope);
            for (int i = start + 1; i < end; i++)
            {
                envelope.Extend(node.Children[i].Envelope);
            }
            return envelope;
        }

        private static void ExtendPath(Envelope envelope, List<RTreeNode> path, int level)
        {
            for (int i = level; i >= 0; i--)
            {
                path[i].Envelope.Extend(envelope);
            }
        }

        private static void SortChildrenForSplit(RTreeNode rTreeNode, int int_2, int count)
        {
            _ = SortAndSumMargins(rTreeNode, int_2, count, CompareByLeftEdge);
        }

        private static int Compare(double double_0, double double_1)
        {
            return double_0 < double_1 ? -1 : double_0 > double_1 ? 1 : 0;
        }

        private static int CompareByLeftEdge(RTreeNode firstRTreeNode, RTreeNode secondRTreeNode)
        {
            return Compare(firstRTreeNode.Envelope.X1, secondRTreeNode.Envelope.X1);
        }

        private static double SortAndSumMargins(RTreeNode rtreeNode_1, int int_2, int count, Comparison<RTreeNode> comparison_0)
        {
            rtreeNode_1.Children.Sort(comparison_0);
            Envelope envelope = EnvelopeOfChildren(rtreeNode_1, 0, int_2);
            Envelope envelope2 = EnvelopeOfChildren(rtreeNode_1, count - int_2, count);
            double num = envelope.Margin + envelope2.Margin;
            for (int i = int_2; i < count - int_2; i++)
            {
                RTreeNode rTreeNode = rtreeNode_1.Children[i];
                envelope.Extend(rTreeNode.Envelope);
                num += envelope.Margin;
            }
            for (int index = count - int_2 - 1; index >= int_2; index--)
            {
                RTreeNode rTreeNode2 = rtreeNode_1.Children[index];
                envelope2.Extend(rTreeNode2.Envelope);
                num += envelope2.Margin;
            }
            return num;
        }
    }
}
