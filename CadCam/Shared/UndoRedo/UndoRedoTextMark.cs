using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoTextMark(Dictionary<string, List<CloseShapeTool>> dictionary0) : IUndoRedoBase
    {

        [ProtoMember(1)]
        private readonly Dictionary<string, List<CloseShapeTool>> _camShapeMarkingShapesPair = dictionary0;

        public bool DoUndo(ICanvas canvas)
        {
            if (((CommonCanvas)canvas).CurrentApplicationMode == CommonEnums.eApplicationMode.CAM)
            {
                CamCanvas? wPFCamCanvas = canvas as CamCanvas;
                foreach (KeyValuePair<string, List<CloseShapeTool>> item in _camShapeMarkingShapesPair)
                {
                    string string_0 = item.Key;
                    List<CloseShapeTool> list_0 = item.Value;
                    CAMShapeTool? cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_0, StringComparison.Ordinal));
                    if (cAMShapeTool == null || list_0 == null)
                    {
                        continue;
                    }
                    _ = cAMShapeTool.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool_0 => list_0.Any(closeShapeTool => closeShapeTool.Id == closeShapeTool_0.Id));
                    cAMShapeTool.SetDirtyFlagOn();
                }
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (((CommonCanvas)canvas).CurrentApplicationMode == CommonEnums.eApplicationMode.CAM)
            {
                CamCanvas? wPFCamCanvas = canvas as CamCanvas;
                foreach (KeyValuePair<string, List<CloseShapeTool>> item in _camShapeMarkingShapesPair)
                {
                    string string_0 = item.Key;
                    List<CloseShapeTool> value = item.Value;
                    CAMShapeTool? cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_0, StringComparison.Ordinal));
                    if (cAMShapeTool != null && value != null)
                    {
                        cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(value);
                        cAMShapeTool.SetDirtyFlagOn();
                    }
                }
            }
            return true;
        }
    }
}
