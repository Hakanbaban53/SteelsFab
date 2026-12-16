namespace SteelsCAM.CadCam.UndoRedo;

public interface IUndoRedoBase
{
#if FULL_CADCAM
	bool DoUndo(ICanvas canvas);

	bool DoRedo(ICanvas canvas);
#endif
}
