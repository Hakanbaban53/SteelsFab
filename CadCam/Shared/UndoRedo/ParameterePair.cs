namespace SteelsCAM.CadCam.UndoRedo
{
    public class ParameterePair
    {
        public string? shapeId { get; set; }

        public required IShapeParameter OldShapeParam { get; set; }

        public required IShapeParameter NewShapeParam { get; set; }
    }
}
