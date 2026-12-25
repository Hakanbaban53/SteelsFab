using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RTreeNode
    {
        [field: CompilerGenerated]
        public RTreeNode? Parent
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public IDrawObject? Data
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public Envelope Envelope
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            internal set;
        }

        [field: CompilerGenerated]
        internal bool IsLeaf
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        internal int Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        internal List<RTreeNode> Children { get; }

        internal RTreeNode()
            : this(null, new Envelope())
        {
        }

        public RTreeNode(IDrawObject? idrawObject1, Envelope envelope1)
        {
            Data = idrawObject1;
            if (Data != null)
            {
                Data.RTreeNode = this;
            }
            Envelope = envelope1;
            Children = [];
        }
    }
}
