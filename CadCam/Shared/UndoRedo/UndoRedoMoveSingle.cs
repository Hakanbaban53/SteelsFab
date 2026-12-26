using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Linq;

using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMoveSingle(UnitPoint offSet, string uniqueID) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private UnitPoint _offset = offSet;

        [ProtoMember(2)]
        private readonly string _shapeId = uniqueID;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(otherDrawObject => (otherDrawObject is not CAMShapeTool camShape) ? _shapeId.Contains(otherDrawObject.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            UnitPoint unitPoint = new(0.0 - _offset.X, 0.0 - _offset.Y);
            drawObject.Move(unitPoint);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                CAMShapeTool? otherCamShape = drawObject as CAMShapeTool;
                wPFCamCanvas.ToolPath.MoveLeadPoint(otherCamShape, unitPoint);
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(otherDrawObject => (otherDrawObject is not CAMShapeTool camShape) ? _shapeId.Contains(otherDrawObject.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            drawObject.Move(_offset);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                CAMShapeTool? otherCamShape = drawObject as CAMShapeTool;
                wPFCamCanvas.ToolPath.MoveLeadPoint(otherCamShape, _offset);
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

    }
}
