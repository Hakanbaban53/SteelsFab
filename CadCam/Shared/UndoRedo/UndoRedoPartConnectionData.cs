using SteelsCAM.CadCam.CAM.Parts;
using System.Collections.Generic;
using System.Diagnostics;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoPartConnectionData
    {
        [ProtoMember(1, AsReference = true)]
        public CAMShapeTool? Camshape { get; set; }

        [ProtoMember(2)]
        public int CommonCutGroupId { get; set; }

        public static void SwapDictionaryValue(Dictionary<string, UndoRedoPartConnectionData>? dictionary0)
        {
            if (dictionary0 == null)
            {
                return;
            }
            foreach (KeyValuePair<string, UndoRedoPartConnectionData> item in dictionary0)
            {
                CAMShapeTool camshape = item.Value.Camshape ?? throw new UnreachableException("Camshape has no value.");
                (item.Value.CommonCutGroupId, camshape.CommoncutGroupId) = (camshape.CommoncutGroupId, item.Value.CommonCutGroupId);
            }
        }
    }
}
