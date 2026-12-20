using System;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoLeadAdd : IUndoRedoBase, IUndoRedoLeadBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly LeadPoint _addedLeadPoint;

        [ProtoMember(2)]
        private readonly int _leadPointIndex;

        public UndoRedoLeadAdd(LeadPoint leadPoint_0, int int_0)
        {
            _addedLeadPoint = leadPoint_0;
            _leadPointIndex = int_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (_leadPointIndex >= 0 && _leadPointIndex < wPFCamCanvas.ToolPath.Count)
                {
                    wPFCamCanvas.ToolPath.RemoveAt(_leadPointIndex);
                    return true;
                }
                return false;
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (_leadPointIndex >= 0 && _leadPointIndex <= wPFCamCanvas.ToolPath.Count)
                {
                    wPFCamCanvas.ToolPath.Insert(_leadPointIndex, _addedLeadPoint);
                    return true;
                }
                return false;
            }
            return true;
        }
    }
}
