using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoTextMark(Dictionary<string, List<CloseShapeTool>> dictionary0) : IUndoRedoBase
    {

        [ProtoMember(1)]
        private readonly Dictionary<string, List<CloseShapeTool>> _camShapeMarkingShapesPair = dictionary0;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas { CurrentApplicationMode: CommonEnums.eApplicationMode.CAM } wPFCamCanvas)
            {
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
            if (canvas is CamCanvas { CurrentApplicationMode: CommonEnums.eApplicationMode.CAM } wPFCamCanvas)
            {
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
