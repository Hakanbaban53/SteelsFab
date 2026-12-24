namespace SteelsCAM.CadCam.UndoRedo
{
    public class ParameterePair
    {
        public string? shapeId { get; set; }

        public IShapeParameter OldShapeParam { get; set; }

        public IShapeParameter NewShapeParam { get; set; }
    }
}
