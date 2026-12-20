using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoNodeMoveMultiple : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private IDrawObject _DrawingObject { get; set; }

        [ProtoMember(2, AsReference = true)]
        private IShapeParameter _OriginalShapeParameter { get; set; }

        [ProtoMember(3, AsReference = true)]
        private IShapeParameter _MovedShapeParameter { get; set; }

        public UndoRedoNodeMoveMultiple(IDrawObject drawingObject, IShapeParameter originalShapeParameter, IShapeParameter movedShapeParameter)
        {
            _DrawingObject = drawingObject;
            _OriginalShapeParameter = originalShapeParameter.CloneParameter();
            _MovedShapeParameter = movedShapeParameter.CloneParameter();
        }

        public bool DoUndo(ICanvas canvas)
        {
            return method_0();
        }

        public bool DoRedo(ICanvas canvas)
        {
            return method_1();
        }

        private bool method_0()
        {
            if (_OriginalShapeParameter != null)
            {
                _DrawingObject.ShapeParam = _OriginalShapeParameter.CloneParameter();
                _DrawingObject.UpdateInRTreeDirect();
                return true;
            }
            return false;
        }

        private bool method_1()
        {
            if (_MovedShapeParameter != null)
            {
                _DrawingObject.ShapeParam = _MovedShapeParameter.CloneParameter();
                _DrawingObject.UpdateInRTreeDirect();
                return true;
            }
            return false;
        }
    }
}
