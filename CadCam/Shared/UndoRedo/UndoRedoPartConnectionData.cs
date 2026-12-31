using SteelsFab.CadCam.CAM.Parts;
using System.Collections.Generic;
using System.Diagnostics;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoPartConnectionData
    {
        public CAMShapeTool? Camshape { get; set; }

        public int CommonCutGroupId { get; set; }

        public static void SwapDictionaryValue(Dictionary<string, UndoRedoPartConnectionData>? dicShapeWithCommonCutGroupId)
        {
            if (dicShapeWithCommonCutGroupId == null)
            {
                return;
            }
            foreach (KeyValuePair<string, UndoRedoPartConnectionData> item in dicShapeWithCommonCutGroupId)
            {
                CAMShapeTool camshape = item.Value.Camshape ?? throw new UnreachableException("Camshape has no value.");
                (item.Value.CommonCutGroupId, camshape.CommoncutGroupId) = (camshape.CommoncutGroupId, item.Value.CommonCutGroupId);
            }
        }
    }
}
