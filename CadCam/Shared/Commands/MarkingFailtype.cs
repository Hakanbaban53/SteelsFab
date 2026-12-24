namespace SteelsCAM.CadCam.Shared.Commands
{
    internal enum MarkingFailtype
    {
        None,
        MarkingShapeIsBigger,
        MarkingShapeInterSectWithHole,
        MarkingShapeIsFullyContainsInHole,
        MarkingShapeIsOutOfShape,
        MarkingTextFailed
    }
}
