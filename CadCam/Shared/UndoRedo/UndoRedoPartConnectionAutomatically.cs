using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoPartConnectionAutomatically(IEnumerable<CAMShapeTool> originalParts, CAMShapeTool connectedPart,
        Dictionary<string, UndoRedoPartConnectionData>? commonCutSnapshot) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<CAMShapeTool> _shapes = [.. originalParts];

        [ProtoMember(2, AsReference = true)]
        private readonly CAMShapeTool _newConnectedShape = connectedPart;

        [ProtoMember(3)]
        private readonly Dictionary<string, UndoRedoPartConnectionData>? _dicShapeWithCommonCutGroupId = commonCutSnapshot;

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is not CamCanvas camCanvas)
            {
                return false;
            }

            bool canCapture = camCanvas.DataModel.UndoRedoBuffer.CanCapture;
            camCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            try
            {
                camCanvas.DataModel.DeleteObject(_newConnectedShape);
                camCanvas.DataModel.AddObjects([.. _shapes]);
                UndoRedoPartConnectionData.SwapDictionaryValue(_dicShapeWithCommonCutGroupId);
                camCanvas.ToolPath.Clear();
            }
            finally
            {
                camCanvas.DataModel.UndoRedoBuffer.CanCapture = canCapture;
            }
            camCanvas.RaiseOnUndoRedoConnectedPartsQuantityChanged([_newConnectedShape]);
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is not CamCanvas camCanvas)
            {
                return false;
            }

            bool canCapture = camCanvas.DataModel.UndoRedoBuffer.CanCapture;
            camCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            try
            {
                camCanvas.DataModel.DeleteObjects(_shapes);
                _newConnectedShape.UpdateMeasurementsAndLocation();
                camCanvas.DataModel.AddObject(_newConnectedShape);
                UndoRedoPartConnectionData.SwapDictionaryValue(_dicShapeWithCommonCutGroupId);
                camCanvas.ToolPath.Clear();
                camCanvas.RaiseOnUndoRedoConnectedPartsQuantityChanged([_newConnectedShape]);
            }
            finally
            {
                camCanvas.DataModel.UndoRedoBuffer.CanCapture = canCapture;
            }
            return true;
        }
    }
}
