using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoNodeMove(string string0, int int0, UnitPoint unitPoint0, UnitPoint unitPoint1) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _shapeId = string0;

        [ProtoMember(2)]
        private readonly int _pointToEdit = int0;

        [ProtoMember(3)]
        private readonly UnitPoint _originalPoint = unitPoint0;

        [ProtoMember(4)]
        private readonly UnitPoint _movedPoint = unitPoint1;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(canvas.DataModel, canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel, canvas);
        }

        private bool Method0(IModel imodel_0, ICanvas canvas)
        {
            if (_pointToEdit >= 0)
            {
                IDrawObject? drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0.Id.Equals(_shapeId, StringComparison.Ordinal));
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

        private bool Method_1(IModel imodel_0, ICanvas canvas)
        {
            if (_pointToEdit >= 0)
            {
                IDrawObject? drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0.Id.Equals(_shapeId, StringComparison.Ordinal));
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
