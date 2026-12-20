using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class RTree
    {
        private readonly int int_0;

        private readonly int int_1;

        private bool bool_0 = true;

        private RTreeNode rtreeNode_0;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        private List<IDrawObject> UpdateItems
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public RTree(int int_2 = 9)
        {
            UpdateItems = new List<IDrawObject>();
            int_0 = Math.Max(4, int_2);
            int_1 = (int)Math.Max(2.0, Math.Ceiling(int_0 * 0.4));
            Clear();
        }

        public RTree(bool bool_1)
            : this()
        {
            bool_0 = bool_1;
        }

        public void AddToUpdateList(IDrawObject idrawObject_0)
        {
            UpdateItems.Add(idrawObject_0);
        }

        public void UpdateTree()
        {
            if (UpdateItems.Count == 0)
            {
                return;
            }
            Remove(UpdateItems);
            List<RTreeNode> list = new();
            foreach (IDrawObject updateItem in UpdateItems)
            {
                list.Add(new RTreeNode(updateItem, updateItem.GetEnvelope()));
            }
            Insert(list);
            UpdateItems = new List<IDrawObject>();
        }

        public void Insert(RTreeNode rtreeNode_1, bool bool_1 = true)
        {
            method_1(rtreeNode_1, rtreeNode_0.Height - 1);
            if (bool_1)
            {
                smethod_4(rtreeNode_0);
            }
        }

        public void Insert(IEnumerable<RTreeNode> ienumerable_0)
        {
            List<RTreeNode> list = ienumerable_0.ToList();
            if (list.Count < int_1)
            {
                foreach (RTreeNode item in list)
                {
                    Insert(item, bool_1: false);
                }
                smethod_4(rtreeNode_0);
                return;
            }
            RTreeNode rTreeNode = method_0(list, 0, 0);
            if (rtreeNode_0.Children.Count == 0)
            {
                rtreeNode_0 = rTreeNode;
            }
            else if (rtreeNode_0.Height == rTreeNode.Height)
            {
                method_4(rtreeNode_0, rTreeNode);
            }
            else
            {
                if (rtreeNode_0.Height < rTreeNode.Height)
                {
                    RTreeNode rTreeNode2 = rtreeNode_0;
                    rtreeNode_0 = rTreeNode;
                    rTreeNode = rTreeNode2;
                }
                method_1(rTreeNode, rtreeNode_0.Height - rTreeNode.Height - 1);
            }
            smethod_4(rtreeNode_0);
        }

        public void Remove(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.RTreeNode != null)
            {
                RTreeNode rTreeNode = null;
                RTreeNode parent = idrawObject_0.RTreeNode.Parent;
                if (parent == null)
                {
                    Clear();
                }
                else
                {
                    parent.Children.Remove(idrawObject_0.RTreeNode);
                    rTreeNode = parent;
                }
                if (rTreeNode != null)
                {
                    method_6(rTreeNode);
                }
            }
        }

        public void Remove(List<IDrawObject> list_1)
        {
            Dictionary<RTreeNode, object> dictionary = new();
            foreach (IDrawObject item in list_1)
            {
                if (item.RTreeNode == null)
                {
                    continue;
                }
                RTreeNode parent = item.RTreeNode.Parent;
                if (parent == null)
                {
                    Clear();
                    continue;
                }
                parent.Children.Remove(item.RTreeNode);
                if (!dictionary.ContainsKey(parent))
                {
                    dictionary.Add(parent, null);
                }
            }
            foreach (RTreeNode key in dictionary.Keys)
            {
                method_6(key);
            }
        }

        public IEnumerable<RTreeNode> SearchContaining(Envelope envelope_0)
        {
            RTreeNode rTreeNode = rtreeNode_0;
            if (!envelope_0.method_0(rTreeNode.Envelope))
            {
                return Enumerable.Empty<RTreeNode>();
            }
            List<RTreeNode> list = new();
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (!envelope_0.method_0(envelope))
                    {
                        continue;
                    }
                    if (rTreeNode.IsLeaf)
                    {
                        if (envelope_0.method_1(envelope))
                        {
                            list.Add(rTreeNode2);
                        }
                    }
                    else if (envelope_0.method_1(envelope))
                    {
                        smethod_0(rTreeNode2, list);
                    }
                    else
                    {
                        stack.Push(rTreeNode2);
                    }
                }
                rTreeNode = stack.smethod_0();
            }
            return list;
        }

        public IEnumerable<RTreeNode> SearchIntersectingOrContaining(Envelope envelope_0, Func<IDrawObject, Envelope, bool, bool> func_0, bool bool_1)
        {
            RTreeNode rTreeNode = rtreeNode_0;
            if (!envelope_0.method_0(rTreeNode.Envelope))
            {
                return Enumerable.Empty<RTreeNode>();
            }
            List<RTreeNode> list = new();
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (envelope_0.method_0(envelope))
                    {
                        if (rTreeNode.IsLeaf && (envelope_0.method_1(envelope) || (func_0 != null && func_0(rTreeNode2.Data, envelope_0, bool_1))))
                        {
                            list.Add(rTreeNode2);
                        }
                        else if (envelope_0.method_1(envelope))
                        {
                            smethod_0(rTreeNode2, list);
                        }
                        else
                        {
                            stack.Push(rTreeNode2);
                        }
                    }
                }
                rTreeNode = stack.smethod_0();
            }
            return list;
        }

        public IEnumerable<RTreeNode> SearchIntersecting(Envelope envelope_0)
        {
            RTreeNode rTreeNode = rtreeNode_0;
            if (!envelope_0.method_0(rTreeNode.Envelope))
            {
                return Enumerable.Empty<RTreeNode>();
            }
            List<RTreeNode> list = new();
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (envelope_0.method_0(envelope))
                    {
                        if (rTreeNode.IsLeaf)
                        {
                            list.Add(rTreeNode2);
                        }
                        else if (envelope_0.method_1(envelope))
                        {
                            smethod_0(rTreeNode2, list);
                        }
                        else
                        {
                            stack.Push(rTreeNode2);
                        }
                    }
                }
                rTreeNode = stack.smethod_0();
            }
            return list;
        }

        public IEnumerable<RTreeNode> Search(double double_0, double double_1, double double_2)
        {
            RTreeNode rTreeNode = rtreeNode_0;
            if (!rTreeNode.Envelope.method_3(double_0, double_1, double_2))
            {
                return Enumerable.Empty<RTreeNode>();
            }
            List<RTreeNode> list = new();
            Stack<RTreeNode> stack = new();
            while (rTreeNode != null)
            {
                for (int i = 0; i < rTreeNode.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rTreeNode.Children[i];
                    Envelope envelope = rTreeNode2.Envelope;
                    if (envelope.method_3(double_0, double_1, double_2))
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
                rTreeNode = stack.smethod_0();
            }
            return list;
        }

        public void Clear()
        {
            rtreeNode_0 = new RTreeNode
            {
                IsLeaf = true,
                Height = 1
            };
        }

        private RTreeNode method_0(List<RTreeNode> list_1, int int_2, int int_3)
        {
            int count = list_1.Count;
            int num = int_0;
            RTreeNode rTreeNode2;
            if (count <= num)
            {
                RTreeNode rTreeNode = new();
                rTreeNode.IsLeaf = true;
                rTreeNode.Height = 1;
                rTreeNode2 = rTreeNode;
                foreach (RTreeNode item in list_1)
                {
                    rTreeNode2.Children.Add(item);
                    item.Parent = rTreeNode2;
                }
            }
            else
            {
                if (int_2 == 0)
                {
                    int_3 = (int)Math.Ceiling(Math.Log(count) / Math.Log(num));
                    num = (int)Math.Ceiling(count / Math.Pow(num, int_3 - 1));
                    if (bool_0)
                    {
                        list_1.Sort(smethod_10);
                    }
                }
                RTreeNode rTreeNode3 = new();
                rTreeNode3.Height = int_3;
                rTreeNode2 = rTreeNode3;
                int num2 = (int)(Math.Ceiling(count / (double)num) * Math.Ceiling(Math.Sqrt(num)));
                int num3 = (int)Math.Ceiling(count / (double)num);
                for (int i = 0; i < count; i += num2)
                {
                    int count2 = (i + num2 >= list_1.Count) ? (list_1.Count - i) : num2;
                    List<RTreeNode> range = list_1.GetRange(i, count2);
                    for (int j = 0; j < range.Count; j += num3)
                    {
                        int count3 = (j + num3 >= range.Count) ? (range.Count - j) : num3;
                        RTreeNode rTreeNode4 = method_0(range.GetRange(j, count3), int_2 + 1, int_3 - 1);
                        rTreeNode4.Parent = rTreeNode2;
                        rTreeNode2.Children.Add(rTreeNode4);
                    }
                }
            }
            smethod_4(rTreeNode2);
            return rTreeNode2;
        }

        private static void smethod_0(RTreeNode rtreeNode_1, List<RTreeNode> list_1)
        {
            Stack<RTreeNode> stack = new();
            while (rtreeNode_1 != null)
            {
                if (rtreeNode_1.IsLeaf)
                {
                    list_1.AddRange(rtreeNode_1.Children);
                }
                else
                {
                    foreach (RTreeNode child in rtreeNode_1.Children)
                    {
                        stack.Push(child);
                    }
                }
                rtreeNode_1 = stack.smethod_0();
            }
        }

        private void method_1(RTreeNode rtreeNode_1, int int_2)
        {
            Envelope envelope = rtreeNode_1.Envelope;
            List<RTreeNode> list = new();
            RTreeNode rTreeNode = method_2(envelope, rtreeNode_0, int_2, list);
            if (rTreeNode != null)
            {
                rTreeNode.Children.Add(rtreeNode_1);
                rTreeNode.Envelope.Extend(envelope);
                rtreeNode_1.Parent = rTreeNode;
                while (int_2 >= 0 && list[int_2].Children.Count > int_0)
                {
                    method_3(list, int_2);
                    int_2--;
                }
                smethod_7(envelope, list, int_2);
            }
        }

        private static double smethod_2(Envelope envelope_0, Envelope envelope_1)
        {
            double num = Math.Max(envelope_0.X1, envelope_1.X1);
            double num2 = Math.Max(envelope_0.Y1, envelope_1.Y1);
            double num3 = Math.Min(envelope_0.X2, envelope_1.X2);
            double num4 = Math.Min(envelope_0.Y2, envelope_1.Y2);
            return (num3 - num) * (num4 - num2);
        }

        private static double smethod_3(Envelope envelope_0, Envelope envelope_1)
        {
            double num = Math.Max(envelope_0.X1, envelope_1.X1);
            double num2 = Math.Max(envelope_0.Y1, envelope_1.Y1);
            double num3 = Math.Min(envelope_0.X2, envelope_1.X2);
            double num4 = Math.Min(envelope_0.Y2, envelope_1.Y2);
            return Math.Max(0.0, num3 - num) * Math.Max(0.0, num4 - num2);
        }

        private RTreeNode method_2(Envelope envelope_0, RTreeNode rtreeNode_1, int int_2, List<RTreeNode> list_1)
        {
            if (rtreeNode_1 == null)
            {
                return null;
            }
            while (true)
            {
                list_1.Add(rtreeNode_1);
                if (rtreeNode_1.IsLeaf || list_1.Count - 1 == int_2)
                {
                    break;
                }
                double num = double.MaxValue;
                double num2 = double.MaxValue;
                RTreeNode rTreeNode = null;
                for (int i = 0; i < rtreeNode_1.Children.Count; i++)
                {
                    RTreeNode rTreeNode2 = rtreeNode_1.Children[i];
                    double area = rTreeNode2.Envelope.Area;
                    double num3 = smethod_2(envelope_0, rTreeNode2.Envelope) - area;
                    if (num3 < num2)
                    {
                        num2 = num3;
                        num = (area < num) ? area : num;
                        rTreeNode = rTreeNode2;
                    }
                    else if (num3 == num2 && area < num)
                    {
                        num = area;
                        rTreeNode = rTreeNode2;
                    }
                }
                rtreeNode_1 = rTreeNode;
            }
            return rtreeNode_1;
        }

        private void method_3(List<RTreeNode> list_1, int int_2)
        {
            RTreeNode rTreeNode = list_1[int_2];
            int count = rTreeNode.Children.Count;
            smethod_8(rTreeNode, int_1, count);
            RTreeNode rtreeNode_0 = new()
            {
                Height = rTreeNode.Height
            };
            int num = method_5(rTreeNode, int_1, count);
            List<RTreeNode> range = rTreeNode.Children.GetRange(num, rTreeNode.Children.Count - num);
            rtreeNode_0.Children.AddRange(range);
            range.ForEach((RTreeNode rTreeNode3) =>
            {
                rTreeNode3.Parent = rtreeNode_0;
            });
            rTreeNode.Children.RemoveRange(num, rTreeNode.Children.Count - num);
            if (rTreeNode.IsLeaf)
            {
                rtreeNode_0.IsLeaf = true;
            }
            smethod_4(rTreeNode);
            smethod_4(rtreeNode_0);
            if (int_2 > 0)
            {
                RTreeNode rTreeNode2 = list_1[int_2 - 1];
                rTreeNode2.Children.Add(rtreeNode_0);
                rtreeNode_0.Parent = rTreeNode2;
            }
            else
            {
                method_4(rTreeNode, rtreeNode_0);
            }
        }

        private void method_4(RTreeNode rtreeNode_1, RTreeNode rtreeNode_2)
        {
            rtreeNode_0 = new RTreeNode
            {
                Children = { rtreeNode_1, rtreeNode_2 },
                Height = rtreeNode_1.Height + 1
            };
            rtreeNode_1.Parent = rtreeNode_0;
            rtreeNode_2.Parent = rtreeNode_0;
            smethod_4(rtreeNode_0);
        }

        private int method_5(RTreeNode rtreeNode_1, int int_2, int int_3)
        {
            double num = double.MaxValue;
            double num2 = double.MaxValue;
            int result = 0;
            for (int i = int_2; i <= int_3 - int_2; i++)
            {
                Envelope envelope = smethod_6(rtreeNode_1, 0, i);
                Envelope envelope2 = smethod_6(rtreeNode_1, i, int_3);
                double num3 = smethod_3(envelope, envelope2);
                double num4 = envelope.Area + envelope2.Area;
                if (num3 < num)
                {
                    num = num3;
                    result = i;
                    num2 = (num4 < num2) ? num4 : num2;
                }
                else if (num3 == num && num4 < num2)
                {
                    num2 = num4;
                    result = i;
                }
            }
            return result;
        }

        private void method_6(RTreeNode rtreeNode_1)
        {
            RTreeNode rTreeNode = rtreeNode_1;
            while (true)
            {
                if (rTreeNode == null)
                {
                    return;
                }
                if (rTreeNode.Children.Count == 0)
                {
                    RTreeNode parent = rTreeNode.Parent;
                    if (parent == null)
                    {
                        break;
                    }
                    parent.Children.Remove(rTreeNode);
                    rTreeNode = parent;
                }
                else
                {
                    smethod_4(rTreeNode);
                    rTreeNode = rTreeNode.Parent;
                }
            }
            Clear();
        }

        private static void smethod_4(RTreeNode rtreeNode_1)
        {
            rtreeNode_1.Envelope = smethod_6(rtreeNode_1, 0, rtreeNode_1.Children.Count);
        }

        private static Envelope smethod_6(RTreeNode rtreeNode_1, int int_2, int int_3)
        {
            Envelope envelope = new(rtreeNode_1.Children[int_2].Envelope);
            for (int i = int_2 + 1; i < int_3; i++)
            {
                envelope.Extend(rtreeNode_1.Children[i].Envelope);
            }
            return envelope;
        }

        private static void smethod_7(Envelope envelope_0, List<RTreeNode> list_1, int int_2)
        {
            for (int num = int_2; num >= 0; num--)
            {
                list_1[num].Envelope.Extend(envelope_0);
            }
        }

        private static void smethod_8(RTreeNode rtreeNode_1, int int_2, int int_3)
        {
            smethod_11(rtreeNode_1, int_2, int_3, smethod_10);
        }

        private static int smethod_9(double double_0, double double_1)
        {
            if (double_0 < double_1)
            {
                return -1;
            }
            if (double_0 > double_1)
            {
                return 1;
            }
            return 0;
        }

        private static int smethod_10(RTreeNode rtreeNode_1, RTreeNode rtreeNode_2)
        {
            return smethod_9(rtreeNode_1.Envelope.X1, rtreeNode_2.Envelope.X1);
        }

        private static double smethod_11(RTreeNode rtreeNode_1, int int_2, int int_3, Comparison<RTreeNode> comparison_0)
        {
            rtreeNode_1.Children.Sort(comparison_0);
            Envelope envelope = smethod_6(rtreeNode_1, 0, int_2);
            Envelope envelope2 = smethod_6(rtreeNode_1, int_3 - int_2, int_3);
            double num = envelope.Margin + envelope2.Margin;
            for (int i = int_2; i < int_3 - int_2; i++)
            {
                RTreeNode rTreeNode = rtreeNode_1.Children[i];
                envelope.Extend(rTreeNode.Envelope);
                num += envelope.Margin;
            }
            for (int num2 = int_3 - int_2 - 1; num2 >= int_2; num2--)
            {
                RTreeNode rTreeNode2 = rtreeNode_1.Children[num2];
                envelope2.Extend(rTreeNode2.Envelope);
                num += envelope2.Margin;
            }
            return num;
        }
    }
}
