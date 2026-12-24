using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMoveDimensionSingle(UnitPoint unitPoint0, string string0) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private UnitPoint _offset = unitPoint0;

        [ProtoMember(2)]
        private readonly string _shapeId = string0;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CompositeDimensionTool? dimensionToolV = Method0(canvas);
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
            CompositeDimensionTool? dimensionToolV = Method0(canvas);
            if (dimensionToolV == null)
            {
                return false;
            }
            dimensionToolV.MoveDimension(_offset, moveForcefully: true);
            dimensionToolV.UpdateInRTreeDirect();
            return true;
        }

        private CompositeDimensionTool? Method0(ICanvas icanvas_0)
        {
            return icanvas_0.DataModel.DimensionLayer.Objects.OfType<CompositeDimensionTool>().FirstOrDefault(dimensionToolV7_0 => _shapeId.Contains(dimensionToolV7_0.Id, StringComparison.Ordinal));
        }

    }
}
