using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    internal interface IUndoRedoBase
    {
        bool DoUndo(ICanvas canvas);

        bool DoRedo(ICanvas canvas);
    }
}
