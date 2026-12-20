using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoRemnantRemove : IUndoRedoBase, IUndoRedoLeadBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly RemnantTool _RemnantTool;

        [ProtoMember(2)]
        private readonly int _RemnantIndex;

        public UndoRedoRemnantRemove(RemnantTool remnantTool_0, int int_0)
        {
            _RemnantTool = remnantTool_0;
            _RemnantIndex = int_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (wPFCamCanvas.RemnantShapes == null)
                {
                    wPFCamCanvas.RemnantShapes = new List<RemnantTool>();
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

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (wPFCamCanvas.RemnantShapes != null && wPFCamCanvas.RemnantShapes.Count != 0)
                {
                    if (wPFCamCanvas.RemnantShapes.Count < _RemnantIndex)
                    {
                        return false;
                    }
                    wPFCamCanvas.RemnantShapes.RemoveAt(_RemnantIndex);
                    wPFCamCanvas.CalculateRemnantSheetArea();
                    wPFCamCanvas.ClearStatusBarMessage();
                    return true;
                }
                return false;
            }
            return true;
        }
    }
}
