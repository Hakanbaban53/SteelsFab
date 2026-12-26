using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMoveCompositeDimension : IUndoRedoBase
    {
        [ProtoMember(1)]
        private UnitPoint _Offset;

        [ProtoMember(2)]
        private readonly Dictionary<CompositeDimensionTool, List<DimensionOwnerDetail>> _Dimensions;

        private UndoRedoMoveCompositeDimension(UnitPoint offset)
        {
            _Offset = offset;
            _Dimensions = [];
        }

        public UndoRedoMoveCompositeDimension(UnitPoint unitPoint0, CompositeDimensionTool dimensionToolV70)
            : this(unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV70);
            _Dimensions.Add(dimensionToolV70, CaptureOwnerDetails(dimensionToolV70));
        }

        public UndoRedoMoveCompositeDimension(UnitPoint offSet, IReadOnlyList<CompositeDimensionTool> compositeDimensions)
            : this(offSet)
        {
            ArgumentNullException.ThrowIfNull(compositeDimensions);
            foreach (CompositeDimensionTool item in compositeDimensions)
            {
                _Dimensions.Add(item, CaptureOwnerDetails(item));
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return MoveDimensions(new UnitPoint(0.0 - _Offset.X, 0.0 - _Offset.Y), canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return MoveDimensions(_Offset, canvas);
        }

        private bool MoveDimensions(UnitPoint unitPoint, ICanvas canvas)
        {
            if (_Dimensions.IsNullOrEmpty())
            {
                return false;
            }
            foreach (KeyValuePair<CompositeDimensionTool, List<DimensionOwnerDetail>> dimension in _Dimensions)
            {
                MoveOwners(unitPoint, dimension.Value);
                dimension.Key.MoveDimension(unitPoint, dimension.Value);
                dimension.Key.UpdateInRTree();
            }
            canvas.DataModel.UpdateRTree();
            return true;
        }

        private static void MoveOwners(UnitPoint unitPoint, List<DimensionOwnerDetail> dimensionOwnerDetails)
        {
            if (dimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            foreach (DimensionOwnerDetail item in dimensionOwnerDetails)
            {
                if (item != null && item.OwnerObject != null)
                {
                    item.OwnerObject.Move(unitPoint);
                }
            }
        }

        private static List<DimensionOwnerDetail> CaptureOwnerDetails(CompositeDimensionTool compositeDimensionTool)
        {
            List<DimensionOwnerDetail> list = [];
            foreach (DimensionOwnerDetail dimensionOwnerDetail in compositeDimensionTool.DimensionParameter.DimensionOwnerDetails ?? throw new UnreachableException("DimensionOwnerDetails has no value."))
            {
                if (dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject.IsSelected)
                {
                    list.Add(dimensionOwnerDetail.Clone(cloneOwner: true));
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
