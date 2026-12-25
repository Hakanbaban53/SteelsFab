using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal interface IUndoRedoBase
    {
        bool DoUndo(ICanvas canvas);

        bool DoRedo(ICanvas canvas);
    }
}
