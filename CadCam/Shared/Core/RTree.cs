using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RTree
    {
        private readonly int int_0;

        private readonly int int_1;

        private readonly bool bool_0 = true;

        private RTreeNode rtreeNode_0;

        private List<IDrawObject> UpdateItems { get; set; }

        public RTree(int int2 = 9)
        {
            UpdateItems = [];
            int_0 = Math.Max(4, int2);
            int_1 = (int)Math.Max(2.0, Math.Ceiling(int_0 * 0.4));
            Clear();
        }

        public RTree(bool bool1)
            : this()
        {
            bool_0 = bool1;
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

        public void Insert(RTreeNode rtreeNode1, bool bool1 = true)
        {
            ArgumentNullException.ThrowIfNull(rtreeNode1);
            Method_1(rtreeNode1, rtreeNode_0.Height - 1);
            if (bool1)
            {
                Smethod4(rtreeNode_0);
            }
        }

        public void Insert(IEnumerable<RTreeNode> ienumerable0)
        {
            List<RTreeNode> list = [.. ienumerable0];
            if (list.Count < int_1)
            {
                foreach (RTreeNode item in list)
                {
                    Insert(item, bool1: false);
                }
                Smethod4(rtreeNode_0);
                return;
            }
            RTreeNode rTreeNode = Method0(list, 0, 0);
            if (rtreeNode_0.Children.Count == 0)
            {
                rtreeNode_0 = rTreeNode;
            }
            else if (rtreeNode_0.Height == rTreeNode.Height)
            {
                Method4(rtreeNode_0, rTreeNode);
            }
            else
            {
                if (rtreeNode_0.Height < rTreeNode.Height)
                {
                    (rTreeNode, rtreeNode_0) = (rtreeNode_0, rTreeNode);
                }
                Method_1(rTreeNode, rtreeNode_0.Height - rTreeNode.Height - 1);
            }
            Smethod4(rtreeNode_0);
        }

        public void Remove(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.RTreeNode != null)
            {
                RTreeNode? rTreeNode = null;
                RTreeNode? parent = drawObject.RTreeNode.Parent;
                if (parent == null)
                {
                    Clear();
                }
                else
                {
                    _ = parent.Children.Remove(drawObject.RTreeNode);
                    rTreeNode = parent;
                }
                if (rTreeNode != null)
                {
                    Method6(rTreeNode);
                }
            }
        }

        public void Remove(IReadOnlyList<IDrawObject> drawObjects)
        {
            HashSet<RTreeNode> dictionary = [];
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
                _ = dictionary.Add(parent);
            }
            foreach (RTreeNode key in dictionary)
            {
                Method6(key);
            }
        }

        public IEnumerable<RTreeNode> SearchContaining(Envelope envelope0)
        {
            RTreeNode? rTreeNode = rtreeNode_0;
            ArgumentNullException.ThrowIfNull(envelope0);
            if (!envelope0.Intersects(rTreeNode.Envelope))
            {
                return [];
            }
            List<RTreeNode> list = [];
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (!envelope0.Intersects(envelope))
                    {
                        continue;
                    }
                    if (rTreeNode.IsLeaf)
                    {
                        if (envelope0.Contains(envelope))
                        {
                            list.Add(rTreeNode2);
                        }
                    }
                    else if (envelope0.Contains(envelope))
                    {
                        Smethod0(rTreeNode2, list);
                    }
                    else
                    {
                        stack.Push(rTreeNode2);
                    }
                }
                _ = stack.TryPop(out rTreeNode);
            }
            return list;
        }

        public IEnumerable<RTreeNode> SearchIntersectingOrContaining(Envelope envelope0, Func<IDrawObject, Envelope, bool, bool> func0, bool isSearchInnerEdgeInRange)
        {
            RTreeNode? rTreeNode = rtreeNode_0;
            ArgumentNullException.ThrowIfNull(envelope0);
            if (!envelope0.Intersects(rTreeNode.Envelope))
            {
                return [];
            }
            List<RTreeNode> list = [];
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (envelope0.Intersects(envelope))
                    {
                        if (rTreeNode.IsLeaf && rTreeNode2.Data is { } data &&
                            (envelope0.Contains(envelope) || (func0 != null && func0(data, envelope0, isSearchInnerEdgeInRange))))
                        {
                            list.Add(rTreeNode2);
                        }
                        else if (envelope0.Contains(envelope))
                        {
                            Smethod0(rTreeNode2, list);
                        }
                        else
                        {
                            stack.Push(rTreeNode2);
                        }
                    }
                }
                _ = stack.TryPop(out rTreeNode);
            }
            return list;
        }

        public IEnumerable<RTreeNode> SearchIntersecting(Envelope envelope0)
        {
            RTreeNode? rTreeNode = rtreeNode_0;
            ArgumentNullException.ThrowIfNull(envelope0);
            if (!envelope0.Intersects(rTreeNode.Envelope))
            {
                return [];
            }
            List<RTreeNode> list = [];
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (envelope0.Intersects(envelope))
                    {
                        if (rTreeNode.IsLeaf)
                        {
                            list.Add(rTreeNode2);
                        }
                        else if (envelope0.Contains(envelope))
                        {
                            Smethod0(rTreeNode2, list);
                        }
                        else
                        {
                            stack.Push(rTreeNode2);
                        }
                    }
                }
                _ = stack.TryPop(out rTreeNode);
            }
            return list;
        }

        public IEnumerable<RTreeNode> Search(double xWhole, double yWhole, double tolerance)
        {
            RTreeNode? rTreeNode = rtreeNode_0;
            if (!rTreeNode.Envelope.ContainsPoint(xWhole, yWhole, tolerance))
            {
                return [];
            }
            List<RTreeNode> list = [];
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (envelope.ContainsPoint(xWhole, yWhole, tolerance))
                    {
                        if (rTreeNode.IsLeaf)
                        {
                            list.Add(rTreeNode2);
                        }
                        else
                        {
                            stack.Push(rTreeNode2);
                        }
                    }
                }
                _ = stack.TryPop(out rTreeNode);
            }
            return list;
        }

        [MemberNotNull(nameof(rtreeNode_0))]
        public void Clear()
        {
            rtreeNode_0 = new RTreeNode
            {
                IsLeaf = true,
                Height = 1
            };
        }

        private RTreeNode Method0(List<RTreeNode> rTreeNodes, int int_2, int height)
        {
            int count = rTreeNodes.Count;
            int num = int_0;
            RTreeNode rTreeNode2;
            if (count <= num)
            {
                RTreeNode rTreeNode = new()
                {
                    IsLeaf = true,
                    Height = 1
                };
                rTreeNode2 = rTreeNode;
                foreach (RTreeNode item in rTreeNodes)
                {
                    rTreeNode2.Children.Add(item);
                    item.Parent = rTreeNode2;
                }
            }
            else
            {
                if (int_2 == 0)
                {
                    height = (int)Math.Ceiling(Math.Log(count) / Math.Log(num));
                    num = (int)Math.Ceiling(count / Math.Pow(num, height - 1));
                    if (bool_0)
                    {
                        rTreeNodes.Sort(Smethod10);
                    }
                }
                RTreeNode rTreeNode3 = new()
                {
                    Height = height
                };
                rTreeNode2 = rTreeNode3;
                int num2 = (int)(Math.Ceiling(count / (double)num) * Math.Ceiling(Math.Sqrt(num)));
                int num3 = (int)Math.Ceiling(count / (double)num);
                for (int i = 0; i < count; i += num2)
                {
                    int count2 = (i + num2 >= rTreeNodes.Count) ? (rTreeNodes.Count - i) : num2;
                    List<RTreeNode> range = rTreeNodes.GetRange(i, count2);
                    for (int j = 0; j < range.Count; j += num3)
                    {
                        int count3 = (j + num3 >= range.Count) ? (range.Count - j) : num3;
                        RTreeNode rTreeNode4 = Method0(range.GetRange(j, count3), int_2 + 1, height - 1);
                        rTreeNode4.Parent = rTreeNode2;
                        rTreeNode2.Children.Add(rTreeNode4);
                    }
                }
            }
            Smethod4(rTreeNode2);
            return rTreeNode2;
        }

        private static void Smethod0(RTreeNode? rTreeNode, List<RTreeNode> rTreeNodes)
        {
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                if (rTreeNode.IsLeaf)
                {
                    rTreeNodes.AddRange(rTreeNode.Children);
                }
                else
                {
                    foreach (RTreeNode child in rTreeNode.Children)
                    {
                        stack.Push(child);
                    }
                }
                _ = stack.TryPop(out rTreeNode);
            }
        }

        private void Method_1(RTreeNode rtreeNode_1, int int_2)
        {
            Envelope envelope = rtreeNode_1.Envelope;
            List<RTreeNode> list = [];
            RTreeNode? rTreeNode = Method2(envelope, rtreeNode_0, int_2, list);
            if (rTreeNode != null)
            {
                rTreeNode.Children.Add(rtreeNode_1);
                rTreeNode.Envelope.Extend(envelope);
                rtreeNode_1.Parent = rTreeNode;
                while (int_2 >= 0 && list[int_2].Children.Count > int_0)
                {
                    Method3(list, int_2);
                    int_2--;
                }
                Smethod7(envelope, list, int_2);
            }
        }

        private static double Smethod2(Envelope firstEnvelope, Envelope secondEnvelope)
        {
            double num = Math.Max(firstEnvelope.X1, secondEnvelope.X1);
            double num2 = Math.Max(firstEnvelope.Y1, secondEnvelope.Y1);
            double num3 = Math.Min(firstEnvelope.X2, secondEnvelope.X2);
            double num4 = Math.Min(firstEnvelope.Y2, secondEnvelope.Y2);
            return (num3 - num) * (num4 - num2);
        }

        private static double Smethod3(Envelope firstEnvelope, Envelope secondEnvelope)
        {
            double num = Math.Max(firstEnvelope.X1, secondEnvelope.X1);
            double num2 = Math.Max(firstEnvelope.Y1, secondEnvelope.Y1);
            double num3 = Math.Min(firstEnvelope.X2, secondEnvelope.X2);
            double num4 = Math.Min(firstEnvelope.Y2, secondEnvelope.Y2);
            return Math.Max(0.0, num3 - num) * Math.Max(0.0, num4 - num2);
        }

        private static RTreeNode? Method2(Envelope envelope, RTreeNode? rtreeNode_1, int int_2, List<RTreeNode> rTreeNodes)
        {
            if (rtreeNode_1 == null)
            {
                return null;
            }
            while (rtreeNode_1 is not null)
            {
                rTreeNodes.Add(rtreeNode_1);
                if (rtreeNode_1.IsLeaf || rTreeNodes.Count - 1 == int_2)
                {
                    break;
                }
                double num = double.MaxValue;
                double maxValue = double.MaxValue;
                RTreeNode? rTreeNode = null;
                for (int i = 0; i < rtreeNode_1.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rtreeNode_1.Children[i];
                    double area = rTreeNode2.Envelope.Area;
                    double num3 = Smethod2(envelope, rTreeNode2.Envelope) - area;
                    if (num3 < maxValue)
                    {
                        maxValue = num3;
                        num = (area < num) ? area : num;
                        rTreeNode = rTreeNode2;
                    }
                    else if (num3 == maxValue && area < num)
                    {
                        num = area;
                        rTreeNode = rTreeNode2;
                    }
                }
                rtreeNode_1 = rTreeNode;
            }
            return rtreeNode_1;
        }

        private void Method3(List<RTreeNode> rTreeNodes, int int_2)
        {
            RTreeNode rTreeNode = rTreeNodes[int_2];
            int count = rTreeNode.Children.Count;
            Smethod8(rTreeNode, int_1, count);
            RTreeNode parent = new()
            {
                Height = rTreeNode.Height
            };
            int num = Method5(rTreeNode, int_1, count);
            List<RTreeNode> range = rTreeNode.Children.GetRange(num, rTreeNode.Children.Count - num);
            parent.Children.AddRange(range);
            range.ForEach(rTreeNode3 =>
            {
                rTreeNode3.Parent = parent;
            });
            rTreeNode.Children.RemoveRange(num, rTreeNode.Children.Count - num);
            if (rTreeNode.IsLeaf)
            {
                parent.IsLeaf = true;
            }
            Smethod4(rTreeNode);
            Smethod4(parent);
            if (int_2 > 0)
            {
                RTreeNode rTreeNode2 = rTreeNodes[int_2 - 1];
                rTreeNode2.Children.Add(parent);
                parent.Parent = rTreeNode2;
            }
            else
            {
                Method4(rTreeNode, parent);
            }
        }

        private void Method4(RTreeNode firstRTreeNode, RTreeNode secondRTreeNode)
        {
            rtreeNode_0 = new RTreeNode
            {
                Children = { firstRTreeNode, secondRTreeNode },
                Height = firstRTreeNode.Height + 1
            };
            firstRTreeNode.Parent = rtreeNode_0;
            secondRTreeNode.Parent = rtreeNode_0;
            Smethod4(rtreeNode_0);
        }

        private static int Method5(RTreeNode rTreeNode, int int_2, int count)
        {
            double num = double.MaxValue;
            double maxValue = double.MaxValue;
            int result = 0;
            for (int i = int_2; i <= count - int_2; i++)
            {
                Envelope envelope = Smethod6(rTreeNode, 0, i);
                Envelope envelope2 = Smethod6(rTreeNode, i, count);
                double num3 = Smethod3(envelope, envelope2);
                double num4 = envelope.Area + envelope2.Area;
                if (num3 < num)
                {
                    num = num3;
                    result = i;
                    maxValue = (num4 < maxValue) ? num4 : maxValue;
                }
                else if (num3 == num && num4 < maxValue)
                {
                    maxValue = num4;
                    result = i;
                }
            }
            return result;
        }

        private void Method6(RTreeNode rtreeNode_1)
        {
            RTreeNode? rTreeNode = rtreeNode_1;
            while (true)
            {
                if (rTreeNode == null)
                {
                    return;
                }
                if (rTreeNode.Children.Count == 0)
                {
                    RTreeNode? parent = rTreeNode.Parent;
                    if (parent == null)
                    {
                        break;
                    }
                    _ = parent.Children.Remove(rTreeNode);
                    rTreeNode = parent;
                }
                else
                {
                    Smethod4(rTreeNode);
                    rTreeNode = rTreeNode.Parent;
                }
            }
            Clear();
        }

        private static void Smethod4(RTreeNode rTreeNode)
        {
            rTreeNode.Envelope = Smethod6(rTreeNode, 0, rTreeNode.Children.Count);
        }

        private static Envelope Smethod6(RTreeNode rTreeNode, int int_2, int count)
        {
            Envelope envelope = new(rTreeNode.Children[int_2].Envelope);
            for (int i = int_2 + 1; i < count; i++)
            {
                envelope.Extend(rTreeNode.Children[i].Envelope);
            }
            return envelope;
        }

        private static void Smethod7(Envelope envelope, List<RTreeNode> rTreeNodes, int int_2)
        {
            for (int num = int_2; num >= 0; num--)
            {
                rTreeNodes[num].Envelope.Extend(envelope);
            }
        }

        private static void Smethod8(RTreeNode rTreeNode, int int_2, int count)
        {
            _ = Smethod11(rTreeNode, int_2, count, Smethod10);
        }

        private static int Smethod9(double double_0, double double_1)
        {
            return double_0 < double_1 ? -1 : double_0 > double_1 ? 1 : 0;
        }

        private static int Smethod10(RTreeNode firstRTreeNode, RTreeNode secondRTreeNode)
        {
            return Smethod9(firstRTreeNode.Envelope.X1, secondRTreeNode.Envelope.X1);
        }

        private static double Smethod11(RTreeNode rtreeNode_1, int int_2, int count, Comparison<RTreeNode> comparison_0)
        {
            rtreeNode_1.Children.Sort(comparison_0);
            Envelope envelope = Smethod6(rtreeNode_1, 0, int_2);
            Envelope envelope2 = Smethod6(rtreeNode_1, count - int_2, count);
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
