using SteelsFab.CadCam.Shared.Core;
using System;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoMoveDimensionSingle(UnitPoint offSet, string shapeId) : IUndoRedoBase
    {
        private UnitPoint _offset = offSet;

        private readonly string _shapeId = shapeId;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CompositeDimensionTool? dimensionToolV = FindDimensionTool(canvas);
            if (dimensionToolV == null)
            {
                return false;
            }
            dimensionToolV.MoveDimension(new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y), moveForcefully: true);
            dimensionToolV.UpdateInRTreeDirect();
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CompositeDimensionTool? dimensionToolV = FindDimensionTool(canvas);
            if (dimensionToolV == null)
            {
                return false;
            }
            dimensionToolV.MoveDimension(_offset, moveForcefully: true);
            dimensionToolV.UpdateInRTreeDirect();
            return true;
        }

        private CompositeDimensionTool? FindDimensionTool(ICanvas canvas)
        {
            return canvas.DataModel.DimensionLayer.Objects.OfType<CompositeDimensionTool>().FirstOrDefault(compositeDimensionTool => _shapeId.Contains(compositeDimensionTool.Id, StringComparison.Ordinal));
        }

    }
}
