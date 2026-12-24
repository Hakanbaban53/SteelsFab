namespace SteelsCAM.CadCam.Shared.Core
{
    internal class IntersectionErrorTool : ContourErrorTool
    {
        public IntersectionErrorParameter IntersectionErrorParameter => (IntersectionErrorParameter)ShapeParam;

        private IntersectionErrorTool(IntersectionErrorParameter intersectionErrorParameter_0)
            : base(ErrorToolType.Intersection, intersectionErrorParameter_0)
        {
        }

        public static IntersectionErrorTool GetErrorTool(IntersectionErrorParameter intersectionErrorParameter0)
        {
            return new IntersectionErrorTool(intersectionErrorParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new IntersectionErrorTool((IntersectionErrorParameter)IntersectionErrorParameter.CloneParameter());
        }
    }
}
