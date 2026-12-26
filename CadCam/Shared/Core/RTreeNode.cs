using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class RTreeNode
    {
        public RTreeNode? Parent { get; set; }

        public IDrawObject? Data { get; private set; }

        public Envelope Envelope { get; internal set; }

        internal bool IsLeaf { get; set; }

        internal int Height { get; set; }

        internal List<RTreeNode> Children { get; }

        internal RTreeNode()
            : this(null, new Envelope())
        {
        }

        public RTreeNode(IDrawObject? drawObject, Envelope envelope)
        {
            Data = drawObject;
            if (Data != null)
            {
                Data.RTreeNode = this;
            }
            Envelope = envelope;
            Children = [];
        }
    }
}
