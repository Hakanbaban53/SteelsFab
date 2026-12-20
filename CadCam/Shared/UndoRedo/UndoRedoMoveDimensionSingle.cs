using System;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoMoveDimensionSingle : IUndoRedoBase
    {
        [ProtoMember(1)]
        private UnitPoint _offset;

        [ProtoMember(2)]
        private readonly string _shapeId;

        public UndoRedoMoveDimensionSingle(UnitPoint unitPoint_0, string string_0)
        {
            _shapeId = string_0;
            _offset = unitPoint_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            CompositeDimensionTool dimensionToolV = method_0(canvas);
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
            CompositeDimensionTool dimensionToolV = method_0(canvas);
            if (dimensionToolV == null)
            {
                return false;
            }
            dimensionToolV.MoveDimension(_offset, moveForcefully: true);
            dimensionToolV.UpdateInRTreeDirect();
            return true;
        }

        private CompositeDimensionTool method_0(ICanvas icanvas_0)
        {
            return icanvas_0.DataModel.DimensionLayer.Objects.OfType<CompositeDimensionTool>().FirstOrDefault((CompositeDimensionTool dimensionToolV7_0) => _shapeId.Contains(dimensionToolV7_0.Id));
        }

    }
}
