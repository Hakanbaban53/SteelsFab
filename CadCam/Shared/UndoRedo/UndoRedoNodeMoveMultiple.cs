using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoNodeMoveMultiple(IDrawObject drawingObject, IShapeParameter originalShapeParameter, IShapeParameter movedShapeParameter) : IUndoRedoBase
    {
        private IDrawObject DrawingObject { get; set; } = drawingObject;

        private IShapeParameter OriginalShapeParameter { get; set; } = originalShapeParameter.CloneParameter();

        private IShapeParameter MovedShapeParameter { get; set; } = movedShapeParameter.CloneParameter();

        public bool DoUndo(ICanvas canvas)
        {
            return ApplyUndo();
        }

        public bool DoRedo(ICanvas canvas)
        {
            return ApplyRedo();
        }

        private bool ApplyUndo()
        {
            if (OriginalShapeParameter != null)
            {
                DrawingObject.ShapeParam = OriginalShapeParameter.CloneParameter();
                DrawingObject.UpdateInRTreeDirect();
                return true;
            }
            return false;
        }

        private bool ApplyRedo()
        {
            if (MovedShapeParameter != null)
            {
                DrawingObject.ShapeParam = MovedShapeParameter.CloneParameter();
                DrawingObject.UpdateInRTreeDirect();
                return true;
            }
            return false;
        }
    }
}
