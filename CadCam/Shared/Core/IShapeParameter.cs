using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Toolpaths;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal abstract partial class IShapeParameter
    {
        [NonSerialized]
        private Dictionary<CommonEnums.SnapPointType, List<ISnapPoint>>? dicNonCalculativeSnapPoints;

        public ICanvasLayer? Layer
        {
            get => _ICanvasLayer;
            set
            {
                _ICanvasLayer = value;
                SetDirty(isDirty: true);
            }
        }

        public IBevel? Bevel
        {
            get => _Bevel;
            set
            {
                _Bevel = value;
                SetDirty(isDirty: true);
            }
        }

        public IDrawObject RequireOriginalDrawing()
        {
            return OriginalDrawing ?? throw new UnreachableException("OriginalDrawing has no value.");
        }

        public bool IsDirty { get; private set; } = true;

        [LocalizedDisplayName("HasEmptyPoint")]
        [Browsable(false)]
        public virtual bool HasEmptyPoint
        {
            get
            {
                if (isEmptyPointSearched == -1)
                {
                    isEmptyPointSearched = 0;
                    hasEmptyPoint = Points.Any(p => p.IsEmpty);
                }
                return hasEmptyPoint;
            }
        }

        [Browsable(false)]
        public abstract UnitPoint[] Points { get; set; }

        public CutEdgeNotCutEdgeInfo CutEdgeNotCutEdgeInfo
        {
            get
            {
                StoredCutEdgeNotCutEdgeInfo ??= new CutEdgeNotCutEdgeInfo(isAutomatic: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                return StoredCutEdgeNotCutEdgeInfo;
            }

            set => StoredCutEdgeNotCutEdgeInfo = value;
        }

        public void AddNonCalculativeSnapPoints(CommonEnums.SnapPointType type, List<ISnapPoint> snapPoints)
        {
            (dicNonCalculativeSnapPoints ??= [])[type] = snapPoints;
        }

        public List<ISnapPoint> GetNonCalculativeSnapPoints(SnapPointSettings snapPointSettings)
        {
            List<ISnapPoint> list = [];
            if (dicNonCalculativeSnapPoints == null)
            {
                return list;
            }
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.VertexSnapPoint, out List<ISnapPoint>? value))
            {
                list.AddRange(value);
            }
            if (snapPointSettings.MidPointSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.MidPointSnapPoint, out List<ISnapPoint>? snapPoints))
            {
                list.AddRange(snapPoints);
            }
            if (snapPointSettings.CenterSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.CenterSnapPoint, out List<ISnapPoint>? otherSnapPoints))
            {
                list.AddRange(otherSnapPoints);
            }
            if (snapPointSettings.QuadrantSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.QuadrantSnapPoint, out List<ISnapPoint>? thirdSnapPoints))
            {
                list.AddRange(thirdSnapPoints);
            }
            if (snapPointSettings.DivisionSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.DivisionSnapPoint, out List<ISnapPoint>? fourthSnapPoints))
            {
                list.AddRange(fourthSnapPoints);
            }
            if (snapPointSettings.NodeSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.NodeSnapPoint, out List<ISnapPoint>? cachedPoints))
            {
                list.AddRange(cachedPoints);
            }
            return list;
        }

        public abstract void ChangeParameterOrder();

        public bool IsGeneratedOrReplacementObject()
        {
            return IsGenerated || IsReplacementObject;
        }

        public bool IsGeneratedObject()
        {
            return IsGenerated || IsConvertedToNormal;
        }

        public bool IsGeneratedOrReplacementObjectOrConvertedToNormal()
        {
            return IsGenerated || IsReplacementObject || IsConvertedToNormal;
        }

        public abstract void SetPoint(int pointToChange, UnitPoint point);

        public abstract void AddOffset(UnitPoint offset);

        public abstract IShapeParameter CloneParameter();

        internal IShapeParameter MovedCopy(UnitPoint offset)
        {
            IShapeParameter copy = CloneParameter();
            copy.AddOffset(offset);
            return copy;
        }

        public void CloneExtraPropertiesTo(IShapeParameter shapeParam)
        {
            ArgumentNullException.ThrowIfNull(shapeParam);
            shapeParam.SpExtendedDistance = SpExtendedDistance;
            shapeParam.EpExtendedDistance = EpExtendedDistance;
            shapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(Bevel);
            shapeParam.IsConvertedToNormal = IsConvertedToNormal;
            shapeParam.IsReplacementObject = IsReplacementObject;
            shapeParam.IsLastCut = IsLastCut;
            shapeParam.StoredCutEdgeNotCutEdgeInfo = CutEdgeNotCutEdgeInfo.Clone();
            shapeParam.Layer = Layer;
            shapeParam.SetDirty(IsDirty);
            shapeParam.DAngle = DAngle;
        }

        [MemberNotNullWhen(true, nameof(Bevel))]
        public bool HasBevel()
        {
            return Bevel != null && (Bevel.TopHeight > 0.0 || Bevel.BottomHeight > 0.0);
        }

        [MemberNotNullWhen(true, nameof(Bevel))]
        public bool HasBevel(BevelCuttingType bevelType)
        {
            if (Bevel == null)
            {
                return false;
            }
            switch (bevelType)
            {
                case BevelCuttingType.Top:
                    if (Bevel.TopHeight > 0.0)
                    {
                        return true;
                    }
                    break;
                case BevelCuttingType.Bottom:
                    if (Bevel.BottomHeight > 0.0)
                    {
                        return true;
                    }
                    break;
                default:
                    break;
            }
            return false;
        }

        public virtual void SetDirty(bool isDirty)
        {
            IsDirty = isDirty;
            if (IsDirty && Layer != null)
            {
                Layer.IsDirty = IsDirty;
                dicNonCalculativeSnapPoints = null;
            }
        }

    }
}
