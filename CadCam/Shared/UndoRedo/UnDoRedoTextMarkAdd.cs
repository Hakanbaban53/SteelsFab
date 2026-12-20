using System;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UnDoRedoTextMarkAdd(TextMarkTool textMarkTool0, int int0) : IUndoRedoBase, IUndoRedoLeadBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly TextMarkTool _TextMarkTool = textMarkTool0;

        [ProtoMember(2)]
        private readonly int _TextMarkToolIndex = int0;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (wPFCamCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    return false;
                }
                if (wPFCamCanvas.RemanantMarkingTexts.Count < _TextMarkToolIndex)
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
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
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
