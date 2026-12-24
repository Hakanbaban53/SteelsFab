namespace SteelsCAM.CadCam.Shared.Graphics.Geometry
{
    internal enum eFPSimplifyTools
    {
        DouglasPeucker = 1,
        Collinear = 2,
        MergeIdenticalPoints = 4,
        MergeParallelEdges = 7,
        ReduceByArea = 11,
        ReduceByDistance = 16,
        ReduceByNth = 22
    }
}
