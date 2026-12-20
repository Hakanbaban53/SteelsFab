using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public abstract partial class IDrawObject : IDisposable
    {
        public static int BoundingRectCount;

        [NonSerialized]
        private RTreeNode _RTreeNode;

        private static long DrawingObjectsCounter;

        private bool disposed;

        public string MarkingGroupId
        {
            get
            {
                return markingGroupId;
            }
            set
            {
                markingGroupId = value;
            }
        }

        public BevelObjects BevelObjects
        {
            get
            {
                return mBevelObjects = (mBevelObjects == null) ? new BevelObjects() : mBevelObjects;
            }
            set
            {
                mBevelObjects = value;
            }
        }

        [Browsable(false)]
        public bool IsSelected
        {
            get
            {
                return mblnSelected;
            }
            set
            {
                if (mblnSelected != value)
                {
                    mblnSelected = value;
                }
            }
        }

        public virtual string Id
        {
            get
            {
                return mId;
            }
            set
            {
                mId = value;
            }
        }

        public string FamilyId
        {
            get
            {
                return mFamilyId;
            }
            set
            {
                mFamilyId = value;
            }
        }

        public int PointToEdit
        {
            get
            {
                return mintPointToEdit;
            }
            set
            {
                mintPointToEdit = value;
            }
        }

        public int PointToDraw
        {
            get
            {
                return mintPointToDraw;
            }
            set
            {
                mintPointToDraw = value;
            }
        }

        public int Angle
        {
            get
            {
                return mAngle;
            }
            set
            {
                mAngle = value;
            }
        }

        public abstract bool IsCloseShape { get; }

        public bool ShowNodePoint
        {
            get
            {
                return mShowNodePoint;
            }
            set
            {
                mShowNodePoint = value;
            }
        }

        public abstract CommonEnums.eShape ObjectType { get; }

        public abstract int MaxDrawingPoints { get; }

        internal bool IsDxfEditLocked => DxfLayerLocked || (this switch
        {
            InsertTool insert => insert.InsertParam.InsertObjects.Any(child => child.IsDxfEditLocked),
            JoinTool join => join.JointToolParameter.DrawingObjects.Any(child => child.IsDxfEditLocked),
            _ => false
        });

        internal bool IsDxfHidden => DxfLayerOff || DxfLayerFrozen || DxfEntityHidden;

        internal bool CanEditInCad => !IsDxfHidden && !IsDxfEditLocked &&
            (this is not (InsertTool or JoinTool) || VisibleDxfObjects().Any());

        internal IEnumerable<IDrawObject> VisibleDxfObjects()
        {
            if (IsDxfHidden)
            {
                return [];
            }

            return this switch
            {
                InsertTool insert => insert.InsertParam.InsertObjects.SelectMany(child => child.VisibleDxfObjects()),
                JoinTool join when !IsDxfHatch => join.JointToolParameter.DrawingObjects.SelectMany(child => child.VisibleDxfObjects()),
                _ => [this]
            };
        }

        internal bool IsProductionGeometry => !IsDxfHatch && !IsDxfHidden && ProductionRole is not (ProductionRole.Auxiliary or ProductionRole.Excluded);

        internal ProductionRole EffectiveProductionRole => ProductionRole is ProductionRole.Cut or ProductionRole.Marking
            ? OperationMode.Mode switch
            {
                CommonEnums.eOperationMode.Cutting => ProductionRole.Cut,
                CommonEnums.eOperationMode.Marking => ProductionRole.Marking,
                _ => ProductionRole.Unspecified
            }
            : ProductionRole;

        public OperationInfo OperationMode
        {
            get
            {
                return mOperationMode ?? (mOperationMode = new OperationInfo(CommonEnums.eOperationMode.Cutting));
            }
            set
            {
                mOperationMode = value;
                if (ShapeParam != null)
                {
                    ShapeParam.SetDirty(isDirty: true);
                }
            }
        }

        public RTreeNode RTreeNode
        {
            get
            {
                return _RTreeNode;
            }
            set
            {
                _RTreeNode = value;
            }
        }

        public CommonEnums.eShape ObjectTypePresentingFor
        {
            get
            {
                return _objectTypePresentingFor;
            }
            set
            {
                _objectTypePresentingFor = value;
            }
        }

        public abstract List<EndPointsInfo> GetEndPointsInfo();

        public IDrawObject()
        {
            mId = GenerateNewID();
            mFamilyId = GenerateNewID();
            mShowNodePoint = ObjectType != CommonEnums.eShape.CAMShape && ObjectType != CommonEnums.eShape.ClosedShape;
            OperationMode = new OperationInfo(CommonEnums.eOperationMode.Cutting);
            _objectTypePresentingFor = ObjectType;
        }

        [ProtoAfterDeserialization]
        private void OnProtoDeserialized()
        {
            if (mlstParentObjects == null)
            {
                mlstParentObjects = new List<IDrawObject>();
            }
        }

        public abstract EntityObject GetNetDXFEntity();

        protected abstract IDrawObject CloneMembers();

        public abstract CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus();

        public abstract string GetInfoAsString();

        public abstract RectangleF GetRectangle();

        public virtual Envelope GetEnvelope()
        {
            // A few non-production overlays do not need a specialized envelope.
            // Their bounding rectangle still provides a safe spatial index range.
            try
            {
                RectangleF bounds = GetBoundingRect();
                if (bounds.IsEmpty || !double.IsFinite(bounds.Left) || !double.IsFinite(bounds.Top)
                    || !double.IsFinite(bounds.Right) || !double.IsFinite(bounds.Bottom))
                {
                    return new Envelope();
                }

                return new Envelope(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
            }
            catch
            {
                return new Envelope();
            }
        }

        public virtual RectangleF GetBoundingBox()
        {
            return RectangleF.Empty;
        }

        public abstract bool GetPointInShape(ICanvas canvas, UnitPoint point);

        public abstract int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck);

        public abstract UnitPoint GetCenterPoint();

        public abstract Entity GetDXFEntity();

        public virtual PolyLineTool GetPolyLine()
        {
            PolyLineTool polyLineTool = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(GetPolylinePoints(isAllPoints: false)));
            polyLineTool.Id = Id;
            return polyLineTool;
        }

        public abstract void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side);

        public virtual void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            throw new NotImplementedException(ObjectType.ToString());
        }

        public abstract UnitPoint[] GetPolylinePoints(bool isAllPoints);

        public virtual UnitPoint[] GetPolyLinePointsForDirection()
        {
            return null;
        }

        public abstract UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type);

        public static string GenerateNewID(string prefix)
        {
            string uniqueId = GetUniqueId();
            return prefix + "_" + HashManager.Instance.Compute(uniqueId);
        }

        private string GenerateNewID()
        {
            string uniqueId = GetUniqueId();
            return HashManager.Instance.Compute(uniqueId);
        }

        private static string GetUniqueId()
        {
            return DateTime.Now.Ticks + "-" + NewCounter();
        }

        private static long NewCounter()
        {
            return Interlocked.Increment(ref DrawingObjectsCounter);
        }

        public static void ResetToNewFile()
        {
            DrawingObjectsCounter = 0L;
        }

        public void AssignNewIdForgroup()
        {
            markingGroupId = GenerateNewID();
        }

        protected string GetMarkgroupIdInCommentFormat(string mGroupId)
        {
            if (string.IsNullOrEmpty(mGroupId))
            {
                return string.Empty;
            }
            return string.Format("{0}|{1}", "MarkGroupId", mGroupId);
        }

        public virtual void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            if (ShapeParam.HasEmptyPoint || IsDxfHidden && canvas is CadCanvas)
            {
                return;
            }
            if (!IsSelected && !IsMouseHover)
            {
                switch (OperationMode.Mode)
                {
                    case CommonEnums.eOperationMode.Marking:
                        DrawShapeDx(target, canvas, target.DisplayBrush.MarkingBrush, null, target.StrokeWidth);
                        break;
                    case CommonEnums.eOperationMode.OpenShape:
                        DrawShapeDx(target, canvas, target.DisplayBrush.OpenShapeBrush, null, target.StrokeWidth);
                        break;
                    default:
                        DrawShapeDx(target, canvas, target.DisplayBrush.DrawingBrush, null, target.StrokeWidth);
                        break;
                    case CommonEnums.eOperationMode.MicroJoint:
                        break;
                }
                return;
            }
            DrawShapeDx(target, canvas, target.DisplayBrush.SelectedObjectBrush, null, target.StrokeWidth);
            if (canvas is CadCanvas)
            {
                CadCanvas wPFCadCanvas = canvas as CadCanvas;
                if (!CanDrawCADSnapPoints(wPFCadCanvas) || !CanDrawCADSnapPointsForCurrentObject() || !wPFCadCanvas.CanDrawNonCalculativeSnapPoints(this))
                {
                    return;
                }
                List<ISnapPoint> snapPoints = GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, canvas.ConfigurationSettings.SnapPointSettings, wPFCadCanvas.MousePoint, wPFCadCanvas.NewDrawingObject);
                if (snapPoints.IsNullOrEmpty())
                {
                    return;
                }
                for (int i = 0; i < snapPoints.Count; i++)
                {
                    if (snapPoints[i] != null)
                    {
                        if (wPFCadCanvas.SnapPoint != null && snapPoints[i].SnapPoint.EqualsInPrecision4(wPFCadCanvas.SnapPoint.SnapPoint))
                        {
                            snapPoints[i].IsAcquired = wPFCadCanvas.SnapPoint.IsAcquired;
                        }
                        Display.DrawSnapPoint(target, snapPoints[i]);
                    }
                }
            }
            else
            {
                if (!(canvas is CamCanvas))
                {
                    return;
                }
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (!CanDrawCAMSnapPointsForCurrentObject(wPFCamCanvas))
                {
                    return;
                }
                List<ISnapPoint> snapPoints2 = GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, canvas.ConfigurationSettings.SnapPointSettings, wPFCamCanvas.MousePoint, wPFCamCanvas.NewDrawingObject);
                if (snapPoints2.IsNullOrEmpty())
                {
                    return;
                }
                for (int j = 0; j < snapPoints2.Count; j++)
                {
                    if (snapPoints2[j] != null)
                    {
                        if (wPFCamCanvas.SnapPoint != null && snapPoints2[j].SnapPoint.EqualsInPrecision4(wPFCamCanvas.SnapPoint.SnapPoint))
                        {
                            snapPoints2[j].IsAcquired = wPFCamCanvas.SnapPoint.IsAcquired;
                        }
                        Display.DrawSnapPoint(target, snapPoints2[j]);
                    }
                }
            }
        }

        public virtual void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            Display.Instance.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, ShapeParam.Points.ToList(), IsCloseShape);
        }

        protected bool CanDrawCADSnapPoints(CadCanvas cadCanvas)
        {
            if (!cadCanvas.IsAnySnapPointActive)
            {
                return false;
            }
            if (cadCanvas.DataModel.SelectedCount < 100)
            {
                return cadCanvas.MCommandHelper.LstCopy.Count < 100;
            }
            return false;
        }

        public bool CanDrawCADSnapPointsForCurrentObject()
        {
            if (!(this is ErrorTool) && !(this is ContourErrorTool))
            {
                return true;
            }
            return false;
        }

        private bool CanDrawCAMSnapPointsForCurrentObject(CamCanvas camCanvas)
        {
            if (this is CompositeDimensionTool)
            {
                if (this == camCanvas.NewDrawingObject)
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        public List<ISnapPoint> GetSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            if (IsDxfHidden && canvas is CadCanvas)
            {
                return [];
            }

            if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
            {
                return CalculateSnapPoints(snapPointMode, canvas, snapPointSettings, mousePoint, newDrawingObject);
            }
            List<ISnapPoint> nonCalculativeSnapPoints = ShapeParam.GetNonCalculativeSnapPoints(snapPointSettings);
            if (nonCalculativeSnapPoints.Count != 0 && ShapeParam.Layer != null)
            {
                return nonCalculativeSnapPoints;
            }
            NonCalculativeSnapPoints(canvas, snapPointSettings, mousePoint, newDrawingObject);
            return ShapeParam.GetNonCalculativeSnapPoints(snapPointSettings);
        }

        protected virtual List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            if (snapPointSettings.VertexSnapPointEnable)
            {
                UnitPoint[] points = ShapeParam.Points;
                foreach (UnitPoint currentPoint in points)
                {
                    if (!list.Exists((ISnapPoint x) => x.SnapPoint.EqualsInPrecision4(currentPoint)))
                    {
                        list.Add(new VertextSnapPoint(this, currentPoint));
                    }
                }
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            }
            return list;
        }

        protected virtual void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
            UnitPoint[] points = ShapeParam.Points;
            foreach (UnitPoint currentPoint in points)
            {
                if (!list.Exists((ISnapPoint x) => x.SnapPoint.EqualsInPrecision4(currentPoint)))
                {
                    list.Add(new VertextSnapPoint(this, currentPoint));
                }
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
        }

        protected virtual List<ISnapPoint> CalculateIntersectingSnapPoints(ICanvas canvas, UnitPoint mousePoint)
        {
            List<ISnapPoint> list = new();
            IEnumerable<IDrawObject> mouseHoverObjects = canvas.DataModel.MouseHoverObjects;
            if (!mouseHoverObjects.IsNullOrEmpty() && mouseHoverObjects.Count() > 1)
            {
                UnitPoint unitPoint = SnapPointHelper.smethod_5(canvas, this, mouseHoverObjects, mousePoint, canvas.CoOrdinateSys.GetHitWidth());
                if (unitPoint != UnitPoint.Empty)
                {
                    list.Add(new IntersectSnapPoint(this, unitPoint));
                }
            }
            return list;
        }

        public virtual void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 1; i <= ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i - 1];
                reference = GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
            }
            ShapeParam.Points = array;
        }

        private static UnitPoint GetScallingOffset(UnitPoint pointToScale, SizeF scaleSize, UnitPoint referencePoint)
        {
            UnitPoint unitPoint = pointToScale;
            unitPoint -= referencePoint;
            unitPoint *= scaleSize;
            return unitPoint + referencePoint;
        }

        public virtual void OnMouseMove(ICanvas canvas, UnitPoint point)
        {
            CommonCanvas wPFCommonCanvas = (CommonCanvas)canvas;
            if (!(wPFCommonCanvas.CurrentCommand is DrawCommand) && !(wPFCommonCanvas.CurrentCommand is TextCommand))
            {
                ShapeParam.SetPoint(PointToEdit, point);
            }
            else
            {
                ShapeParam.SetPoint(PointToDraw, point);
            }
        }

        public virtual CommonEnums.eDrawObjectMouseDown OnMouseDown(ICanvas canvas, UnitPoint point)
        {
            CommonCanvas wPFCommonCanvas = (CommonCanvas)canvas;
            if (!(wPFCommonCanvas.CurrentCommand is DrawCommand) && !(wPFCommonCanvas.CurrentCommand is TextCommand))
            {
                if (PointToEdit == -1)
                {
                    IsSelected = false;
                }
                ShapeParam.SetPoint(PointToEdit, point);
            }
            else
            {
                if (PointToDraw != MaxDrawingPoints - 1)
                {
                    PointToDraw++;
                }
                ShapeParam.SetPoint(PointToDraw, point);
            }
            return GetMouseDownDrawingStatus();
        }

        public virtual void OnMouseUp(ICanvas canvas, UnitPoint point)
        {
        }

        public virtual void OnKeyDown(ICanvas canvas, Avalonia.Input.Key key)
        {
        }

        public virtual void CompleteDrawingOperation()
        {
            PointToDraw = 0;
            IsSelected = false;
        }


        public virtual RectangleF GetBoundingRect()
        {
            return GetRectangle();
        }

        public virtual RectangleF GetBoundingRectWOThreshold()
        {
            BoundingRectCount++;
            return GetRectangle();
        }

        public virtual bool PointInObject(ICanvas canvas, UnitPoint point)
        {
            return GetPointInShape(canvas, point);
        }

        public int GetEditPoint(ICanvas canvas, UnitPoint point)
        {
            PointToEdit = IsHitPoint(canvas, point);
            return PointToEdit;
        }

        public virtual void RotateShape(double degree, UnitPoint referencePoint)
        {
            UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
            for (int i = 0; i < ShapeParam.Points.Length; i++)
            {
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(mShapeParam.Points[i], referencePoint, degree);
            }
            ShapeParam.Points = array;
        }

        public virtual IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            return null;
        }

        public virtual IDrawObject ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            return null;
        }

        public virtual IDrawObject ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool handleLoops)
        {
            return null;
        }

        public virtual IDrawObject Create(double offsetBy, bool isInsideOffset)
        {
            return null;
        }

        public virtual UnitPoint[] OffsetEndPoints(double offsetBy)
        {
            return null;
        }

        public virtual UnitPoint CenterOfGravity()
        {
            return new UnitPoint(double.NaN, double.NaN);
        }

        public virtual double Area()
        {
            return double.NaN;
        }

        public abstract UnitPoint Minimum();

        public abstract UnitPoint Maximum();

        public IDrawObject Clone()
        {
            IDrawObject drawObject = CloneMembers();
            drawObject.IsSelected = IsSelected;
            drawObject.OperationMode = OperationMode.Clone();
            drawObject.ProductionRole = ProductionRole;
            drawObject.DxfLayerName = DxfLayerName;
            drawObject.DxfLayerLocked = DxfLayerLocked;
            drawObject.DxfLayerOff = DxfLayerOff;
            drawObject.DxfLayerFrozen = DxfLayerFrozen;
            drawObject.DxfEntityHidden = DxfEntityHidden;
            drawObject.DxfEntityColor = DxfEntityColor;
            drawObject.DxfLayerColor = DxfLayerColor;
            drawObject.DxfDisplayColor = DxfDisplayColor;
            drawObject.DxfUsesInsertLayer = DxfUsesInsertLayer;
            drawObject.DxfEntityLinetype = DxfEntityLinetype;
            drawObject.DxfLayerPattern = DxfLayerPattern;
            drawObject.DxfDisplayPattern = DxfDisplayPattern;
            drawObject.DxfLinetypeScale = DxfLinetypeScale;
            drawObject.DxfDimensionTextOverride = DxfDimensionTextOverride;
            drawObject.IsDxfHatch = IsDxfHatch;
            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
            drawObject.ObjectTypePresentingFor = ObjectTypePresentingFor;
            drawObject.IsMarkingCommandApplied = IsMarkingCommandApplied;
            drawObject.MarkingGroupId = MarkingGroupId;
            ShapeHelper.AssignExistingFamilyId(this, drawObject);
            drawObject.ObjectIndex = ObjectIndex;
            drawObject.LoopId = LoopId;
            drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ShapeParam.Bevel);
            drawObject.BevelOperationMode = BevelOperationMode;
            if (BevelObjects.TopBevelObject != null)
            {
                IDrawObject drawObject2 = BevelObjects.TopBevelObject.Clone();
                ShapeHelper.AssignExistingObjectId(drawObject, drawObject2);
                drawObject.BevelObjects.TopBevelObject = drawObject2;
            }
            if (BevelObjects.TopBevelAttachedObjects != null)
            {
                drawObject.BevelObjects.TopBevelAttachedObjects = BevelObjects.TopBevelAttachedObjects.CloneWithSameId();
            }
            if (BevelObjects.BottomBevelObject != null)
            {
                IDrawObject drawObject3 = BevelObjects.BottomBevelObject.Clone();
                ShapeHelper.AssignExistingObjectId(drawObject, drawObject3);
                drawObject.BevelObjects.BottomBevelObject = drawObject3;
            }
            if (BevelObjects.BottomBevelAttachedObjects != null)
            {
                drawObject.BevelObjects.BottomBevelAttachedObjects = BevelObjects.BottomBevelAttachedObjects.CloneWithSameId();
            }
            return drawObject;
        }

        protected void SetDirty()
        {
            if (ShapeParam != null)
            {
                ShapeParam.SetDirty(isDirty: true);
            }
        }

        public void SetMouseHover(bool isTrue)
        {
            IsMouseHover = isTrue;
        }

        public virtual void OnSelect()
        {
            if (ShapeParam.Layer != null)
            {
                ShapeParam.Layer.SelectedObjects.Add(this);
                ShapeParam.Layer.IsSelectionDirty = true;
            }
        }

        public virtual void OnDeSelect()
        {
            if (ShapeParam.Layer != null)
            {
                ShapeParam.Layer.SelectedObjects.Remove(this);
                ShapeParam.Layer.IsSelectionDirty = true;
            }
        }

        public virtual bool IsGuideObject()
        {
            return false;
        }

        public void ClearParentObjects()
        {
            mlstParentObjects = new List<IDrawObject>();
        }

        public void UpdateInRTreeDirect()
        {
            if (RTreeNode != null && ShapeParam.Layer != null)
            {
                ShapeParam.Layer.RTree.Remove(this);
                ShapeParam.Layer.RTree.Insert(new RTreeNode(this, GetEnvelope()));
            }
        }

        public void UpdateInRTree()
        {
            if (RTreeNode != null && ShapeParam.Layer != null)
            {
                ShapeParam.Layer.RTree.AddToUpdateList(this);
            }
        }

        protected IEnumerable<IDrawObject> GetNeighbourDrawingObjects(bool excludeTargetDrawingObject)
        {
            if (ShapeParam.Layer == null)
            {
                return null;
            }
            Envelope envelope = GetEnvelope();
            IEnumerable<RTreeNode> ienumerable_ = ShapeParam.Layer.RTree.SearchIntersecting(envelope);
            List<IDrawObject> list = RTreeHelper.ExtractIDrawObjects(ienumerable_);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            if (excludeTargetDrawingObject)
            {
                list.Remove(this);
            }
            return list;
        }

        public void SetOperationMode(CommonEnums.eOperationMode operationMode)
        {
            OperationMode.Mode = operationMode;
            if (ShapeParam != null)
            {
                ShapeParam.SetDirty(isDirty: true);
            }
        }

        internal void AssignProductionRole(ProductionRole role)
        {
            ProductionRole = role;
            SetOperationMode(role switch
            {
                ProductionRole.Cut => CommonEnums.eOperationMode.Cutting,
                ProductionRole.Marking => CommonEnums.eOperationMode.Marking,
                _ => OperationMode.Mode
            });
        }

        public void SetProperties(IDrawObject sourceDrawingObject)
        {
            ShapeParam.DAngle = sourceDrawingObject.ShapeParam.DAngle;
            OperationMode = new OperationInfo(sourceDrawingObject.OperationMode.Mode);
            ProductionRole = sourceDrawingObject.ProductionRole;
            DxfLayerName = sourceDrawingObject.DxfLayerName;
            DxfLayerLocked = sourceDrawingObject.DxfLayerLocked;
            DxfLayerOff = sourceDrawingObject.DxfLayerOff;
            DxfLayerFrozen = sourceDrawingObject.DxfLayerFrozen;
            DxfEntityHidden = sourceDrawingObject.DxfEntityHidden;
            DxfEntityColor = sourceDrawingObject.DxfEntityColor;
            DxfLayerColor = sourceDrawingObject.DxfLayerColor;
            DxfDisplayColor = sourceDrawingObject.DxfDisplayColor;
            DxfUsesInsertLayer = sourceDrawingObject.DxfUsesInsertLayer;
            DxfEntityLinetype = sourceDrawingObject.DxfEntityLinetype;
            DxfLayerPattern = sourceDrawingObject.DxfLayerPattern;
            DxfDisplayPattern = sourceDrawingObject.DxfDisplayPattern;
            DxfLinetypeScale = sourceDrawingObject.DxfLinetypeScale;
            DxfDimensionTextOverride = sourceDrawingObject.DxfDimensionTextOverride;
            IsDxfHatch = sourceDrawingObject.IsDxfHatch;
            ShapeParam.IsGenerated = sourceDrawingObject.ShapeParam.IsGenerated;
            ShapeParam.IsConvertedToNormal = sourceDrawingObject.ShapeParam.IsConvertedToNormal;
            ShapeParam.IsLastCut = sourceDrawingObject.ShapeParam.IsLastCut;
            BevelOperationMode = sourceDrawingObject.BevelOperationMode;
            ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(sourceDrawingObject.ShapeParam.Bevel);
            ShapeParam.CutEdgeNotCutEdgeInfo = sourceDrawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
            MarkingGroupId = sourceDrawingObject.MarkingGroupId;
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
                if (disposing)
                {
                    ShapeParam.Dispose();
                }
                disposed = true;
            }
        }

        ~IDrawObject()
        {
            DisposeInternal(disposing: false);
        }
    }
}
