using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoPartConnection(CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, CAMShapeTool camshapeTool2, Dictionary<string, UndoRedoPartConnectionData>? connectionData) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly CAMShapeTool _shape1 = camshapeTool0;

        [ProtoMember(2, AsReference = true)]
        private readonly CAMShapeTool _shape2 = camshapeTool1;

        [ProtoMember(3, AsReference = true)]
        private readonly CAMShapeTool _newConnectedShape = camshapeTool2;

        [ProtoMember(4)]
        private readonly Dictionary<string, UndoRedoPartConnectionData>? _dicShapeWithCommonCutGroupId = connectionData;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObject(_newConnectedShape);
            _shape1.UpdateMeasurementsAndLocation();
            _shape2.UpdateMeasurementsAndLocation();
            canvas.DataModel.AddObjects([_shape1, _shape2]);
            UndoRedoPartConnectionData.SwapDictionaryValue(_dicShapeWithCommonCutGroupId);
            ((CamCanvas)canvas).ToolPath.Clear();
            canvas.DataModel.UndoRedoBuffer.CanCapture = true;
            ((CamCanvas)canvas).RaiseOnUndoRedoConnectedPartsQuantityChanged([_newConnectedShape]);
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObject(_shape1);
            canvas.DataModel.DeleteObject(_shape2);
            _newConnectedShape.UpdateMeasurementsAndLocation();
            canvas.DataModel.AddObject(_newConnectedShape);
            UndoRedoPartConnectionData.SwapDictionaryValue(_dicShapeWithCommonCutGroupId);
            ((CamCanvas)canvas).ToolPath.Clear();
            ((CamCanvas)canvas).RaiseOnUndoRedoConnectedPartsQuantityChanged([_newConnectedShape]);
            canvas.DataModel.UndoRedoBuffer.CanCapture = true;
            return true;
        }
    }
}
