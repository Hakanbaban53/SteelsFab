using SteelsFab.CadCam.Shared.Core;
using System;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoRotateDimensionSingle(string shapeId, double rotationDegrees, UnitPoint pivot) : IUndoRedoBase
    {
        private readonly double _degree = rotationDegrees;

        private readonly UnitPoint _referencePoint = pivot;

        private readonly string _shapeId = shapeId;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            double degree = (360.0 - _degree) % 360.0;
            CompositeDimensionTool? dimensionToolV = FindDimensionTool(canvas);
            if (dimensionToolV == null)
            {
                return false;
            }
            dimensionToolV.RotateDimension(degree, _referencePoint);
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
            dimensionToolV.RotateDimension(_degree, _referencePoint);
            return true;
        }

        private CompositeDimensionTool? FindDimensionTool(ICanvas canvas)
        {
            return canvas.DataModel.DimensionLayer.Objects.OfType<CompositeDimensionTool>().FirstOrDefault(compositeDimensionTool => _shapeId.Contains(compositeDimensionTool.Id, StringComparison.Ordinal));
        }

    }
}
