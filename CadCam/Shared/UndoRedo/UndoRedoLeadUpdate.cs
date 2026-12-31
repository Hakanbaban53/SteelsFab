using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoLeadUpdate(LeadPoint leadPoint, int index) : IUndoRedoBase, IUndoRedoLeadBase
    {
        private LeadPoint _oldLeadPoint = leadPoint;

        private LeadPoint? _newLeadPoint;

        private readonly int _leadPointIndex = index;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                _newLeadPoint = null;
                if (wPFCamCanvas.ToolPath.Count == 0)
                {
                    return false;
                }
                if (wPFCamCanvas.ToolPath.Count < _leadPointIndex)
                {
                    return false;
                }
                _newLeadPoint = wPFCamCanvas.ToolPath[_leadPointIndex];
                wPFCamCanvas.ToolPath[_leadPointIndex] = _oldLeadPoint;
                return true;
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (_newLeadPoint is not { } newLeadPoint)
                {
                    return false;
                }

                if (wPFCamCanvas.ToolPath.Count == 0)
                {
                    return false;
                }
                if (wPFCamCanvas.ToolPath.Count < _leadPointIndex)
                {
                    return false;
                }
                _oldLeadPoint = wPFCamCanvas.ToolPath[_leadPointIndex];
                wPFCamCanvas.ToolPath[_leadPointIndex] = newLeadPoint;
                return true;
            }
            return true;
        }
    }
}
