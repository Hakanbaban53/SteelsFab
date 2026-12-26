using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemnantRemove(RemnantTool remnantTool0, int remnantIndex) : IUndoRedoBase, IUndoRedoLeadBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly RemnantTool _RemnantTool = remnantTool0;

        [ProtoMember(2)]
        private readonly int _RemnantIndex = remnantIndex;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                wPFCamCanvas.RemnantShapes ??= [];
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
            if (canvas is CamCanvas wPFCamCanvas)
            {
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
