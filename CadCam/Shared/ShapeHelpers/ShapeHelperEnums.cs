namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal static class ShapeHelperEnums
    {
        public enum IntersectionStatus
        {
            NonIntersecting,
            IsIntersecting,
            ShapeClosed
        }

        public enum ResolveIntersectionStatus
        {
            NonIntersecting,
            IsIntersecting,
            Parallel,
            Shape1InsideShape2,
            Shape2InsideShape1,
            ShapeClosed,
            Overlaps
        }
    }
}
