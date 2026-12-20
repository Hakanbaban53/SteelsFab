using System;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UnDoRedoTextMarkAdd : IUndoRedoBase, IUndoRedoLeadBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly TextMarkTool _TextMarkTool;

        [ProtoMember(2)]
        private readonly int _TextMarkToolIndex;

        public UnDoRedoTextMarkAdd(TextMarkTool textMarkTool_0, int int_0)
        {
            _TextMarkTool = textMarkTool_0;
            _TextMarkToolIndex = int_0;
        }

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
