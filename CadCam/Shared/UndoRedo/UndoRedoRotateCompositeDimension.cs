using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotateCompositeDimension : IUndoRedoBase
    {
#pragma warning restore CS0169

        [ProtoMember(2)]
        private readonly double _Degree;

        [ProtoMember(3)]
        private UnitPoint _ReferencePoint;

        [ProtoMember(4)]
        private readonly Dictionary<CompositeDimensionTool, List<DimensionOwnerDetail>> _Dimensions;

        private UndoRedoRotateCompositeDimension(double double_0, UnitPoint unitPoint_0)
        {
            _Degree = double_0;
            _ReferencePoint = unitPoint_0;
            _Dimensions = [];
        }

        public UndoRedoRotateCompositeDimension(double double0, UnitPoint unitPoint0, CompositeDimensionTool dimensionToolV70)
            : this(double0, unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV70);
            _Dimensions.Add(dimensionToolV70, Method2(dimensionToolV70));
        }

        public UndoRedoRotateCompositeDimension(double double0, UnitPoint unitPoint0, IReadOnlyList<CompositeDimensionTool> list0)
            : this(double0, unitPoint0)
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
            double double_ = (360.0 - _Degree) % 360.0;
            return Method0(double_, _ReferencePoint, canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(_Degree, _ReferencePoint, canvas);
        }

        private bool Method0(double double_0, UnitPoint unitPoint, ICanvas canvas)
        {
            if (_Dimensions.IsNullOrEmpty())
            {
                return false;
            }
            foreach (KeyValuePair<CompositeDimensionTool, List<DimensionOwnerDetail>> dimension in _Dimensions)
            {
                Method_1(double_0, unitPoint, dimension.Value);
                dimension.Key.RotateDimension(double_0, unitPoint, dimension.Value);
                dimension.Key.UpdateInRTree();
            }
            canvas.DataModel.UpdateRTree();
            return true;
        }

        private static void Method_1(double double_0, UnitPoint unitPoint, List<DimensionOwnerDetail> dimensionOwnerDetails)
        {
            if (dimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            foreach (DimensionOwnerDetail item in dimensionOwnerDetails)
            {
                if (item != null && item.OwnerObject != null)
                {
                    item.OwnerObject.RotateShape(double_0, unitPoint);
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
