namespace SteelsCAM.CadCam.Shared.Core
{
    internal class OverlapErrorTool : ContourErrorTool
    {
        public OverlapErrorParameter OverlapErrorParameter => (OverlapErrorParameter)ShapeParam;

        internal bool HasCoincidentEdges { get; set; }

        private OverlapErrorTool(OverlapErrorParameter overlapErrorParameter_0)
            : base(ErrorToolType.Overlapping, overlapErrorParameter_0)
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
