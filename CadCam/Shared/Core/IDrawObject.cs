using ProtoBuf;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Runtime.Serialization;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal abstract partial class IDrawObject
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            mlstParentObjects ??= [];
        }

        private static long DrawingObjectsCounter;

        [field: ProtoMember(24)]
        [LegacyName("markingGroupId")]
        public string MarkingGroupId { get; set; } = string.Empty;

        public BevelObjects BevelObjects
        {
            get => StoredBevelObjects ??= new BevelObjects(); set => StoredBevelObjects = value;
        }

        [Browsable(false)]
        public bool IsSelected
        {
            get => mblnSelected;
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
            get => mId; set => mId = value;
        }

        [field: ProtoMember(8)]
        [LegacyName("mIsParent")]
        public bool IsParent { get; set; }

        [field: ProtoMember(11)]
        [LegacyName("mFamilyId")]
        public string FamilyId { get; set; } = string.Empty;

        [field: ProtoMember(4)]
        [LegacyName("mintPointToEdit")]
        public int PointToEdit { get; set; }

        [field: ProtoMember(5)]
        [LegacyName("mintPointToDraw")]
        public int PointToDraw { get; set; }

        [field: ProtoMember(6)]
        [LegacyName("mAngle")]
        public int Angle { get; set; }

        public abstract bool IsCloseShape { get; }

        [field: ProtoMember(9)]
        [LegacyName("mShowNodePoint")]
        public bool ShowNodePoint { get; set; }

        public abstract CommonEnums.EShape ObjectType { get; }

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
            return IsDxfHidden
                ? []
                : this switch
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
                CommonEnums.EOperationMode.Cutting => ProductionRole.Cut,
                CommonEnums.EOperationMode.Marking => ProductionRole.Marking,
                CommonEnums.EOperationMode.OpenShape
                    or CommonEnums.EOperationMode.Loop
                    or CommonEnums.EOperationMode.MicroJoint
                    or CommonEnums.EOperationMode.CommonCutConsider
                    or CommonEnums.EOperationMode.CommoncutIgnore => ProductionRole.Unspecified,
                _ => ProductionRole.Unspecified
            }
            : ProductionRole;

        public OperationInfo OperationMode
        {
            get => mOperationMode ??= new OperationInfo(CommonEnums.EOperationMode.Cutting);
            set
            {
                mOperationMode = value;
                ShapeParam?.SetDirty(isDirty: true);
            }
        }

        [field: NonSerialized]
        [LegacyName("_RTreeNode")]
        public RTreeNode? RTreeNode { get; set; }

        [field: ProtoMember(22)]
        [LegacyName("_objectTypePresentingFor")]
        public CommonEnums.EShape ObjectTypePresentingFor { get; set; }

        public abstract List<EndPointsInfo> GetEndPointsInfo();

        public IDrawObject()
        {
            mId = GenerateNewID();
            FamilyId = GenerateNewID();
            ShowNodePoint = ObjectType is not CommonEnums.EShape.CAMShape and not CommonEnums.EShape.ClosedShape;
            OperationMode = new OperationInfo(CommonEnums.EOperationMode.Cutting);
            ObjectTypePresentingFor = ObjectType;
        }

        public abstract EntityObject? GetNetDXFEntity();

        protected abstract IDrawObject CloneMembers();

        public abstract CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus();

        public abstract string GetInfoAsString();

        public abstract RectangleF GetRectangle();

        public virtual Envelope GetEnvelope()
        {
            // A few non-production overlays do not need a specialized envelope.
            // Their bounding rectangle still provides a safe spatial index range.
            try
            {
                RectangleF bounds = GetBoundingRect();
                return bounds.IsEmpty || !double.IsFinite(bounds.Left) || !double.IsFinite(bounds.Top)
                    || !double.IsFinite(bounds.Right) || !double.IsFinite(bounds.Bottom)
                    ? new Envelope()
                    : new Envelope(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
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

        internal abstract Entity? GetDXFEntity();

        public virtual PolyLineTool GetPolyLine()
        {
            PolyLineTool polyLineTool = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(GetPolylinePoints(isAllPoints: false)));
            polyLineTool.Id = Id;
            return polyLineTool;
        }

        public abstract void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side);

        public virtual void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            throw new NotImplementedException(ObjectType.ToString());
        }

        public abstract UnitPoint[] GetPolylinePoints(bool isAllPoints);

        public virtual UnitPoint[]? GetPolyLinePointsForDirection()
        {
            return null;
        }

        public abstract UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type);

        public static string GenerateNewID(string prefix)
        {
            string uniqueId = GetUniqueId();
            return prefix + "_" + HashManager.Instance.Compute(uniqueId);
        }

        private static string GenerateNewID()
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
            MarkingGroupId = GenerateNewID();
        }

        protected static string GetMarkgroupIdInCommentFormat(string mGroupId)
        {
            return string.IsNullOrEmpty(mGroupId) ? string.Empty : string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}|{1}", "MarkGroupId", mGroupId);
        }

        public virtual void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(canvas);

            if (ShapeParam.HasEmptyPoint || (IsDxfHidden && canvas is CadCanvas))
            {
                return;
            }
            if (!IsSelected && !IsMouseHover)
            {
                switch (OperationMode.Mode)
                {
                    case CommonEnums.EOperationMode.Marking:
                        DrawShapeDx(target, canvas, target.DisplayBrush.MarkingBrush, null, target.StrokeWidth);
                        break;
                    case CommonEnums.EOperationMode.OpenShape:
                        DrawShapeDx(target, canvas, target.DisplayBrush.OpenShapeBrush, null, target.StrokeWidth);
                        break;
                    case CommonEnums.EOperationMode.Cutting:
                    case CommonEnums.EOperationMode.Loop:
                    case CommonEnums.EOperationMode.CommonCutConsider:
                    case CommonEnums.EOperationMode.CommoncutIgnore:
                    default:
                        DrawShapeDx(target, canvas, target.DisplayBrush.DrawingBrush, null, target.StrokeWidth);
                        break;
                    case CommonEnums.EOperationMode.MicroJoint:
                        break;
                }
                return;
            }
            DrawShapeDx(target, canvas, target.DisplayBrush.SelectedObjectBrush, null, target.StrokeWidth);
            if (canvas is CadCanvas wPFCadCanvas)
            {
                // Taps gather shapes then, so their handles would only cover small holes.
                if (wPFCadCanvas.IsMultiSelecting || !CanDrawCADSnapPoints(wPFCadCanvas) || !CanDrawCADSnapPointsForCurrentObject() || !wPFCadCanvas.CanDrawNonCalculativeSnapPoints(this))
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
                if (canvas is not CamCanvas)
                {
                    return;
                }
                if (canvas is not CamCanvas wPFCamCanvas || !CanDrawCAMSnapPointsForCurrentObject(wPFCamCanvas))
                {
                    return;
                }
                List<ISnapPoint> otherSnapPoints = GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, canvas.ConfigurationSettings.SnapPointSettings, wPFCamCanvas.MousePoint, wPFCamCanvas.NewDrawingObject);
                if (otherSnapPoints.IsNullOrEmpty())
                {
                    return;
                }
                for (int j = 0; j < otherSnapPoints.Count; j++)
                {
                    if (otherSnapPoints[j] != null)
                    {
                        if (wPFCamCanvas.SnapPoint != null && otherSnapPoints[j].SnapPoint.EqualsInPrecision4(wPFCamCanvas.SnapPoint.SnapPoint))
                        {
                            otherSnapPoints[j].IsAcquired = wPFCamCanvas.SnapPoint.IsAcquired;
                        }
                        Display.DrawSnapPoint(target, otherSnapPoints[j]);
                    }
                }
            }
        }

        public virtual void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Display.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, [.. ShapeParam.Points], IsCloseShape);
        }

        protected static bool CanDrawCADSnapPoints(CadCanvas cadCanvas)
        {
            ArgumentNullException.ThrowIfNull(cadCanvas);
            return cadCanvas.IsAnySnapPointActive && cadCanvas.DataModel.SelectedCount < 100 && cadCanvas.MCommandHelper.LstCopy.Count < 100;
        }

        public bool CanDrawCADSnapPointsForCurrentObject()
        {
            return this is not ErrorTool and not ContourErrorTool;
        }

        private bool CanDrawCAMSnapPointsForCurrentObject(CamCanvas? camCanvas)
        {
            return camCanvas != null && this is CompositeDimensionTool && this != camCanvas.NewDrawingObject;
        }

        public List<ISnapPoint> GetSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            ArgumentNullException.ThrowIfNull(snapPointSettings);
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

        protected virtual List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            ArgumentNullException.ThrowIfNull(snapPointSettings);
            if (snapPointSettings.VertexSnapPointEnable)
            {
                UnitPoint[] points = ShapeParam.Points;
                foreach (UnitPoint currentPoint in points)
                {
                    if (!list.Exists(x => x.SnapPoint.EqualsInPrecision4(currentPoint)))
                    {
                        list.Add(new VertexSnapPoint(this, currentPoint));
                    }
                }
                ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
            }
            return list;
        }

        protected virtual void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            UnitPoint[] points = ShapeParam.Points;
            foreach (UnitPoint currentPoint in points)
            {
                if (!list.Exists(x => x.SnapPoint.EqualsInPrecision4(currentPoint)))
                {
                    list.Add(new VertexSnapPoint(this, currentPoint));
                }
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
        }

        protected virtual List<ISnapPoint> CalculateIntersectingSnapPoints(ICanvas? canvas, UnitPoint mousePoint)
        {
            List<ISnapPoint> list = [];
            if (canvas is null)
            {
                return list;
            }
            IEnumerable<IDrawObject> mouseHoverObjects = canvas.DataModel.MouseHoverObjects;
            if (!mouseHoverObjects.IsNullOrEmpty() && mouseHoverObjects.Count() > 1)
            {
                UnitPoint unitPoint = SnapPointHelper.FindIntersectionSnap(canvas, this, mouseHoverObjects, mousePoint);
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
            ArgumentNullException.ThrowIfNull(canvas);
            CommonCanvas wPFCommonCanvas = (CommonCanvas)canvas;
            if (wPFCommonCanvas.CurrentCommand is not DrawCommand and not TextCommand)
            {
                ShapeParam.SetPoint(PointToEdit, point);
            }
            else
            {
                ShapeParam.SetPoint(PointToDraw, point);
            }
        }

        public virtual CommonEnums.EDrawObjectMouseDown OnMouseDown(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CommonCanvas wPFCommonCanvas = (CommonCanvas)canvas;
            if (wPFCommonCanvas.CurrentCommand is not DrawCommand and not TextCommand)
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
                reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
            }
            ShapeParam.Points = array;
        }

        public virtual IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            return null;
        }

        public virtual IDrawObject? ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            return null;
        }

        public virtual IDrawObject? ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool handleLoops)
        {
            return null;
        }

        public virtual IDrawObject? Create(double offsetBy, bool isInsideOffset)
        {
            return null;
        }

        public virtual UnitPoint[]? OffsetEndPoints(double offsetBy)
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
                IDrawObject topBevelObject = BevelObjects.TopBevelObject.Clone();
                ShapeHelper.AssignExistingObjectId(drawObject, topBevelObject);
                drawObject.BevelObjects.TopBevelObject = topBevelObject;
            }
            if (BevelObjects.TopBevelAttachedObjects != null)
            {
                drawObject.BevelObjects.TopBevelAttachedObjects = BevelObjects.TopBevelAttachedObjects.CloneWithSameId();
            }
            if (BevelObjects.BottomBevelObject != null)
            {
                IDrawObject bottomBevelObject = BevelObjects.BottomBevelObject.Clone();
                ShapeHelper.AssignExistingObjectId(drawObject, bottomBevelObject);
                drawObject.BevelObjects.BottomBevelObject = bottomBevelObject;
            }
            if (BevelObjects.BottomBevelAttachedObjects != null)
            {
                drawObject.BevelObjects.BottomBevelAttachedObjects = BevelObjects.BottomBevelAttachedObjects.CloneWithSameId();
            }
            return drawObject;
        }

        protected void SetDirty()
        {
            ShapeParam?.SetDirty(isDirty: true);
        }

        public void SetMouseHover(bool isTrue)
        {
            IsMouseHover = isTrue;
        }

        public virtual void OnSelect()
        {
            if (ShapeParam.Layer != null)
            {
                _ = ShapeParam.Layer.SelectedObjects.Add(this);
                ShapeParam.Layer.IsSelectionDirty = true;
            }
        }

        public virtual void OnDeSelect()
        {
            if (ShapeParam.Layer != null)
            {
                _ = ShapeParam.Layer.SelectedObjects.Remove(this);
                ShapeParam.Layer.IsSelectionDirty = true;
            }
        }

        public virtual bool IsGuideObject()
        {
            return false;
        }

        public void ClearParentObjects()
        {
            mlstParentObjects = [];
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

        protected IEnumerable<IDrawObject>? GetNeighbourDrawingObjects(bool excludeTargetDrawingObject)
        {
            if (ShapeParam.Layer == null)
            {
                return null;
            }
            Envelope envelope = GetEnvelope();
            IEnumerable<RTreeNode> rTreeNodes = ShapeParam.Layer.RTree.SearchIntersecting(envelope);
            List<IDrawObject> list = RTreeHelper.ExtractIDrawObjects(rTreeNodes);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            if (excludeTargetDrawingObject)
            {
                _ = list.Remove(this);
            }
            return list;
        }

        public void SetOperationMode(CommonEnums.EOperationMode operationMode)
        {
            OperationMode.Mode = operationMode;
            ShapeParam?.SetDirty(isDirty: true);
        }

        internal void AssignProductionRole(ProductionRole role)
        {
            ProductionRole = role;
            SetOperationMode(role switch
            {
                ProductionRole.Cut => CommonEnums.EOperationMode.Cutting,
                ProductionRole.Marking => CommonEnums.EOperationMode.Marking,
                ProductionRole.Unspecified or ProductionRole.Auxiliary or ProductionRole.Excluded or _ => OperationMode.Mode
            });
        }

        public void SetProperties(IDrawObject sourceDrawingObject)
        {
            ArgumentNullException.ThrowIfNull(sourceDrawingObject);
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

    }
}
