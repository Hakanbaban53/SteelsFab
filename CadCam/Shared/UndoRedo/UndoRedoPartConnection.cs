using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoPartConnection : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private CAMShapeTool _shape1;

        [ProtoMember(2, AsReference = true)]
        private CAMShapeTool _shape2;

        [ProtoMember(3, AsReference = true)]
        private CAMShapeTool _newConnectedShape;

        [ProtoMember(4)]
        private Dictionary<string, UndoRedoPartConnectionData> _dicShapeWithCommonCutGroupId;

        public UndoRedoPartConnection(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, CAMShapeTool camshapeTool_2, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
        {
            _shape1 = camshapeTool_0;
            _shape2 = camshapeTool_1;
            _newConnectedShape = camshapeTool_2;
            _dicShapeWithCommonCutGroupId = dictionary_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObject(_newConnectedShape);
            _shape1.UpdateMeasurementsAndLocation();
            _shape2.UpdateMeasurementsAndLocation();
            canvas.DataModel.AddObjects(new List<IDrawObject> { _shape1, _shape2 });
            UndoRedoPartConnectionData.SwapDictionaryValue(_dicShapeWithCommonCutGroupId);
            (canvas as CamCanvas).ToolPath.Clear();
            canvas.DataModel.UndoRedoBuffer.CanCapture = true;
            (canvas as CamCanvas).RaiseOnUndoRedoConnectedPartsQuantityChanged(new List<CAMShapeTool> { _newConnectedShape });
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObject(_shape1);
            canvas.DataModel.DeleteObject(_shape2);
            _newConnectedShape.UpdateMeasurementsAndLocation();
            canvas.DataModel.AddObject(_newConnectedShape);
            UndoRedoPartConnectionData.SwapDictionaryValue(_dicShapeWithCommonCutGroupId);
            (canvas as CamCanvas).ToolPath.Clear();
            (canvas as CamCanvas).RaiseOnUndoRedoConnectedPartsQuantityChanged(new List<CAMShapeTool> { _newConnectedShape });
            canvas.DataModel.UndoRedoBuffer.CanCapture = true;
            return true;
        }
    }
}
