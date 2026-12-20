using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoPartConnectionAutomatically : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private List<CAMShapeTool> _shapes;

        [ProtoMember(2, AsReference = true)]
        private CAMShapeTool _newConnectedShape;

        [ProtoMember(3)]
        private Dictionary<string, UndoRedoPartConnectionData> _dicShapeWithCommonCutGroupId;

        public UndoRedoPartConnectionAutomatically(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
        {
            _shapes = list_0;
            _newConnectedShape = camshapeTool_0;
            _dicShapeWithCommonCutGroupId = dictionary_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObject(_newConnectedShape);
            canvas.DataModel.AddObjects(_shapes.Cast<IDrawObject>().ToList());
            UndoRedoPartConnectionData.SwapDictionaryValue(_dicShapeWithCommonCutGroupId);
            (canvas as CamCanvas).ToolPath.Clear();
            canvas.DataModel.UndoRedoBuffer.CanCapture = true;
            (canvas as CamCanvas).RaiseOnUndoRedoConnectedPartsQuantityChanged(new List<CAMShapeTool> { _newConnectedShape });
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObjects(_shapes);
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
