namespace SteelsFab.CadCam.Shared.Commands
{
    internal enum MarkingFailType
    {
        None,
        MarkingShapeIsBigger,
        MarkingShapeInterSectWithHole,
        MarkingShapeIsFullyContainsInHole,
        MarkingShapeIsOutOfShape,
        MarkingTextFailed
    }
}
