using SteelsFab.CadCam.Shared.Core;
using System;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotateDimensionSingle(string string0, double double0, UnitPoint unitPoint0) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _degree = double0;

        [ProtoMember(2)]
        private readonly UnitPoint _referencePoint = unitPoint0;

        [ProtoMember(3)]
        private readonly string _shapeId = string0;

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
