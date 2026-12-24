using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoPropertyEdit(string shapeId, IShapeParameter oldShapeParam, IShapeParameter newShapeParam) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly IShapeParameter _oldShapeParam = oldShapeParam;

        [ProtoMember(2, AsReference = true)]
        private readonly IShapeParameter _newShapeParam = newShapeParam;

        [ProtoMember(3)]
        private readonly string _shapeId = shapeId;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel);
        }

        private bool Method0(IModel imodel_0)
        {
            IDrawObject? drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0.Id.Equals(_shapeId, StringComparison.Ordinal));
            if (drawObject != null)
            {
                drawObject.ShapeParam = _oldShapeParam;
                return true;
            }
            return false;
        }

        private bool Method_1(IModel imodel_0)
        {
            IDrawObject? drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0.Id.Equals(_shapeId, StringComparison.Ordinal));
            if (drawObject != null)
            {
                drawObject.ShapeParam = _newShapeParam;
                return true;
            }
            return false;
        }

    }
}
