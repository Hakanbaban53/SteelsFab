using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoNodeMove(string string0, int int0, UnitPoint unitPoint0, UnitPoint unitPoint1) : IUndoRedoBase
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
                IDrawObject drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0.Id.Equals(_shapeId, StringComparison.Ordinal));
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
                IDrawObject drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0.Id.Equals(_shapeId, StringComparison.Ordinal));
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
