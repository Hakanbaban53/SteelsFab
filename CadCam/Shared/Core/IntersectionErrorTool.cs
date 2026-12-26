namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectionErrorTool : ContourErrorTool
    {
        public IntersectionErrorParameter IntersectionErrorParameter => (IntersectionErrorParameter)ShapeParam;

        private IntersectionErrorTool(IntersectionErrorParameter intersectionErrorParameter)
            : base(ErrorToolType.Intersection, intersectionErrorParameter)
        {
        }

        public static IntersectionErrorTool GetErrorTool(IntersectionErrorParameter intersectionErrorParameter)
        {
            return new IntersectionErrorTool(intersectionErrorParameter);
        }

        protected override IDrawObject CloneMembers()
        {
            return new IntersectionErrorTool((IntersectionErrorParameter)IntersectionErrorParameter.CloneParameter());
        }
    }
}
