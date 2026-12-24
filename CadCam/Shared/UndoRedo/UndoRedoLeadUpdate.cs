using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using System;
using SteelsCAM.CadCam.CAM.Lead;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoLeadUpdate(LeadPoint leadPoint0, int int0) : IUndoRedoBase, IUndoRedoLeadBase
    {
        [ProtoMember(1, AsReference = true)]
        private LeadPoint _oldLeadPoint = leadPoint0;

        [ProtoMember(2, AsReference = true)]
        private LeadPoint? _newLeadPoint;

        [ProtoMember(3)]
        private readonly int _leadPointIndex = int0;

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
