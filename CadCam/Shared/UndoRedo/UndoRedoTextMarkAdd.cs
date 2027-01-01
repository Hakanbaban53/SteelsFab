using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoTextMarkAdd(TextMarkTool textMarkTool, int textMarkIndex) : IUndoRedoBase, IUndoRedoLeadBase
    {
        private readonly TextMarkTool _TextMarkTool = textMarkTool;

        private readonly int _TextMarkToolIndex = textMarkIndex;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (wPFCamCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    return false;
                }
                if (wPFCamCanvas.RemanantMarkingTexts.Count <= _TextMarkToolIndex)
                {
                    return false;
                }
                wPFCamCanvas.RemanantMarkingTexts.RemoveAt(_TextMarkToolIndex);
                return true;
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (wPFCamCanvas.RemanantMarkingTexts == null)
                {
                    return false;
                }
                if (wPFCamCanvas.RemanantMarkingTexts.Count < _TextMarkToolIndex)
                {
                    return false;
                }
                wPFCamCanvas.RemanantMarkingTexts.Insert(_TextMarkToolIndex, _TextMarkTool);
                return true;
            }
            return true;
        }
    }
}
