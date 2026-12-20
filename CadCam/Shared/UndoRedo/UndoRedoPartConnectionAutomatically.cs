using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoPartConnectionAutomatically(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, Dictionary<string, UndoRedoPartConnectionData> dictionary_0) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<CAMShapeTool> _shapes = list_0;

        [ProtoMember(2, AsReference = true)]
        private readonly CAMShapeTool _newConnectedShape = camshapeTool_0;

        [ProtoMember(3)]
        private readonly Dictionary<string, UndoRedoPartConnectionData> _dicShapeWithCommonCutGroupId = dictionary_0;

        public bool DoUndo(ICanvas canvas)
        {
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObject(_newConnectedShape);
            canvas.DataModel.AddObjects([.. _shapes.Cast<IDrawObject>()]);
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
