namespace SteelsCAM.CadCam.Command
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
