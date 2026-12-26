using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Linq;

using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMoveSingle(UnitPoint unitPoint0, string string0) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private UnitPoint _offset = unitPoint0;

        [ProtoMember(2)]
        private readonly string _shapeId = string0;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(drawObject2 => (drawObject2 is not CAMShapeTool camShape) ? _shapeId.Contains(drawObject2.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            UnitPoint unitPoint = new(0.0 - _offset.X, 0.0 - _offset.Y);
            drawObject.Move(unitPoint);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                CAMShapeTool? camShape5 = drawObject as CAMShapeTool;
                wPFCamCanvas.ToolPath.MoveLeadPoint(camShape5, unitPoint);
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(drawObject2 => (drawObject2 is not CAMShapeTool camShape) ? _shapeId.Contains(drawObject2.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            drawObject.Move(_offset);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                CAMShapeTool? camShape5 = drawObject as CAMShapeTool;
                wPFCamCanvas.ToolPath.MoveLeadPoint(camShape5, _offset);
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

    }
}
