using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoTextMark : IUndoRedoBase
    {
        [CompilerGenerated]
        private sealed class Class1486
        {
            private sealed class Class1487
            {
                public Class1486 class1486_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(CloseShapeTool closeShapeTool_1)
                {
                    return closeShapeTool_1.Id == closeShapeTool_0.Id;
                }
            }

            public string string_0;

            public List<CloseShapeTool> list_0;

            public bool method_0(CAMShapeTool camshapeTool_0)
            {
                return camshapeTool_0.UniqueID.Equals(string_0);
            }

            public bool method_1(CloseShapeTool closeShapeTool_0)
            {
                return list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
            }
        }

        [ProtoMember(1)]
        private Dictionary<string, List<CloseShapeTool>> _camShapeMarkingShapesPair = new();

        public UndoRedoTextMark(Dictionary<string, List<CloseShapeTool>> dictionary_0)
        {
            _camShapeMarkingShapesPair = dictionary_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (((CommonCanvas)canvas).CurrentApplicationMode == CommonEnums.eApplicationMode.CAM)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                foreach (KeyValuePair<string, List<CloseShapeTool>> item in _camShapeMarkingShapesPair)
                {
                    string string_0 = item.Key;
                    List<CloseShapeTool> list_0 = item.Value;
                    CAMShapeTool cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0));
                    if (cAMShapeTool == null || list_0 == null)
                    {
                        continue;
                    }
                    cAMShapeTool.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id));
                    cAMShapeTool.SetDirtyFlagOn();
                }
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (((CommonCanvas)canvas).CurrentApplicationMode == CommonEnums.eApplicationMode.CAM)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                foreach (KeyValuePair<string, List<CloseShapeTool>> item in _camShapeMarkingShapesPair)
                {
                    string string_0 = item.Key;
                    List<CloseShapeTool> value = item.Value;
                    CAMShapeTool cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0));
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
