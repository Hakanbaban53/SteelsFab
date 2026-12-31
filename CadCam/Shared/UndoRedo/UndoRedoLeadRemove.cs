using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoLeadRemove(LeadPoint leadPoint, int index) : IUndoRedoBase, IUndoRedoLeadBase
    {
        private readonly LeadPoint _removedLeadPoint = leadPoint;

        private readonly int _leadPointIndex = index;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (_leadPointIndex >= 0 && _leadPointIndex <= wPFCamCanvas.ToolPath.Count)
                {
                    wPFCamCanvas.ToolPath.Insert(_leadPointIndex, _removedLeadPoint);
                    return true;
                }
                return false;
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (_leadPointIndex >= 0 && _leadPointIndex < wPFCamCanvas.ToolPath.Count)
                {
                    wPFCamCanvas.ToolPath.RemoveAt(_leadPointIndex);
                    return true;
                }
                return false;
            }
            return true;
        }
    }
}
