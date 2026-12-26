using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ImportExport;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal abstract partial class IDrawObject
    {
        [ProtoMember(1)]
        public int ObjectIndex = -1;

        [ProtoMember(2, AsReference = true)]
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

        [ProtoMember(3, IsRequired = true)]
        private bool mblnSelected = true;
        [ProtoMember(7)]
        private string mId = string.Empty;
        [ProtoMember(12, AsReference = true)]
        private OperationInfo? mOperationMode;

        [ProtoMember(13, AsReference = true)]
        public List<IDrawObject> mlstParentObjects = [];

        [ProtoMember(10, AsReference = true)]
        [LegacyName("mBevelObjects")]
        private BevelObjects? StoredBevelObjects { get; set; }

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
        [LegacyName("mCutEdgeNotCutEdgeInfo")]
        private CutEdgeNotCutEdgeInfo? StoredCutEdgeNotCutEdgeInfo { get; set; }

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
        [LegacyName("_LineParameters")]
        private List<LineParameter>? LineParameters { get; set; }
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
    internal partial class DrawingLayer(CommonEnums.CanvasLayers canvasLayers0, bool isSelectable) : ICanvasLayer
    {
        [ProtoMember(2, AsReference = true)]
        private List<IDrawObject> mlstIdrawObjects = [];
        [ProtoMember(8)]
        private readonly bool _CanSuspendResumeRTreeUpdate = isSelectable;

        [ProtoMember(9)]
        private bool _CanUpdate = isSelectable;

        [field: ProtoMember(1)]
        [LegacyName("mstrId")]
        public string Id { get; } = Guid.NewGuid().ToString();

        [field: ProtoMember(5)]
        [LegacyName("mstrName")]
        public string Name { get; } = string.Empty;

        [field: ProtoMember(11)]
        [LegacyName("_Type")]
        public CommonEnums.CanvasLayers Type { get; } = canvasLayers0;

        public IEnumerable<IDrawObject> Objects => mlstIdrawObjects;

        [field: ProtoMember(3)]
        [LegacyName("mblnEnabled")]
        public bool Enabled { get; set; } = true;

        [field: ProtoMember(4)]
        [LegacyName("mblnVisible")]
        public bool Visible { get; set; } = true;

        [field: ProtoMember(6)]
        [LegacyName("_IsDirty")]
        public bool IsDirty { get; set; }

        [ProtoAfterDeserialization]
        internal void RestoreSelectionLists()
        {
            GuideObjects ??= [];
            SelectedObjects ??= [];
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
