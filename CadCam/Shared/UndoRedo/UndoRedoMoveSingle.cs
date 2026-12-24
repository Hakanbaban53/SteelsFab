using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Linq;

using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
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
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? _shapeId.Contains(idrawObject_0.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            UnitPoint unitPoint = new(0.0 - _offset.X, 0.0 - _offset.Y);
            drawObject.Move(unitPoint);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                CAMShapeTool? camshapeTool_ = drawObject as CAMShapeTool;
                wPFCamCanvas.ToolPath.MoveLeadPoint(camshapeTool_, unitPoint);
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? _shapeId.Contains(idrawObject_0.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            drawObject.Move(_offset);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                CAMShapeTool? camshapeTool_ = drawObject as CAMShapeTool;
                wPFCamCanvas.ToolPath.MoveLeadPoint(camshapeTool_, _offset);
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

    }
}
