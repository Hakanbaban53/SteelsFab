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
        private Dictionary<CommonEnums.SnapPointType, List<ISnapPoint>> dicNonCalculativeSnapPoints = new();

        private bool disposed;

        public ICanvasLayer Layer
        {
            get
            {
                return _ICanvasLayer;
            }
            set
            {
                _ICanvasLayer = value;
                SetDirty(isDirty: true);
            }
        }

        public IBevel Bevel
        {
            get
            {
                return _Bevel;
            }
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
                    hasEmptyPoint = Points.Any((UnitPoint p) => p.IsEmpty);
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
                if (mCutEdgeNotCutEdgeInfo == null)
                {
                    mCutEdgeNotCutEdgeInfo = new CutEdgeNotCutEdgeInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                }
                return mCutEdgeNotCutEdgeInfo;
            }
            set
            {
                mCutEdgeNotCutEdgeInfo = value;
            }
        }

        public void AddNonCalculativeSnapPoints(CommonEnums.SnapPointType type, List<ISnapPoint> snapPoints)
        {
            dicNonCalculativeSnapPoints[type] = snapPoints;
        }

        public List<ISnapPoint> GetNonCalculativeSnapPoints(SnapPointSettings snapPointSettings)
        {
            List<ISnapPoint> list = new();
            if (dicNonCalculativeSnapPoints.Count == 0)
            {
                return list;
            }
            if (snapPointSettings.VertexSnapPointEnable && dicNonCalculativeSnapPoints.ContainsKey(CommonEnums.SnapPointType.VertexSnapPoint))
            {
                list.AddRange(dicNonCalculativeSnapPoints[CommonEnums.SnapPointType.VertexSnapPoint]);
            }
            if (snapPointSettings.MidPointSnapPointEnable && dicNonCalculativeSnapPoints.ContainsKey(CommonEnums.SnapPointType.MidPointSnapPoint))
            {
                list.AddRange(dicNonCalculativeSnapPoints[CommonEnums.SnapPointType.MidPointSnapPoint]);
            }
            if (snapPointSettings.CenterSnapPointEnable && dicNonCalculativeSnapPoints.ContainsKey(CommonEnums.SnapPointType.CenterSnapPoint))
            {
                list.AddRange(dicNonCalculativeSnapPoints[CommonEnums.SnapPointType.CenterSnapPoint]);
            }
            if (snapPointSettings.QuadrantSnapPointEnable && dicNonCalculativeSnapPoints.ContainsKey(CommonEnums.SnapPointType.QuadrantSnapPoint))
            {
                list.AddRange(dicNonCalculativeSnapPoints[CommonEnums.SnapPointType.QuadrantSnapPoint]);
            }
            if (snapPointSettings.DivisionSnapPointEnable && dicNonCalculativeSnapPoints.ContainsKey(CommonEnums.SnapPointType.DivisionSnapPoint))
            {
                list.AddRange(dicNonCalculativeSnapPoints[CommonEnums.SnapPointType.DivisionSnapPoint]);
            }
            if (snapPointSettings.NodeSnapPointEnable && dicNonCalculativeSnapPoints.ContainsKey(CommonEnums.SnapPointType.NodeSnapPoint))
            {
                list.AddRange(dicNonCalculativeSnapPoints[CommonEnums.SnapPointType.NodeSnapPoint]);
            }
            return list;
        }

        public abstract void ChangeParameterOrder();

        public bool IsGeneratedOrReplacementObject()
        {
            if (!IsGenerated)
            {
                return IsReplacementObject;
            }
            return true;
        }

        public bool IsGeneratedObject()
        {
            if (!IsGenerated)
            {
                return IsConvertedToNormal;
            }
            return true;
        }

        public bool IsGeneratedOrReplacementObjectOrConvertedToNormal()
        {
            if (!IsGenerated && !IsReplacementObject)
            {
                return IsConvertedToNormal;
            }
            return true;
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
            if (Bevel.BottomHeight > 0.0)
            {
                return true;
            }
            return false;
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
                dicNonCalculativeSnapPoints = new Dictionary<CommonEnums.SnapPointType, List<ISnapPoint>>();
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
