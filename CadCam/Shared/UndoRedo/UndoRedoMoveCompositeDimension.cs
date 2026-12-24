using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMoveCompositeDimension : IUndoRedoBase
    {
        [ProtoMember(1)]
        private UnitPoint _Offset;

        [ProtoMember(2)]
        private readonly Dictionary<CompositeDimensionTool, List<DimensionOwnerDetail>> _Dimensions;

        private UndoRedoMoveCompositeDimension(UnitPoint unitPoint_0)
        {
            _Offset = unitPoint_0;
            _Dimensions = [];
        }

        public UndoRedoMoveCompositeDimension(UnitPoint unitPoint0, CompositeDimensionTool dimensionToolV70)
            : this(unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV70);
            _Dimensions.Add(dimensionToolV70, Method2(dimensionToolV70));
        }

        public UndoRedoMoveCompositeDimension(UnitPoint unitPoint0, IReadOnlyList<CompositeDimensionTool> list0)
            : this(unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            foreach (CompositeDimensionTool item in list0)
            {
                _Dimensions.Add(item, Method2(item));
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(new UnitPoint(0.0 - _Offset.X, 0.0 - _Offset.Y), canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(_Offset, canvas);
        }

        private bool Method0(UnitPoint unitPoint_0, ICanvas icanvas_0)
        {
            if (_Dimensions.IsNullOrEmpty())
            {
                return false;
            }
            foreach (KeyValuePair<CompositeDimensionTool, List<DimensionOwnerDetail>> dimension in _Dimensions)
            {
                Method_1(unitPoint_0, dimension.Value);
                dimension.Key.MoveDimension(unitPoint_0, dimension.Value);
                dimension.Key.UpdateInRTree();
            }
            icanvas_0.DataModel.UpdateRTree();
            return true;
        }

        private static void Method_1(UnitPoint unitPoint_0, List<DimensionOwnerDetail> list_0)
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

        private static List<DimensionOwnerDetail> Method2(CompositeDimensionTool dimensionToolV7_0)
        {
            List<DimensionOwnerDetail> list = [];
            foreach (DimensionOwnerDetail dimensionOwnerDetail in dimensionToolV7_0.DimensionParameter.DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value."))
            {
                if (dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject.IsSelected)
                {
                    list.Add(dimensionOwnerDetail.Clone(bool0: true));
                }
                else
                {
                    list.Add(new DimensionOwnerDetail(null, []));
                }
            }
            return list;
        }
    }
}
