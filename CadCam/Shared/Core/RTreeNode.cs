using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class RTreeNode
    {
        private readonly List<RTreeNode> list_0;

        [CompilerGenerated]
        private RTreeNode rtreeNode_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private Envelope envelope_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private int int_0;

        public RTreeNode Parent
        {
            [CompilerGenerated]
            get
            {
                return rtreeNode_0;
            }
            [CompilerGenerated]
            set
            {
                rtreeNode_0 = value;
            }
        }

        public IDrawObject Data
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            private set
            {
                idrawObject_0 = value;
            }
        }

        public Envelope Envelope
        {
            [CompilerGenerated]
            get
            {
                return envelope_0;
            }
            [CompilerGenerated]
            internal set
            {
                envelope_0 = value;
            }
        }

        internal bool IsLeaf
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        internal int Height
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        internal List<RTreeNode> Children => list_0;

        internal RTreeNode()
            : this(null, new Envelope())
        {
        }

        public RTreeNode(IDrawObject idrawObject_1, Envelope envelope_1)
        {
            Data = idrawObject_1;
            if (Data != null)
            {
                Data.RTreeNode = this;
            }
            Envelope = envelope_1;
            list_0 = new List<RTreeNode>();
        }
    }
}
