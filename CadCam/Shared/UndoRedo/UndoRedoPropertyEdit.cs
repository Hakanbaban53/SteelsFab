using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoPropertyEdit(string shapeId, IShapeParameter oldShapeParam, IShapeParameter newShapeParam) : IUndoRedoBase
    {
        private readonly IShapeParameter _oldShapeParam = oldShapeParam;

        private readonly IShapeParameter _newShapeParam = newShapeParam;

        private readonly string _shapeId = shapeId;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyUndo(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyRedo(canvas.DataModel);
        }

        private bool ApplyUndo(IModel model)
        {
            IDrawObject? drawObject = model.DrawingObjects.Find(otherDrawObject => otherDrawObject.Id.Equals(_shapeId, StringComparison.Ordinal));
            if (drawObject != null)
            {
                drawObject.ShapeParam = _oldShapeParam;
                return true;
            }
            return false;
        }

        private bool ApplyRedo(IModel model)
        {
            IDrawObject? drawObject = model.DrawingObjects.Find(otherDrawObject => otherDrawObject.Id.Equals(_shapeId, StringComparison.Ordinal));
            if (drawObject != null)
            {
                drawObject.ShapeParam = _newShapeParam;
                return true;
            }
            return false;
        }

    }
}
