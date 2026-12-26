using SteelsFab.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoNodeMove(string shapeId, int pointToEdit, UnitPoint unitPoint0, UnitPoint unitPoint1) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _shapeId = shapeId;

        [ProtoMember(2)]
        private readonly int _pointToEdit = pointToEdit;

        [ProtoMember(3)]
        private readonly UnitPoint _originalPoint = unitPoint0;

        [ProtoMember(4)]
        private readonly UnitPoint _movedPoint = unitPoint1;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyUndo(canvas.DataModel, canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyRedo(canvas.DataModel, canvas);
        }

        private bool ApplyUndo(IModel model, ICanvas canvas)
        {
            if (_pointToEdit >= 0)
            {
                IDrawObject? drawObject = model.DrawingObjects.Find(drawObject2 => drawObject2.Id.Equals(_shapeId, StringComparison.Ordinal));
                if (drawObject != null)
                {
                    if (drawObject is PolygonTool polygonTool)
                    {
                        polygonTool.OnMouseMove(canvas, _originalPoint);
                    }
                    drawObject.ShapeParam.SetPoint(_pointToEdit, _originalPoint);
                    drawObject.UpdateInRTreeDirect();
                    return true;
                }
            }
            return false;
        }

        private bool ApplyRedo(IModel model, ICanvas canvas)
        {
            if (_pointToEdit >= 0)
            {
                IDrawObject? drawObject = model.DrawingObjects.Find(drawObject2 => drawObject2.Id.Equals(_shapeId, StringComparison.Ordinal));
                if (drawObject != null)
                {
                    if (drawObject is PolygonTool polygonTool)
                    {
                        polygonTool.OnMouseMove(canvas, _movedPoint);
                    }
                    drawObject.ShapeParam.SetPoint(_pointToEdit, _movedPoint);
                    drawObject.UpdateInRTreeDirect();
                    return true;
                }
            }
            return false;
        }

    }
}
