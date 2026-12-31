using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoNodeMove(string shapeId, int pointToEdit, UnitPoint originalPoint, UnitPoint movedPoint) : IUndoRedoBase
    {
        private readonly string _shapeId = shapeId;

        private readonly int _pointToEdit = pointToEdit;

        private readonly UnitPoint _originalPoint = originalPoint;

        private readonly UnitPoint _movedPoint = movedPoint;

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
                IDrawObject? drawObject = model.DrawingObjects.Find(otherDrawObject => otherDrawObject.Id.Equals(_shapeId, StringComparison.Ordinal));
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
                IDrawObject? drawObject = model.DrawingObjects.Find(otherDrawObject => otherDrawObject.Id.Equals(_shapeId, StringComparison.Ordinal));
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
