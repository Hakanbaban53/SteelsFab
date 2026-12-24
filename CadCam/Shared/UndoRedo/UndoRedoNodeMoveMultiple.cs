using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoNodeMoveMultiple(IDrawObject drawingObject, IShapeParameter originalShapeParameter, IShapeParameter movedShapeParameter) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private IDrawObject _DrawingObject { get; set; } = drawingObject;

        [ProtoMember(2, AsReference = true)]
        private IShapeParameter _OriginalShapeParameter { get; set; } = originalShapeParameter.CloneParameter();

        [ProtoMember(3, AsReference = true)]
        private IShapeParameter _MovedShapeParameter { get; set; } = movedShapeParameter.CloneParameter();

        public bool DoUndo(ICanvas canvas)
        {
            return Method0();
        }

        public bool DoRedo(ICanvas canvas)
        {
            return Method_1();
        }

        private bool Method0()
        {
            if (_OriginalShapeParameter != null)
            {
                _DrawingObject.ShapeParam = _OriginalShapeParameter.CloneParameter();
                _DrawingObject.UpdateInRTreeDirect();
                return true;
            }
            return false;
        }

        private bool Method_1()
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
