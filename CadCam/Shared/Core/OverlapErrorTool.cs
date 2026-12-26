namespace SteelsFab.CadCam.Shared.Core
{
    internal class OverlapErrorTool : ContourErrorTool
    {
        public OverlapErrorParameter OverlapErrorParameter => (OverlapErrorParameter)ShapeParam;

        internal bool HasCoincidentEdges { get; set; }

        private OverlapErrorTool(OverlapErrorParameter overlapErrorParameter)
            : base(ErrorToolType.Overlapping, overlapErrorParameter)
        {
        }

        public static OverlapErrorTool GetErrorTool(OverlapErrorParameter overlapErrorParameter0)
        {
            return new OverlapErrorTool(overlapErrorParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new OverlapErrorTool((OverlapErrorParameter)OverlapErrorParameter.CloneParameter());
        }
    }
}
