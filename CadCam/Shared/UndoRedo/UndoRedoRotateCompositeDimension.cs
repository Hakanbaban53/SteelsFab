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

        private UndoRedoRotateCompositeDimension(double degree, UnitPoint referencePoint4)
        {
            _Degree = degree;
            _ReferencePoint = referencePoint4;
            _Dimensions = [];
        }

        public UndoRedoRotateCompositeDimension(double degree, UnitPoint referencePoint, CompositeDimensionTool dimensionToolV70)
            : this(degree, referencePoint)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV70);
            _Dimensions.Add(dimensionToolV70, CaptureOwnerDetails(dimensionToolV70));
        }

        public UndoRedoRotateCompositeDimension(double rotationAngle, UnitPoint referencePoint, IReadOnlyList<CompositeDimensionTool> compositeDimensions)
            : this(rotationAngle, referencePoint)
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
            double degree = (360.0 - _Degree) % 360.0;
            return RotateDimensions(degree, _ReferencePoint, canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RotateDimensions(_Degree, _ReferencePoint, canvas);
        }

        private bool RotateDimensions(double degree, UnitPoint unitPoint, ICanvas canvas)
        {
            if (_Dimensions.IsNullOrEmpty())
            {
                return false;
            }
            foreach (KeyValuePair<CompositeDimensionTool, List<DimensionOwnerDetail>> dimension in _Dimensions)
            {
                RotateOwners(degree, unitPoint, dimension.Value);
                dimension.Key.RotateDimension(degree, unitPoint, dimension.Value);
                dimension.Key.UpdateInRTree();
            }
            canvas.DataModel.UpdateRTree();
            return true;
        }

        private static void RotateOwners(double degree, UnitPoint unitPoint, List<DimensionOwnerDetail> dimensionOwnerDetails)
        {
            if (dimensionOwnerDetails.IsNullOrEmpty())
            {
                return;
            }
            foreach (DimensionOwnerDetail item in dimensionOwnerDetails)
            {
                if (item != null && item.OwnerObject != null)
                {
                    item.OwnerObject.RotateShape(degree, unitPoint);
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
