namespace SteelsCAM.CadCam.Shared.Commands
{
    public enum MarkingFailtype
    {
        None,
        MarkingShapeIsBigger,
        MarkingShapeInterSectWithHole,
        MarkingShapeIsFullyContainsInHole,
        MarkingShapeIsOutOfShape,
        MarkingTextFailed
    }
}
