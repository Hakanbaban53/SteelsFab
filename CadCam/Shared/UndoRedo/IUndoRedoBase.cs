namespace SteelsCAM.CadCam.UndoRedo
{
    public interface IUndoRedoBase
    {
        bool DoUndo(ICanvas canvas);

        bool DoRedo(ICanvas canvas);
    }
}
