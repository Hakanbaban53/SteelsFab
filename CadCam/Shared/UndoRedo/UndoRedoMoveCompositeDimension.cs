using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoMoveCompositeDimension : IUndoRedoBase
    {
        [ProtoMember(1)]
        private UnitPoint _Offset;

        [ProtoMember(2)]
        private Dictionary<CompositeDimensionTool, List<DimensionOwnerDetail>> _Dimensions;

        private UndoRedoMoveCompositeDimension(UnitPoint unitPoint_0)
        {
            _Offset = unitPoint_0;
            _Dimensions = new Dictionary<CompositeDimensionTool, List<DimensionOwnerDetail>>();
        }

        public UndoRedoMoveCompositeDimension(UnitPoint unitPoint_0, CompositeDimensionTool dimensionToolV7_0)
            : this(unitPoint_0)
        {
            _Dimensions.Add(dimensionToolV7_0, method_2(dimensionToolV7_0));
        }

        public UndoRedoMoveCompositeDimension(UnitPoint unitPoint_0, List<CompositeDimensionTool> list_0)
            : this(unitPoint_0)
        {
            foreach (CompositeDimensionTool item in list_0)
            {
                _Dimensions.Add(item, method_2(item));
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            return method_0(new UnitPoint(0.0 - _Offset.X, 0.0 - _Offset.Y), canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return method_0(_Offset, canvas);
        }

        private bool method_0(UnitPoint unitPoint_0, ICanvas icanvas_0)
        {
            if (_Dimensions.IsNullOrEmpty())
            {
                return false;
            }
            foreach (KeyValuePair<CompositeDimensionTool, List<DimensionOwnerDetail>> dimension in _Dimensions)
            {
                method_1(unitPoint_0, dimension.Value);
                dimension.Key.MoveDimension(unitPoint_0, dimension.Value);
                dimension.Key.UpdateInRTree();
            }
            icanvas_0.DataModel.UpdateRTree();
            return true;
        }

        private void method_1(UnitPoint unitPoint_0, List<DimensionOwnerDetail> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            foreach (DimensionOwnerDetail item in list_0)
            {
                if (item != null && item.OwnerObject != null)
                {
                    item.OwnerObject.Move(unitPoint_0);
                }
            }
        }

        private List<DimensionOwnerDetail> method_2(CompositeDimensionTool dimensionToolV7_0)
        {
            List<DimensionOwnerDetail> list = new();
            foreach (DimensionOwnerDetail dimensionOwnerDetail in dimensionToolV7_0.DimensionParameter.DimensionOwnerDetails)
            {
                if (dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject.IsSelected)
                {
                    list.Add(dimensionOwnerDetail.Clone(bool_0: true));
                }
                else
                {
                    list.Add(null);
                }
            }
            return list;
        }
    }
}
