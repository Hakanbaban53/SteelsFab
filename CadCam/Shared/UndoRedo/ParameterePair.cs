namespace SteelsCAM.CadCam.UndoRedo
{
    public class ParameterePair
    {
        public string shapeId;

        public IShapeParameter OldShapeParam { get; set; }

        public IShapeParameter NewShapeParam { get; set; }
    }
}
