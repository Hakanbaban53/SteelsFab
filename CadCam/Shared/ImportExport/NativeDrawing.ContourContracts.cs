using System.Collections.Generic;
using System.IO;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [ProtoContract(SkipConstructor = true)]
    public partial class JoinTool : IDrawObject
    {
        [ProtoMember(2)]
        private bool mIsCogAreaPositive = true;

        [ProtoMember(3)]
        private UnitPoint _geometryOffset = new(0.0, 0.0);

        [ProtoMember(4)]
        private UnitPoint mOffset;

        [ProtoMember(5)]
        private UnitPoint mFirstShapePoint = UnitPoint.Null;

        public UnitPoint GeometryOffset
        {
            get
            {
                return _geometryOffset;
            }
            set
            {
                _geometryOffset = value;
            }
        }
    }

    [ProtoContract]
    public partial class JointToolParameter : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private List<IDrawObject> mDrawingObjects = new();

        public List<IDrawObject> DrawingObjects
        {
            get
            {
                return mDrawingObjects;
            }
            set
            {
                mDrawingObjects = value;
            }
        }
    }

    [ProtoContract(SkipConstructor = true)]
    public partial class CloseShapeTool : IDrawObject
    {
        [ProtoMember(1)]
        private bool isOuterShape = true;

        [ProtoMember(2)]
        public bool mIsTopBevelDirty;

        [ProtoMember(3)]
        public bool mIsBottomBevelDirty;

        [ProtoMember(4, AsReference = true)]
        private CloseShapeTool mTopBevelCloseShape;

        [ProtoMember(5, AsReference = true)]
        private CloseShapeTool mBottomBevelCloseShape;

        [ProtoMember(6)]
        private RectangleF mCurrentLocation = RectangleF.Null;

        [ProtoMember(9)]
        private bool mIsCogAreaPositive = true;

        [ProtoMember(10)]
        private UnitPoint _geometryOffset = new(0.0, 0.0);

        [ProtoMember(11)]
        private UnitPoint mOffset;

        [ProtoMember(12)]
        private UnitPoint mFirstShapePoint = UnitPoint.Null;

        [ProtoMember(13)]
        private short IsCircleFlag = -1;

        [ProtoMember(14)]
        private bool mIsCircle;

        [ProtoMember(16, AsReference = true)]
        private List<CAMShapeTool> mChildren = new();

        [ProtoMember(18)]
        private CloseShapeCuttingSequence mCloseShapeCuttingSequence;

        [ProtoMember(7, AsReference = true)]
        public CloseShapeTool OffsettedInner { get; set; }

        [ProtoMember(17)]
        public double RotationAngle { get; set; }

        public CloseShapeCuttingSequence CloseShapeCuttingSequence
        {
            get => mCloseShapeCuttingSequence;
            set => mCloseShapeCuttingSequence = value;
        }

        public UnitPoint GeometryOffset
        {
            get
            {
                return _geometryOffset;
            }
            set
            {
                _geometryOffset = value;
            }
        }
    }

    [ProtoContract]
    public partial class CloseShapeParameter : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private List<IDrawObject> mlstDrawingObjects = new();

        [ProtoMember(3)]
        private Dictionary<int, string> originalDrawingObjectMapping = new();

        [ProtoMember(2, AsReference = true)]
        public List<CloseShapeTool> MarkingMappingShapes { get; set; }

        public List<IDrawObject> DrawingObjects
        {
            get
            {
                return mlstDrawingObjects;
            }
            set
            {
                mlstDrawingObjects = value;
            }
        }
    }

    [ProtoContract]
    public partial class CAMShapeTool : IDrawObject
    {
        internal const int DefaultCommonCutGroupId = 0;
        internal const string TransparentFill = "#00FFFFFF";

        [ProtoMember(3)]
        private string _shapeName;

#pragma warning disable CS0414 // Written to and read back by protobuf-net only.
        [ProtoMember(4)]
        private bool isDirty = true;
#pragma warning restore CS0414

        [ProtoMember(5)]
        private UnitPoint _drawingOffset = new(0.0, 0.0);

        [ProtoMember(6)]
        public bool IsShadowShape;

        [ProtoMember(7)]
        public bool IsEditShape;

        [ProtoMember(8)]
        private string _DrawingFillColor = TransparentFill;

        [ProtoMember(9)]
        private int mRotation = 1;

        [ProtoMember(10)]
        private double _rotationAngle;

        [ProtoMember(11)]
        private double _RotationAngleAdjusted;

        [ProtoMember(12)]
        private int mShapeIndex = -1;

        [ProtoMember(13)]
        private int mHoleIndex = -1;

        [ProtoMember(14)]
        private int mIDIndex = -1;

        [ProtoMember(15)]
        private string mUniqueID = string.Empty;

        [ProtoMember(16, AsReference = true)]
        public CloseShapeTool OffsettedPart;

        [ProtoMember(17)]
        private int mGroupId = -1;

        [ProtoMember(18)]
        private int mCommoncutGroupId = DefaultCommonCutGroupId;

        [ProtoMember(1, AsReference = true, DynamicType = true)]
        public object Data { get; set; }

        [ProtoMember(2)]
        public bool NeedToPreviewBevel { get; set; }

        [ProtoMember(19, AsReference = true)]
        public CAMShapeParameter CAMShapeParam
        {
            get
            {
                if (ShapeParam == null)
                {
                    ShapeParam = new CAMShapeParameter();
                }
                return (CAMShapeParameter)ShapeParam;
            }
        }

        public string ShapeName
        {
            get
            {
                if (string.IsNullOrEmpty(_shapeName) && !string.IsNullOrEmpty(Data as string))
                {
                    _shapeName = Path.GetFileNameWithoutExtension(Data as string);
                }
                return _shapeName;
            }
            set
            {
                _shapeName = value;
            }
        }
    }

    [ProtoContract]
    public partial class CAMShapeParameter : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private CloseShapeTool mClosedShapeOuterLayer;

        [ProtoMember(2, AsReference = true)]
        private List<CloseShapeTool> mClosedShapeInnerObjects = new();

        [ProtoMember(3, AsReference = true)]
        private List<CloseShapeTool> mMarkingShapes = new();

        [ProtoMember(4, AsReference = true)]
        private List<CloseShapeTool> mOpenShapes = new();

        [ProtoMember(5, AsReference = true)]
        private List<IDrawObject> mCommonCutObjects = new();

        public CloseShapeTool ClosedShapeOuterLayer
        {
            get
            {
                return mClosedShapeOuterLayer;
            }
            set
            {
                mClosedShapeOuterLayer = value;
            }
        }

        public List<CloseShapeTool> ClosedShapeInnerObjects
        {
            get
            {
                return mClosedShapeInnerObjects;
            }
            set
            {
                mClosedShapeInnerObjects = value;
            }
        }

        public List<CloseShapeTool> MarkingShapes
        {
            get
            {
                return mMarkingShapes;
            }
            private set
            {
                mMarkingShapes = value;
            }
        }

        public List<CloseShapeTool> OpenShapes
        {
            get
            {
                return mOpenShapes;
            }
            private set
            {
                mOpenShapes = value;
            }
        }

        public List<IDrawObject> CommonCutObjects
        {
            get
            {
                return mCommonCutObjects;
            }
            private set
            {
                mCommonCutObjects = value;
            }
        }
    }
}
