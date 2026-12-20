using System;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoLeadUpdate : IUndoRedoBase, IUndoRedoLeadBase
    {
        [ProtoMember(1, AsReference = true)]
        private LeadPoint _oldLeadPoint;

        [ProtoMember(2, AsReference = true)]
        private LeadPoint _newLeadPoint;

        [ProtoMember(3)]
        private readonly int _leadPointIndex;

        public UndoRedoLeadUpdate(LeadPoint leadPoint_0, int int_0)
        {
            _oldLeadPoint = leadPoint_0;
            _newLeadPoint = null;
            _leadPointIndex = int_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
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
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (wPFCamCanvas.ToolPath.Count == 0)
                {
                    return false;
                }
                if (wPFCamCanvas.ToolPath.Count < _leadPointIndex)
                {
                    return false;
                }
                _oldLeadPoint = wPFCamCanvas.ToolPath[_leadPointIndex];
                wPFCamCanvas.ToolPath[_leadPointIndex] = _newLeadPoint;
                return true;
            }
            return true;
        }
    }
}
