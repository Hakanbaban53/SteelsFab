using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public abstract partial class IShapeParameter : IDisposable
    {
        [NonSerialized]
        private Dictionary<CommonEnums.SnapPointType, List<ISnapPoint>> dicNonCalculativeSnapPoints = [];

        private bool disposed;

        public ICanvasLayer Layer
        {
            get => _ICanvasLayer;
            set
            {
                _ICanvasLayer = value;
                SetDirty(isDirty: true);
            }
        }

        public IBevel Bevel
        {
            get => _Bevel;
            set
            {
                _Bevel = value;
                SetDirty(isDirty: true);
            }
        }

        public bool IsDirty => _IsDirty;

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
                mCutEdgeNotCutEdgeInfo ??= new CutEdgeNotCutEdgeInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                return mCutEdgeNotCutEdgeInfo;
            }

            set => mCutEdgeNotCutEdgeInfo = value;
        }

        public void AddNonCalculativeSnapPoints(CommonEnums.SnapPointType type, List<ISnapPoint> snapPoints)
        {
            dicNonCalculativeSnapPoints[type] = snapPoints;
        }

        public List<ISnapPoint> GetNonCalculativeSnapPoints(SnapPointSettings snapPointSettings)
        {
            List<ISnapPoint> list = [];
            if (dicNonCalculativeSnapPoints.Count == 0)
            {
                return list;
            }
            if (snapPointSettings.VertexSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.VertexSnapPoint, out List<ISnapPoint>? value))
            {
                list.AddRange(value);
            }
            if (snapPointSettings.MidPointSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.MidPointSnapPoint, out List<ISnapPoint>? value1))
            {
                list.AddRange(value1);
            }
            if (snapPointSettings.CenterSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.CenterSnapPoint, out List<ISnapPoint>? value2))
            {
                list.AddRange(value2);
            }
            if (snapPointSettings.QuadrantSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.QuadrantSnapPoint, out List<ISnapPoint>? value3))
            {
                list.AddRange(value3);
            }
            if (snapPointSettings.DivisionSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.DivisionSnapPoint, out List<ISnapPoint>? value4))
            {
                list.AddRange(value4);
            }
            if (snapPointSettings.NodeSnapPointEnable && dicNonCalculativeSnapPoints.TryGetValue(CommonEnums.SnapPointType.NodeSnapPoint, out List<ISnapPoint>? value5))
            {
                list.AddRange(value5);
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

        public void CloneExtraPropertiesTo(IShapeParameter shapeParam)
        {
            shapeParam.SpExtendedDistance = SpExtendedDistance;
            shapeParam.EpExtendedDistance = EpExtendedDistance;
            shapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(Bevel);
            shapeParam.IsConvertedToNormal = IsConvertedToNormal;
            shapeParam.IsReplacementObject = IsReplacementObject;
            shapeParam.IsLastCut = IsLastCut;
            shapeParam.mCutEdgeNotCutEdgeInfo = CutEdgeNotCutEdgeInfo.Clone();
            shapeParam.Layer = Layer;
            shapeParam.SetDirty(IsDirty);
            shapeParam.DAngle = DAngle;
        }

        public bool HasBevel()
        {
            if (Bevel == null)
            {
                return false;
            }
            if (Bevel.TopHeight > 0.0)
            {
                return true;
            }
            return Bevel.BottomHeight > 0.0;
        }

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
            }
            return false;
        }

        public virtual void SetDirty(bool isDirty)
        {
            _IsDirty = isDirty;
            if (_IsDirty && Layer != null)
            {
                Layer.IsDirty = _IsDirty;
                dicNonCalculativeSnapPoints = [];
            }
        }

        public void Dispose()
        {
            DisposeInternal(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void DisposeInternal(bool disposing)
        {
            if (!disposed)
            {
                disposed = true;
            }
        }

        ~IShapeParameter()
        {
            DisposeInternal(disposing: false);
        }
    }
}
