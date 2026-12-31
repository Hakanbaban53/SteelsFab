using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ImportExport;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace SteelsFab.CadCam.Shared.Core
{
    internal abstract partial class IDrawObject
    {
        public int ObjectIndex = -1;

        private IShapeParameter? mShapeParam;

        public IShapeParameter ShapeParam
        {
            // Every drawing object creates its parameters as it is constructed or loaded.
            get => mShapeParam!;
            set
            {
                mShapeParam = value;
                SetDirty();
            }
        }

        private bool mblnSelected = true;
        private string mId = string.Empty;
        private OperationInfo? mOperationMode;

        public List<IDrawObject> mlstParentObjects = [];

        private BevelObjects? StoredBevelObjects { get; set; }

        public string? LoopId { get; set; }

        public CommonEnums.BevelOperationMode BevelOperationMode { get; set; }

        public bool IsCopyAsArrayObject { get; set; }

        public bool IsRotateObject { get; set; }

        public bool IsMirrorObject { get; set; }

        public bool IsMirrorObjectOriginal { get; set; }

        public bool IsCopyAsArrayOriginal { get; set; }

        public bool IsMouseHover { get; private set; }

        public bool IsMarkingCommandApplied { get; set; }

        internal ProductionRole ProductionRole { get; set; }

        internal string? DxfLayerName { get; set; }

        internal bool DxfLayerLocked { get; set; }

        internal bool DxfLayerOff { get; set; }

        internal bool DxfLayerFrozen { get; set; }

        internal bool DxfEntityHidden { get; set; }

        internal DxfColor? DxfEntityColor { get; set; }

        internal DxfColor? DxfLayerColor { get; set; }

        internal DxfColor? DxfDisplayColor { get; set; }

        internal bool DxfUsesInsertLayer { get; set; }

        internal string? DxfEntityLinetype { get; set; }

        internal DxfLinePattern? DxfLayerPattern { get; set; }

        internal DxfLinePattern? DxfDisplayPattern { get; set; }

        internal double? DxfLinetypeScale { get; set; }

        internal string? DxfDimensionTextOverride { get; set; }

        [field: OptionalField]
        internal bool IsDxfHatch { get; set; }
    }

    internal enum ProductionRole
    {
        Unspecified,
        Cut,
        Marking,
        Auxiliary,
        Excluded
    }

    internal abstract partial class IShapeParameter
    {
        private short isEmptyPointSearched = -1;

        private bool hasEmptyPoint;

        public IDrawObject? OriginalDrawing;
        private ICanvasLayer? _ICanvasLayer;

        private IBevel? _Bevel;

        public double SpExtendedDistance { get; set; }

        public double EpExtendedDistance { get; set; }

        [Browsable(false)]
        public bool IsGenerated { get; set; }

        [Browsable(false)]
        public bool IsReplacementObject { get; set; }

        [Browsable(false)]
        public bool IsLastCut { get; set; }

        private CutEdgeNotCutEdgeInfo? StoredCutEdgeNotCutEdgeInfo { get; set; }

        [Browsable(false)]
        public bool IsConvertedToNormal { get; set; }

        public double DAngle { get; set; }
    }

    internal partial class LineTool : IDrawObject { }

    internal partial class CircleTool : IDrawObject { }

    internal partial class ArcTool : IDrawObject { }

    internal partial class Arc3Tool : IDrawObject { }

    internal partial class RectangleTool : IDrawObject
    {
        private RectangleF boundingRectangle = RectangleF.Null;
    }

    internal partial class PolyLineTool : IDrawObject { }

    internal partial class EllipseTool : IDrawObject { }

    internal partial class LineParameter : IShapeParameter
    {
        protected UnitPoint mStartPoint;

        protected UnitPoint mEndPoint;
    }

    internal partial class CircleParameter : IShapeParameter
    {
        protected UnitPoint mCenterPoint;

        protected double mRadius;

        private bool mFitInside = true;
    }

    internal partial class ArcParameter : IShapeParameter
    {
        protected double mRadius;

        protected UnitPoint mCenterPoint;

        protected UnitPoint mStartPoint = new(0.0, 0.0);

        protected UnitPoint mEndPoint = new(0.0, 0.0);

        private CommonEnums.EArc3PDirection mDirection = CommonEnums.EArc3PDirection.kCCW;

        private UnitPoint m_p1 = UnitPoint.Empty;

        private UnitPoint m_p2 = UnitPoint.Empty;

        private UnitPoint m_p3 = UnitPoint.Empty;

        private double mStartAngle;

        private double mEndAngle;

        [LocalizedDisplayName("ClockWise")]
        [Browsable(false)]
        public bool ClockWise { get; set; }
    }

    internal partial class Arc3Parameter : IShapeParameter
    {
        private UnitPoint mP1 = UnitPoint.Empty;

        private UnitPoint mP2 = UnitPoint.Empty;

        private UnitPoint mP3 = UnitPoint.Empty;

        private UnitPoint mCenterPoint;

        private double mRadius;

        private double mStartAngle;

        private double mEndAngle;

        private CommonEnums.EArc3PDirection m_direction = CommonEnums.EArc3PDirection.kCCW;
    }

    internal partial class RectangleParameter : IShapeParameter
    {
        private UnitPoint PreviousPS = UnitPoint.Empty;

        private UnitPoint PreviousPE = UnitPoint.Empty;

        private UnitPoint PreviousPF = UnitPoint.Empty;

        private UnitPoint PreviousPC = UnitPoint.Empty;

        private double _browsableHeight;

        private double _browsableWidth;

        protected int mStatus;

        private double _angle;

        private double mWidth;

        private double mHeight;

        protected UnitPoint mStartPoint;

        protected UnitPoint mEndPoint;

        protected UnitPoint mFirstPoint;

        protected UnitPoint mSecondPoint;

        private List<LineParameter>? LineParameters { get; set; }
    }

    internal partial class PolyLineParameter : IShapeParameter
    {
        protected List<UnitPoint> mlstPolyLinePoints = [];
    }

    internal partial class EllipseParameter : IShapeParameter
    {
        protected double mXRadius;

        protected double mYRadius;

        protected double mAngle;

        private double mStartAngleR;

        private double mEndAngleR = Math.PI * 2.0;

        protected UnitPoint mCenterPoint;
    }

    internal partial class DrawingLayer(CommonEnums.CanvasLayers canvasLayers, bool isSelectable) : ICanvasLayer
    {
        private List<IDrawObject> mlstIdrawObjects = [];
        private readonly bool _CanSuspendResumeRTreeUpdate = isSelectable;

        private bool _CanUpdate = isSelectable;

        public string Id { get; } = Guid.NewGuid().ToString();

        public string Name { get; } = string.Empty;

        public CommonEnums.CanvasLayers Type { get; } = canvasLayers;

        public IEnumerable<IDrawObject> Objects => mlstIdrawObjects;

        public bool Enabled { get; set; } = true;

        public bool Visible { get; set; } = true;

        public bool IsDirty { get; set; }

        internal void RestoreSelectionLists()
        {
            GuideObjects ??= [];
            SelectedObjects ??= [];
            mlstIdrawObjects ??= [];
        }
    }

    internal partial class TrackLineTool : LineTool
    {
        public CommonEnums.TrackingTypes TrackingType { get; set; }
    }

    internal partial class TrackArcTool : ArcTool
    {
        private bool IsVisibleOnCanvas { get; set; }

        public CommonEnums.TrackingTypes TrackingType { get; set; }

        public bool IsStartPointFixed { get; set; }

        public double ReferenceStartAngle { get; set; }

        public double ReferenceEndAngle { get; set; }
    }
}
