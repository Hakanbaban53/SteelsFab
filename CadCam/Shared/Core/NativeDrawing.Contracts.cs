using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Toolpaths;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ImportExport;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [ProtoContract]
    internal abstract partial class IDrawObject
    {
        [ProtoMember(1)]
        public int ObjectIndex = -1;

        [ProtoMember(2, AsReference = true)]
        private IShapeParameter mShapeParam;

        public IShapeParameter ShapeParam
        {
            get => mShapeParam;
            set
            {
                mShapeParam = value;
                SetDirty();
            }
        }

        [ProtoMember(3, IsRequired = true)]
        private bool mblnSelected = true;

        [ProtoMember(4)]
        private int mintPointToEdit;

        [ProtoMember(5)]
        private int mintPointToDraw;

        [ProtoMember(6)]
        private int mAngle;

        [ProtoMember(7)]
        private string mId = string.Empty;

        [ProtoMember(8)]
        private bool mIsParent;

        [ProtoMember(9)]
        private bool mShowNodePoint;

        [ProtoMember(11)]
        private string mFamilyId = string.Empty;

        [ProtoMember(12, AsReference = true)]
        private OperationInfo? mOperationMode;

        [ProtoMember(13, AsReference = true)]
        public List<IDrawObject> mlstParentObjects = [];

        [ProtoMember(22)]
        private CommonEnums.EShape _objectTypePresentingFor;

        [ProtoMember(24)]
        private string markingGroupId = string.Empty;

        [ProtoMember(10, AsReference = true)]
        private BevelObjects? mBevelObjects { get; set; }

        [ProtoMember(14)]
        public string? LoopId { get; set; }

        [ProtoMember(15)]
        public CommonEnums.BevelOperationMode BevelOperationMode { get; set; }

        [ProtoMember(16)]
        public bool IsCopyAsArrayObject { get; set; }

        [ProtoMember(17)]
        public bool IsRotateObject { get; set; }

        [ProtoMember(18)]
        public bool IsMirrorObject { get; set; }

        [ProtoMember(19)]
        public bool IsMirrorObjectOriginal { get; set; }

        [ProtoMember(20)]
        public bool IsCopyAsArrayOriginal { get; set; }

        [ProtoMember(21)]
        public bool IsMouseHover { get; private set; }

        [ProtoMember(23)]
        public bool IsMarkingCommandApplied { get; set; }

        [ProtoMember(25)]
        internal ProductionRole ProductionRole { get; set; }

        [ProtoMember(26)]
        internal string? DxfLayerName { get; set; }

        [ProtoMember(27)]
        internal bool DxfLayerLocked { get; set; }

        [ProtoMember(28)]
        internal bool DxfLayerOff { get; set; }

        [ProtoMember(29)]
        internal bool DxfLayerFrozen { get; set; }

        [ProtoMember(30)]
        internal bool DxfEntityHidden { get; set; }

        [ProtoMember(31)]
        internal DxfColor? DxfEntityColor { get; set; }

        [ProtoMember(32)]
        internal DxfColor? DxfLayerColor { get; set; }

        [ProtoMember(33)]
        internal DxfColor? DxfDisplayColor { get; set; }

        [ProtoMember(34)]
        internal bool DxfUsesInsertLayer { get; set; }

        [ProtoMember(35)]
        internal string? DxfEntityLinetype { get; set; }

        [ProtoMember(36)]
        internal DxfLinePattern? DxfLayerPattern { get; set; }

        [ProtoMember(37)]
        internal DxfLinePattern? DxfDisplayPattern { get; set; }

        [ProtoMember(38)]
        internal double? DxfLinetypeScale { get; set; }

        [ProtoMember(39)]
        internal string? DxfDimensionTextOverride { get; set; }

        [field: OptionalField]
        [ProtoMember(40)]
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

    [ProtoContract]
    internal abstract partial class IShapeParameter
    {
        [ProtoMember(3)]
        private short isEmptyPointSearched = -1;

        [ProtoMember(4)]
        private bool hasEmptyPoint;

        [ProtoMember(5, AsReference = true)]
        public IDrawObject? OriginalDrawing;

        [ProtoMember(10)]
        private bool _IsDirty = true;

        [ProtoMember(11, AsReference = true)]
        private ICanvasLayer? _ICanvasLayer;

        [ProtoMember(13, AsReference = true)]
        private IBevel? _Bevel;

        [ProtoMember(1)]
        public double SpExtendedDistance { get; set; }

        [ProtoMember(2)]
        public double EpExtendedDistance { get; set; }

        [ProtoMember(6)]
        [Browsable(false)]
        public bool IsGenerated { get; set; }

        [ProtoMember(7)]
        [Browsable(false)]
        public bool IsReplacementObject { get; set; }

        [ProtoMember(8)]
        [Browsable(false)]
        public bool IsLastCut { get; set; }

        [ProtoMember(9, AsReference = true)]
        private CutEdgeNotCutEdgeInfo? mCutEdgeNotCutEdgeInfo { get; set; }

        [ProtoMember(12)]
        [Browsable(false)]
        public bool IsConvertedToNormal { get; set; }

        [ProtoMember(14)]
        public double DAngle { get; set; }
    }

    [ProtoContract]
    internal partial class LineTool : IDrawObject { }

    [ProtoContract(SkipConstructor = true)]
    internal partial class CircleTool : IDrawObject { }

    [ProtoContract]
    internal partial class ArcTool : IDrawObject { }

    [ProtoContract(SkipConstructor = true)]
    internal partial class Arc3Tool : IDrawObject { }

    [ProtoContract(SkipConstructor = true)]
    internal partial class RectangleTool : IDrawObject
    {
        [ProtoMember(1)]
        private RectangleF boundingRectangle = RectangleF.Null;
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class PolyLineTool : IDrawObject { }

    [ProtoContract(SkipConstructor = true)]
    internal partial class EllipseTool : IDrawObject { }

    [ProtoContract(SkipConstructor = true)]
    internal partial class LineParameter : IShapeParameter
    {
        [ProtoMember(1)]
        protected UnitPoint mStartPoint;

        [ProtoMember(2)]
        protected UnitPoint mEndPoint;
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class CircleParameter : IShapeParameter
    {
        [ProtoMember(1)]
        protected UnitPoint mCenterPoint;

        [ProtoMember(2)]
        protected double mRadius;

        [ProtoMember(3)]
        private bool mFitInside = true;
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class ArcParameter : IShapeParameter
    {
        [ProtoMember(1)]
        protected double mRadius;

        [ProtoMember(2)]
        protected UnitPoint mCenterPoint;

        [ProtoMember(3)]
        protected UnitPoint mStartPoint = new(0.0, 0.0);

        [ProtoMember(4)]
        protected UnitPoint mEndPoint = new(0.0, 0.0);

        [ProtoMember(5)]
        private CommonEnums.EArc3PDirection mDirection = CommonEnums.EArc3PDirection.kCCW;

        [ProtoMember(6)]
        private UnitPoint m_p1 = UnitPoint.Empty;

        [ProtoMember(7)]
        private UnitPoint m_p2 = UnitPoint.Empty;

        [ProtoMember(8)]
        private UnitPoint m_p3 = UnitPoint.Empty;

        [ProtoMember(10)]
        private double mStartAngle;

        [ProtoMember(11)]
        private double mEndAngle;

        [LocalizedDisplayName("ClockWise")]
        [ProtoMember(9)]
        [Browsable(false)]
        public bool ClockWise { get; set; }
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class Arc3Parameter : IShapeParameter
    {
        [ProtoMember(1)]
        private readonly CommonEnums.EArc3Type mType;

        [ProtoMember(2)]
        private UnitPoint mP1 = UnitPoint.Empty;

        [ProtoMember(3)]
        private UnitPoint mP2 = UnitPoint.Empty;

        [ProtoMember(4)]
        private UnitPoint mP3 = UnitPoint.Empty;

        [ProtoMember(5)]
        private UnitPoint mCenterPoint;

        [ProtoMember(6)]
        private double mRadius;

        [ProtoMember(7)]
        private double mStartAngle;

        [ProtoMember(8)]
        private double mEndAngle;

        [ProtoMember(9)]
        private CommonEnums.EArc3PDirection m_direction = CommonEnums.EArc3PDirection.kCCW;
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class RectangleParameter : IShapeParameter
    {
        [ProtoMember(1)]
        private UnitPoint PreviousPS = UnitPoint.Empty;

        [ProtoMember(2)]
        private UnitPoint PreviousPE = UnitPoint.Empty;

        [ProtoMember(3)]
        private UnitPoint PreviousPF = UnitPoint.Empty;

        [ProtoMember(4)]
        private UnitPoint PreviousPC = UnitPoint.Empty;

        [ProtoMember(5)]
        private double _browsableHeight;

        [ProtoMember(6)]
        private double _browsableWidth;

        [ProtoMember(7)]
        protected int mStatus;

        [ProtoMember(8)]
        private double _angle;

        [ProtoMember(9)]
        private double mWidth;

        [ProtoMember(10)]
        private double mHeight;

        [ProtoMember(11)]
        protected UnitPoint mStartPoint;

        [ProtoMember(12)]
        protected UnitPoint mEndPoint;

        [ProtoMember(13)]
        protected UnitPoint mFirstPoint;

        [ProtoMember(14)]
        protected UnitPoint mSecondPoint;

        [ProtoMember(15, AsReference = true)]
        private List<LineParameter>? _LineParameters { get; set; }
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class PolyLineParameter : IShapeParameter
    {
        [ProtoMember(1)]
        protected List<UnitPoint> mlstPolyLinePoints = [];
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class EllipseParameter : IShapeParameter
    {
        [ProtoMember(1)]
        protected double mXRadius;

        [ProtoMember(2)]
        protected double mYRadius;

        [ProtoMember(3)]
        protected double mAngle;

        [ProtoMember(4)]
        private double mStartAngleR;

        [ProtoMember(5)]
        private double mEndAngleR = Math.PI * 2.0;

        [ProtoMember(6)]
        protected UnitPoint mCenterPoint;
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class DrawingLayer(CommonEnums.CanvasLayers canvasLayers0, bool bool0) : ICanvasLayer
    {
        [ProtoMember(1)]
        private readonly string mstrId = Guid.NewGuid().ToString();

        [ProtoMember(2, AsReference = true)]
        private List<IDrawObject> mlstIdrawObjects = [];

        [ProtoMember(3)]
        private bool mblnEnabled = true;

        [ProtoMember(4)]
        private bool mblnVisible = true;

        [ProtoMember(5)]
        private readonly string mstrName = string.Empty;

        [ProtoMember(6)]
        private bool _IsDirty;

        [ProtoMember(7, AsReference = true)]
        private HashSet<IDrawObject> _SelectedObjects = [];

        [ProtoMember(8)]
        private readonly bool _CanSuspendResumeRTreeUpdate = bool0;

        [ProtoMember(9)]
        private bool _CanUpdate = bool0;

        [ProtoMember(10)]
        private bool _isSelectionDirty;

        [ProtoMember(11)]
        private readonly CommonEnums.CanvasLayers _Type = canvasLayers0;

        [ProtoMember(12, AsReference = true)]
        private List<IDrawObject> _guideObjects = [];

        public string Id => mstrId;

        public string Name => mstrName;

        public CommonEnums.CanvasLayers Type => _Type;

        public IEnumerable<IDrawObject> Objects => mlstIdrawObjects;

        public bool Enabled
        {
            get => mblnEnabled; set => mblnEnabled = value;
        }

        public bool Visible
        {
            get => mblnVisible; set => mblnVisible = value;
        }

        public bool IsDirty
        {
            get => _IsDirty; set => _IsDirty = value;
        }

        [ProtoAfterDeserialization]
        internal void RestoreSelectionLists()
        {
            _guideObjects ??= [];
            _SelectedObjects ??= [];
            mlstIdrawObjects ??= [];
        }
    }

    [ProtoContract]
    internal partial class TrackLineTool : LineTool
    {
        [ProtoMember(1)]
        public CommonEnums.TrackingTypes TrackingType { get; set; }
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class TrackArcTool : ArcTool
    {
        [ProtoMember(1)]
        private bool IsVisibleOnCanvas { get; set; }

        [ProtoMember(2)]
        public CommonEnums.TrackingTypes TrackingType { get; set; }

        [ProtoMember(3)]
        public bool IsStartPointFixed { get; set; }

        [ProtoMember(4)]
        public double ReferenceStartAngle { get; set; }

        [ProtoMember(5)]
        public double ReferenceEndAngle { get; set; }
    }
}
