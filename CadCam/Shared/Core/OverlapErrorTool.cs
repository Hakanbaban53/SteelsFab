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

        public static OverlapErrorTool GetErrorTool(OverlapErrorParameter overlapErrorParameter)
        {
            return new OverlapErrorTool(overlapErrorParameter);
        }

        protected override IDrawObject CloneMembers()
        {
            return new OverlapErrorTool((OverlapErrorParameter)OverlapErrorParameter.CloneParameter());
        }
    }
}
