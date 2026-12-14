namespace SteelsCAM.CadCam.UndoRedo;

public interface IUndoRedoBase
{
#if WINDOWS
	bool DoUndo(ICanvas canvas);

	bool DoRedo(ICanvas canvas);
#endif
}
