namespace SteelsCAM.CadCam
{
    public class IntersectionErrorTool : ContourErrorTool
    {
        public IntersectionErrorParameter IntersectionErrorParameter => (IntersectionErrorParameter)ShapeParam;

        private IntersectionErrorTool(IntersectionErrorParameter intersectionErrorParameter_0)
            : base(ErrorToolType.Intersection, intersectionErrorParameter_0)
        {
        }

        public static IntersectionErrorTool GetErrorTool(IntersectionErrorParameter intersectionErrorParameter_0)
        {
            return new IntersectionErrorTool(intersectionErrorParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            return new IntersectionErrorTool(IntersectionErrorParameter.CloneParameter() as IntersectionErrorParameter);
        }
    }
}
