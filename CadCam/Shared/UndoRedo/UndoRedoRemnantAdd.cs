using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoRemnantAdd(RemnantTool remnantTool, int remnantIndex) : IUndoRedoBase, IUndoRedoLeadBase
    {
        private readonly RemnantTool _RemnantTool = remnantTool;

        private readonly int _RemnantIndex = remnantIndex;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (wPFCamCanvas.RemnantShapes.IsNullOrEmpty())
                {
                    return false;
                }
                if (wPFCamCanvas.RemnantShapes.Count <= _RemnantIndex)
                {
                    return false;
                }
                wPFCamCanvas.RemnantShapes.RemoveAt(_RemnantIndex);
                wPFCamCanvas.CalculateRemnantSheetArea();
                wPFCamCanvas.ClearStatusBarMessage();
                return true;
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (wPFCamCanvas.RemnantShapes == null)
                {
                    return false;
                }
                if (wPFCamCanvas.RemnantShapes.Count < _RemnantIndex)
                {
                    return false;
                }
                wPFCamCanvas.RemnantShapes.Insert(_RemnantIndex, _RemnantTool);
                wPFCamCanvas.CalculateRemnantSheetArea();
                wPFCamCanvas.ClearStatusBarMessage();
                return true;
            }
            return true;
        }
    }
}
