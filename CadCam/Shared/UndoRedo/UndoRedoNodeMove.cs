using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoNodeMove : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _shapeId;

        [ProtoMember(2)]
        private readonly int _pointToEdit;

        [ProtoMember(3)]
        private readonly UnitPoint _originalPoint;

        [ProtoMember(4)]
        private readonly UnitPoint _movedPoint;

        public UndoRedoNodeMove(string string_0, int int_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            _shapeId = string_0;
            _pointToEdit = int_0;
            _originalPoint = unitPoint_0;
            _movedPoint = unitPoint_1;
        }

        public bool DoUndo(ICanvas canvas)
        {
            return method_0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return method_1(canvas.DataModel);
        }

        private bool method_0(IModel imodel_0)
        {
            if (_pointToEdit >= 0)
            {
                IDrawObject drawObject = imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(_shapeId));
                if (drawObject != null)
                {
                    if (drawObject is PolygonTool)
                    {
                        PolygonTool polygonTool = drawObject as PolygonTool;
                        polygonTool.OnMouseMove(null, _originalPoint);
                    }
                    drawObject.ShapeParam.SetPoint(_pointToEdit, _originalPoint);
                    drawObject.UpdateInRTreeDirect();
                    return true;
                }
            }
            return false;
        }

        private bool method_1(IModel imodel_0)
        {
            if (_pointToEdit >= 0)
            {
                IDrawObject drawObject = imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(_shapeId));
                if (drawObject != null)
                {
                    if (drawObject is PolygonTool)
                    {
                        PolygonTool polygonTool = drawObject as PolygonTool;
                        polygonTool.OnMouseMove(null, _movedPoint);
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
