using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoTextMark(Dictionary<string, List<CloseShapeTool>> markingsByPart) : IUndoRedoBase
    {

        [ProtoMember(1)]
        private readonly Dictionary<string, List<CloseShapeTool>> _camShapeMarkingShapesPair = markingsByPart;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CamCanvas { CurrentApplicationMode: CommonEnums.EApplicationMode.CAM } wPFCamCanvas)
            {
                foreach (KeyValuePair<string, List<CloseShapeTool>> item in _camShapeMarkingShapesPair)
                {
                    string key = item.Key;
                    List<CloseShapeTool> closeShapes = item.Value;
                    CAMShapeTool? cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault(camShape => camShape.UniqueID.Equals(key, StringComparison.Ordinal));
                    if (cAMShapeTool == null || closeShapes == null)
                    {
                        continue;
                    }
                    _ = cAMShapeTool.CAMShapeParam.MarkingShapes.RemoveAll(closeShape => closeShapes.Any(closeShapeTool => closeShapeTool.Id == closeShape.Id));
                    cAMShapeTool.SetDirtyFlagOn();
                }
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CamCanvas { CurrentApplicationMode: CommonEnums.EApplicationMode.CAM } wPFCamCanvas)
            {
                foreach (KeyValuePair<string, List<CloseShapeTool>> item in _camShapeMarkingShapesPair)
                {
                    string key = item.Key;
                    List<CloseShapeTool> value = item.Value;
                    CAMShapeTool? cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault(camShape => camShape.UniqueID.Equals(key, StringComparison.Ordinal));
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
