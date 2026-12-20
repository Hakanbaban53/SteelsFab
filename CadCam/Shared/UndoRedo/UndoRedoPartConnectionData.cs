using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoPartConnectionData
    {
        [ProtoMember(1, AsReference = true)]
        public CAMShapeTool Camshape { get; set; }

        [ProtoMember(2)]
        public int CommonCutGroupId { get; set; }

        public static void SwapDictionaryValue(Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
        {
            if (dictionary_0 == null)
            {
                return;
            }
            foreach (KeyValuePair<string, UndoRedoPartConnectionData> item in dictionary_0)
            {
                CAMShapeTool camshape = item.Value.Camshape;
                int commoncutGroupId = camshape.CommoncutGroupId;
                camshape.CommoncutGroupId = item.Value.CommonCutGroupId;
                item.Value.CommonCutGroupId = commoncutGroupId;
            }
        }
    }
}
